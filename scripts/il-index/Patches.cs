using System.Text.Json;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace IlIndex;

sealed class PatchMethod
{
    public string Role { get; set; } = "";   // prefix | postfix | transpiler | finalizer | ilmanipulator
    public string Method { get; set; } = "";
    public bool CanSkip { get; set; }         // prefix returning bool: may skip the original
}

/// <summary>One Harmony patch (ModulePatch class, [HarmonyPatch] class or manual Harmony.Patch call) and its target.</summary>
sealed class PatchRec
{
    public string Mod { get; set; } = "";
    public string Dll { get; set; } = "";
    public string PatchType { get; set; } = "";
    public string Mechanism { get; set; } = "";   // ModulePatch | HarmonyPatch | Harmony.Patch
    public string? Target { get; set; }           // method id, same format as the call index
    public string? TargetAsm { get; set; }
    public string? Instance { get; set; }         // generic instance the target was looked up on
    public bool Dynamic { get; set; }             // target computed at runtime (resolved or not)
    public string? Hint { get; set; }             // how it was resolved, or the clues when it was not
    public List<PatchMethod> Methods { get; set; } = [];
}

sealed class PatchCache
{
    public int Version { get; set; }
    public string Source { get; set; } = "";
    public long Length { get; set; }
    public long MTime { get; set; }
    public string EftStamp { get; set; } = "";
    public List<PatchRec> Patches { get; set; } = [];
}

/// <summary>Finds every Harmony patch in BepInEx/plugins/** and the method each one targets.</summary>
static class PatchScanner
{
    const int Version = 2;
    static readonly string[] ModulePatchBases = ["SPT.Reflection.Patching.ModulePatch", "Aki.Reflection.Patching.ModulePatch"];
    static readonly string[] Roles = ["prefix", "postfix", "transpiler", "finalizer", "ilmanipulator"];

    /// <summary>Per-DLL cache keyed by the DLL (path/size/mtime) AND Assembly-CSharp (targets are resolved against it).</summary>
    public static List<PatchRec> LoadAll(string game, string cacheDir, bool rebuild, out int dllCount)
    {
        var plugins = Path.Combine(game, "BepInEx", "plugins");
        var dlls = Directory.Exists(plugins)
            ? Directory.EnumerateFiles(plugins, "*.dll", SearchOption.AllDirectories).Select(Path.GetFullPath).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList()
            : [];
        dllCount = dlls.Count;
        var eft = new FileInfo(Path.Combine(Inputs.Managed(game), "Assembly-CSharp.dll"));
        var stamp = eft.Exists ? $"{eft.Length}:{eft.LastWriteTimeUtc.Ticks}" : "";
        Directory.CreateDirectory(cacheDir);

        DefaultAssemblyResolver? resolver = null;
        var all = new List<PatchRec>();
        int scanned = 0;
        try
        {
            foreach (var dll in dlls)
            {
                var fi = new FileInfo(dll);
                var file = Path.ChangeExtension(Inputs.CacheFile(cacheDir, dll), ".patches.json");
                var pc = rebuild ? null : TryLoad(file, fi, stamp);
                if (pc == null)
                {
                    resolver ??= Inputs.MakeResolver(game, dlls);
                    pc = new PatchCache { Version = Version, Source = fi.FullName, Length = fi.Length, MTime = fi.LastWriteTimeUtc.Ticks, EftStamp = stamp };
                    try { pc.Patches = Scan(fi.FullName, resolver); }
                    catch (BadImageFormatException) { } // native DLL
                    catch (Exception e) { Console.Error.WriteLine($"warn: {fi.Name}: {e.GetType().Name}: {e.Message}"); }
                    File.WriteAllText(file, JsonSerializer.Serialize(pc));
                    scanned++;
                }
                all.AddRange(pc.Patches);
            }
        }
        finally { resolver?.Dispose(); }
        if (scanned > 0) Console.Error.WriteLine($"scanned {scanned} DLL(s) for patches");
        return all;
    }

    static PatchCache? TryLoad(string file, FileInfo fi, string stamp)
    {
        if (!File.Exists(file)) return null;
        try
        {
            var pc = JsonSerializer.Deserialize<PatchCache>(File.ReadAllText(file));
            return pc != null && pc.Version == Version && pc.Length == fi.Length && pc.MTime == fi.LastWriteTimeUtc.Ticks && pc.EftStamp == stamp
                && string.Equals(pc.Source, fi.FullName, StringComparison.OrdinalIgnoreCase) ? pc : null;
        }
        catch (JsonException) { return null; }
    }

    static List<PatchRec> Scan(string dll, IAssemblyResolver resolver)
    {
        var asm = AssemblyDefinition.ReadAssembly(dll, new ReaderParameters { AssemblyResolver = resolver, ReadingMode = ReadingMode.Deferred, InMemory = true });
        var module = asm.MainModule;
        var mod = asm.Name.Name;
        var result = new List<PatchRec>();
        if (!module.AssemblyReferences.Any(r => r.Name is "0Harmony" or "spt-reflection")) return result;

        foreach (var t in module.GetTypes())
        {
            if (t.IsAbstract && !t.IsSealed) continue; // abstract bases (static classes are abstract+sealed in IL)
            if (IsModulePatch(t)) result.Add(ModulePatch(t, mod, dll, resolver));
            else if (t.CustomAttributes.Any(IsHarmonyPatchAttr)) result.AddRange(HarmonyAttrPatches(t, mod, dll, resolver));
        }
        if (mod != "spt-reflection") result.AddRange(ManualPatches(module, mod, dll, resolver));
        return result;
    }

