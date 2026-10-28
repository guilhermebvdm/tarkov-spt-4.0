using System.Text;

namespace IlIndex;

/// <summary>The CLI queries. Output: one result per line, Type::Method(params)  [assembly].</summary>
sealed class Queries
{
    readonly Graph g;
    readonly Options o;
    readonly SourceLocator src;
    readonly string? inAsm;
    int printed, truncated;
    Dictionary<int, List<int>>? byCallee, byCaller, generatedByOrigin;

    record Row(int Sym, EdgeKind Kind, int Instance, string? Tag)
    {
        public int Count = 1;
        public bool FromGenerated;
    }

    public Queries(Graph g, Options o, SourceLocator src)
    {
        this.g = g;
        this.o = o;
        this.src = src;
        inAsm = o.In == null ? null : ResolveAsm(o.In);
    }

    /// <summary>Prints the whole declaration with line numbers, ready to cite as file:line.</summary>
    public int Source(string spec)
    {
        var targets = Match(spec, fields: false);
        if (targets.Count == 0) return NotFound(spec, fields: false);
        int rc = 0;
        foreach (var t in targets)
        {
            Header(Label(t));
            var loc = src.Locate(t, out var why);
            if (loc == null)
            {
                Console.WriteLine("  " + why);
                var dll = src.DllOf(g.Syms[t].Asm);
                Console.WriteLine($"  alternative: ilspycmd -t {g.Syms[t].Type.Split('/')[0]} \"{dll ?? "<dll>"}\"");
                rc = 1;
                continue;
            }
            Console.WriteLine($"{loc.File}:{loc.Start}-{loc.End}{(loc.Note == null ? "" : $"  ({loc.Note})")}");
            foreach (var (n, text) in src.Lines(loc)) Console.WriteLine($"{n,6}  {text}");
            printed++;
        }
        return rc;
    }

    // ---- queries ----------------------------------------------------------------------------

    public int Callers(string spec)
    {
        var targets = Match(spec, fields: false);
        if (targets.Count == 0) return NotFound(spec, fields: false);
        foreach (var t in targets)
        {
            Header($"callers of {Label(t)}");
            if (Tree(t, 1, CallerRows, [t]) == 0)
            {
                Line("  (none)");
                if (g.OverridesOf(t).Any() && !o.Virtual)
                    Line("  hint: it overrides a base/interface method; callvirt sites usually reference the base - try --virtual");
            }
            if (!o.Virtual) continue;
            foreach (var b in Bases(t))
            {
                Header($"callers of base {Label(b)}  (may dispatch to {g.Syms[t].Type})");
                if (Tree(b, 1, CallerRows, [b]) == 0) Line("  (none)");
            }
        }
        return Done();
    }

    public int Callees(string spec)
    {
        var targets = Match(spec, fields: false);
        if (targets.Count == 0) return NotFound(spec, fields: false);
        foreach (var t in targets)
        {
            var rows = CalleeRows(t);
            Header($"callees of {Label(t)}  ({rows.Count} distinct)");
            if (Tree(t, 1, _ => rows, [t], CalleeRows) == 0) Line("  (none)");
        }
        return Done();
    }

    public int Overrides(string spec)
    {
        var targets = Match(spec, fields: false);
        if (targets.Count == 0) return NotFound(spec, fields: false);

        var parent = targets.ToDictionary(t => t, _ => -1);
        var queue = new Queue<int>(targets);
        while (queue.Count > 0)
        {
            var x = queue.Dequeue();
            foreach (var d in g.OverriddenBy(x))
                if (parent.TryAdd(d, x)) queue.Enqueue(d);
        }

        var found = parent.Where(kv => kv.Value >= 0 && Keep(kv.Key)).Select(kv => kv.Key)
            .OrderBy(s => g.Syms[s].Asm).ThenBy(s => g.Syms[s].Id, StringComparer.Ordinal).ToList();
        Header($"overrides of {string.Join(" | ", targets.Select(t => Label(t) + Flags(t)))}  ({found.Count})");
        foreach (var s in found)
        {
            var via = targets.Contains(parent[s]) ? "" : $"  (via {g.Syms[parent[s]].Type})";
            Line($"  {Label(s)}{Flags(s)}{via}");
        }
        if (found.Count == 0) Line("  (none)");
        return Done();
    }

