using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace IlIndex;

/// <summary>Where a method lives in source: repo-relative file and 1-based line range of the whole declaration.</summary>
sealed record SrcLoc(string File, int Start, int End, string? Note);

/// <summary>Maps an indexed symbol to its declaration in the decompiled EFT dump or in a mod's source folder.</summary>
sealed class SourceLocator
{
    readonly Graph g;
    readonly string repo;
    readonly Dictionary<string, (string Root, bool Dump)> roots = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, CsFile?> files = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, List<string>> csFiles = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<int, (SrcLoc? Loc, string? Why)> cache = [];
    Dictionary<string, string>? dumpPaths;

    public SourceLocator(Graph g, string repo)
    {
        this.g = g;
        this.repo = repo;
        var config = Path.Combine(repo, "scripts", "il-index", "sources.json");
        if (!File.Exists(config)) return;
        using var doc = JsonDocument.Parse(File.ReadAllText(config));
        foreach (var p in doc.RootElement.EnumerateObject())
        {
            if (p.Name.StartsWith('_')) continue;
            var (root, dump) = p.Value.ValueKind == JsonValueKind.String
                ? (p.Value.GetString()!, false)
                : (p.Value.GetProperty("root").GetString()!, p.Value.TryGetProperty("layout", out var l) && l.GetString() == "eft-dump");
            var resolved = ResolveRoot(root);
            if (resolved != null) roots[p.Name] = (resolved, dump);
        }
    }

    string? ResolveRoot(string root)
    {
        const string token = "{active-fork}";
        int i = root.IndexOf(token, StringComparison.Ordinal);
        if (i < 0) return Path.Combine(repo, root);
        var modDir = Path.Combine(repo, root[..i]);
        string? fork = null;
        var marker = Path.Combine(modDir, ".active-fork");
        if (File.Exists(marker)) fork = File.ReadAllText(marker).Trim();
        else if (Directory.Exists(Path.Combine(modDir, "modded"))) fork = "modded";
        else if (Directory.Exists(modDir))
            fork = Directory.GetDirectories(modDir, "modded-V*").Select(Path.GetFileName)
                .Select(n => (Name: n!, Num: int.TryParse(Regex.Match(n!, @"^modded-V(\d+)").Groups[1].Value, out var k) ? k : -1))
                .Where(x => x.Num >= 0).OrderByDescending(x => x.Num).Select(x => x.Name).FirstOrDefault();
        return fork == null ? null : Path.Combine(modDir, fork + root[(i + token.Length)..]);
    }

    public string Rel(string path) => Path.GetRelativePath(repo, path).Replace('\\', '/');

    public SrcLoc? Locate(int sym, out string? why)
    {
        if (!cache.TryGetValue(sym, out var c)) cache[sym] = c = (Find(sym, out var w), w);
        why = c.Why;
        return c.Loc;
    }

    SrcLoc? Find(int sym, out string? why)
    {
        why = null;
        string? note = null;
        if (g.Defs.TryGetValue(sym, out var d) && d.Origin >= 0)
        {
            note = $"compiler-generated {g.Syms[sym].Name} lives inside {g.Syms[d.Origin].Name}";
            sym = d.Origin;
        }
        var s = g.Syms[sym];
        if (!roots.TryGetValue(s.Asm, out var root))
        {
            why = $"no source mapped for assembly {s.Asm} (scripts/il-index/sources.json)";
            return null;
        }
        if (!Directory.Exists(root.Root))
        {
            why = root.Dump ? $"decompiled dump not found at {Rel(root.Root)} - run: bash scripts/decompile-eft.sh" : $"source folder not found: {Rel(root.Root)}";
            return null;
        }

        var chain = s.Type.Split('/');
        var candidates = root.Dump ? DumpFiles(root.Root, chain[0]) : SearchFiles(root.Root, chain[0]);
        if (candidates.Count == 0)
        {
            why = $"type {chain[0]} not found under {Rel(root.Root)}";
            return null;
        }
        foreach (var file in candidates)
        {
            var f = Load(file);
            if (f == null) continue;
            var body = f.FindTypeChain(chain);
            if (body == null) continue;
            var hit = f.FindMember(body.Value.Open, body.Value.Close, BaseName(chain[^1]), s.Name, s.Sig);
            if (hit == null) continue;
            var n = string.Join("; ", new[] { note, hit.Value.Note }.Where(x => x != null));
            return new SrcLoc(Rel(file), f.Line(hit.Value.Start), f.Line(hit.Value.End), n.Length == 0 ? null : n);
        }
        why = $"{s.Name} not found in {string.Join(", ", candidates.Select(Rel))}";
        return null;
    }

