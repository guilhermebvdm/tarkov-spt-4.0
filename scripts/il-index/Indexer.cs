using Mono.Cecil;
using Mono.Cecil.Cil;

namespace IlIndex;

/// <summary>Reads one assembly with Mono.Cecil and records every call/field/override it contains.</summary>
sealed class Indexer
{
    readonly AsmIndex ix = new();
    readonly Dictionary<string, int> str = [];
    readonly Dictionary<(int, int), int> syms = [];
    readonly Dictionary<(ModuleDefinition, uint), int> refCache = [];
    public int BodyErrors;

    public static AsmIndex Build(string path, IAssemblyResolver resolver, out int bodyErrors)
    {
        var asm = AssemblyDefinition.ReadAssembly(path, new ReaderParameters
        {
            AssemblyResolver = resolver,
            ReadingMode = ReadingMode.Deferred,
            InMemory = true, // read the file once and release it: the game install is never locked or touched
            ReadSymbols = false,
        });
        var fi = new FileInfo(path);
        var ix = new Indexer();
        ix.ix.AsmName = asm.Name.Name;
        ix.ix.SourcePath = fi.FullName;
        ix.ix.Length = fi.Length;
        ix.ix.MTime = fi.LastWriteTimeUtc.Ticks;
        ix.Run(asm.MainModule);
        bodyErrors = ix.BodyErrors;
        return ix.ix;
    }

    void Run(ModuleDefinition module)
    {
        var types = module.GetTypes().ToList();
        var stateMachines = MapStateMachines(types);

        foreach (var t in types)
        {
            if (t.BaseType != null)
                ix.Types.Add((S(TypeName(t)), S(module.Assembly.Name.Name), S(TypeName(t.BaseType)), S(TypeAsm(t.BaseType))));
            if (t.HasInterfaces && !t.IsInterface && !IsGeneratedType(t)) AddInheritedImpls(t);
        }

        foreach (var t in types)
        foreach (var m in t.Methods)
        {
            var def = new MethodDef { Sym = SymOf(m), Flags = FlagsOf(m) };
            var (origin, gen) = FindOrigin(m, stateMachines);
            if (origin != null) { def.Origin = SymOf(origin); def.Gen = gen; }
            if (m.IsVirtual && (def.Flags & MFlags.Generated) == 0)
                def.Overrides = FindOverridden(m).Select(Ref).Distinct().ToArray();
            ix.Defs.Add(def);

            if (!m.HasBody) continue;
            Mono.Collections.Generic.Collection<Instruction> body;
            try { body = m.Body.Instructions; }
            catch (Exception) { BodyErrors++; continue; }

            for (int i = 0; i < body.Count; i++)
            {
                var ins = body[i];
                switch (ins.OpCode.Code)
                {
                    case Code.Call: AddEdge(def.Sym, ins, EdgeKind.Call, body, i); break;
                    case Code.Callvirt: AddEdge(def.Sym, ins, EdgeKind.Callvirt, body, i); break;
                    case Code.Newobj: AddEdge(def.Sym, ins, EdgeKind.Newobj, body, i); break;
                    case Code.Ldftn: AddEdge(def.Sym, ins, EdgeKind.Ldftn, body, i); break;
                    case Code.Ldvirtftn: AddEdge(def.Sym, ins, EdgeKind.Ldvirtftn, body, i); break;
                    case Code.Ldfld: case Code.Ldsfld: AddField(def.Sym, ins, FieldOp.Read); break;
                    case Code.Ldflda: case Code.Ldsflda: AddField(def.Sym, ins, FieldOp.Addr); break;
                    case Code.Stfld: case Code.Stsfld: AddField(def.Sym, ins, FieldOp.Write); break;
                }
            }
        }
    }