    public int Field(string spec)
    {
        var targets = Match(spec, fields: true);
        if (targets.Count == 0) return NotFound(spec, fields: true);
        var set = targets.ToHashSet();
        foreach (var t in targets)
        {
            var rows = new Dictionary<(int, FieldOp, string?), int>();
            foreach (var f in g.Fields)
            {
                if (f.Field != t) continue;
                var (v, tag) = View(f.Method);
                if (!Keep(v)) continue;
                var k = (v, f.Op, tag);
                rows[k] = rows.GetValueOrDefault(k) + 1;
            }
            Header($"field {Label(t)}");
            var writes = rows.Where(r => r.Key.Item2 == FieldOp.Write).ToList();
            var reads = rows.Where(r => r.Key.Item2 != FieldOp.Write).ToList();
            Line($"  writes (stfld/stsfld): {writes.Count}");
            foreach (var r in Sorted(writes)) Line($"    {Label(r.Key.Item1)}{Count(r.Value)}{TagText(r.Key.Item3)}");
            Line($"  reads (ldfld/ldsfld, & = ldflda): {reads.Count}");
            foreach (var r in Sorted(reads)) Line($"    {(r.Key.Item2 == FieldOp.Addr ? "& " : "")}{Label(r.Key.Item1)}{Count(r.Value)}{TagText(r.Key.Item3)}");
        }
        return Done();

        IEnumerable<KeyValuePair<(int, FieldOp, string?), int>> Sorted(IEnumerable<KeyValuePair<(int, FieldOp, string?), int>> xs) =>
            xs.OrderBy(r => g.Syms[r.Key.Item1].Asm).ThenBy(r => g.Syms[r.Key.Item1].Id, StringComparer.Ordinal);
    }

    public int Events(string spec)
    {
        var (type, name) = SplitSpec(spec);
        var adds = Match($"{type}::add_{name}", fields: false).ToHashSet();
        var removes = Match($"{type}::remove_{name}", fields: false).ToHashSet();
        if (adds.Count == 0 && removes.Count == 0) return NotFound($"{type}::add_{name}", fields: false);
        var queried = adds.Concat(removes).Select(s => g.Syms[s].Type).ToHashSet();
        if (!o.Exact)
        {
            adds = Related(adds);
            removes = Related(removes);
        }

        var added = new List<(int Caller, string? Tag, int Handler, int Decl)>();
        var removed = new List<(int Caller, string? Tag, int Handler, int Decl)>();
        var removedHandlers = new HashSet<int>(); // unfiltered: a -= in another assembly still balances the +=
        foreach (var e in g.Edges)
        {
            bool isAdd = adds.Contains(e.Callee);
            if (!isAdd && !removes.Contains(e.Callee)) continue;
            if (!isAdd && e.Note >= 0) removedHandlers.Add(e.Note);
            var (v, tag) = View(e.Caller);
            if (!Keep(v)) continue;
            (isAdd ? added : removed).Add((v, tag, e.Note, e.Callee));
        }

        Header($"event {g.Syms[(adds.Count > 0 ? adds : removes).First()].Type}::{name}");
        var decls = adds.Concat(removes).Select(s => (g.Syms[s].Type, g.Syms[s].Asm)).Distinct().OrderBy(x => x.Type, StringComparer.Ordinal).ToList();
        Line(o.Exact
            ? "  declarations (--exact): " + string.Join(", ", decls.Select(d => d.Type))
            : $"  related declarations (base / interface / derived / implementers): {string.Join(", ", decls.Select(d => d.Type))}");
        Print("+= add", added);
        Print("-= remove", removed);

        var leaks = added.Where(a => a.Handler >= 0 && !removedHandlers.Contains(a.Handler)).ToList();
        Line($"  added but never removed (by handler, over all {(o.Exact ? "matched" : "related")} declarations, within the indexed DLLs): {leaks.Count}");
        foreach (var a in leaks.OrderBy(a => g.Syms[a.Caller].Asm).ThenBy(a => g.Syms[a.Caller].Id, StringComparer.Ordinal))
            Line($"    {HandlerText(a.Handler)}  (added in {g.Syms[a.Caller].Id})");
        return Done();

        void Print(string title, List<(int Caller, string? Tag, int Handler, int Decl)> list)
        {
            Line($"  {title}: {list.Count}");
            foreach (var x in list.OrderBy(a => g.Syms[a.Caller].Asm).ThenBy(a => g.Syms[a.Caller].Id, StringComparer.Ordinal))
            {
                var via = queried.Contains(g.Syms[x.Decl].Type) ? "" : $"  [via {g.Syms[x.Decl].Type}::{g.Syms[x.Decl].Name}]";
                Line($"    {Label(x.Caller)}{TagText(x.Tag)}{via}  handler: {HandlerText(x.Handler)}");
            }
        }
    }

