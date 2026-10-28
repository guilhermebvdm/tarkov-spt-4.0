namespace IlIndex;

enum EdgeKind : byte { Call, Callvirt, Newobj, Ldftn, Ldvirtftn }

enum FieldOp : byte { Read, Write, Addr }

/// <summary>Why a compiler-generated method exists (lambda, state machine...).</summary>
enum GenKind : byte { None, Lambda, LocalFn, Async, Iterator, AsyncIterator, Generated }

[Flags]
enum MFlags : byte { None = 0, Virtual = 1, Abstract = 2, Static = 4, Generated = 8 }

/// <summary>A method defined in an indexed assembly.</summary>
sealed class MethodDef
{
    public int Sym;
    public MFlags Flags;
    /// <summary>Sym of the user-written method a lambda/state machine body belongs to (-1 = none).</summary>
    public int Origin = -1;
    public GenKind Gen;
    /// <summary>Syms of the base/interface methods this one directly overrides or implements.</summary>
    public int[] Overrides = [];
}

struct Edge
{
    public int Caller, Callee;
    /// <summary>Generic instance as written at the call site, e.g. AICoreAgentClass`1&lt;BotLogicDecision&gt; (text index, -1 = none).</summary>
    public int Instance;
    /// <summary>For add_/remove_ calls: sym of the delegate target found by ldftn just before (-1 = unknown).</summary>
    public int Note;
    public int Offset;
    public EdgeKind Kind;
}

struct FieldAccess
{
    public int Method, Field, Offset;
    public FieldOp Op;
}

/// <summary>
/// Index of ONE assembly, as built by <see cref="Indexer"/> and cached on disk.
/// All ints are local: Str indexes for texts, Syms indexes for methods/fields.
/// </summary>
sealed class AsmIndex
{
    public const int FormatVersion = 2;
    const int Magic = 0x58494C49; // "ILIX"

    public string AsmName = "", SourcePath = "";
    public long Length, MTime;
    public List<string> Str = [];
    /// <summary>(id, assembly) as Str indexes. Method id: Type::Name(ShortParams); field id: Type::name.</summary>
    public List<(int Id, int Asm)> Syms = [];
    public List<MethodDef> Defs = [];
    public List<Edge> Edges = [];
    public List<FieldAccess> Fields = [];
    /// <summary>(method, interface method) implemented through an INHERITED member: class C : Base, I where Base::M is I::M.</summary>
    public List<(int Method, int Base)> Impls = [];
    /// <summary>(type, asm, base type, base asm) as Str indexes, for every type that has a base.</summary>
    public List<(int Type, int Asm, int Base, int BaseAsm)> Types = [];

