using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Mono.Cecil;

namespace IlIndex;

/// <summary>Game path, input DLL set and the on-disk cache.</summary>
static class Inputs
{
    /// <summary>Alias → DLL. A name with '/' is relative to the game root; a bare file name is searched under BepInEx/plugins.</summary>
    public static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["eft"] = "EscapeFromTarkov_Data/Managed/Assembly-CSharp.dll",
        ["sain"] = "SAIN.dll",
        ["bigbrain"] = "DrakiaXYZ-BigBrain.dll",
        ["orbit"] = "ORBIT.dll",
        ["untar"] = "UNTARGHPlugin.dll",
        ["morebots"] = "MoreBotsPlugin.dll",
        ["icm"] = "TRLImmersiveCombatMedicine.dll",
        ["fika"] = "Fika.Core.dll",
        ["visceral"] = "VisceralCombat.dll",
        ["bloodfx"] = "VolumetricBloodFX.dll",
        ["bundleloader"] = "nexus-bundleloader.dll",
    };

    public static readonly string[] Defaults = ["eft", "sain", "bigbrain", "orbit", "untar", "morebots", "icm"];

    public static string RepoRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            for (var d = new DirectoryInfo(start); d != null; d = d.Parent)
                if (File.Exists(Path.Combine(d.FullName, "AGENTS.md")) && Directory.Exists(Path.Combine(d.FullName, "scripts", "il-index")))
                    return d.FullName;
        return Directory.GetCurrentDirectory();
    }

    /// <summary>Same precedence as compile-mod.sh: --game &gt; $SPT_PATH &gt; .spt-path &gt; D:/SPT.</summary>
    public static string GamePath(Options o, string repo)
    {
        if (!string.IsNullOrWhiteSpace(o.Game)) return o.Game!;
        var env = Environment.GetEnvironmentVariable("SPT_PATH");
        if (!string.IsNullOrWhiteSpace(env)) return env;
        var file = Path.Combine(repo, ".spt-path");
        if (File.Exists(file))
        {
            var line = File.ReadAllLines(file).LastOrDefault(l => l.StartsWith("SPT_PATH="));
            if (line != null && line.Length > 9) return line[9..].Trim();
        }
        return "D:/SPT";
    }

    public static string Managed(string game) => Path.Combine(game, "EscapeFromTarkov_Data", "Managed");
    static string Plugins(string game) => Path.Combine(game, "BepInEx", "plugins");

    public static List<string> ResolveDlls(Options o, string game)
    {
        var specs = new List<string>(o.Asm ?? [.. Defaults]);
        specs.AddRange(o.Add);
        var result = new List<string>();
        foreach (var spec in specs)
        {
            var found = Expand(spec, game).ToList();
            if (found.Count == 0) Console.Error.WriteLine($"warn: '{spec}' not found under {game} - skipped");
            foreach (var f in found)
                if (!result.Contains(f, StringComparer.OrdinalIgnoreCase)) result.Add(f);
        }
        return result;
    }

    static IEnumerable<string> Expand(string spec, string game)
    {
        if (spec.Equals("all-plugins", StringComparison.OrdinalIgnoreCase))
        {
            if (Directory.Exists(Plugins(game)))
                foreach (var f in Directory.EnumerateFiles(Plugins(game), "*.dll", SearchOption.AllDirectories)) yield return Path.GetFullPath(f);
            yield break;
        }
        var target = Aliases.TryGetValue(spec, out var a) ? a : spec;
        if (!target.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) target += ".dll";

        foreach (var candidate in new[] { target, Path.Combine(game, target), Path.Combine(Managed(game), target), Path.Combine(Plugins(game), target) })
            if (File.Exists(candidate)) { yield return Path.GetFullPath(candidate); yield break; }

        if (target.Contains('/') || target.Contains('\\') || !Directory.Exists(Plugins(game))) yield break;
        var hit = Directory.EnumerateFiles(Plugins(game), target, SearchOption.AllDirectories).FirstOrDefault();
        if (hit != null) yield return Path.GetFullPath(hit);
    }

    /// <summary>Resolver over Managed + BepInEx/core + every plugin folder, so cross-assembly refs get their real names.</summary>
    internal static DefaultAssemblyResolver MakeResolver(string game, IEnumerable<string> dlls)
    {
        var r = new DefaultAssemblyResolver();
        foreach (var d in r.GetSearchDirectories()) r.RemoveSearchDirectory(d);
        var dirs = new List<string> { Managed(game), Path.Combine(game, "BepInEx", "core") };
        dirs.AddRange(dlls.Select(f => Path.GetDirectoryName(f)!));
        if (Directory.Exists(Plugins(game)))
            dirs.AddRange(Directory.EnumerateFiles(Plugins(game), "*.dll", SearchOption.AllDirectories).Select(f => Path.GetDirectoryName(f)!));
        foreach (var d in dirs.Where(Directory.Exists).Distinct(StringComparer.OrdinalIgnoreCase)) r.AddSearchDirectory(d);
        return r;
    }

    public static string CacheFile(string cacheDir, string dll)
    {
        var full = Path.GetFullPath(dll).Replace('\\', '/').ToLowerInvariant();
        var hash = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(full)))[..10].ToLowerInvariant();
        return Path.Combine(cacheDir, Path.GetFileNameWithoutExtension(dll) + "-" + hash + ".idx");
    }

    /// <summary>Loads each DLL from cache (keyed by path + size + mtime) or indexes it and saves the cache.</summary>
    public static Graph Load(List<string> dlls, string game, string cacheDir, bool rebuild)
    {
        Directory.CreateDirectory(cacheDir);
        var g = new Graph();
        DefaultAssemblyResolver? resolver = null;
        try
        {
            foreach (var dll in dlls)
            {
                var fi = new FileInfo(dll);
                var cache = CacheFile(cacheDir, dll);
                var ix = rebuild ? null : AsmIndex.TryLoad(cache, fi.FullName, fi.Length, fi.LastWriteTimeUtc.Ticks);
                if (ix == null)
                {
                    resolver ??= MakeResolver(game, dlls);
                    var sw = Stopwatch.StartNew();
                    Console.Error.Write($"indexing {fi.Name} ... ");
                    int errors;
                    try { ix = Indexer.Build(fi.FullName, resolver, out errors); }
                    catch (BadImageFormatException)
                    {
                        // native DLLs sit next to plugins (e.g. libcrc32_pclmulqdq.dll): not .NET, nothing to index
                        Console.Error.WriteLine("skipped (not a .NET assembly)");
                        continue;
                    }
                    ix.Save(cache);
                    Console.Error.WriteLine($"{ix.Defs.Count} methods, {ix.Edges.Count} calls, {ix.Fields.Count} field accesses in {sw.Elapsed.TotalSeconds:F1}s"
                        + (errors > 0 ? $" ({errors} unreadable bodies)" : ""));
                }
                g.Merge(ix);
            }
        }
        finally { resolver?.Dispose(); }
        return g;
    }
}