    /// <summary>
    /// class C : Base, I — when C does not declare I::M itself, the CLR maps it to an inherited Base::M
    /// (ex.: LocalGame : BaseLocalGame&lt;T&gt;, IBotGame uses BaseLocalGame`1::add_UpdateByUnity).
    /// </summary>
    void AddInheritedImpls(TypeDefinition t)
    {
        foreach (var ii in t.Interfaces)
        {
            var idef = TryResolve(ii.InterfaceType);
            if (idef == null) continue;
            foreach (var im in idef.Methods)
            {
                if (im.IsStatic) continue;
                if (t.Methods.Any(x => x.Name == im.Name && SameSig(x, im))
                    || t.Methods.Any(x => x.HasOverrides && x.Overrides.Any(o => o.Name == im.Name))) continue;
                for (var bt = t.BaseType; bt != null;)
                {
                    var bd = TryResolve(bt);
                    if (bd == null) break;
                    var hit = bd.Methods.FirstOrDefault(x => !x.IsStatic && x.Name == im.Name && SameSig(x, im));
                    if (hit != null) { ix.Impls.Add((Ref(hit), Ref(im))); break; }
                    bt = bd.BaseType;
                }
            }
        }
    }

    void AddEdge(int caller, Instruction ins, EdgeKind kind, IList<Instruction> body, int i)
    {
        if (ins.Operand is not MethodReference r) return;
        var e = new Edge { Caller = caller, Callee = Ref(r), Instance = -1, Note = -1, Offset = ins.Offset, Kind = kind };
        var inst = InstanceText(r);
        if (inst != null) e.Instance = S(inst);
        // `x.E += handler` compiles to ldftn handler; newobj Delegate::.ctor; callvirt add_E — record the handler
        if (kind is EdgeKind.Call or EdgeKind.Callvirt && (r.Name.StartsWith("add_") || r.Name.StartsWith("remove_")))
            for (int j = i - 1; j >= 0 && j >= i - 12; j--)
                if (body[j].OpCode.Code is Code.Ldftn or Code.Ldvirtftn && body[j].Operand is MethodReference h) { e.Note = Ref(h); break; }
        ix.Edges.Add(e);
    }

    void AddField(int method, Instruction ins, FieldOp op)
    {
        if (ins.Operand is not FieldReference f) return;
        ix.Fields.Add(new FieldAccess { Method = method, Field = FieldRef(f), Offset = ins.Offset, Op = op });
    }

    // ---- symbols ---------------------------------------------------------------------------

    int S(string s)
    {
        if (!str.TryGetValue(s, out int i)) { i = ix.Str.Count; ix.Str.Add(s); str[s] = i; }
        return i;
    }

    int Sym(string id, string asm)
    {
        var key = (S(id), S(asm));
        if (!syms.TryGetValue(key, out int i)) { i = ix.Syms.Count; ix.Syms.Add(key); syms[key] = i; }
        return i;
    }

    int SymOf(MethodDefinition m) => Sym(MethodId(m), m.Module.Assembly.Name.Name);

    /// <summary>Method reference → sym of its definition (generic instances collapse to the open generic).</summary>
    int Ref(MethodReference r)
    {
        var key = (r.Module, r.MetadataToken.ToUInt32());
        bool cacheable = r.MetadataToken.RID != 0;
        if (cacheable && refCache.TryGetValue(key, out int cached)) return cached;

        MethodDefinition? d = r as MethodDefinition;
        if (d == null) try { d = r.Resolve(); } catch (Exception) { /* missing assembly: fall back to the reference */ }
        int sym;
        if (d != null) sym = SymOf(d);
        else
        {
            var e = r.GetElementMethod();
            sym = Sym(MethodId(e), ScopeAsm(e.DeclaringType));
        }
        if (cacheable) refCache[key] = sym;
        return sym;
    }

    int FieldRef(FieldReference f)
    {
        var key = (f.Module, f.MetadataToken.ToUInt32());
        bool cacheable = f.MetadataToken.RID != 0;
        if (cacheable && refCache.TryGetValue(key, out int cached)) return cached;

        FieldDefinition? d = f as FieldDefinition;
        if (d == null) try { d = f.Resolve(); } catch (Exception) { }
        int sym = d != null
            ? Sym(TypeName(d.DeclaringType) + "::" + d.Name, d.Module.Assembly.Name.Name)
            : Sym(TypeName(f.DeclaringType) + "::" + f.Name, ScopeAsm(f.DeclaringType));
        if (cacheable) refCache[key] = sym;
        return sym;
    }