    /// <summary>
    /// Closure of a member over overrides/implementations (both directions) plus same-name-and-signature members
    /// on base and derived types — e.g. BaseLocalGame`1::add_X ↔ IBotGame::add_X ↔ NetworkGame`1::add_X.
    /// </summary>
    HashSet<int> Related(HashSet<int> seeds)
    {
        var set = new HashSet<int>(seeds);
        var queue = new Queue<int>(seeds);
        while (queue.Count > 0)
        {
            var x = queue.Dequeue();
            var s = g.Syms[x];
            var next = g.OverridesOf(x).Concat(g.OverriddenBy(x)).ToList();
            var member = s.Id[s.Type.Length..]; // ::Name(Sig)
            var seen = new HashSet<(string, string)>();
            var up = (s.Asm, s.Type);
            while (g.BaseOf.TryGetValue(up, out var b) && seen.Add(b))
            {
                if (g.FindSym(b.Asm, b.Type + member) is int hit) next.Add(hit);
                up = b;
            }
            var down = new Stack<(string Asm, string Type)>(g.DerivedOf(s.Asm, s.Type));
            while (down.Count > 0)
            {
                var d = down.Pop();
                if (!seen.Add(d)) continue;
                if (g.FindSym(d.Asm, d.Type + member) is int hit) next.Add(hit);
                foreach (var dd in g.DerivedOf(d.Asm, d.Type)) down.Push(dd);
            }
            foreach (var n in next)
                if (set.Add(n)) queue.Enqueue(n);
        }
        return set;
    }

