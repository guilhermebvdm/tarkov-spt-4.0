using System.Diagnostics;

namespace IlIndex;

sealed class Options
{
    public string? Command;
    public List<string> Args = [];
    public string? Game, Ns, In, Name, Cache, Target;
    public List<string>? Asm;
    public List<string> Add = [];
    public int Depth = 1, Limit = 200;
    public bool Virtual, Raw, Rebuild, Time, NoAccessors, Exact, Src, Conflicts;

    public static Options Parse(string[] argv)
    {
        var o = new Options();
        for (int i = 0; i < argv.Length; i++)
        {
            var a = argv[i];
            string? inline = null;
            if (a.StartsWith("--") && a.Contains('=')) { inline = a[(a.IndexOf('=') + 1)..]; a = a[..a.IndexOf('=')]; }
            string Value() => inline ?? (++i < argv.Length ? argv[i] : throw new ArgumentException($"{a} needs a value"));
            List<string> ListValue() => [.. Value().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
            switch (a)
            {
                case "--game": o.Game = Value(); break;
                case "--asm": (o.Asm ??= []).AddRange(ListValue()); break;
                case "--add": o.Add.AddRange(ListValue()); break;
                case "--ns": o.Ns = Value(); break;
                case "--in": o.In = Value(); break;
                case "--name": o.Name = Value(); break;
                case "--no-accessors": o.NoAccessors = true; break;
                case "--cache": o.Cache = Value(); break;
                case "--depth": o.Depth = Math.Max(1, int.Parse(Value())); break;
                case "--limit": o.Limit = int.Parse(Value()); break;
                case "--virtual": o.Virtual = true; break;
                case "--raw": o.Raw = true; break;
                case "--rebuild": o.Rebuild = true; break;
                case "--time": o.Time = true; break;
                case "--exact": o.Exact = true; break;
                case "--related": o.Exact = false; break;
                case "--src": o.Src = true; break;
                case "--target": o.Target = Value(); break;
                case "--conflicts": o.Conflicts = true; break;
                case "-h": case "--help": o.Command = "help"; break;
                default:
                    if (a.StartsWith("--")) throw new ArgumentException($"unknown option {a}");
                    if (o.Command == null) o.Command = a; else o.Args.Add(a);
                    break;
            }
        }
        return o;
    }
}

static class Program
{
    const string Usage = """
        il-index - exact call index read from the IL of .NET DLLs (EFT + mods)

        usage: il-index <query> [args] [options]
          callers   <Type::Method>        who calls it (call/callvirt/newobj/ldftn/ldvirtftn)
          callees   <Type::Method>        what it calls (lambda/async bodies folded in)
          overrides <Type::Method>        every override/implementation, transitively
          field     <Type::field>         who writes (stfld/stsfld) and reads (ldfld/ldsfld/ldflda)
          events    <Type::Event>         who calls add_/remove_ (+= without -=)
          cross     <asmA> <asmB>         methods of B called from A
          find      <text>                symbols whose id contains text (case-insensitive)
          source    <Type::Method>        the method's source, numbered (EFT dump or mod source; see sources.json)
          patches                         Harmony patches of every DLL in BepInEx/plugins, by target + conflicts
          index                           build/refresh the caches and print stats

        Type may be full (EFT.BotOwner) or short (BotOwner); nested as Outer/Inner or Outer+Inner;
        `1 arity optional. Add (params) to pick one overload: Foo::Bar(Int32,String).

        options:
          --game <path>        game root (default: $SPT_PATH > .spt-path > D:/SPT)
          --asm a,b            replace the default DLL set (aliases: eft sain bigbrain orbit untar morebots icm fika
                               all-plugins, a DLL name searched under BepInEx/plugins, or a path)
          --add a,b            add DLLs to the default set
          --ns <prefix>        keep only results whose type starts with prefix
          --in <asm>           keep only results from that assembly (name or alias)
          --name <text>        keep only results whose member name contains text (case-insensitive)
          --no-accessors       hide property getters/setters (get_*/set_*)
          --depth N            follow callers/callees N levels (tree)
          --virtual            callers: also list callers of the base/interface methods it overrides
          --raw                callees: do not fold or hide compiler-generated members
          --exact              events: only the declaration given (default joins base/interface/derived ones)
          --src                append file:line (method start) to every result
          --target <T::M>      patches: only patches on that method
          --conflicts          patches: only the conflict summary
          --limit N            max result lines (default 200, 0 = all)
          --rebuild            ignore the cache
          --time               print load/query time to stderr
        """;

    static int Main(string[] argv)
    {
        Options o;
        try { o = Options.Parse(argv); }
        catch (Exception e) when (e is ArgumentException or FormatException)
        {
            Console.Error.WriteLine("error: " + e.Message);
            return 2;
        }
        if (o.Command is null or "help") { Console.WriteLine(Usage); return o.Command == null ? 2 : 0; }

        var sw = Stopwatch.StartNew();
        var repo = Inputs.RepoRoot();
        var game = Inputs.GamePath(o, repo);
        var cacheDir = o.Cache ?? Path.Combine(repo, "scripts", "il-index", ".cache");

        if (o.Command == "patches") // independent of the call index: scans all of BepInEx/plugins
        {
            var patches = PatchScanner.LoadAll(game, cacheDir, o.Rebuild, out int dllCount);
            if (dllCount == 0) { Console.Error.WriteLine($"error: no DLL under {game}/BepInEx/plugins"); return 2; }
            var prc = PatchReport.Print(patches, o, dllCount);
            if (o.Time) Console.Error.WriteLine($"[time] total {sw.ElapsedMilliseconds} ms");
            return prc;
        }

        var dlls = Inputs.ResolveDlls(o, game);
        if (dlls.Count == 0) { Console.Error.WriteLine($"error: no DLL found (game path: {game})"); return 2; }
        var g = Inputs.Load(dlls, game, cacheDir, o.Rebuild);
        var loadMs = sw.ElapsedMilliseconds;

        var q = new Queries(g, o, new SourceLocator(g, repo));
        int rc;
        try
        {
            string Arg(int i) => i < o.Args.Count ? o.Args[i] : throw new ArgumentException($"'{o.Command}' needs {i + 1} argument(s)");
            rc = o.Command switch
            {
                "callers" => q.Callers(Arg(0)),
                "callees" => q.Callees(Arg(0)),
                "overrides" => q.Overrides(Arg(0)),
                "field" => q.Field(Arg(0)),
                "events" => q.Events(Arg(0)),
                "cross" => q.Cross(Arg(0), Arg(1)),
                "find" => q.Find(Arg(0)),
                "source" => q.Source(Arg(0)),
                "index" => q.Stats(game, cacheDir),
                _ => throw new ArgumentException($"unknown query '{o.Command}' (try --help)"),
            };
        }
        catch (ArgumentException e)
        {
            Console.Error.WriteLine("error: " + e.Message);
            rc = 2;
        }
        if (o.Time) Console.Error.WriteLine($"[time] load {loadMs} ms, total {sw.ElapsedMilliseconds} ms");
        return rc;
    }
}