    static bool IsModulePatch(TypeDefinition t)
    {
        for (var bt = t.BaseType; bt != null;)
        {
            if (ModulePatchBases.Contains(bt.FullName)) return true;
            var bd = Indexer.TryResolve(bt);
            if (bd == null) return false;
            bt = bd.BaseType;
        }
        return false;
    }

    static bool IsHarmonyPatchAttr(CustomAttribute ca) => ca.AttributeType.Name == "HarmonyPatch" && ca.AttributeType.Namespace == "HarmonyLib";

    static PatchRec ModulePatch(TypeDefinition t, string mod, string dll, IAssemblyResolver resolver)
    {
        var rec = new PatchRec { Mod = mod, Dll = dll, PatchType = t.FullName, Mechanism = "ModulePatch" };
        foreach (var m in t.Methods)
            foreach (var ca in m.CustomAttributes)
            {
                var n = ca.AttributeType.Name; // PatchPrefixAttribute ...
                if (!n.StartsWith("Patch") || !n.EndsWith("Attribute")) continue;
                var role = n[5..^9].ToLowerInvariant();
                if (Roles.Contains(role)) rec.Methods.Add(Method(m, role));
            }
        MethodDefinition? gtm = null;
        for (TypeDefinition? x = t; x != null && gtm == null; x = x.BaseType == null ? null : Indexer.TryResolve(x.BaseType))
            gtm = x.Methods.FirstOrDefault(m => m.Name == "GetTargetMethod" && m.HasBody);
        var ev = new Evaluator(resolver);
        SetTarget(rec, gtm == null ? new UnkV("GetTargetMethod not found") : ev.Run(gtm), ev);
        return rec;
    }

    static IEnumerable<PatchRec> HarmonyAttrPatches(TypeDefinition t, string mod, string dll, IAssemblyResolver resolver)
    {
        var classInfo = HarmonyInfo.From(t.CustomAttributes.Where(IsHarmonyPatchAttr));
        var targetMethod = t.Methods.FirstOrDefault(m => m.Name == "TargetMethod" && m.IsStatic && m.HasBody);
        var targetMethods = t.Methods.FirstOrDefault(m => m.Name == "TargetMethods" && m.IsStatic);
        var groups = new Dictionary<string, (HarmonyInfo Info, List<PatchMethod> Methods)>();
        foreach (var m in t.Methods)
        {
            var role = HarmonyRole(m);
            if (role == null) continue;
            var info = classInfo.Merge(HarmonyInfo.From(m.CustomAttributes.Where(IsHarmonyPatchAttr)));
            var key = info.Key;
            if (!groups.TryGetValue(key, out var gr)) groups[key] = gr = (info, []);
            gr.Methods.Add(Method(m, role));
        }
        foreach (var (info, methods) in groups.Values)
        {
            var rec = new PatchRec { Mod = mod, Dll = dll, PatchType = t.FullName, Mechanism = "HarmonyPatch", Methods = methods };
            var ev = new Evaluator(resolver);
            if (targetMethods != null) { rec.Dynamic = true; rec.Hint = "TargetMethods() returns several targets"; }
            else if (targetMethod != null) SetTarget(rec, ev.Run(targetMethod), ev);
            else SetTarget(rec, info.Resolve(ev), null);
            yield return rec;
        }
    }

    static string? HarmonyRole(MethodDefinition m)
    {
        foreach (var ca in m.CustomAttributes)
            if (ca.AttributeType.Namespace == "HarmonyLib" && ca.AttributeType.Name.StartsWith("Harmony"))
            {
                var r = ca.AttributeType.Name[7..].ToLowerInvariant();
                if (Roles.Contains(r)) return r;
            }
        var byName = m.Name.ToLowerInvariant();
        return m.IsStatic && Roles.Contains(byName) ? byName : null;
    }

    /// <summary>harmony.Patch(original, prefix: new HarmonyMethod(...), ...) calls anywhere in the DLL.</summary>
    static IEnumerable<PatchRec> ManualPatches(ModuleDefinition module, string mod, string dll, IAssemblyResolver resolver)
    {
        foreach (var t in module.GetTypes())
        foreach (var m in t.Methods)
        {
            if (!m.HasBody) continue;
            bool any;
            try { any = m.Body.Instructions.Any(i => i.Operand is MethodReference r && r.Name == "Patch" && r.DeclaringType.FullName == "HarmonyLib.Harmony"); }
            catch (Exception) { continue; }
            if (!any) continue;
            var found = new List<PatchRec>();
            var ev = new Evaluator(resolver);
            ev.Run(m, (r, args) =>
            {
                if (r.Name != "Patch" || r.DeclaringType.FullName != "HarmonyLib.Harmony") return;
                var rec = new PatchRec { Mod = mod, Dll = dll, PatchType = Indexer.MethodId(m), Mechanism = "Harmony.Patch" };
                var names = (Indexer.TryResolveMethod(r) ?? r).Parameters; // MemberRef signatures carry no parameter names
                for (int i = 0; i < r.Parameters.Count; i++)
                {
                    var v = args[i + 1];
                    var pname = names[i].Name.ToLowerInvariant();
                    if (i == 0) SetTarget(rec, v, ev);
                    else if (Roles.Contains(pname) && v is HarmonyV { Inner: MethodV hm }) rec.Methods.Add(Method(hm.M, pname));
                    else if (Roles.Contains(pname) && v is HarmonyV) rec.Methods.Add(new PatchMethod { Role = pname, Method = "?" });
                }
                found.Add(rec);
            });
            foreach (var rec in found) yield return rec;
        }
    }