    internal static string MethodId(MethodReference m)
    {
        var ps = m.HasParameters ? string.Join(",", m.Parameters.Select(p => Short(p.ParameterType))) : "";
        return TypeName(m.DeclaringType) + "::" + m.Name + "(" + ps + ")";
    }

    /// <summary>Declaring type full name with generic instances erased: AICoreAgentClass`1&lt;X&gt; → AICoreAgentClass`1.</summary>
    internal static string TypeName(TypeReference t) => (t is GenericInstanceType gi ? gi.ElementType : t).FullName;

    /// <summary>Assembly that defines the type (resolved when possible, else the reference scope).</summary>
    internal static string TypeAsm(TypeReference t) => TryResolve(t) is { } d ? d.Module.Assembly.Name.Name : ScopeAsm(t);

    /// <summary>Compact parameter type name (no namespace) used in method ids.</summary>
    internal static string Short(TypeReference t) => t switch
    {
        ByReferenceType br => Short(br.ElementType) + "&",
        PointerType pt => Short(pt.ElementType) + "*",
        ArrayType at => Short(at.ElementType) + "[" + new string(',', at.Rank - 1) + "]",
        GenericInstanceType gi => StripArity(gi.ElementType.Name) + "<" + string.Join(",", gi.GenericArguments.Select(Short)) + ">",
        FunctionPointerType => "fnptr",
        TypeSpecification ts => Short(ts.ElementType), // modreq/modopt/pinned
        _ => t.Name,
    };

    static string StripArity(string name)
    {
        int i = name.IndexOf('`');
        return i < 0 ? name : name[..i];
    }

    internal static string ScopeAsm(TypeReference t)
    {
        while (t.DeclaringType != null) t = t.DeclaringType;
        return t.Scope switch
        {
            ModuleDefinition md => md.Assembly.Name.Name,
            AssemblyNameReference an => an.Name,
            ModuleReference mr => mr.Name,
            _ => "?",
        };
    }

    internal static string? InstanceText(MethodReference r)
    {
        if (r is GenericInstanceMethod gm)
            return gm.DeclaringType.FullName + "::" + gm.Name + "<" + string.Join(",", gm.GenericArguments.Select(a => a.FullName)) + ">";
        return r.DeclaringType is GenericInstanceType gi ? gi.FullName : null;
    }

    // ---- compiler-generated code ------------------------------------------------------------

    static bool IsGeneratedType(TypeDefinition t)
    {
        for (var x = t; x != null; x = x.DeclaringType)
            if (x.Name.StartsWith('<')) return true;
        return false;
    }

    static MFlags FlagsOf(MethodDefinition m)
    {
        var f = MFlags.None;
        if (m.IsVirtual) f |= MFlags.Virtual;
        if (m.IsAbstract) f |= MFlags.Abstract;
        if (m.IsStatic) f |= MFlags.Static;
        if (m.Name.StartsWith('<') || IsGeneratedType(m.DeclaringType)) f |= MFlags.Generated;
        return f;
    }

    /// <summary>State machine type (&lt;Foo&gt;d__N) → the async/iterator method that owns it, via its *StateMachineAttribute.</summary>
    static Dictionary<TypeDefinition, (MethodDefinition M, GenKind Kind)> MapStateMachines(List<TypeDefinition> types)
    {
        var map = new Dictionary<TypeDefinition, (MethodDefinition, GenKind)>();
        foreach (var t in types)
        foreach (var m in t.Methods)
        {
            if (!m.HasCustomAttributes) continue;
            foreach (var ca in m.CustomAttributes)
            {
                var kind = ca.AttributeType.Name switch
                {
                    "AsyncStateMachineAttribute" => GenKind.Async,
                    "IteratorStateMachineAttribute" => GenKind.Iterator,
                    "AsyncIteratorStateMachineAttribute" => GenKind.AsyncIterator,
                    _ => GenKind.None,
                };
                if (kind == GenKind.None) continue;
                try
                {
                    if (ca.ConstructorArguments.Count == 1 && ca.ConstructorArguments[0].Value is TypeReference tr && tr.Resolve() is { } td)
                        map[td] = (m, kind);
                }
                catch (Exception) { }
            }
        }
        return map;
    }