    CsFile? Load(string file)
    {
        if (!files.TryGetValue(file, out var f))
            files[file] = f = File.Exists(file) ? new CsFile(File.ReadAllText(file)) : null;
        return f;
    }

    /// <summary>EFT dump rule: folder = namespace (dots kept), file = name minus backtick + "-arity" (types-index.json "path" when it diverges).</summary>
    List<string> DumpFiles(string root, string outer)
    {
        int dot = outer.LastIndexOf('.');
        var ns = dot < 0 ? "" : outer[..dot];
        var name = dot < 0 ? outer : outer[(dot + 1)..];
        int tick = name.IndexOf('`');
        var baseName = Sanitize(tick < 0 ? name : name[..tick]);
        var dir = ns.Length == 0 ? root : Path.Combine(root, Sanitize(ns));
        var result = new List<string>();

        dumpPaths ??= LoadDumpPaths(root);
        if (dumpPaths.TryGetValue(outer, out var mapped)) result.Add(Path.Combine(root, mapped));
        result.Add(Path.Combine(dir, baseName + (tick < 0 ? "" : "-" + name[(tick + 1)..]) + ".cs"));
        // obfuscated generics lose `N in IL (AICoreLayerClass) but the dump keeps it (AICoreLayerClass-1.cs)
        if (tick < 0 && Directory.Exists(dir)) result.AddRange(Directory.EnumerateFiles(dir, baseName + "-*.cs"));
        return result.Where(File.Exists).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    static Dictionary<string, string> LoadDumpPaths(string root)
    {
        var map = new Dictionary<string, string>();
        var index = Path.Combine(Path.GetDirectoryName(root)!, "types-index.json");
        if (!File.Exists(index)) return map;
        using var doc = JsonDocument.Parse(File.ReadAllText(index));
        if (!doc.RootElement.TryGetProperty("types", out var types)) return map;
        foreach (var t in types.EnumerateArray())
            if (t.TryGetProperty("path", out var p) && t.TryGetProperty("fqn", out var fqn))
                map[fqn.GetString()!] = p.GetString()!;
        return map;
    }

    static string Sanitize(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s) sb.Append("<>:\"/\\|?*".Contains(ch) ? '_' : ch);
        return sb.ToString();
    }

    /// <summary>Any layout: files declaring the type, those in the right namespace first.</summary>
    List<string> SearchFiles(string root, string outer)
    {
        if (!csFiles.TryGetValue(root, out var all))
            csFiles[root] = all = Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
                .Where(f => !Regex.IsMatch("/" + Path.GetRelativePath(root, f).Replace('\\', '/'), @"/(bin|obj|graphify-out|References|\.git)/", RegexOptions.IgnoreCase)).ToList();
        int dot = outer.LastIndexOf('.');
        var ns = dot < 0 ? "" : outer[..dot];
        var decl = new Regex(@"\b(class|struct|interface|enum|record)\s+" + Regex.Escape(BaseName(outer[(dot + 1)..])) + @"\b");
        var hits = new List<(string File, bool Ns)>();
        foreach (var f in all)
        {
            var text = File.ReadAllText(f);
            if (decl.IsMatch(text)) hits.Add((f, ns.Length == 0 || Regex.IsMatch(text, @"\bnamespace\s+" + Regex.Escape(ns) + @"\s*[;{]")));
        }
        return hits.OrderBy(h => h.Ns ? 0 : 1).Select(h => h.File).ToList();
    }

    internal static string BaseName(string typeName)
    {
        int dot = typeName.LastIndexOf('.');
        var n = dot < 0 ? typeName : typeName[(dot + 1)..];
        int tick = n.IndexOf('`');
        return tick < 0 ? n : n[..tick];
    }

    public string? DllOf(string asm) => g.Loaded.FirstOrDefault(l => l.AsmName == asm).Path;

    public IEnumerable<(int Line, string Text)> Lines(SrcLoc loc)
    {
        var f = Load(Path.Combine(repo, loc.File));
        if (f == null) yield break;
        for (int i = loc.Start; i <= loc.End && i <= f.LineCount; i++) yield return (i, f.LineText(i));
    }
}