    static PatchMethod Method(MethodDefinition m, string role) =>
        new() { Role = role, Method = m.DeclaringType.FullName + "::" + m.Name, CanSkip = role == "prefix" && m.ReturnType.FullName == "System.Boolean" };

    static void SetTarget(PatchRec rec, V? v, Evaluator? ev)
    {
        if (v is MethodV mv)
        {
            rec.Target = Indexer.MethodId(mv.M);
            rec.TargetAsm = mv.M.Module.Assembly.Name.Name;
            rec.Instance = mv.Inst is GenericInstanceType gi ? gi.FullName : null;
            rec.Dynamic = mv.Dynamic;
            rec.Hint = mv.How;
            return;
        }
        rec.Dynamic = true;
        var clues = ev?.Clues() ?? "";
        var what = v switch
        {
            UnkV u => u.Hint,
            null => "no value returned",
            NullV => "returns null on the analysed path (target chosen by branches the evaluator does not follow)",
            _ => "returns a " + v.GetType().Name[..^1].ToLowerInvariant() + " value, not a method",
        };
        rec.Hint = what + (clues.Length > 0 ? " | clues: " + clues : "");
    }

    // ---- [HarmonyPatch(...)] arguments ------------------------------------------------------------

    sealed record HarmonyInfo(TypeReference? Type, string? TypeName, string? Name, TypeReference[]? Args, int MethodType)
    {
        public string Key => $"{Type?.FullName ?? TypeName}|{Name}|{string.Join(",", Args?.Select(a => a.FullName) ?? [])}|{MethodType}";

        public static HarmonyInfo From(IEnumerable<CustomAttribute> attrs)
        {
            TypeReference? type = null; string? typeName = null, name = null; TypeReference[]? args = null; int mt = -1;
            foreach (var ca in attrs)
            {
                var strings = new List<string>();
                foreach (var a in ca.ConstructorArguments)
                {
                    if (a.Value is TypeReference tr) type = tr;
                    else if (a.Value is string s) strings.Add(s);
                    else if (a.Value is CustomAttributeArgument[] arr && arr.All(x => x.Value is TypeReference)) args = arr.Select(x => (TypeReference)x.Value).ToArray();
                    else if (a.Type.Name == "MethodType" && a.Value is int i) mt = i;
                }
                if (strings.Count == 2 && type == null) { typeName = strings[0]; name = strings[1]; }
                else if (strings.Count >= 1) name = strings[^1];
            }
            return new HarmonyInfo(type, typeName, name, args, mt);
        }

        public HarmonyInfo Merge(HarmonyInfo m) =>
            new(m.Type ?? Type, m.TypeName ?? TypeName, m.Name ?? Name, m.Args ?? Args, m.MethodType >= 0 ? m.MethodType : MethodType);

        public V Resolve(Evaluator ev)
        {
            var tv = Type != null ? new TypeV(Type, $"typeof({Type.Name})", false) : TypeName != null ? ev.TypeByName(TypeName) : null;
            if (tv is not TypeV t) return new UnkV("[HarmonyPatch] without a target type (set by another attribute or at runtime)");
            var types = Args == null ? null : new ArrV(Args.Select(a => (V?)new TypeV(a, a.Name, false)).ToArray());
            return MethodType switch
            {
                1 => ev.Find(t, "get_" + Name, null, "[HarmonyPatch(MethodType.Getter)]"),
                2 => ev.Find(t, "set_" + Name, null, "[HarmonyPatch(MethodType.Setter)]"),
                3 => ev.Find(t, ".ctor", types ?? new ArrV([]), "[HarmonyPatch(MethodType.Constructor)]"),
                4 => ev.Find(t, ".cctor", null, "[HarmonyPatch(MethodType.StaticConstructor)]"),
                5 or 6 => ev.MoveNext(ev.Find(t, Name ?? "", types, "[HarmonyPatch]")),
                _ => Name == null ? new UnkV("[HarmonyPatch] without a method name") : ev.Find(t, Name, types, "[HarmonyPatch]"),
            };
        }
    }
}

// ---- symbolic values for the GetTargetMethod evaluator ----------------------------------------------

abstract class V;
sealed class UnkV(string hint) : V { public readonly string Hint = hint; }
sealed class NullV : V;
sealed class StrV(string s) : V { public readonly string S = s; }
sealed class IntV(long n) : V { public readonly long N = n; }
sealed class ArrV(V?[] items) : V { public readonly V?[] Items = items; }
sealed class TypeV(TypeReference t, string how, bool dynamic) : V { public readonly TypeReference T = t; public readonly string How = how; public readonly bool Dynamic = dynamic; }
sealed class PropV(TypeV t, string name) : V { public readonly TypeV T = t; public readonly string Name = name; }
/// <summary>A method collection: declared only (GetDeclaredMethods) or including base types (GetMethods), or constructors.</summary>
sealed class MethodsV(TypeV t, string how, bool declared = true, bool ctors = false) : V
{
    public readonly TypeV T = t; public readonly string How = how; public readonly bool Declared = declared, Ctors = ctors;
}
sealed class FnV(MethodDefinition? m) : V { public readonly MethodDefinition? M = m; }
sealed class HarmonyV(V? inner) : V { public readonly V? Inner = inner; }
sealed class MethodV(MethodDefinition m, TypeReference? inst, string how, bool dynamic) : V
{
    public readonly MethodDefinition M = m; public readonly TypeReference? Inst = inst; public readonly string How = how; public readonly bool Dynamic = dynamic;
}