    public void Save(string file)
    {
        var tmp = file + ".tmp";
        using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20))
        using (var w = new BinaryWriter(fs))
        {
            w.Write(Magic); w.Write(FormatVersion);
            w.Write(SourcePath); w.Write(Length); w.Write(MTime); w.Write(AsmName);
            w.Write(Str.Count); foreach (var s in Str) w.Write(s);
            w.Write(Syms.Count); foreach (var (id, asm) in Syms) { w.Write(id); w.Write(asm); }
            w.Write(Defs.Count);
            foreach (var d in Defs)
            {
                w.Write(d.Sym); w.Write((byte)d.Flags); w.Write(d.Origin); w.Write((byte)d.Gen);
                w.Write(d.Overrides.Length); foreach (var o in d.Overrides) w.Write(o);
            }
            w.Write(Edges.Count);
            foreach (var e in Edges)
            {
                w.Write(e.Caller); w.Write(e.Callee); w.Write(e.Instance); w.Write(e.Note); w.Write(e.Offset); w.Write((byte)e.Kind);
            }
            w.Write(Fields.Count);
            foreach (var f in Fields) { w.Write(f.Method); w.Write(f.Field); w.Write(f.Offset); w.Write((byte)f.Op); }
            w.Write(Impls.Count);
            foreach (var (m, b) in Impls) { w.Write(m); w.Write(b); }
            w.Write(Types.Count);
            foreach (var (t, a, b, ba) in Types) { w.Write(t); w.Write(a); w.Write(b); w.Write(ba); }
        }
        File.Move(tmp, file, overwrite: true);
    }

    /// <summary>Loads the cache only if it was built from the same file (path + size + mtime) with this format.</summary>
    public static AsmIndex? TryLoad(string file, string source, long length, long mtime)
    {
        if (!File.Exists(file)) return null;
        try
        {
            using var r = new BinaryReader(new MemoryStream(File.ReadAllBytes(file)));
            if (r.ReadInt32() != Magic || r.ReadInt32() != FormatVersion) return null;
            var a = new AsmIndex { SourcePath = r.ReadString(), Length = r.ReadInt64(), MTime = r.ReadInt64(), AsmName = r.ReadString() };
            if (!string.Equals(a.SourcePath, source, StringComparison.OrdinalIgnoreCase) || a.Length != length || a.MTime != mtime) return null;

            int n = r.ReadInt32(); a.Str = new List<string>(n);
            for (int i = 0; i < n; i++) a.Str.Add(r.ReadString());
            n = r.ReadInt32(); a.Syms = new List<(int, int)>(n);
            for (int i = 0; i < n; i++) a.Syms.Add((r.ReadInt32(), r.ReadInt32()));
            n = r.ReadInt32(); a.Defs = new List<MethodDef>(n);
            for (int i = 0; i < n; i++)
            {
                var d = new MethodDef { Sym = r.ReadInt32(), Flags = (MFlags)r.ReadByte(), Origin = r.ReadInt32(), Gen = (GenKind)r.ReadByte() };
                int k = r.ReadInt32();
                if (k > 0) { d.Overrides = new int[k]; for (int j = 0; j < k; j++) d.Overrides[j] = r.ReadInt32(); }
                a.Defs.Add(d);
            }
            n = r.ReadInt32(); a.Edges = new List<Edge>(n);
            for (int i = 0; i < n; i++)
                a.Edges.Add(new Edge { Caller = r.ReadInt32(), Callee = r.ReadInt32(), Instance = r.ReadInt32(), Note = r.ReadInt32(), Offset = r.ReadInt32(), Kind = (EdgeKind)r.ReadByte() });
            n = r.ReadInt32(); a.Fields = new List<FieldAccess>(n);
            for (int i = 0; i < n; i++)
                a.Fields.Add(new FieldAccess { Method = r.ReadInt32(), Field = r.ReadInt32(), Offset = r.ReadInt32(), Op = (FieldOp)r.ReadByte() });
            n = r.ReadInt32(); a.Impls = new List<(int, int)>(n);
            for (int i = 0; i < n; i++) a.Impls.Add((r.ReadInt32(), r.ReadInt32()));
            n = r.ReadInt32(); a.Types = new List<(int, int, int, int)>(n);
            for (int i = 0; i < n; i++) a.Types.Add((r.ReadInt32(), r.ReadInt32(), r.ReadInt32(), r.ReadInt32()));
            return a;
        }
        catch (Exception e) when (e is IOException or EndOfStreamException or InvalidDataException)
        {
            return null;
        }
    }
}

/// <summary>A method or field, identified by (assembly, id).</summary>
sealed class Sym
{
    public required string Id, Asm, Type, Name, Sig;
    public bool IsField => Sig.Length == 0;

    public static Sym Parse(string id, string asm)
    {
        int sep = id.IndexOf("::", StringComparison.Ordinal);
        string type = sep < 0 ? "" : id[..sep];
        string rest = sep < 0 ? id : id[(sep + 2)..];
        int p = rest.IndexOf('(');
        return new Sym { Id = id, Asm = asm, Type = type, Name = p < 0 ? rest : rest[..p], Sig = p < 0 ? "" : rest[p..] };
    }
}

/// <summary>All loaded assemblies merged, with global sym/text ids.</summary>
sealed class Graph
{
    public readonly List<Sym> Syms = [];
    public readonly List<string> Texts = [];
    public readonly Dictionary<int, MethodDef> Defs = [];
    public readonly List<Edge> Edges = [];
    public readonly List<FieldAccess> Fields = [];
    public readonly List<(string AsmName, string Path, int Defs, int Edges, int Fields)> Loaded = [];