    public int Cross(string a, string b)
    {
        var an = ResolveAsm(a);
        var bn = ResolveAsm(b);
        if (!g.Loaded.Any(l => l.AsmName.Equals(an, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException($"'{a}' is not among the indexed assemblies ({string.Join(", ", g.Loaded.Select(l => l.AsmName))}) - add it with --add");

        var by = new Dictionary<int, (int Calls, HashSet<int> Callers)>();
        foreach (var e in g.Edges)
        {
            if (!g.Syms[e.Caller].Asm.Equals(an, StringComparison.OrdinalIgnoreCase)) continue;
            if (!g.Syms[e.Callee].Asm.Equals(bn, StringComparison.OrdinalIgnoreCase) || !KeepNs(e.Callee)) continue;
            if (!by.TryGetValue(e.Callee, out var v)) by[e.Callee] = v = (0, []);
            v.Callers.Add(View(e.Caller).Sym);
            by[e.Callee] = (v.Calls + 1, v.Callers);
        }
        Header($"{an} -> {bn}: {by.Count} methods, {by.Values.Sum(v => v.Calls)} call sites");
        foreach (var (s, v) in by.OrderBy(kv => g.Syms[kv.Key].Id, StringComparer.Ordinal))
            Line($"  {g.Syms[s].Id}  x{v.Calls} from {v.Callers.Count} method(s)");
        return Done();
    }

    public int Find(string text)
    {
        var hits = Enumerable.Range(0, g.Syms.Count)
            .Where(i => g.Syms[i].Id.Contains(text, StringComparison.OrdinalIgnoreCase) && Keep(i))
            .OrderBy(i => g.Defs.ContainsKey(i) ? 0 : 1).ThenBy(i => g.Syms[i].Id, StringComparer.Ordinal).ToList();
        Header($"symbols containing '{text}': {hits.Count}");
        foreach (var i in hits)
            Line($"  {Label(i)}{(g.Syms[i].IsField ? "  (field)" : "")}{(g.Defs.ContainsKey(i) || g.Syms[i].IsField ? "" : "  (reference only)")}");
        return Done();
    }

    public int Stats(string game, string cacheDir)
    {
        Line($"game:  {game}");
        Line($"cache: {cacheDir}");
        foreach (var l in g.Loaded)
            Line($"  {l.AsmName,-32} {l.Defs,8} methods {l.Edges,9} calls {l.Fields,9} field accesses   {l.Path}");
        Line($"  {"total",-32} {g.Defs.Count,8} methods {g.Edges.Count,9} calls {g.Fields.Count,9} field accesses   ({g.Syms.Count} symbols)");
        return 0;
    }

    // ---- tree / rows ------------------------------------------------------------------------

    /// <summary>Prints rows of <paramref name="sym"/>, expanding each child down to --depth (each node expanded once).</summary>
    int Tree(int sym, int level, Func<int, List<Row>> rows, HashSet<int> seen, Func<int, List<Row>>? deeper = null)
    {
        var list = rows(sym);
        var indent = new string(' ', level * 2);
        foreach (var r in list)
        {
            bool canExpand = level < o.Depth;
            bool expand = canExpand && seen.Add(r.Sym);
            Line($"{indent}{KindText(r.Kind),-9} {Label(r.Sym)}{Count(r.Count)}{InstanceText(r.Instance)}{TagText(r.Tag)}{(canExpand && !expand ? "  (see above)" : "")}");
            if (expand) Tree(r.Sym, level + 1, deeper ?? rows, seen, deeper);
        }
        return list.Count;
    }

    List<Row> CallerRows(int sym)
    {
        var rows = new Dictionary<(int, EdgeKind, int, string?), Row>();
        foreach (var e in EdgesTo(sym))
        {
            var (v, tag) = View(e.Caller);
            if (!Keep(v)) continue;
            var k = (v, e.Kind, e.Instance, tag);
            if (rows.TryGetValue(k, out var r)) r.Count++; else rows[k] = new Row(v, e.Kind, e.Instance, tag);
        }
        return [.. rows.Values.OrderBy(r => g.Syms[r.Sym].Asm).ThenBy(r => g.Syms[r.Sym].Id, StringComparer.Ordinal)];
    }

    /// <summary>Calls made by sym in IL order, then those made inside its lambdas/state machines (folded unless --raw).</summary>
    List<Row> CalleeRows(int sym)
    {
        var bodies = new List<int> { sym };
        if (!o.Raw) bodies.AddRange(GeneratedOf(sym));
        var rows = new Dictionary<(int, EdgeKind, int, string?), Row>();
        var order = new List<Row>();
        foreach (var body in bodies)
        foreach (var e in EdgesFrom(body))
        {
            if (!o.Raw && IsPlumbing(e.Callee)) continue;
            if (!Keep(e.Callee)) continue;
            var tag = body == sym ? null : View(body).Tag;
            var k = (e.Callee, e.Kind, e.Instance, tag);
            if (rows.TryGetValue(k, out var r)) { r.Count++; continue; }
            rows[k] = r = new Row(e.Callee, e.Kind, e.Instance, tag) { FromGenerated = body != sym };
            order.Add(r);
        }
        return order;
    }

    IEnumerable<Edge> EdgesTo(int sym)
    {
        if (o.Depth == 1)
        {
            foreach (var e in g.Edges) if (e.Callee == sym) yield return e;
            yield break;
        }
        byCallee ??= GroupEdges(e => e.Callee);
        if (byCallee.TryGetValue(sym, out var l)) foreach (var i in l) yield return g.Edges[i];
    }

    IEnumerable<Edge> EdgesFrom(int sym)
    {
        byCaller ??= GroupEdges(e => e.Caller);
        if (byCaller.TryGetValue(sym, out var l)) foreach (var i in l) yield return g.Edges[i];
    }

    Dictionary<int, List<int>> GroupEdges(Func<Edge, int> key)
    {
        var d = new Dictionary<int, List<int>>();
        for (int i = 0; i < g.Edges.Count; i++)
        {
            var k = key(g.Edges[i]);
            if (!d.TryGetValue(k, out var l)) d[k] = l = [];
            l.Add(i);
        }
        return d;
    }

    List<int> GeneratedOf(int origin)
    {
        generatedByOrigin ??= g.Defs.Values.Where(d => d.Origin >= 0).GroupBy(d => d.Origin)
            .ToDictionary(x => x.Key, x => x.Select(d => d.Sym).OrderBy(s => g.Syms[s].Id, StringComparer.Ordinal).ToList());
        return generatedByOrigin.GetValueOrDefault(origin) ?? [];
    }

    /// <summary>Compiler plumbing hidden from folded callees: lambda/display-class/state-machine members and async builders.</summary>
    bool IsPlumbing(int sym)
    {
        var s = g.Syms[sym];
        return s.Name.StartsWith('<') || s.Type.Contains('<')
            || s.Type.StartsWith("System.Runtime.CompilerServices.Async", StringComparison.Ordinal);
    }

    IEnumerable<int> Bases(int sym)
    {
        var seen = new HashSet<int>();
        var stack = new Stack<int>([sym]);
        while (stack.Count > 0)
            foreach (var b in g.OverridesOf(stack.Pop()))
                if (seen.Add(b)) { yield return b; stack.Push(b); }
    }

    // ---- matching / filters -----------------------------------------------------------------

    internal static (string Type, string Name) SplitSpec(string spec)
    {
        int p = spec.IndexOf('(');
        var head = p < 0 ? spec : spec[..p];
        int sep = head.LastIndexOf("::", StringComparison.Ordinal);
        if (sep <= 0 || sep + 2 >= head.Length) throw new ArgumentException($"expected Type::Member, got '{spec}'");
        return (head[..sep], head[(sep + 2)..]);
    }

    List<int> Match(string spec, bool fields)
    {
        var (type, name) = SplitSpec(spec);
        int p = spec.IndexOf('(');
        var sig = p < 0 ? null : spec[p..].Replace(" ", "");
        var q = NormType(type);
        var res = Scan(q, anyArity: !q.Contains('`'));
        // obfuscated generics often lose the `N suffix in IL (AICoreLayerClass<T> is "AICoreLayerClass"): retry ignoring arity
        if (res.Count == 0 && q.Contains('`')) res = Scan(StripArity(q), anyArity: true);
        return res;

        List<int> Scan(string qt, bool anyArity)
        {
            var hits = new List<int>();
            for (int i = 0; i < g.Syms.Count; i++)
            {
                var s = g.Syms[i];
                if (s.IsField != fields || s.Name != name || (sig != null && s.Sig != sig)) continue;
                if (TypeMatches(s.Type, qt, anyArity)) hits.Add(i);
            }
            return hits;
        }
    }

    internal static string NormType(string t) => t.Replace('+', '.').Replace('/', '.');

    internal static bool TypeMatches(string type, string q, bool anyArity)
    {
        var t = NormType(type);
        if (Eq(t)) return true;
        return anyArity && t.Contains('`') && Eq(StripArity(t));
        bool Eq(string x) => x == q || x.EndsWith("." + q, StringComparison.Ordinal);
    }

    internal static string StripArity(string t)
    {
        var sb = new StringBuilder(t.Length);
        for (int i = 0; i < t.Length; i++)
        {
            if (t[i] == '`') { while (i + 1 < t.Length && char.IsDigit(t[i + 1])) i++; continue; }
            sb.Append(t[i]);
        }
        return sb.ToString();
    }

    int NotFound(string spec, bool fields)
    {
        var (_, name) = SplitSpec(spec);
        Console.Error.WriteLine($"no {(fields ? "field" : "method")} matches '{spec}'");
        var near = Enumerable.Range(0, g.Syms.Count)
            .Where(i => g.Syms[i].IsField == fields && g.Syms[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            .OrderBy(i => g.Defs.ContainsKey(i) ? 0 : 1).Take(10).ToList();
        if (near.Count > 0)
        {
            Console.Error.WriteLine("same member name in:");
            foreach (var i in near) Console.Error.WriteLine($"  {Label(i)}");
        }
        else Console.Error.WriteLine($"try: il-index find {name}");
        return 1;
    }

    bool Keep(int sym)
    {
        var s = g.Syms[sym];
        if (!KeepNs(sym) || (inAsm != null && !s.Asm.Equals(inAsm, StringComparison.OrdinalIgnoreCase))) return false;
        if (o.Name != null && !s.Name.Contains(o.Name, StringComparison.OrdinalIgnoreCase)) return false;
        return !o.NoAccessors || !(s.Name.StartsWith("get_") || s.Name.StartsWith("set_"));
    }

    bool KeepNs(int sym) => o.Ns == null || NormType(g.Syms[sym].Type).StartsWith(NormType(o.Ns), StringComparison.Ordinal);

    /// <summary>Alias / DLL file name / assembly name → assembly name as recorded in the index.</summary>
    string ResolveAsm(string spec)
    {
        var file = Inputs.Aliases.TryGetValue(spec, out var a) ? Path.GetFileName(a) : spec;
        if (!file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) file += ".dll";
        var hit = g.Loaded.FirstOrDefault(l => Path.GetFileName(l.Path).Equals(file, StringComparison.OrdinalIgnoreCase));
        return hit.AsmName ?? spec;
    }

    // ---- formatting ---------------------------------------------------------------------------

    /// <summary>Compiler-generated method → (user-written origin, "lambda &lt;Foo&gt;b__3_0"). Others unchanged.</summary>
    (int Sym, string? Tag) View(int sym)
    {
        if (o.Raw || !g.Defs.TryGetValue(sym, out var d) || d.Origin < 0) return (sym, null);
        var s = g.Syms[sym];
        var name = s.Name.StartsWith('<') ? s.Name : s.Type[(s.Type.LastIndexOf('/') + 1)..] + "::" + s.Name;
        var kind = d.Gen switch
        {
            GenKind.Lambda => "lambda",
            GenKind.LocalFn => "local fn",
            GenKind.Async => "async",
            GenKind.Iterator => "iterator",
            GenKind.AsyncIterator => "async iterator",
            _ => "generated",
        };
        return (d.Origin, $"{kind} {name}");
    }

    string Label(int sym)
    {
        var s = $"{g.Syms[sym].Id}  [{g.Syms[sym].Asm}]";
        if (!o.Src || g.Syms[sym].IsField) return s;
        var loc = src.Locate(sym, out _);
        return loc == null ? s : $"{s}  @ {loc.File}:{loc.Start}";
    }

    string Flags(int sym) => !g.Defs.TryGetValue(sym, out var d) ? ""
        : (d.Flags & MFlags.Abstract) != 0 ? "  (abstract)"
        : (d.Flags & MFlags.Virtual) != 0 ? "  (virtual)" : "";

    string HandlerText(int handler)
    {
        if (handler < 0) return "?";
        var (v, tag) = View(handler);
        return Label(v) + TagText(tag);
    }

    string InstanceText(int instance) => instance < 0 ? "" : $"  via {g.Texts[instance]}";
    static string TagText(string? tag) => tag == null ? "" : $"  {{{tag}}}";
    static string Count(int n) => n > 1 ? $"  x{n}" : "";

    static string KindText(EdgeKind k) => k switch
    {
        EdgeKind.Call => "call",
        EdgeKind.Callvirt => "callvirt",
        EdgeKind.Newobj => "newobj",
        EdgeKind.Ldftn => "ldftn",
        _ => "ldvirtftn",
    };

    void Header(string s)
    {
        if (printed > 0) Console.WriteLine();
        Console.WriteLine(s);
    }

    void Line(string s)
    {
        if (o.Limit > 0 && printed >= o.Limit) { truncated++; return; }
        Console.WriteLine(s);
        printed++;
    }

    int Done()
    {
        if (truncated > 0) Console.WriteLine($"... +{truncated} more lines (--limit 0 for all)");
        return 0;
    }
}