/// <summary>
/// Straight-line symbolic execution of a reflection method (GetTargetMethod / TargetMethod / a method calling harmony.Patch):
/// tracks typeof, strings, BaseType, AccessTools.* / Type.GetMethod and GetDeclaredMethods(..).Single(lambda). Branches are
/// not followed; anything it cannot model becomes UnkV with a hint.
/// </summary>
sealed class Evaluator(IAssemblyResolver resolver)
{
    readonly List<string> strings = [], types = [];
    readonly Dictionary<string, V?> fields = [];

    public string Clues()
    {
        var parts = new List<string>();
        if (types.Count > 0) parts.Add("types: " + string.Join(", ", types.Distinct()));
        if (strings.Count > 0) parts.Add("strings: " + string.Join(", ", strings.Distinct().Select(s => $"\"{s}\"")));
        return string.Join("; ", parts);
    }

    public V? Run(MethodDefinition m, Action<MethodReference, V?[]>? onCall = null)
    {
        if (!m.HasBody) return new UnkV("no body");
        var stack = new Stack<V?>();
        var locals = new Dictionary<int, V?>();
        var rets = new List<V?>();
        V? Pop() => stack.Count > 0 ? stack.Pop() : null;

        foreach (var ins in m.Body.Instructions)
        {
            var code = ins.OpCode.Code;
            switch (code)
            {
                case Code.Ldtoken when ins.Operand is TypeReference tr:
                    types.Add(tr.Name); stack.Push(new TypeV(tr, $"typeof({tr.Name})", false)); break;
                case Code.Ldstr: strings.Add((string)ins.Operand); stack.Push(new StrV((string)ins.Operand)); break;
                case Code.Ldnull: stack.Push(new NullV()); break;
                case Code.Ldc_I4_M1: case Code.Ldc_I4_0: case Code.Ldc_I4_1: case Code.Ldc_I4_2: case Code.Ldc_I4_3: case Code.Ldc_I4_4:
                case Code.Ldc_I4_5: case Code.Ldc_I4_6: case Code.Ldc_I4_7: case Code.Ldc_I4_8: case Code.Ldc_I4_S: case Code.Ldc_I4: case Code.Ldc_I8:
                    stack.Push(new IntV(IntOf(ins))); break;
                case Code.Newarr: { var n = Pop() as IntV; stack.Push(new ArrV(new V?[Math.Clamp((int)(n?.N ?? 0), 0, 64)])); break; }
                case Code.Dup: { var v = Pop(); stack.Push(v); stack.Push(v); break; }
                case Code.Stelem_Ref: case Code.Stelem_Any:
                    { var v = Pop(); var i = Pop() as IntV; if (Pop() is ArrV a && i != null && i.N >= 0 && i.N < a.Items.Length) a.Items[i.N] = v; break; }
                case Code.Stloc_0: case Code.Stloc_1: case Code.Stloc_2: case Code.Stloc_3: case Code.Stloc_S: case Code.Stloc:
                    locals[LocalIndex(ins)] = Pop(); break;
                case Code.Ldloc_0: case Code.Ldloc_1: case Code.Ldloc_2: case Code.Ldloc_3: case Code.Ldloc_S: case Code.Ldloc:
                    stack.Push(locals.GetValueOrDefault(LocalIndex(ins))); break;
                case Code.Stsfld: fields[((FieldReference)ins.Operand).FullName] = Pop(); break;
                case Code.Stfld: { var v = Pop(); Pop(); fields[((FieldReference)ins.Operand).FullName] = v; break; }
                case Code.Ldsfld: { var f = (FieldReference)ins.Operand; stack.Push(fields.GetValueOrDefault(f.FullName) ?? new UnkV("field " + f.Name)); break; }
                case Code.Ldfld: { Pop(); var f = (FieldReference)ins.Operand; stack.Push(fields.GetValueOrDefault(f.FullName) ?? new UnkV("field " + f.Name)); break; }
                case Code.Ldftn: stack.Push(new FnV(Indexer.TryResolveMethod((MethodReference)ins.Operand))); break;
                case Code.Ldvirtftn: Pop(); stack.Push(new FnV(Indexer.TryResolveMethod((MethodReference)ins.Operand))); break;
                case Code.Call: case Code.Callvirt: case Code.Newobj:
                    {
                        var r = (MethodReference)ins.Operand;
                        var args = new V?[r.Parameters.Count + 1];
                        for (int k = r.Parameters.Count; k >= 1; k--) args[k] = Pop();
                        if (r.HasThis && code != Code.Newobj) args[0] = Pop();
                        onCall?.Invoke(r, args);
                        var res = Apply(r, args, code == Code.Newobj);
                        if (code == Code.Newobj || r.ReturnType.FullName != "System.Void") stack.Push(res);
                        break;
                    }
                case Code.Ret: if (stack.Count > 0) rets.Add(Pop()); break;
                case Code.Castclass: case Code.Isinst: case Code.Box: case Code.Unbox_Any: break;
                default:
                    {
                        int pops = Pops(ins.OpCode.StackBehaviourPop), pushes = Pushes(ins.OpCode.StackBehaviourPush);
                        if (pops < 0) stack.Clear(); else for (int k = 0; k < pops; k++) Pop();
                        for (int k = 0; k < pushes; k++) stack.Push(new UnkV(ins.OpCode.Name));
                        break;
                    }
            }
        }
        var methods = rets.OfType<MethodV>().GroupBy(x => x.M).ToList();
        if (methods.Count == 1) return methods[0].First();
        if (methods.Count > 1) return new UnkV("several possible targets: " + string.Join(", ", methods.Select(x => Indexer.MethodId(x.Key))));
        return rets.LastOrDefault(r => r is UnkV) ?? rets.LastOrDefault();
    }