/// <summary>A C# file with strings/comments/preprocessor lines blanked out, so braces and names can be matched structurally.</summary>
sealed class CsFile
{
    public readonly string Text, M;
    readonly int[] depth, close, lineStarts;

    public CsFile(string text)
    {
        Text = text;
        M = Mask(text);
        depth = new int[M.Length + 1];
        close = new int[M.Length];
        var stack = new Stack<int>();
        int dd = 0;
        for (int i = 0; i < M.Length; i++)
        {
            depth[i] = dd;
            close[i] = -1;
            if (M[i] == '{') { stack.Push(i); dd++; }
            else if (M[i] == '}' && stack.Count > 0) { close[stack.Pop()] = i; dd--; }
        }
        depth[M.Length] = dd;
        var ls = new List<int> { 0 };
        for (int i = 0; i < text.Length; i++) if (text[i] == '\n') ls.Add(i + 1);
        lineStarts = [.. ls];
    }

    public int Line(int pos)
    {
        int i = Array.BinarySearch(lineStarts, pos);
        return (i >= 0 ? i : ~i - 1) + 1;
    }

    public string LineText(int line)
    {
        int a = lineStarts[line - 1];
        int b = line < lineStarts.Length ? lineStarts[line] : Text.Length;
        return Text[a..b].TrimEnd('\r', '\n');
    }

    public int LineCount => lineStarts.Length;

    // ---- masking ----------------------------------------------------------------------------

    static string Mask(string s)
    {
        var m = s.ToCharArray();
        bool lineStart = true;
        for (int i = 0; i < s.Length;)
        {
            char c = s[i];
            if (c == '\n') { lineStart = true; i++; continue; }
            if (lineStart && c == '#')
            {
                int e = s.IndexOf('\n', i);
                if (e < 0) e = s.Length;
                Blank(m, i, e); i = e; continue;
            }
            if (!char.IsWhiteSpace(c)) lineStart = false;
            int end = SkipNonCode(s, i);
            if (end > i) { Blank(m, i, end); i = end; continue; }
            i++;
        }
        return new string(m);
    }

    static void Blank(char[] m, int a, int b)
    {
        for (int k = a; k < b && k < m.Length; k++) if (m[k] != '\n' && m[k] != '\r') m[k] = ' ';
    }

    /// <summary>If s[i] starts a comment, string or char literal, returns the index just after it; otherwise i.</summary>
    static int SkipNonCode(string s, int i)
    {
        int n = s.Length;
        char c = s[i], nx = i + 1 < n ? s[i + 1] : '\0';
        if (c == '/' && nx == '/') { int e = s.IndexOf('\n', i); return e < 0 ? n : e; }
        if (c == '/' && nx == '*') { int e = s.IndexOf("*/", i + 2, StringComparison.Ordinal); return e < 0 ? n : e + 2; }
        if (c == '\'')
        {
            int j = i + 1;
            while (j < n && s[j] != '\'' && s[j] != '\n') j += s[j] == '\\' ? 2 : 1;
            return Math.Min(j + 1, n);
        }
        if (i > 0 && (char.IsLetterOrDigit(s[i - 1]) || s[i - 1] == '_')) return i;

        int q = i;
        bool interp = false, verbatim = false;
        while (q < n && (s[q] == '$' || s[q] == '@')) { if (s[q] == '$') interp = true; else verbatim = true; q++; }
        if (q >= n || s[q] != '"') return i;
        if (!verbatim && q + 2 < n && s[q + 1] == '"' && s[q + 2] == '"')
        {
            int k = q;
            while (k < n && s[k] == '"') k++;
            var fence = new string('"', k - q);
            int e = s.IndexOf(fence, k, StringComparison.Ordinal);
            return e < 0 ? n : e + fence.Length;
        }
        int j2 = q + 1;
        while (j2 < n)
        {
            char d = s[j2];
            if (verbatim)
            {
                if (d == '"') { if (j2 + 1 < n && s[j2 + 1] == '"') { j2 += 2; continue; } return j2 + 1; }
            }
            else
            {
                if (d == '\\') { j2 += 2; continue; }
                if (d == '"') return j2 + 1;
                if (d == '\n') return j2;
            }
            if (interp && d == '{')
            {
                if (j2 + 1 < n && s[j2 + 1] == '{') { j2 += 2; continue; }
                j2 = SkipHole(s, j2 + 1);
                continue;
            }
            j2++;
        }
        return n;
    }