    /// <summary>Interface implementations through inherited members, keyed by the implementing method.</summary>
    public readonly Dictionary<int, List<int>> ExtraOverrides = [];
    /// <summary>(asm, type) → (asm, base type).</summary>
    public readonly Dictionary<(string Asm, string Type), (string Asm, string Type)> BaseOf = [];

    readonly Dictionary<(string Asm, string Id), int> symIds = [];
    readonly Dictionary<string, int> textIds = [];
    Dictionary<int, List<int>>? overriddenBy;
    Dictionary<(string, string), List<(string Asm, string Type)>>? derivedOf;

    public int? FindSym(string asm, string id) => symIds.TryGetValue((asm, id), out int s) ? s : null;

    /// <summary>Base/interface methods the method directly overrides or implements (declared or through an inherited member).</summary>
    public IEnumerable<int> OverridesOf(int sym)
    {
        if (Defs.TryGetValue(sym, out var d)) foreach (var o in d.Overrides) yield return o;
        if (ExtraOverrides.TryGetValue(sym, out var extra)) foreach (var o in extra) yield return o;
    }

    /// <summary>Methods that directly override/implement sym.</summary>
    public IReadOnlyList<int> OverriddenBy(int sym)
    {
        if (overriddenBy == null)
        {
            overriddenBy = [];
            foreach (var d in Defs.Values)
                foreach (var o in OverridesOf(d.Sym))
                {
                    if (!overriddenBy.TryGetValue(o, out var l)) overriddenBy[o] = l = [];
                    l.Add(d.Sym);
                }
        }
        return overriddenBy.TryGetValue(sym, out var r) ? r : [];
    }

    public IReadOnlyList<(string Asm, string Type)> DerivedOf(string asm, string type)
    {
        if (derivedOf == null)
        {
            derivedOf = [];
            foreach (var (t, b) in BaseOf)
            {
                if (!derivedOf.TryGetValue(b, out var l)) derivedOf[b] = l = [];
                l.Add(t);
            }
        }
        return derivedOf.TryGetValue((asm, type), out var r) ? r : [];
    }

    int SymOf(string id, string asm)
    {
        if (!symIds.TryGetValue((asm, id), out int g))
        {
            g = Syms.Count;
            Syms.Add(Sym.Parse(id, asm));
            symIds[(asm, id)] = g;
        }
        return g;
    }

    int TextOf(string s)
    {
        if (!textIds.TryGetValue(s, out int g)) { g = Texts.Count; Texts.Add(s); textIds[s] = g; }
        return g;
    }

    public void Merge(AsmIndex a)
    {
        var sm = new int[a.Syms.Count];
        for (int i = 0; i < sm.Length; i++) sm[i] = SymOf(a.Str[a.Syms[i].Id], a.Str[a.Syms[i].Asm]);
        int S(int i) => i < 0 ? -1 : sm[i];

        foreach (var d in a.Defs)
        {
            d.Sym = S(d.Sym); d.Origin = S(d.Origin);
            for (int j = 0; j < d.Overrides.Length; j++) d.Overrides[j] = S(d.Overrides[j]);
            Defs[d.Sym] = d;
        }
        foreach (var e0 in a.Edges)
        {
            var e = e0;
            e.Caller = S(e.Caller); e.Callee = S(e.Callee); e.Note = S(e.Note);
            e.Instance = e.Instance < 0 ? -1 : TextOf(a.Str[e.Instance]);
            Edges.Add(e);
        }
        foreach (var f0 in a.Fields)
        {
            var f = f0;
            f.Method = S(f.Method); f.Field = S(f.Field);
            Fields.Add(f);
        }
        foreach (var (m, b) in a.Impls)
        {
            if (!ExtraOverrides.TryGetValue(S(m), out var l)) ExtraOverrides[S(m)] = l = [];
            if (!l.Contains(S(b))) l.Add(S(b));
        }
        foreach (var (t, asm, b, basm) in a.Types)
            BaseOf[(a.Str[asm], a.Str[t])] = (a.Str[basm], a.Str[b]);
        Loaded.Add((a.AsmName, a.SourcePath, a.Defs.Count, a.Edges.Count, a.Fields.Count));
    }
}