    V Apply(MethodReference r, V?[] a, bool newobj)
    {
        var dt = r.DeclaringType.GetElementType().FullName;
        var name = r.Name;
        V? This = a[0];
        V? A(int i) => i + 1 < a.Length ? a[i + 1] : null;
        string? S(int i) => (A(i) as StrV)?.S;
        ArrV? Types() => a.Skip(1).OfType<ArrV>().FirstOrDefault();

        if (newobj)
        {
            if (dt == "HarmonyLib.HarmonyMethod")
                return new HarmonyV(A(0) is TypeV ht && S(1) is { } hn ? Find(ht, hn, A(2) as ArrV, "HarmonyMethod(Type, name)") : A(0));
            if (a.Length == 3 && A(1) is FnV fn) return fn; // delegate ctor (object, IntPtr)
            return new UnkV("new " + r.DeclaringType.Name);
        }

        switch (dt, name)
        {
            case ("System.Type", "GetTypeFromHandle"): return A(0) ?? new UnkV("typeof(?)");
            case ("System.Type", "get_BaseType"):
                return This is TypeV tb && Indexer.TryResolve(tb.T)?.BaseType is { } bt ? new TypeV(bt, tb.How + ".BaseType", true) : Unk(r, a);
            case ("System.Type", "get_DeclaringType"):
                return This is TypeV td && td.T.DeclaringType is { } dtt ? new TypeV(dtt, td.How + ".DeclaringType", true) : Unk(r, a);
            case ("System.Type", "GetNestedType"): return This is TypeV tn && S(0) is { } nn ? Nested(tn, nn) : Unk(r, a);
            case ("System.Type", "MakeByRefType"): return This is TypeV tr ? new TypeV(new ByReferenceType(tr.T), tr.How + "&", tr.Dynamic) : Unk(r, a);
            case ("System.Type", "MakeArrayType"): return This is TypeV ta ? new TypeV(new ArrayType(ta.T), ta.How + "[]", ta.Dynamic) : Unk(r, a);
            case ("System.Type", "GetMethod"): return This is TypeV tm && S(0) is { } mn ? Find(tm, mn, Types(), $"{tm.How}.GetMethod(\"{mn}\")") : Unk(r, a);
            case ("System.Type", "GetConstructor"): return This is TypeV tc ? Find(tc, ".ctor", Types() ?? new ArrV([]), $"{tc.How}.GetConstructor") : Unk(r, a);
            case ("System.Type", "GetProperty"): return This is TypeV tp && S(0) is { } pn ? new PropV(tp, pn) : Unk(r, a);
            case ("System.Type", "GetMethods"): return This is TypeV tms ? new MethodsV(tms, $"{tms.How}.GetMethods()", declared: false) : Unk(r, a);
            case ("System.Type", "GetConstructors"): return This is TypeV tcs ? new MethodsV(tcs, $"{tcs.How}.GetConstructors()", ctors: true) : Unk(r, a);
            case ("System.Reflection.PropertyInfo", "GetGetMethod" or "get_GetMethod"):
                return This is PropV pg ? Find(pg.T, "get_" + pg.Name, null, $"{pg.T.How}.GetProperty(\"{pg.Name}\").GetMethod") : Unk(r, a);
            case ("System.Reflection.PropertyInfo", "GetSetMethod" or "get_SetMethod"):
                return This is PropV ps ? Find(ps.T, "set_" + ps.Name, null, $"{ps.T.How}.GetProperty(\"{ps.Name}\").SetMethod") : Unk(r, a);
            case ("System.Reflection.MethodInfo", "MakeGenericMethod"): return This ?? Unk(r, a);
            case ("HarmonyLib.HarmonyMethod", "op_Implicit"): return new HarmonyV(A(0));
        }

        if (dt == "HarmonyLib.AccessTools")
        {
            bool declared = name.StartsWith("Declared");
            var op = declared ? name[8..] : name;
            TypeV? t = A(0) as TypeV;
            string? member = S(1);
            if (A(0) is StrV colon && colon.S.Contains(':')) // AccessTools.Method("Type:Method")
            {
                t = TypeByName(colon.S[..colon.S.IndexOf(':')]) as TypeV;
                member = colon.S[(colon.S.IndexOf(':') + 1)..];
            }
            switch (op)
            {
                case "Method" when t != null && member != null: return Find(t, member, Types(), $"AccessTools.{name}({t.How}, \"{member}\")", declared);
                case "PropertyGetter" when t != null && member != null: return Find(t, "get_" + member, null, $"AccessTools.{name}({t.How}, \"{member}\")", declared);
                case "PropertySetter" when t != null && member != null: return Find(t, "set_" + member, null, $"AccessTools.{name}({t.How}, \"{member}\")", declared);
                case "Property" when t != null && member != null: return new PropV(t, member);
                case "Constructor" when t != null: return Find(t, ".ctor", Types() ?? new ArrV([]), $"AccessTools.{name}({t.How})", true);
                case "GetDeclaredMethods" when t != null: return new MethodsV(t, $"AccessTools.GetDeclaredMethods({t.How})");
                case "GetDeclaredConstructors" when t != null: return new MethodsV(t, $"AccessTools.GetDeclaredConstructors({t.How})", ctors: true);
                case "FirstMethod" when t != null && A(1) is FnV f: return ByLambda(new MethodsV(t, $"AccessTools.FirstMethod({t.How}"), f, ", lambda)");
                case "TypeByName" when S(0) is { } tn: return TypeByName(tn);
                case "Inner" when t != null && member != null: return Nested(t, member);
                case "EnumeratorMoveNext" or "AsyncMoveNext": return MoveNext(A(0));
            }
        }
        if (dt == "System.Linq.Enumerable" && A(0) is MethodsV src && name is "Single" or "First" or "SingleOrDefault" or "FirstOrDefault" or "Last" or "LastOrDefault")
        {
            if (A(1) is FnV pred) return ByLambda(src, pred, $".{name}(lambda)");
            if (a.Length == 2) // no predicate: only well-defined when there is exactly one candidate
            {
                var all = Candidates(src);
                return all.Count == 1 ? new MethodV(all[0], src.T.T, $"{src.How}.{name}()", true) : new UnkV($"{src.How}.{name}() over {all.Count} candidates");
            }
        }
        return Unk(r, a);
    }