    static int SkipHole(string s, int j)
    {
        int d = 0;
        while (j < s.Length)
        {
            int e = SkipNonCode(s, j);
            if (e > j) { j = e; continue; }
            if (s[j] == '{') d++;
            else if (s[j] == '}') { if (d == 0) return j + 1; d--; }
            j++;
        }
        return s.Length;
    }

    // ---- types ------------------------------------------------------------------------------

    /// <summary>Body braces of Outer/Inner/... (Cecil nested names).</summary>
    public (int Open, int Close)? FindTypeChain(string[] chain)
    {
        int from = 0, to = M.Length, want = -1;
        (int, int)? body = null;
        foreach (var part in chain)
        {
            body = FindType(SourceLocator.BaseName(part), from, to, want);
            if (body == null) return null;
            from = body.Value.Item1 + 1;
            to = body.Value.Item2;
            want = depth[from];
        }
        return body;
    }

    (int, int)? FindType(string name, int from, int to, int wantDepth)
    {
        var re = new Regex(@"\b(?:class|struct|interface|enum|record(?:\s+(?:class|struct))?)\s+" + Regex.Escape(name) + @"\b");
        (int, int)? best = null;
        int bestDepth = int.MaxValue;
        for (var m = re.Match(M, from, to - from); m.Success; m = m.NextMatch())
        {
            int d = depth[m.Index];
            if (wantDepth >= 0 ? d != wantDepth : d >= bestDepth) continue;
            int open = -1;
            for (int j = m.Index + m.Length; j < to; j++)
            {
                if (M[j] == '{') { open = j; break; }
                if (M[j] == ';') break;
            }
            if (open < 0 || close[open] < 0) continue;
            best = (open, close[open]);
            bestDepth = d;
            if (wantDepth >= 0) break;
        }
        return best;
    }

    // ---- members ----------------------------------------------------------------------------

    static readonly Dictionary<string, string> Operators = new()
    {
        ["op_Addition"] = "+", ["op_Subtraction"] = "-", ["op_Multiply"] = "*", ["op_Division"] = "/", ["op_Modulus"] = "%",
        ["op_Equality"] = "==", ["op_Inequality"] = "!=", ["op_LessThan"] = "<", ["op_GreaterThan"] = ">",
        ["op_LessThanOrEqual"] = "<=", ["op_GreaterThanOrEqual"] = ">=", ["op_UnaryNegation"] = "-", ["op_UnaryPlus"] = "+",
        ["op_LogicalNot"] = "!", ["op_OnesComplement"] = "~", ["op_Increment"] = "++", ["op_Decrement"] = "--",
        ["op_BitwiseAnd"] = "&", ["op_BitwiseOr"] = "|", ["op_ExclusiveOr"] = "^", ["op_LeftShift"] = "<<", ["op_RightShift"] = ">>",
        ["op_True"] = "true", ["op_False"] = "false",
    };

    static readonly HashSet<string> NotDeclPrefix =
        ["new", "return", "await", "throw", "else", "case", "goto", "yield", "in", "is", "as", "nameof", "typeof", "sizeof", "default", "when", "and", "or", "not"];