    /// <summary>
    /// Links lambdas (&lt;Foo&gt;b__N_M), local functions (&lt;Foo&gt;g__Bar|N_M) and state machine members
    /// (&lt;Foo&gt;d__N::MoveNext) back to the user-written method Foo.
    /// </summary>
    static (MethodDefinition?, GenKind) FindOrigin(MethodDefinition m, Dictionary<TypeDefinition, (MethodDefinition M, GenKind Kind)> sm)
    {
        if (!m.Name.StartsWith('<'))
        {
            for (var x = m.DeclaringType; x != null; x = x.DeclaringType)
                if (sm.TryGetValue(x, out var o)) return (o.M, o.Kind);
            return (null, GenKind.None);
        }

        int close = m.Name.IndexOf('>');
        if (close <= 1) return (null, GenKind.None);
        var originName = m.Name[1..close];
        var kind = close + 1 < m.Name.Length ? m.Name[close + 1] switch { 'b' => GenKind.Lambda, 'g' => GenKind.LocalFn, _ => GenKind.Generated } : GenKind.Generated;

        var ot = m.DeclaringType;
        while (ot.DeclaringType != null && ot.Name.StartsWith('<')) ot = ot.DeclaringType;
        var om = ot.Methods.FirstOrDefault(x => x.Name == originName && x != m);
        return om == null ? (null, GenKind.None) : (om, kind);
    }

    // ---- overrides ----------------------------------------------------------------------------

    /// <summary>Nearest base virtual this method overrides + interface methods it implements.</summary>
    static IEnumerable<MethodReference> FindOverridden(MethodDefinition m)
    {
        foreach (var o in m.Overrides) yield return o; // explicit (.override) — explicit interface impls

        if (!m.IsNewSlot)
        {
            var bt = m.DeclaringType.BaseType;
            while (bt != null)
            {
                var bd = TryResolve(bt);
                if (bd == null) break;
                var bm = bd.Methods.FirstOrDefault(x => x.IsVirtual && x.Name == m.Name && SameSig(x, m));
                if (bm != null) { yield return bm; break; }
                bt = bd.BaseType;
            }
        }

        if (!m.DeclaringType.HasInterfaces) yield break;
        foreach (var ii in m.DeclaringType.Interfaces)
        {
            var id = TryResolve(ii.InterfaceType);
            if (id == null) continue;
            foreach (var im in id.Methods)
                if (im.Name == m.Name && SameSig(im, m)) yield return im;
        }
    }

    internal static TypeDefinition? TryResolve(TypeReference t)
    {
        try { return t.Resolve(); } catch (Exception) { return null; }
    }

    internal static MethodDefinition? TryResolveMethod(MethodReference m)
    {
        try { return m.Resolve(); } catch (Exception) { return null; }
    }

    /// <summary>Parameter-wise match; any side using a generic parameter matches anything.</summary>
    internal static bool SameSig(MethodDefinition a, MethodDefinition b)
    {
        if (a.Parameters.Count != b.Parameters.Count || a.GenericParameters.Count != b.GenericParameters.Count) return false;
        for (int i = 0; i < a.Parameters.Count; i++)
        {
            var pa = a.Parameters[i].ParameterType;
            var pb = b.Parameters[i].ParameterType;
            if (pa.ContainsGenericParameter || pb.ContainsGenericParameter) continue;
            if (pa.FullName != pb.FullName) return false;
        }
        return true;
    }
}