    UnkV Unk(MethodReference r, V?[] a)
    {
        var args = a.Skip(1).Select(x => x switch
        {
            StrV s => $"\"{s.S}\"",
            TypeV t => t.How,
            MethodsV ms => ms.How,
            FnV => "lambda",
            UnkV u => u.Hint.Length > 60 ? "..." : u.Hint,
            _ => "?",
        });
        var self = a[0] switch { TypeV t => t.How + ".", UnkV u => u.Hint.Length > 60 ? "" : u.Hint + ".", _ => r.DeclaringType.Name + "." };
        return new UnkV($"{self}{r.Name}({string.Join(", ", args)})");
    }

    public V TypeByName(string name)
    {
        foreach (var asm in new[] { "Assembly-CSharp" })
        {
            try
            {
                var t = resolver.Resolve(new AssemblyNameReference(asm, null))?.MainModule.GetType(name.Replace('+', '/'));
                if (t != null) return new TypeV(t, $"TypeByName(\"{name}\")", true);
            }
            catch (AssemblyResolutionException) { }
        }
        return new UnkV($"TypeByName(\"{name}\")");
    }

    static V Nested(TypeV t, string name)
    {
        var nt = Indexer.TryResolve(t.T)?.NestedTypes.FirstOrDefault(n => n.Name == name);
        return nt == null ? new UnkV($"{t.How}.Inner(\"{name}\")") : new TypeV(nt, $"{t.How}.{name}", t.Dynamic);
    }

    /// <summary>AccessTools.Method semantics: declared methods first, then base types (unless declaredOnly).</summary>
    public V Find(TypeV t, string name, ArrV? argTypes, string how, bool declaredOnly = false)
    {
        // explicit interface property: PropertyGetter(T, "Ns.IFoo.Bar") is the method "Ns.IFoo.get_Bar"
        var dot = name.LastIndexOf('.');
        if (dot > 4 && (name.StartsWith("get_") || name.StartsWith("set_")))
            name = name[4..(dot + 1)] + name[..4] + name[(dot + 1)..];
        var want = argTypes?.Items.Select(x => x is TypeV tv ? Indexer.Short(tv.T) : null).ToList();
        for (var td = Indexer.TryResolve(t.T); td != null; td = td.BaseType == null || declaredOnly ? null : Indexer.TryResolve(td.BaseType))
        {
            var hits = td.Methods.Where(m => m.Name == name).ToList();
            if (want != null && want.All(w => w != null))
                hits = hits.Where(m => m.Parameters.Count == want.Count && m.Parameters.Select(p => Indexer.Short(p.ParameterType)).SequenceEqual(want!)).ToList();
            if (hits.Count == 1) return new MethodV(hits[0], t.T, how, t.Dynamic);
            if (hits.Count > 1) return new UnkV($"{how}: ambiguous ({hits.Count} overloads of {name})");
        }
        return new UnkV($"{how}: {name} not found on {t.T.FullName}");
    }

    public V MoveNext(V? method)
    {
        if (method is not MethodV mv) return new UnkV("EnumeratorMoveNext(?)");
        foreach (var ca in mv.M.CustomAttributes)
            if (ca.AttributeType.Name.EndsWith("StateMachineAttribute") && ca.ConstructorArguments.FirstOrDefault().Value is TypeReference sm
                && Indexer.TryResolve(sm)?.Methods.FirstOrDefault(x => x.Name == "MoveNext") is { } mn)
                return new MethodV(mn, null, mv.How + " -> MoveNext", mv.Dynamic);
        return new UnkV($"{mv.How}: no state machine");
    }