    /// <summary>Declaration of IL member <paramref name="il"/> (method, .ctor, accessor, event, operator) inside a type body.</summary>
    public (int Start, int End, string? Note)? FindMember(int open, int closeBrace, string typeName, string il, string sig)
    {
        int md = depth[open + 1];
        string? iface = null;
        var name = il;
        int lastDot = il.LastIndexOf('.');
        if (lastDot > 0 && il != ".ctor" && il != ".cctor")
        {
            iface = SourceLocator.BaseName(il[..lastDot]);
            name = il[(lastDot + 1)..];
        }
        var prefix = iface == null ? @"(?<![\w@.])" : @"(?<![\w@])" + Regex.Escape(iface) + @"(?:<[^(){};]*?>)?\s*\.\s*";

        if (name is ".ctor" or ".cctor" || (name == "Finalize" && sig == "()"))
        {
            var pat = name == "Finalize" ? @"~\s*" + Regex.Escape(typeName) + @"\s*\(" : prefix + Regex.Escape(typeName) + @"\s*\(";
            var ctor = Pick(Callables(pat, open, closeBrace, md, ctor: true)
                .Where(c => name != ".cctor" || IsStatic(c.Start)).Where(c => name != ".ctor" || !IsStatic(c.Start)).ToList(), sig, null);
            if (ctor != null || name == "Finalize") return ctor;
            int decl = DeclStart(open, depth[open]);
            return (decl, decl, $"no explicit {(name == ".cctor" ? "static constructor" : "constructor")} in source: compiler-generated (field initializers run there) - showing the type declaration");
        }
        if (name.StartsWith("get_") || name.StartsWith("set_"))
        {
            var prop = name[4..];
            var accessor = name[..3];
            var pat = prop == "Item" ? prefix + @"this\s*\[" : prefix + Regex.Escape(prop) + @"\s*(?:\{|=>)";
            var list = Properties(pat, open, closeBrace, md, indexer: prop == "Item");
            var hit = Pick(list, prop == "Item" ? IndexerSig(sig, accessor) : "()", $"{accessor} accessor of property {prop}");
            if (hit != null) return hit;
        }
        if (name.StartsWith("add_") || name.StartsWith("remove_"))
        {
            var ev = name[(name.IndexOf('_') + 1)..];
            var re = new Regex(@"\bevent\b[^;{}=]*?" + (iface == null ? @"(?<![\w@.])" : Regex.Escape(iface) + @"\s*\.\s*") + Regex.Escape(ev) + @"\s*(?:;|\{|=|,)");
            for (var m = re.Match(M, open, closeBrace - open); m.Success; m = m.NextMatch())
            {
                if (depth[m.Index] != md) continue;
                int end = M[m.Index + m.Length - 1] == '{' ? close[m.Index + m.Length - 1] : StatementEnd(m.Index, md);
                return (DeclStart(m.Index, md), end, $"{name[..name.IndexOf('_')]} accessor of event {ev}");
            }
        }
        if (Operators.TryGetValue(name, out var op) || name is "op_Implicit" or "op_Explicit")
        {
            var pat = name is "op_Implicit" or "op_Explicit"
                ? @"\b" + (name == "op_Implicit" ? "implicit" : "explicit") + @"\s+operator\b[^(;{}]*\("
                : @"\boperator\s*" + Regex.Escape(op!) + @"\s*\(";
            var hit = Pick(Callables(pat, open, closeBrace, md, ctor: false, keyword: true), sig, null);
            if (hit != null) return hit;
        }
        return Pick(Callables(prefix + Regex.Escape(name) + @"\s*(?:<[^(){};=]*?>)?\s*\(", open, closeBrace, md, ctor: false), sig, null);
    }

    static string IndexerSig(string sig, string accessor)
    {
        // set_Item(K, V) has the value as an extra last parameter
        if (accessor != "set") return sig;
        var ps = SplitTop(sig.Trim('(', ')'), ',');
        return "(" + string.Join(",", ps.Take(Math.Max(0, ps.Count - 1))) + ")";
    }

    record Cand(int Start, int End, List<string> Params);

    List<Cand> Callables(string pattern, int open, int closeBrace, int md, bool ctor, bool keyword = false)
    {
        var list = new List<Cand>();
        var re = new Regex(pattern);
        for (var m = re.Match(M, open, closeBrace - open); m.Success; m = m.NextMatch())
        {
            if (depth[m.Index] != md || (!keyword && !IsDeclaration(m.Index, ctor))) continue;
            int lp = m.Index + m.Length - 1;
            int rp = MatchParen(lp, '(', ')');
            if (rp < 0) continue;
            int end = BodyEnd(rp + 1, md);
            if (end < 0) continue;
            list.Add(new Cand(DeclStart(m.Index, md), end, ParseParams(M[(lp + 1)..rp])));
        }
        return list;
    }

    List<Cand> Properties(string pattern, int open, int closeBrace, int md, bool indexer)
    {
        var list = new List<Cand>();
        var re = new Regex(pattern);
        for (var m = re.Match(M, open, closeBrace - open); m.Success; m = m.NextMatch())
        {
            if (depth[m.Index] != md || !IsDeclaration(m.Index, ctor: false)) continue;
            var ps = new List<string>();
            int j = m.Index + m.Length - 1;
            if (indexer)
            {
                int rb = MatchParen(j, '[', ']');
                if (rb < 0) continue;
                ps = ParseParams(M[(j + 1)..rb]);
                j = rb + 1;
            }
            int end = BodyEnd(j, md);
            if (end < 0) continue;
            int after = NextNonSpace(end + 1);
            if (after < M.Length && M[after] == '=' && M[end] == '}') end = StatementEnd(after, md); // { get; set; } = init;
            list.Add(new Cand(DeclStart(m.Index, md), end, ps));
        }
        return list;
    }

    static (int, int, string?)? Pick(List<Cand> cands, string sig, string? note)
    {
        if (cands.Count == 0) return null;
        if (cands.Count == 1) return (cands[0].Start, cands[0].End, note);
        var want = SplitTop(sig.Trim('(', ')'), ',').Select(NormIl).ToList();
        var exact = cands.Where(c => c.Params.SequenceEqual(want)).ToList();
        if (exact.Count >= 1) return (exact[0].Start, exact[0].End, note);
        var byCount = cands.Where(c => c.Params.Count == want.Count).ToList();
        if (byCount.Count == 1) return (byCount[0].Start, byCount[0].End, Join(note, "overload picked by parameter count"));
        var c0 = byCount.Count > 0 ? byCount[0] : cands[0];
        return (c0.Start, c0.End, Join(note, $"overload ambiguous ({cands.Count} candidates), showing the first"));
    }

    static string Join(string? a, string b) => a == null ? b : a + "; " + b;

    bool IsStatic(int start) => Regex.IsMatch(M[start..Math.Min(M.Length, start + 200)], @"^[^(]*\bstatic\b");

    /// <summary>The token before a name decides declaration vs. expression (field initializer, expression body).</summary>
    bool IsDeclaration(int pos, bool ctor)
    {
        int p = pos - 1;
        while (p >= 0 && char.IsWhiteSpace(M[p])) p--;
        if (p < 0) return ctor;
        char c = M[p];
        if (char.IsLetterOrDigit(c) || c == '_')
        {
            int a = p;
            while (a > 0 && (char.IsLetterOrDigit(M[a - 1]) || M[a - 1] == '_')) a--;
            return !NotDeclPrefix.Contains(M[a..(p + 1)]);
        }
        if (c == '>') return !(p > 0 && M[p - 1] == '=');
        if (c is ']' or '?' or '*') return true;
        return ctor && c is '{' or '}' or ';';
    }

    /// <summary>First token of the declaration: after the previous ; { } at member depth, skipping attributes.</summary>
    int DeclStart(int pos, int md)
    {
        int p = pos - 1;
        while (p >= 0 && !(M[p] is ';' or '{' or '}' && depth[p] <= md + (M[p] == '}' ? 1 : 0))) p--;
        int s = p + 1;
        while (true)
        {
            s = NextNonSpace(s);
            if (s < pos && M[s] == '[')
            {
                int e = MatchParen(s, '[', ']');
                if (e < 0 || e >= pos) break;
                s = e + 1;
                continue;
            }
            break;
        }
        return Math.Min(s, pos);
    }

    int NextNonSpace(int i)
    {
        while (i < M.Length && char.IsWhiteSpace(M[i])) i++;
        return i;
    }

    int MatchParen(int at, char openCh, char closeCh)
    {
        int d = 0;
        for (int i = at; i < M.Length; i++)
        {
            if (M[i] == openCh) d++;
            else if (M[i] == closeCh && --d == 0) return i;
        }
        return -1;
    }

    /// <summary>After the parameter list: { body } | => expr; | ; — skipping constraints and ctor initializers.</summary>
    int BodyEnd(int from, int md)
    {
        int paren = 0;
        for (int j = from; j < M.Length; j++)
        {
            char c = M[j];
            if (c == '(') paren++;
            else if (c == ')') paren--;
            else if (paren > 0) continue;
            else if (c == '{') return close[j];
            else if (c == ';') return j;
            else if (c == '=' && j + 1 < M.Length && M[j + 1] == '>') return StatementEnd(j + 2, md);
            else if (c == '}') return -1;
        }
        return -1;
    }

    int StatementEnd(int from, int md)
    {
        int paren = 0;
        for (int j = from; j < M.Length; j++)
        {
            char c = M[j];
            if (c is '(' or '[') paren++;
            else if (c is ')' or ']') paren--;
            else if (c == ';' && paren <= 0 && depth[j] == md) return j;
            else if (c == '}' && depth[j] == md) return j - 1;
        }
        return M.Length - 1;
    }