    /// <summary>
    /// GetDeclaredMethods(T).Single(x => ...): reads the lambda's constants (GetParameters().Length == N,
    /// parameter names / method name strings, typeof(...) parameter types) and keeps the methods that satisfy all of them.
    /// </summary>
    V ByLambda(MethodsV src, FnV pred, string op)
    {
        var td = Indexer.TryResolve(src.T.T);
        if (td == null || pred.M == null || !pred.M.HasBody) return new UnkV($"{src.How}{op}");
        var body = pred.M.Body.Instructions;
        int? count = null;
        var strs = new List<string>();
        var tys = new List<TypeReference>();
        bool captured = false;
        for (int i = 0; i < body.Count; i++)
        {
            var ins = body[i];
            if (ins.OpCode.Code == Code.Ldlen)
                for (int j = i + 1; j < Math.Min(body.Count, i + 3); j++)
                    if (body[j].OpCode.Name.StartsWith("ldc.i4")) { count = (int)IntOf(body[j]); break; }
            if (ins.OpCode.Code == Code.Ldstr) strs.Add((string)ins.Operand);
            if (ins.OpCode.Code == Code.Ldtoken && ins.Operand is TypeReference tr) tys.Add(tr);
            if (ins.OpCode.Code == Code.Ldfld && ins.Operand is FieldReference f && f.DeclaringType.Name.Contains("DisplayClass")) captured = true;
        }
        strings.AddRange(strs);
        types.AddRange(tys.Select(x => x.Name));
        var desc = string.Join(", ", new[]
        {
            count is int c ? $"params={c}" : null,
            strs.Count > 0 ? "names=" + string.Join("/", strs) : null,
            tys.Count > 0 ? "types=" + string.Join("/", tys.Select(x => x.Name)) : null,
        }.Where(x => x != null));
        if (desc.Length == 0) return new UnkV($"{src.How}{op} with no constant filter{(captured ? " (uses captured values)" : "")}");

        var hits = Candidates(src).Where(m => (count == null || m.Parameters.Count == count)
            && strs.All(s => m.Name == s || m.Parameters.Any(p => p.Name == s))
            && tys.All(t => m.Parameters.Any(p => SameType(p.ParameterType, t)) || SameType(m.ReturnType, t))).ToList();
        var how = $"{src.How}{op[..^1]}: {desc})";
        if (hits.Count == 1) return new MethodV(hits[0], src.T.T, how, true);
        return new UnkV(hits.Count == 0 ? $"{how} matches nothing" : $"{how} matches {hits.Count}: {string.Join(", ", hits.Select(h => h.Name))}");
    }

    static List<MethodDefinition> Candidates(MethodsV src)
    {
        var list = new List<MethodDefinition>();
        for (var td = Indexer.TryResolve(src.T.T); td != null; td = src.Declared || src.Ctors || td.BaseType == null ? null : Indexer.TryResolve(td.BaseType))
            list.AddRange(td.Methods.Where(m => src.Ctors ? m.IsConstructor && !m.IsStatic : !m.IsConstructor));
        return list;
    }

    static bool SameType(TypeReference a, TypeReference b) =>
        a.FullName == b.FullName || Indexer.TypeName(a) == Indexer.TypeName(b);

    static long IntOf(Instruction ins) => ins.OpCode.Code switch
    {
        Code.Ldc_I4_M1 => -1, Code.Ldc_I4_0 => 0, Code.Ldc_I4_1 => 1, Code.Ldc_I4_2 => 2, Code.Ldc_I4_3 => 3, Code.Ldc_I4_4 => 4,
        Code.Ldc_I4_5 => 5, Code.Ldc_I4_6 => 6, Code.Ldc_I4_7 => 7, Code.Ldc_I4_8 => 8,
        Code.Ldc_I4_S => (sbyte)ins.Operand, Code.Ldc_I4 => (int)ins.Operand, Code.Ldc_I8 => (long)ins.Operand, _ => 0,
    };

    static int LocalIndex(Instruction ins) => ins.OpCode.Code switch
    {
        Code.Stloc_0 or Code.Ldloc_0 => 0, Code.Stloc_1 or Code.Ldloc_1 => 1, Code.Stloc_2 or Code.Ldloc_2 => 2, Code.Stloc_3 or Code.Ldloc_3 => 3,
        _ => ins.Operand is VariableDefinition v ? v.Index : -1,
    };

    static int Pops(StackBehaviour s) => s switch
    {
        StackBehaviour.Pop0 or StackBehaviour.Varpop => 0,
        StackBehaviour.Pop1 or StackBehaviour.Popi or StackBehaviour.Popref => 1,
        StackBehaviour.Pop1_pop1 or StackBehaviour.Popi_pop1 or StackBehaviour.Popi_popi or StackBehaviour.Popi_popi8 or StackBehaviour.Popi_popr4
            or StackBehaviour.Popi_popr8 or StackBehaviour.Popref_pop1 or StackBehaviour.Popref_popi => 2,
        StackBehaviour.PopAll => -1,
        _ => 3,
    };

    static int Pushes(StackBehaviour s) => s switch
    {
        StackBehaviour.Push0 or StackBehaviour.Varpush => 0,
        StackBehaviour.Push1_push1 => 2,
        _ => 1,
    };
}