    // ---- parameter types ------------------------------------------------------------------------

    static readonly Dictionary<string, string> Keywords = new()
    {
        ["bool"] = "Boolean", ["byte"] = "Byte", ["sbyte"] = "SByte", ["char"] = "Char", ["decimal"] = "Decimal",
        ["double"] = "Double", ["float"] = "Single", ["int"] = "Int32", ["uint"] = "UInt32", ["long"] = "Int64",
        ["ulong"] = "UInt64", ["short"] = "Int16", ["ushort"] = "UInt16", ["object"] = "Object", ["string"] = "String",
        ["void"] = "Void", ["nint"] = "IntPtr", ["nuint"] = "UIntPtr", ["dynamic"] = "Object",
    };

    static readonly HashSet<string> Modifiers = ["this", "params", "scoped", "readonly", "ref", "out", "in"];

    static List<string> ParseParams(string list) =>
        list.Trim().Length == 0 ? [] : SplitTop(list, ',').Select(NormParam).ToList();

    static string NormParam(string p)
    {
        p = Regex.Replace(p, @"^\s*(\[[^\]]*\]\s*)+", "");
        int eq = IndexTop(p, '=');
        if (eq >= 0) p = p[..eq];
        p = p.Trim();
        bool byRef = false;
        while (true)
        {
            var m = Regex.Match(p, @"^(\w+)\s+");
            if (!m.Success || !Modifiers.Contains(m.Groups[1].Value)) break;
            if (m.Groups[1].Value is "ref" or "out" or "in") byRef = true;
            p = p[m.Length..];
        }
        var nm = Regex.Match(p, @"^(.*\S)\s+@?\w+$", RegexOptions.Singleline);
        if (nm.Success) p = nm.Groups[1].Value;
        return NormType(p) + (byRef ? "&" : "");
    }

    static string NormType(string t)
    {
        t = Regex.Replace(t.Replace("global::", ""), @"\s+", " ").Trim();
        if (t.EndsWith('?')) return NormType(t[..^1]);
        if (t.EndsWith('*')) return NormType(t[..^1]) + "*";
        if (t.EndsWith(']'))
        {
            int lb = t.LastIndexOf('[');
            return NormType(t[..lb]) + "[" + new string(',', t[lb..].Count(ch => ch == ',')) + "]";
        }
        if (t.StartsWith('(') && t.EndsWith(')'))
            return "ValueTuple<" + string.Join(",", SplitTop(t[1..^1], ',').Select(e =>
            {
                var m = Regex.Match(e.Trim(), @"^(.*\S)\s+@?\w+$");
                return NormType(m.Success ? m.Groups[1].Value : e);
            })) + ">";
        var parts = SplitTop(t, '.');
        t = parts[^1].Trim();
        int lt = t.IndexOf('<');
        if (lt > 0 && t.EndsWith('>'))
            return t[..lt].Trim() + "<" + string.Join(",", SplitTop(t[(lt + 1)..^1], ',').Select(NormType)) + ">";
        return Keywords.TryGetValue(t, out var k) ? k : t;
    }

    /// <summary>IL short names, with Nullable&lt;X&gt; → X since source nullability (int?) was already dropped.</summary>
    static string NormIl(string t)
    {
        t = t.Trim();
        var m = Regex.Match(t, @"^Nullable<(.*)>(&?)$");
        return m.Success ? m.Groups[1].Value + m.Groups[2].Value : t;
    }

    static List<string> SplitTop(string s, char sep)
    {
        var parts = new List<string>();
        int d = 0, start = 0;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c is '<' or '(' or '[') d++;
            else if (c is '>' or ')' or ']') d--;
            else if (c == sep && d == 0) { parts.Add(s[start..i]); start = i + 1; }
        }
        parts.Add(s[start..]);
        return parts.Where(x => x.Trim().Length > 0).ToList();
    }

    static int IndexTop(string s, char ch)
    {
        int d = 0;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c is '<' or '(' or '[') d++;
            else if (c is '>' or ')' or ']') d--;
            else if (c == ch && d == 0 && !(i + 1 < s.Length && s[i + 1] == '>')) return i;
        }
        return -1;
    }
}