/// <summary>`patches` output: by target, unresolved dynamic targets, conflicts.</summary>
static class PatchReport
{
    public static int Print(List<PatchRec> all, Options o, int dllCount)
    {
        int printed = 0, truncated = 0;
        void Line(string s)
        {
            if (o.Limit > 0 && printed >= o.Limit) { truncated++; return; }
            Console.WriteLine(s);
            printed++;
        }

        var recs = all.Where(r => o.In == null || ModMatches(r, o.In)).ToList();
        if (o.Ns != null) recs = recs.Where(r => r.Target != null && Queries.NormType(Sym.Parse(r.Target, "").Type).StartsWith(Queries.NormType(o.Ns), StringComparison.Ordinal)).ToList();
        if (o.Target != null) recs = recs.Where(r => r.Target != null && TargetMatches(r.Target, o.Target)).ToList();
        var resolved = recs.Where(r => r.Target != null).ToList();
        var unresolved = recs.Where(r => r.Target == null).ToList();

        // conflicts are computed over ALL patches, then kept if they touch the filtered set
        var conflicts = all.Where(r => r.Target != null).GroupBy(r => (r.Target!, r.TargetAsm!))
            .Where(gr => gr.Select(r => r.Mod).Distinct().Count() >= 2)
            .Where(gr => gr.Any(r => recs.Contains(r)))
            .OrderByDescending(gr => gr.Any(r => r.Methods.Any(m => m.CanSkip)))
            .ThenBy(gr => gr.Key.Item1, StringComparer.Ordinal).ToList();

        Console.WriteLine($"patches: {recs.Count} in {recs.Select(r => r.Mod).Distinct().Count()} mod(s); {resolved.Count} with a known target "
            + $"({resolved.Count(r => r.Dynamic)} resolved from runtime reflection), {unresolved.Count} unresolved - {dllCount} DLLs scanned under BepInEx/plugins");

        if (!o.Conflicts)
        {
            foreach (var gr in resolved.GroupBy(r => (r.Target!, r.TargetAsm!)).OrderBy(gr => gr.Key.Item1, StringComparer.Ordinal))
            {
                Console.WriteLine();
                var inst = gr.Select(r => r.Instance).FirstOrDefault(x => x != null);
                Line($"{gr.Key.Item1}  [{gr.Key.Item2}]{(inst == null ? "" : $"  via {inst}")}");
                foreach (var r in gr.OrderBy(r => r.Mod, StringComparer.OrdinalIgnoreCase))
                    foreach (var line in Rows(r)) Line("  " + line);
            }
            if (unresolved.Count > 0)
            {
                Console.WriteLine();
                Line($"dynamic targets NOT resolved (computed at runtime; clues from the IL): {unresolved.Count}");
                foreach (var r in unresolved.OrderBy(r => r.Mod, StringComparer.OrdinalIgnoreCase).ThenBy(r => r.PatchType, StringComparer.Ordinal))
                {
                    Line($"  {r.Mod}  {r.PatchType}  ({r.Mechanism}; {string.Join(", ", r.Methods.Select(RoleText))})");
                    Line($"    hint: {r.Hint}");
                }
            }
        }

        Console.WriteLine();
        Line($"conflicts - targets patched by 2+ mods: {conflicts.Count}{(conflicts.Count > 0 ? "  (! = a prefix may skip the original)" : "")}");
        foreach (var gr in conflicts)
        {
            bool skip = gr.Any(r => r.Methods.Any(m => m.CanSkip));
            var mods = gr.GroupBy(r => r.Mod).OrderBy(m => m.Key, StringComparer.OrdinalIgnoreCase)
                .Select(m => $"{m.Key} ({string.Join(", ", m.SelectMany(r => r.Methods).Select(RoleText).Distinct())})");
            Line($"  {(skip ? "!" : " ")} {gr.Key.Item1}  [{gr.Key.Item2}]  {string.Join(" | ", mods)}");
        }
        if (truncated > 0) Console.WriteLine($"... +{truncated} more lines (--limit 0 for all)");
        return 0;
    }

    static IEnumerable<string> Rows(PatchRec r)
    {
        var how = r.Dynamic ? $"dynamic, resolved: {r.Hint}" : "static";
        if (r.Methods.Count == 0) { yield return $"?  {r.Mod}  {r.PatchType}  ({r.Mechanism}; no patch method found)  [{how}]"; yield break; }
        foreach (var m in r.Methods)
            yield return $"{RoleText(m),-38} {r.Mod}  {m.Method}  [{how}]";
    }

    static string RoleText(PatchMethod m) => m.CanSkip ? m.Role + " [skip-original possible]" : m.Role;

    static bool ModMatches(PatchRec r, string spec)
    {
        var file = Inputs.Aliases.TryGetValue(spec, out var a) ? Path.GetFileName(a) : spec;
        if (!file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) file += ".dll";
        return r.Mod.Equals(spec, StringComparison.OrdinalIgnoreCase) || Path.GetFileName(r.Dll).Equals(file, StringComparison.OrdinalIgnoreCase);
    }

    static bool TargetMatches(string target, string spec)
    {
        var s = Sym.Parse(target, "");
        var (type, name) = Queries.SplitSpec(spec);
        if (s.Name != name) return false;
        var q = Queries.NormType(type);
        return Queries.TypeMatches(s.Type, q, !q.Contains('`')) || Queries.TypeMatches(s.Type, Queries.StripArity(q), true);
    }
}
