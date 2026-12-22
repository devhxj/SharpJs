using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Emit;

public sealed record EmittedFile(string RelativePath, string Content);

/// <summary>
/// Pipeline stage [7] (GOAL §4.2–§4.4, §5.2–§5.4, §6.1–§6.4, §7.4): emits deterministic ES2022 modules,
/// companion <c>.d.ts</c> declarations, shared internal ES2022 classes/structs (<c>__types.js</c>),
/// and on-demand <c>runtime.mjs</c>.
/// </summary>
public static class JsEmitter
{
    public static ImmutableArray<EmittedFile> Emit(
        AssemblySet set,
        ReachabilityResult reachability,
        TypeNameFormatter formatter,
        BindingTable bindings,
        List<Diagnostic> diagnostics,
        IReadOnlySet<string>? topLevelAwaitModules = null)
    {
        var moduleByType = new Dictionary<(int Assembly, int Type), ModuleRecord>();
        foreach (var module in reachability.Modules)
            moduleByType[(set.IndexOf(module.Assembly), module.TypeToken)] = module;

        var reachedPrivateMethods = reachability.Methods
            .Where(static m => m.Reason != "export" && !TypePlan.IsOpenGeneric(m.Inst.TypeArgs) && !TypePlan.IsOpenGeneric(m.Inst.MethodArgs))
            .ToList();

        var files = new List<EmittedFile>();
        var usedBindings = new SortedDictionary<string, BindingEntry>(StringComparer.Ordinal);
        var usedSelfHosted = new SortedDictionary<string, BindingEntry>(StringComparer.Ordinal);
        var usedHelpers = new SortedSet<string>(StringComparer.Ordinal);
        var modulePlans = new List<ModuleEmitPlan>();
        var tlaPaths = new HashSet<string>(ModuleOutputPath.Comparer);
        if (topLevelAwaitModules is not null)
        {
            foreach (var path in topLevelAwaitModules)
                if (JsNaming.TryValidateModulePath(path, out var normalized, out _))
                    tlaPaths.Add(normalized);
        }

        foreach (var module in reachability.Modules.OrderBy(static m => JsNaming.NormalizePosix(m.OutputPath), StringComparer.Ordinal))
        {
            if (string.IsNullOrEmpty(module.OutputPath)) continue;
            var normalizedPath = JsNaming.NormalizePosix(module.OutputPath);
            var isTla = tlaPaths.Contains(normalizedPath);
            var plan = PlanModule(set, module, normalizedPath, isTla, moduleByType, reachedPrivateMethods, formatter, bindings, usedBindings, usedSelfHosted, usedHelpers, diagnostics);
            if (plan is null) continue;
            modulePlans.Add(plan);
        }

        var internalExportsByModule = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        foreach (var plan in modulePlans)
            plan.Imports.CollectRequiredExports(internalExportsByModule);

        // Emit reached non-module internal classes/structs (incl. monomorphized generic instances) into __types.js.
        var internalTypes = CollectInternalTypes(set, reachability, moduleByType, formatter, bindings);
        if (internalTypes.Count > 0)
        {
            var typesJs = EmitInternalTypes(set, internalTypes, moduleByType, reachedPrivateMethods, formatter, bindings, usedBindings, usedSelfHosted, usedHelpers, internalExportsByModule, diagnostics);
            if (typesJs is not null)
                files.Add(new EmittedFile(TypePlan.InternalTypesModulePath, typesJs));
        }

        // TLA × cycle hard rule (GOAL §7.4, §10.4): refuse to emit any deadlock artifacts.
        if (DetectTlaInCycle(modulePlans, diagnostics))
            return [];

        // Sync-cycle TDZ warning check (GOAL §7.4).
        DetectSyncCycleTdz(modulePlans, diagnostics);

        if (usedSelfHosted.Count > 0)
        {
            var bindingsJs = EmitSelfHostedBindings(set, moduleByType, formatter, bindings, usedBindings, usedSelfHosted, usedHelpers, diagnostics);
            if (bindingsJs is not null)
                files.Add(new EmittedFile(BindingTable.SelfHostedModulePath, bindingsJs));
        }

        foreach (var plan in modulePlans)
        {
            internalExportsByModule.TryGetValue(plan.ModulePath, out var neededByTypes);
            files.Add(new EmittedFile(plan.ModulePath, RenderModuleJs(plan, neededByTypes)));
            files.Add(new EmittedFile(DtsPathFor(plan.ModulePath), RenderDts(plan.Fields, plan.Methods)));
        }

        if (usedBindings.Count > 0 || usedHelpers.Count > 0)
            files.Add(new EmittedFile(BindingTable.RuntimeModulePath, EmitRuntime(usedBindings.Values, usedHelpers)));

        return [.. files.OrderBy(static f => f.RelativePath, StringComparer.Ordinal)];
    }

    public static string DtsPathFor(string jsPath)
        => ModuleOutputPath.DeclarationPath(jsPath);

    private static List<ReachedType> CollectInternalTypes(
        AssemblySet set,
        ReachabilityResult reachability,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        TypeNameFormatter formatter,
        BindingTable bindings)
    {
        var seen = new HashSet<(int Assembly, int Token, string InstKey)>();
        var list = new List<ReachedType>();
        foreach (var type in reachability.Types)
        {
            if (TypePlan.IsFrameworkAssembly(type.Assembly.Name)) continue;
            if (bindings.IsRuntimeInterceptedType(type.DisplayName) || BindingTable.IsCollectionRuntimeType(type.DisplayName)) continue;
            if (TypePlan.IsInterfaceDefinition(type.Assembly, type.Handle)) continue;
            if (TypePlan.IsDelegateDefinition(set, type.Assembly, type.Handle, formatter)) continue;
            if (TypePlan.IsValueTypeDefinition(set, type.Assembly, type.Handle, formatter) &&
                type.DisplayName.StartsWith("System.", StringComparison.Ordinal))
                continue;
            var def = type.Assembly.Metadata.GetTypeDefinition(type.Handle);
            if (def.GetGenericParameters().Count > 0 && type.TypeArgs.IsDefaultOrEmpty) continue;
            if (TypePlan.IsOpenGeneric(type.TypeArgs)) continue;
            var key = (set.IndexOf(type.Assembly), type.Token);
            if (moduleByType.ContainsKey(key)) continue;
            if (!seen.Add((key.Item1, key.Item2, type.InstantiationKey))) continue;
            list.Add(type);
        }
        return list;
    }

    private static string? EmitInternalTypes(
        AssemblySet set,
        List<ReachedType> types,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        List<ReachedMethod> reachedPrivateMethods,
        TypeNameFormatter formatter,
        BindingTable bindings,
        SortedDictionary<string, BindingEntry> usedBindings,
        SortedDictionary<string, BindingEntry> usedSelfHosted,
        SortedSet<string> usedHelpers,
        Dictionary<string, SortedSet<string>> internalExportsByModule,
        List<Diagnostic> diagnostics)
    {
        // Topological sort so base classes appear before derived classes in ES2022 class declarations.
        var byKey = types.ToDictionary(t => (set.IndexOf(t.Assembly), t.Token, t.InstantiationKey));
        var ordered = new List<ReachedType>(types.Count);
        var state = new Dictionary<(int Assembly, int Token, string InstKey), int>();
        foreach (var t in types.OrderBy(static t => t.Assembly.Name, StringComparer.Ordinal).ThenBy(static t => t.DisplayName, StringComparer.Ordinal).ThenBy(static t => t.InstantiationKey, StringComparer.Ordinal))
            Visit(t);

        void Visit(ReachedType t)
        {
            var k = (set.IndexOf(t.Assembly), t.Token, t.InstantiationKey);
            if (state.TryGetValue(k, out var s) && s != 0) return;
            state[k] = 1;
            if (TypePlan.HasDirectBaseInSameSet(set, t.Assembly, t.Handle, formatter, out var baseAsm, out var baseDef, out var baseArgs, t.TypeArgs))
            {
                var baseInstKey = baseArgs.IsDefaultOrEmpty ? string.Empty : "<" + string.Join(",", baseArgs.Select(static a => a.Display)) + ">";
                if (byKey.TryGetValue((set.IndexOf(baseAsm), MetadataTokens.GetToken(baseDef), baseInstKey), out var baseType))
                    Visit(baseType);
            }
            state[k] = 2;
            ordered.Add(t);
        }

        var runtimeImports = new SortedSet<string>(StringComparer.Ordinal);
        var moduleImports = new ModuleImports(TypePlan.InternalTypesModulePath);
        var bodies = new StringBuilder();
        var failed = false;

        foreach (var type in ordered)
        {
            var asm = type.Assembly;
            var metadata = asm.Metadata;
            var def = metadata.GetTypeDefinition(type.Handle);
            var typeArgs = type.TypeArgs.IsDefault ? ImmutableArray<TypeInfo>.Empty : type.TypeArgs;
            var typeInst = typeArgs.IsEmpty ? Instantiation.Empty : new Instantiation(typeArgs, ImmutableArray<TypeInfo>.Empty);
            var jsClass = TypePlan.InternalTypeJsName(asm, type.Handle, typeArgs);
            var isStruct = TypePlan.IsValueTypeDefinition(set, asm, type.Handle, formatter);
            var hasBase = TypePlan.HasDirectBaseInSameSet(set, asm, type.Handle, formatter, out var baseAsm, out var baseDef, out var baseArgs, typeArgs);
            var baseInstKey = baseArgs.IsDefaultOrEmpty ? string.Empty : "<" + string.Join(",", baseArgs.Select(static a => a.Display)) + ">";
            hasBase = hasBase && byKey.ContainsKey((set.IndexOf(baseAsm), MetadataTokens.GetToken(baseDef), baseInstKey));

            var typeTags = TypePlan.CollectAssignableTypeTags(set, asm, type.Handle, formatter, typeArgs);
            var instanceFields = new List<InternalFieldPlan>();
            var staticFields = new List<InternalFieldPlan>();

            foreach (var fh in def.GetFields())
            {
                var f = metadata.GetFieldDefinition(fh);
                var name = metadata.GetString(f.Name);
                var fType = f.DecodeSignature(formatter, typeInst);
                var isVt = TypePlan.IsStructType(set, fType, formatter);
                string initExpr;
                if (isVt && TypePlan.TryResolve(set, asm, fType, out var fAsm, out var fDef))
                    initExpr = $"new {TypePlan.InternalTypeJsName(fAsm, fDef, fType.Args)}()";
                else
                    initExpr = MarshallingTable.For(fType).DefaultJsLiteral;
                var plan = new InternalFieldPlan(name, f.Attributes.HasFlag(FieldAttributes.Static) ? TypePlan.MangledStaticFieldName(name) : TypePlan.MangledInstanceFieldName(name), fType, isVt, initExpr);
                if (f.Attributes.HasFlag(FieldAttributes.Static)) staticFields.Add(plan);
                else instanceFields.Add(plan);
            }

            instanceFields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            staticFields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));

            bodies.Append("export class ").Append(jsClass);
            if (hasBase) bodies.Append(" extends ").Append(TypePlan.InternalTypeJsName(baseAsm, baseDef, baseArgs));
            bodies.Append(" {\n");

            var displayTag = typeArgs.IsEmpty ? asm.TypeName(type.Handle) : asm.TypeName(type.Handle) + "<" + string.Join(", ", typeArgs.Select(static a => a.Display)) + ">";
            bodies.Append("  $type = ").Append(JsQuote(displayTag)).Append(";\n");
            bodies.Append("  $types = [").Append(string.Join(", ", typeTags.Select(JsQuote))).Append("];\n");

            foreach (var sf in staticFields)
                bodies.Append("  static ").Append(sf.JsName).Append(" = ").Append(sf.InitExpr).Append(";\n");
            foreach (var inf in instanceFields)
                bodies.Append("  ").Append(inf.JsName).Append(" = ").Append(inf.InitExpr).Append(";\n");

            if (isStruct)
            {
                bodies.Append("  $clone() {\n");
                bodies.Append("    const $c = new ").Append(jsClass).Append("();\n");
                foreach (var inf in instanceFields)
                {
                    if (inf.IsStruct)
                        bodies.Append("    $c.").Append(inf.JsName).Append(" = this.").Append(inf.JsName).Append(".$clone();\n");
                    else
                        bodies.Append("    $c.").Append(inf.JsName).Append(" = this.").Append(inf.JsName).Append(";\n");
                }
                bodies.Append("    return $c;\n");
                bodies.Append("  }\n");
            }

            var asmIdx = set.IndexOf(asm);
            var typeInstKey = typeInst.TypeArgs.IsEmpty ? string.Empty : string.Join(",", typeInst.TypeArgs.Select(static a => a.Display));
            var emittedMethodKeys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var mh in def.GetMethods())
            {
                var mDef = metadata.GetMethodDefinition(mh);
                if (mDef.RelativeVirtualAddress == 0) continue;
                var rawName = metadata.GetString(mDef.Name);
                var mToken = MetadataTokens.GetToken(mh);
                var isCtor = rawName == ".ctor";
                var isCctor = rawName == ".cctor";

                var instantiations = new List<Instantiation>();
                if (isCtor || isCctor)
                {
                    instantiations.Add(typeInst);
                }
                else
                {
                    foreach (var rm in reachedPrivateMethods)
                    {
                        if (set.IndexOf(rm.Assembly) != asmIdx || rm.Token != mToken) continue;
                        var rmTypeKey = rm.Inst.TypeArgs.IsDefaultOrEmpty ? string.Empty : string.Join(",", rm.Inst.TypeArgs.Select(static a => a.Display));
                        if (rmTypeKey != typeInstKey) continue;
                        instantiations.Add(rm.Inst);
                    }
                }

                foreach (var mInst in instantiations)
                {
                    if (!emittedMethodKeys.Add($"{mToken:X8}|{mInst.Key}")) continue;
                    var ir = IrBuilder.Build(set, null, asm, moduleByType, mh, formatter, bindings, diagnostics, mInst);
                    if (ir is null)
                    {
                        failed = true;
                        continue;
                    }

                    CollectImports(TypePlan.InternalTypesModulePath, ir, runtimeImports, moduleImports, bindings, usedBindings, usedSelfHosted, usedHelpers, out _);

                    if (isCctor)
                    {
                        bodies.Append("  static {\n");
                        bodies.Append("    (() => {\n");
                        RenderIrBody(bodies, ir, isExport: false, "      ");
                        bodies.Append("    })();\n");
                        bodies.Append("  }\n");
                        continue;
                    }

                    var jsParams = ir.IsInstance ? ir.Parameters.Skip(1).ToList() : ir.Parameters.ToList();
                    var sig = mDef.DecodeSignature(formatter, mInst);
                    if (isCtor)
                    {
                        var factory = TypePlan.MangledFactoryName(sig);
                        bodies.Append("  static ").Append(factory).Append('(').Append(string.Join(", ", jsParams.Select(static p => p.Name))).Append(") {\n");
                        bodies.Append("    const $o = new ").Append(jsClass).Append("();\n");
                        bodies.Append("    $o.").Append(ir.JsName).Append('(').Append(string.Join(", ", jsParams.Select(static p => p.Name))).Append(");\n");
                        bodies.Append("    return $o;\n");
                        bodies.Append("  }\n");
                    }

                    if (!ir.IsInstance) bodies.Append("  static ");
                    else bodies.Append("  ");
                    bodies.Append(ir.JsName).Append('(').Append(string.Join(", ", jsParams.Select(static p => p.Name))).Append(") {\n");
                    RenderIrBody(bodies, ir, isExport: false, "    ");
                    bodies.Append("  }\n");

                    // Emit alias for explicit interface implementations (e.g. IFoo.Method -> Method__).
                    var dot = rawName.LastIndexOf('.');
                    if (dot > 0 && !isCtor && !isCctor && ir.IsInstance)
                    {
                        var shortName = rawName[(dot + 1)..];
                        var alias = TypePlan.MangledMethodName(shortName, sig, mInst.MethodArgs);
                        if (alias != ir.JsName)
                        {
                            bodies.Append("  ").Append(alias).Append('(').Append(string.Join(", ", jsParams.Select(static p => p.Name))).Append(") {\n");
                            bodies.Append("    return this.").Append(ir.JsName).Append('(').Append(string.Join(", ", jsParams.Select(static p => p.Name))).Append(");\n");
                            bodies.Append("  }\n");
                        }
                    }
                }
            }

            bodies.Append("}\n\n");
        }

        if (failed) return null;

        var sb = new StringBuilder();
        var expanded = RuntimeHelpers.ExpandWithDependencies(runtimeImports.Where(RuntimeHelpers.IsHelper)).ToList();
        var allRuntime = new SortedSet<string>(runtimeImports, StringComparer.Ordinal);
        foreach (var h in expanded)
        {
            allRuntime.Add(h);
            usedHelpers.Add(h);
        }
        if (allRuntime.Count > 0)
            sb.Append("import { ").Append(string.Join(", ", allRuntime)).Append(" } from \"./").Append(BindingTable.RuntimeModulePath).Append("\";\n");
        moduleImports.CollectRequiredExports(internalExportsByModule);
        moduleImports.Render(sb);
        if (allRuntime.Count > 0 || moduleImports.HasImports) sb.Append('\n');
        sb.Append(bodies.ToString().TrimEnd()).Append('\n');
        return sb.ToString();
    }

    private static ModuleEmitPlan? PlanModule(
        AssemblySet set,
        ModuleRecord module,
        string modulePath,
        bool hasTopLevelAwait,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        List<ReachedMethod> reachedPrivateMethods,
        TypeNameFormatter formatter,
        BindingTable bindings,
        SortedDictionary<string, BindingEntry> usedBindings,
        SortedDictionary<string, BindingEntry> usedSelfHosted,
        SortedSet<string> usedHelpers,
        List<Diagnostic> diagnostics)
    {
        var assembly = module.Assembly;
        var metadata = assembly.Metadata;
        var typeDef = metadata.GetTypeDefinition(module.TypeHandle);

        var fields = new List<FieldPlan>();
        foreach (var handle in typeDef.GetFields())
        {
            var field = metadata.GetFieldDefinition(handle);
            if (!field.Attributes.HasFlag(FieldAttributes.Static)) continue;
            var name = metadata.GetString(field.Name);
            var isPublic = field.Attributes.HasFlag(FieldAttributes.Public);
            var isReadOnly = field.Attributes.HasFlag(FieldAttributes.InitOnly);
            var isLiteral = field.Attributes.HasFlag(FieldAttributes.Literal);
            var type = field.DecodeSignature(formatter, Instantiation.Empty);
            var isStruct = TypePlan.IsStructType(set, type, formatter);
            string? structTypeJs = null;
            if (isStruct && TypePlan.TryResolve(set, assembly, type, out var fAsm, out var fDef))
                structTypeJs = TypePlan.InternalTypeJsName(fAsm, fDef, type.Args);
            fields.Add(new FieldPlan(name, JsNaming.EscapeIdentifier(name), type, MarshallingTable.For(type), isPublic, isReadOnly, isLiteral, isStruct, structTypeJs));
        }
        fields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));

        var asmIdx = set.IndexOf(assembly);
        var methodsToEmit = new List<(MethodDefinitionHandle Handle, string RawName, string JsName, Instantiation Inst, bool IsExport)>();
        MethodDefinitionHandle? cctorHandle = null;
        var exportNames = new Dictionary<string, string>(StringComparer.Ordinal);
        var hasOverloadError = false;
        var emittedPrivateKeys = new HashSet<string>(StringComparer.Ordinal);

        foreach (var handle in typeDef.GetMethods())
        {
            var method = metadata.GetMethodDefinition(handle);
            var rawName = metadata.GetString(method.Name);
            if (rawName == ".cctor")
            {
                cctorHandle = handle;
                continue;
            }
            var isExport = method.Attributes.HasFlag(MethodAttributes.Public) && method.Attributes.HasFlag(MethodAttributes.Static);
            if (isExport)
            {
                var jsName = JsNaming.EscapeIdentifier(rawName);
                var sigText = assembly.MethodDisplayName(handle, formatter, Instantiation.Empty);
                if (exportNames.TryGetValue(jsName, out var existing))
                {
                    diagnostics.Add(new Diagnostic(
                        DiagnosticIds.ExportedMethodOverload,
                        DiagnosticSeverity.Error,
                        $"模块 {assembly.Name}::{module.TypeName} 公开导出面存在同名方法重载或转义冲突：{existing} 与 {sigText}（JS 标识符 '{jsName}'）。"));
                    hasOverloadError = true;
                    continue;
                }
                exportNames.Add(jsName, sigText);
                methodsToEmit.Add((handle, rawName, jsName, Instantiation.Empty, true));
                continue;
            }

            var token = MetadataTokens.GetToken(handle);
            foreach (var rm in reachedPrivateMethods)
            {
                if (set.IndexOf(rm.Assembly) != asmIdx || rm.Token != token) continue;
                if (!emittedPrivateKeys.Add($"{token:X8}|{rm.Inst.Key}")) continue;
                var jsName = TypePlan.MangledModuleGenericMethodName(rawName, rm.Inst.MethodArgs);
                methodsToEmit.Add((handle, rawName, jsName, rm.Inst, false));
            }
        }

        if (hasOverloadError) return null;
        methodsToEmit.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));

        var runtimeImports = new SortedSet<string>(StringComparer.Ordinal);
        var moduleImports = new ModuleImports(modulePath);
        var typeImports = new SortedSet<string>(StringComparer.Ordinal);
        var loweredMethods = new List<(IrMethod Ir, bool IsExport)>();
        var cctorFieldReads = new HashSet<string>(StringComparer.Ordinal);

        foreach (var field in fields)
        {
            if (field.StructTypeJs is { } stj)
                typeImports.Add(stj);
            if (field.IsStruct && !field.IsReadOnly && !field.IsLiteral)
            {
                runtimeImports.Add("__sjs_clone");
                usedHelpers.Add("__sjs_clone");
            }
        }

        IrMethod? cctorIr = null;
        if (cctorHandle is { } ch)
        {
            cctorIr = IrBuilder.Build(set, module, assembly, moduleByType, ch, formatter, bindings, diagnostics);
            if (cctorIr is null) return null;
            CollectImports(modulePath, cctorIr, runtimeImports, moduleImports, bindings, usedBindings, usedSelfHosted, usedHelpers, out var cctorTypes, cctorFieldReads);
            foreach (var ti in cctorTypes) typeImports.Add(ti);
        }

        foreach (var entry in methodsToEmit)
        {
            var ir = IrBuilder.Build(set, module, assembly, moduleByType, entry.Handle, formatter, bindings, diagnostics, entry.Inst);
            if (ir is null) return null;
            CollectImports(modulePath, ir, runtimeImports, moduleImports, bindings, usedBindings, usedSelfHosted, usedHelpers, out var mTypes);
            foreach (var ti in mTypes) typeImports.Add(ti);
            loweredMethods.Add((ir, entry.IsExport));
        }

        return new ModuleEmitPlan(modulePath, assembly.Name + "::" + module.TypeName, fields, loweredMethods, cctorIr, runtimeImports, moduleImports, typeImports, cctorFieldReads, hasTopLevelAwait);
    }

    private static bool DetectTlaInCycle(List<ModuleEmitPlan> plans, List<Diagnostic> diagnostics)
    {
        var byPath = plans.ToDictionary(static p => p.ModulePath, StringComparer.Ordinal);
        var found = false;
        foreach (var plan in plans)
        {
            if (!plan.HasTopLevelAwait) continue;
            if (!CanReachSelf(byPath, plan.ModulePath)) continue;
            diagnostics.Add(new Diagnostic(
                DiagnosticIds.TlaInCycle,
                DiagnosticSeverity.Error,
                $"TLA 循环依赖死锁：{plan.FullName}（{plan.ModulePath}）包含顶层 await 且处于模块依赖循环中，已拒绝发射产物（GOAL §7.4）。"));
            found = true;
        }
        return found;

        static bool CanReachSelf(Dictionary<string, ModuleEmitPlan> byPath, string target)
        {
            if (!byPath.TryGetValue(target, out var startPlan)) return false;
            var visited = new HashSet<string>(StringComparer.Ordinal);
            var queue = new Queue<string>(startPlan.Imports.PeerTargets);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (current == target) return true;
                if (!visited.Add(current)) continue;
                if (!byPath.TryGetValue(current, out var p)) continue;
                foreach (var next in p.Imports.PeerTargets) queue.Enqueue(next);
            }
            return false;
        }
    }

    private static void DetectSyncCycleTdz(List<ModuleEmitPlan> plans, List<Diagnostic> diagnostics)
    {
        var byPath = plans.ToDictionary(static p => p.ModulePath, StringComparer.Ordinal);
        foreach (var plan in plans)
        {
            if (plan.CctorFieldReads.Count == 0) continue;
            foreach (var target in plan.CctorFieldReads)
            {
                if (!CanReach(byPath, target, plan.ModulePath)) continue;
                diagnostics.Add(new Diagnostic(
                    DiagnosticIds.SyncCycleCctorTdz,
                    DiagnosticSeverity.Warning,
                    $"同步循环初始化风险：{plan.FullName} 的静态构造函数在顶层读取了循环依赖模块 {target} 的可变导出字段，可能触发暂时性死区（TDZ）。"));
            }
        }

        static bool CanReach(Dictionary<string, ModuleEmitPlan> byPath, string start, string goal)
        {
            var visited = new HashSet<string>(StringComparer.Ordinal);
            var queue = new Queue<string>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (!visited.Add(current)) continue;
                if (current == goal) return true;
                if (!byPath.TryGetValue(current, out var p)) continue;
                foreach (var next in p.Imports.PeerTargets) queue.Enqueue(next);
            }
            return false;
        }
    }

    private static string? EmitSelfHostedBindings(
        AssemblySet set,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        TypeNameFormatter formatter,
        BindingTable bindings,
        SortedDictionary<string, BindingEntry> usedBindings,
        SortedDictionary<string, BindingEntry> usedSelfHosted,
        SortedSet<string> usedHelpers,
        List<Diagnostic> diagnostics)
    {
        var compiled = new SortedDictionary<string, (BindingEntry Entry, IrMethod Ir)>(StringComparer.Ordinal);
        var queue = new Queue<BindingEntry>(usedSelfHosted.Values);
        var queued = new HashSet<string>(usedSelfHosted.Keys, StringComparer.Ordinal);
        var runtimeImports = new SortedSet<string>(StringComparer.Ordinal);
        var moduleImports = new ModuleImports(BindingTable.SelfHostedModulePath);
        var typeImports = new SortedSet<string>(StringComparer.Ordinal);
        var failed = false;

        while (queue.Count > 0)
        {
            var entry = queue.Dequeue();
            if (entry.SelfHosted is not { } sh) continue;
            var ir = IrBuilder.Build(set, null, sh.Assembly, moduleByType, sh.Handle, formatter, bindings, diagnostics);
            if (ir is null)
            {
                failed = true;
                continue;
            }
            var before = usedSelfHosted.Count;
            CollectImports(BindingTable.SelfHostedModulePath, ir, runtimeImports, moduleImports, bindings, usedBindings, usedSelfHosted, usedHelpers, out var mTypes);
            foreach (var ti in mTypes) typeImports.Add(ti);
            if (usedSelfHosted.Count > before)
            {
                foreach (var (exp, added) in usedSelfHosted)
                    if (queued.Add(exp))
                        queue.Enqueue(added);
            }
            compiled[entry.RuntimeExport] = (entry, ir);
        }

        if (failed) return null;

        var sb = new StringBuilder();
        var expanded = RuntimeHelpers.ExpandWithDependencies(runtimeImports.Where(RuntimeHelpers.IsHelper)).ToList();
        var allRuntime = new SortedSet<string>(runtimeImports, StringComparer.Ordinal);
        foreach (var h in expanded)
        {
            allRuntime.Add(h);
            usedHelpers.Add(h);
        }
        if (allRuntime.Count > 0)
            sb.Append("import { ").Append(string.Join(", ", allRuntime)).Append(" } from \"./").Append(BindingTable.RuntimeModulePath).Append("\";\n");
        if (typeImports.Count > 0)
            sb.Append("import { ").Append(string.Join(", ", typeImports)).Append(" } from \"./").Append(TypePlan.InternalTypesModulePath).Append("\";\n");
        moduleImports.Render(sb);
        if (allRuntime.Count > 0 || typeImports.Count > 0 || moduleImports.HasImports) sb.Append('\n');

        var first = true;
        foreach (var (exportName, (entry, ir)) in compiled)
        {
            if (!first) sb.Append('\n');
            first = false;
            AppendBindingJsDoc(sb, entry, ir);
            sb.Append("export function ").Append(exportName).Append('(')
              .Append(string.Join(", ", ir.Parameters.Select(static p => p.Name)))
              .Append(") {\n");
            RenderIrBody(sb, ir, isExport: false, "  ");
            sb.Append("}\n");
        }
        return sb.ToString();
    }

    private static void AppendBindingJsDoc(StringBuilder sb, BindingEntry entry, IrMethod? ir = null)
    {
        sb.Append("/**\n");
        sb.Append(" * ").Append(EscapeJsDoc(entry.FullSignature)).Append('\n');
        var hasNote = !string.IsNullOrWhiteSpace(entry.FidelityNote);
        var sourceName = entry.SelfHosted?.SourceName;
        var hasSource = !string.IsNullOrWhiteSpace(sourceName);
        var hasDiff = !string.IsNullOrWhiteSpace(entry.DifferentialCase);
        if (hasNote || hasSource || hasDiff)
        {
            sb.Append(" *\n");
            if (hasNote) sb.Append(" * ").Append(EscapeJsDoc(entry.FidelityNote)).Append('\n');
            if (hasSource) sb.Append(" * Source: `").Append(EscapeJsDoc(sourceName!)).Append("`\n");
            if (hasDiff) sb.Append(" * Diff: `").Append(EscapeJsDoc(entry.DifferentialCase)).Append("`\n");
        }
        if (ir is not null)
        {
            foreach (var p in ir.Parameters)
                sb.Append(" * @param {").Append(p.Marshal.DtsType).Append("} ").Append(p.Name).Append('\n');
            sb.Append(" * @returns {").Append(ir.ReturnMarshal.DtsType).Append("}\n");
        }
        sb.Append(" */\n");
    }

    private static string EscapeJsDoc(string text)
        => text.Replace("\r\n", " ", StringComparison.Ordinal)
            .Replace("\r", " ", StringComparison.Ordinal)
            .Replace("\n", " ", StringComparison.Ordinal)
            .Replace("*/", "*\\/", StringComparison.Ordinal);

    private static void CollectImports(
        string fromModulePath,
        IrMethod ir,
        SortedSet<string> runtimeImports,
        ModuleImports moduleImports,
        BindingTable bindings,
        SortedDictionary<string, BindingEntry> usedBindings,
        SortedDictionary<string, BindingEntry> usedSelfHosted,
        SortedSet<string> usedHelpers,
        out HashSet<string> typeImports,
        HashSet<string>? cctorFieldReads = null)
    {
        typeImports = new HashSet<string>(StringComparer.Ordinal);

        void UseHelper(string name)
        {
            runtimeImports.Add(name);
            foreach (var expanded in RuntimeHelpers.ExpandWithDependencies([name]))
                usedHelpers.Add(expanded);
        }

        foreach (var local in ir.Locals)
            if (local.StructInitJsType is { } initType)
                typeImports.Add(initType);

        if (!ir.ExceptionRegions.IsDefaultOrEmpty &&
            ir.ExceptionRegions.Any(static r => r.Kind == ExceptionRegionKind.Catch && r.CatchTypeTag is not null))
            UseHelper("__sjs_isInst");

        foreach (var block in ir.Blocks)
        {
            foreach (var op in block.Ops)
            {
                switch (op)
                {
                    case IrLoadArg { NeedsClone: true }:
                    case IrStoreArg { NeedsClone: true }:
                    case IrLoadLocal { NeedsClone: true }:
                    case IrStoreLocal { NeedsClone: true }:
                    case IrLoadIndirect { NeedsClone: true }:
                    case IrStoreIndirect { NeedsClone: true }:
                    case IrLoadField { NeedsClone: true }:
                    case IrStoreField { NeedsClone: true }:
                    case IrMakeRef { NeedsClone: true }:
                    case IrLoadStaticField { NeedsClone: true }:
                    case IrStoreStaticField { NeedsClone: true, IsCrossModule: false }:
                    case IrCall { CloneReturn: true }:
                        UseHelper("__sjs_clone");
                        break;
                }

                switch (op)
                {
                    case IrMakeRef r:
                        UseHelper("__sjs_ref");
                        if (r.NeedsTypesImport && r.TypeJsName is { } rtj) typeImports.Add(rtj);
                        break;
                    case IrMakeModuleFieldRef r:
                        UseHelper("__sjs_ref");
                        moduleImports.AddField(r.FromModulePath, r.JsName);
                        if (r.SetterName is { } setter)
                            moduleImports.AddField(r.FromModulePath, setter);
                        break;
                    case IrMakeFieldRef mf:
                        UseHelper("__sjs_ref");
                        if (mf.FieldIsStruct) UseHelper("__sjs_clone");
                        if (!mf.ReceiverIsByRef && !mf.ReceiverIsValueType) UseHelper("__sjs_nullCheck");
                        break;
                    case IrLoadStaticField { IsInternalTypeField: true, InternalTypeJsName: { } lti }:
                        typeImports.Add(lti);
                        break;
                    case IrStoreStaticField { IsInternalTypeField: true, InternalTypeJsName: { } sti }:
                        typeImports.Add(sti);
                        break;
                    case IrLoadStaticField { IsCrossModule: true, FromModulePath: { } target, JsName: var name }:
                        moduleImports.AddField(target, name);
                        cctorFieldReads?.Add(target);
                        break;
                    case IrStoreStaticField { IsCrossModule: true, FromModulePath: { } target, FieldName: var name }:
                        moduleImports.AddField(target, JsNaming.SetterName(name));
                        break;
                    case IrLoadField { ReceiverIsByRef: false, ReceiverIsValueType: false }:
                    case IrStoreField { ReceiverIsByRef: false, ReceiverIsValueType: false }:
                        UseHelper("__sjs_nullCheck");
                        break;
                    case IrNewObj n:
                        typeImports.Add(n.TypeJsName);
                        break;
                    case IrInitObj i:
                        typeImports.Add(i.TypeJsName);
                        break;
                    case IrBox:
                        UseHelper("__sjs_box");
                        break;
                    case IrUnboxAny:
                        UseHelper("__sjs_unboxAny");
                        break;
                    case IrIsInst:
                        UseHelper("__sjs_isInst");
                        break;
                    case IrCastClass:
                        UseHelper("__sjs_castClass");
                        break;
                    case IrNewException:
                        UseHelper("__sjs_newEx");
                        break;
                    case IrGetExceptionMessage:
                        UseHelper("__sjs_exMessage");
                        break;
                    case IrGetExceptionInner:
                        UseHelper("__sjs_exInner");
                        break;
                    case IrBinary b:
                        if (BinaryHelperName(b) is { } bh) UseHelper(bh);
                        break;
                    case IrConv c:
                        if (ConvHelperName(c) is { } ch) UseHelper(ch);
                        break;
                    case IrCall { Target: IrBoundCallTarget { Binding: var binding } }:
                        if (binding.Kind is BindingKind.Inline or BindingKind.Alias)
                            break;
                        if (binding.SelfHosted is not null)
                        {
                            if (fromModulePath != BindingTable.SelfHostedModulePath)
                                moduleImports.Add(JsNaming.RelativeSpecifier(fromModulePath, BindingTable.SelfHostedModulePath), binding.RuntimeExport);
                            usedSelfHosted.TryAdd(binding.RuntimeExport, binding);
                        }
                        else
                        {
                            runtimeImports.Add(binding.RuntimeExport);
                            usedBindings.TryAdd(binding.RuntimeExport, binding);
                            if (binding.HelperDependencies is { Length: > 0 } deps)
                                foreach (var expanded in RuntimeHelpers.ExpandWithDependencies(deps))
                                    usedHelpers.Add(expanded);
                        }
                        break;
                    case IrCall { Target: IrImportCallTarget imp }:
                        if (imp.ModuleSpecifier == BindingTable.RuntimeModulePath)
                        {
                            runtimeImports.Add(imp.ExportName);
                            if (RuntimeHelpers.IsHelper(imp.ExportName))
                                UseHelper(imp.ExportName);
                            else if (bindings.TryGetByExport(imp.ExportName, out var prim))
                            {
                                usedBindings.TryAdd(prim.RuntimeExport, prim);
                                if (prim.HelperDependencies is { Length: > 0 } primDeps)
                                    foreach (var expanded in RuntimeHelpers.ExpandWithDependencies(primDeps))
                                        usedHelpers.Add(expanded);
                            }
                        }
                        else
                        {
                            moduleImports.Add(imp.ModuleSpecifier, imp.ExportName);
                        }
                        break;
                    case IrCall { Target: IrModuleCallTarget { IsCrossModule: true, FromModulePath: { } target, JsName: var name } }:
                        moduleImports.AddPeer(target, name);
                        break;
                    case IrCall { Target: IrInternalStaticCallTarget { TypeJsName: var tj, NeedsTypesImport: true } }:
                        typeImports.Add(tj);
                        break;
                    case IrCall { Target: IrInstanceCallTarget inst }:
                        if (inst.NeedsTypesImport && (!inst.IsVirtual || inst.ConstrainedNeedsBox)) typeImports.Add(inst.DeclaringTypeJsName);
                        if (inst.ConstrainedNeedsBox) UseHelper("__sjs_box");
                        else if (inst.IsVirtual && !inst.ReceiverIsValueType) UseHelper("__sjs_nullCheck");
                        break;
                    case IrRuntimeCall rc:
                        UseHelper(rc.HelperName);
                        if (rc.CloneReturn) UseHelper("__sjs_clone");
                        break;
                    case IrLoadFunction lf:
                        if (lf.IsCrossModule && lf.FromModulePath is { } lfTarget && lf.MethodJsName is { } lfName)
                        {
                            moduleImports.AddPeer(lfTarget, lfName);
                        }
                        if (lf.NeedsTypesImport && lf.InternalTypeJsName is { } lfType) typeImports.Add(lfType);
                        if (lf.IsVirtual) UseHelper("__sjs_nullCheck");
                        break;
                    case IrNewDelegate:
                        UseHelper("__sjs_delCreate");
                        break;
                    case IrInvokeDelegate id:
                        UseHelper("__sjs_nullCheck");
                        if (id.CloneReturn) UseHelper("__sjs_clone");
                        break;
                    case IrNewArray na:
                        UseHelper("__sjs_newArr");
                        if (na.StructTypeJs is { } nast) typeImports.Add(nast);
                        break;
                    case IrArrayLength:
                        UseHelper("__sjs_arrLen");
                        break;
                    case IrLoadElem:
                        UseHelper("__sjs_arrGet");
                        break;
                    case IrStoreElem:
                        UseHelper("__sjs_arrSet");
                        break;
                    case IrArrayElemRef:
                        UseHelper("__sjs_arrElemRef");
                        break;
                }
            }
        }
    }

    private static string? BinaryHelperName(IrBinary b) => (b.Type, b.Op) switch
    {
        (StackType.Int32, IrBinaryOp.Div) => "__sjs_i32Div",
        (StackType.Int32, IrBinaryOp.Rem) => "__sjs_i32Rem",
        (StackType.Int32, IrBinaryOp.DivUn) => "__sjs_u32Div",
        (StackType.Int32, IrBinaryOp.RemUn) => "__sjs_u32Rem",
        (StackType.Int32, IrBinaryOp.AddOvf) => "__sjs_i32AddOvf",
        (StackType.Int32, IrBinaryOp.AddOvfUn) => "__sjs_u32AddOvf",
        (StackType.Int32, IrBinaryOp.SubOvf) => "__sjs_i32SubOvf",
        (StackType.Int32, IrBinaryOp.SubOvfUn) => "__sjs_u32SubOvf",
        (StackType.Int32, IrBinaryOp.MulOvf) => "__sjs_i32MulOvf",
        (StackType.Int32, IrBinaryOp.MulOvfUn) => "__sjs_u32MulOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Div) => "__sjs_i64Div",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Rem) => "__sjs_i64Rem",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.DivUn) => "__sjs_u64Div",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.RemUn) => "__sjs_u64Rem",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.AddOvf) => "__sjs_i64AddOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.AddOvfUn) => "__sjs_u64AddOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.SubOvf) => "__sjs_i64SubOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.SubOvfUn) => "__sjs_u64SubOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.MulOvf) => "__sjs_i64MulOvf",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.MulOvfUn) => "__sjs_u64MulOvf",
        _ => null,
    };

    private static string? ConvHelperName(IrConv c) => c.Kind switch
    {
        IrConvKind.I8 or IrConvKind.I when c.SourceType == StackType.Float64 => "__sjs_floatToI64",
        IrConvKind.U8 or IrConvKind.U when c.SourceType == StackType.Float64 => "__sjs_floatToU64",
        IrConvKind.I1 or IrConvKind.U1 or IrConvKind.I2 or IrConvKind.U2 or IrConvKind.I4 or IrConvKind.U4 when c.SourceType == StackType.Float64 => "__sjs_floatToI32",
        IrConvKind.OvfI1 or IrConvKind.OvfU1 or IrConvKind.OvfI2 or IrConvKind.OvfU2 or IrConvKind.OvfI4 or IrConvKind.OvfU4 or
        IrConvKind.OvfI8 or IrConvKind.OvfU8 or IrConvKind.OvfI or IrConvKind.OvfU or
        IrConvKind.OvfI1Un or IrConvKind.OvfU1Un or IrConvKind.OvfI2Un or IrConvKind.OvfU2Un or IrConvKind.OvfI4Un or IrConvKind.OvfU4Un or
        IrConvKind.OvfI8Un or IrConvKind.OvfU8Un or IrConvKind.OvfIUn or IrConvKind.OvfUUn => "__sjs_convOvf",
        _ => null,
    };

    private static string FieldAlias(string path, string symbol) => "$field" + JsNaming.HashName(path) + "_" + symbol;

    // Keep module paths and export names separate from URL-encoded specifiers and local aliases.
    private sealed class ModuleImports(string fromModulePath)
    {
        private readonly SortedDictionary<string, SortedSet<string>> _imports = new(StringComparer.Ordinal);
        private readonly Dictionary<string, SortedSet<string>> _peerExports = new(StringComparer.Ordinal);

        public bool HasImports => _imports.Count > 0;
        public IEnumerable<string> PeerTargets => _peerExports.Keys;

        public void Add(string specifier, string binding)
        {
            if (!_imports.TryGetValue(specifier, out var symbols))
                _imports[specifier] = symbols = new SortedSet<string>(StringComparer.Ordinal);
            symbols.Add(binding);
        }

        public void AddField(string target, string symbol) => AddPeer(target, symbol, FieldAlias(target, symbol));

        public void AddPeer(string target, string symbol, string? alias = null)
        {
            if (!_peerExports.TryGetValue(target, out var exports))
                _peerExports[target] = exports = new SortedSet<string>(StringComparer.Ordinal);
            exports.Add(symbol);
            Add(JsNaming.RelativeSpecifier(fromModulePath, target), alias is null ? symbol : $"{symbol} as {alias}");
        }

        public void CollectRequiredExports(Dictionary<string, SortedSet<string>> required)
        {
            foreach (var (path, symbols) in _peerExports)
            {
                if (!required.TryGetValue(path, out var exports))
                    required[path] = exports = new SortedSet<string>(StringComparer.Ordinal);
                exports.UnionWith(symbols);
            }
        }

        public void Render(StringBuilder sb)
        {
            foreach (var (specifier, symbols) in _imports)
                sb.Append("import { ").Append(string.Join(", ", symbols)).Append(" } from ").Append(JsQuote(specifier)).Append(";\n");
        }
    }

    private static string RenderModuleJs(ModuleEmitPlan plan, SortedSet<string>? neededByTypes)
    {
        var sb = new StringBuilder();
        var hasImports = false;
        var exportedSymbols = new HashSet<string>(StringComparer.Ordinal);

        if (plan.RuntimeImports.Count > 0)
        {
            var spec = JsNaming.RelativeSpecifier(plan.ModulePath, BindingTable.RuntimeModulePath);
            sb.Append("import { ").Append(string.Join(", ", plan.RuntimeImports)).Append(" } from \"").Append(spec).Append("\";\n");
            hasImports = true;
        }
        if (plan.TypeImports.Count > 0)
        {
            var spec = JsNaming.RelativeSpecifier(plan.ModulePath, TypePlan.InternalTypesModulePath);
            sb.Append("import { ").Append(string.Join(", ", plan.TypeImports)).Append(" } from \"").Append(spec).Append("\";\n");
            hasImports = true;
        }
        plan.Imports.Render(sb);
        hasImports |= plan.Imports.HasImports;
        if (hasImports && (plan.Fields.Count > 0 || plan.Cctor is not null || plan.Methods.Count > 0 || plan.HasTopLevelAwait)) sb.Append('\n');

        foreach (var field in plan.Fields)
        {
            var kw = field.IsLiteral ? "const" : "let";
            var init = field.StructTypeJs is { } stj ? $"new {stj}()" : field.Marshal.DefaultJsLiteral;
            if (field.IsPublic)
            {
                sb.Append("export ");
                exportedSymbols.Add(field.JsName);
            }
            sb.Append(kw).Append(' ').Append(field.JsName).Append(" = ").Append(init).Append(";\n");
            var setter = JsNaming.SetterName(field.RawName);
            var publicSetter = field.IsPublic && !field.IsReadOnly && !field.IsLiteral;
            var internalSetter = !publicSetter && neededByTypes is not null && neededByTypes.Contains(setter);
            if (publicSetter || internalSetter)
            {
                if (publicSetter)
                {
                    sb.Append("export ");
                    exportedSymbols.Add(setter);
                }
                sb.Append("function ").Append(setter).Append("($v) {\n");
                sb.Append("  ").Append(field.JsName).Append(" = ").Append(field.IsStruct ? "__sjs_clone($v)" : MarshallingTable.CoerceForField("$v", field.Marshal)).Append(";\n");
                sb.Append("}\n");
            }
        }

        if (plan.Cctor is { } cctor)
        {
            if (plan.Fields.Count > 0) sb.Append('\n');
            if (plan.HasTopLevelAwait)
            {
                sb.Append("await (async () => {\n");
                RenderIrBody(sb, cctor, isExport: false, "  ");
                sb.Append("})();\n");
            }
            else
            {
                sb.Append("(() => {\n");
                RenderIrBody(sb, cctor, isExport: false, "  ");
                sb.Append("})();\n");
            }
        }
        else if (plan.HasTopLevelAwait)
        {
            if (plan.Fields.Count > 0) sb.Append('\n');
            sb.Append("await Promise.resolve();\n");
        }

        if ((plan.Fields.Count > 0 || plan.Cctor is not null || plan.HasTopLevelAwait) && plan.Methods.Count > 0) sb.Append('\n');

        for (var i = 0; i < plan.Methods.Count; i++)
        {
            if (i > 0) sb.Append('\n');
            var (ir, isExport) = plan.Methods[i];
            if (isExport)
            {
                sb.Append("export ");
                exportedSymbols.Add(ir.JsName);
            }
            sb.Append("function ").Append(ir.JsName).Append('(')
              .Append(string.Join(", ", ir.Parameters.Select(static p => p.Name)))
              .Append(") {\n");
            RenderIrBody(sb, ir, isExport, "  ");
            sb.Append("}\n");
        }

        if (neededByTypes is not null)
        {
            var extras = neededByTypes.Where(s => !exportedSymbols.Contains(s)).ToList();
            if (extras.Count > 0)
                sb.Append("\nexport { ").Append(string.Join(", ", extras)).Append(" };\n");
        }
        return sb.ToString();
    }

    private static void RenderIrBody(StringBuilder sb, IrMethod ir, bool isExport, string indent)
    {
        if (isExport)
        {
            foreach (var p in ir.Parameters)
            {
                if (p.Marshal.Kind is ValueKind.Char or ValueKind.Int32 or ValueKind.UInt32 or ValueKind.Int64 or ValueKind.UInt64 or ValueKind.NativeInt or ValueKind.NativeUInt or ValueKind.Float32)
                    sb.Append(indent).Append(p.Name).Append(" = ").Append(MarshallingTable.WrapInbound(p.Name, p.Marshal)).Append(";\n");
            }
        }

        foreach (var local in ir.Locals)
        {
            var init = local.StructInitJsType is { } stj ? $"new {stj}()" : local.Marshal.DefaultJsLiteral;
            sb.Append(indent).Append("let l").Append(local.Index).Append(" = ").Append(init).Append(";\n");
        }
        for (var s = 0; s < ir.MaxStackSlots; s++)
            sb.Append(indent).Append("let s").Append(s).Append(";\n");

        if (ir.IsSingleBlock)
        {
            var block = ir.Blocks[0];
            foreach (var op in block.Ops) RenderOp(sb, op, indent);
            var lastOpTerminates = block.Ops.Length > 0 && block.Ops[^1] is IrThrow or IrRethrow or IrEndFinally or IrEndFilter;
            if (!lastOpTerminates)
                RenderTerminator(sb, block.Terminator, ir.ReturnMarshal, isExport, indent, inDispatcher: false, blockOffsetById: null);
        }
        else if (ir.ExceptionRegions.IsDefaultOrEmpty)
        {
            sb.Append(indent).Append("let $pc = 0;\n");
            sb.Append(indent).Append("while (true) {\n");
            sb.Append(indent).Append("  switch ($pc) {\n");
            foreach (var block in ir.Blocks)
            {
                sb.Append(indent).Append("    case ").Append(block.Id).Append(": {\n");
                foreach (var op in block.Ops) RenderOp(sb, op, indent + "      ");
                var lastOpTerminates = block.Ops.Length > 0 && block.Ops[^1] is IrThrow or IrRethrow or IrEndFinally or IrEndFilter;
                if (!lastOpTerminates)
                    RenderTerminator(sb, block.Terminator, ir.ReturnMarshal, isExport, indent + "      ", inDispatcher: true, blockOffsetById: null);
                sb.Append(indent).Append("    }\n");
            }
            sb.Append(indent).Append("  }\n");
            sb.Append(indent).Append("}\n");
        }
        else
        {
            RenderExceptionDispatcher(sb, ir, isExport, indent);
        }
    }

    private static void RenderExceptionDispatcher(StringBuilder sb, IrMethod ir, bool isExport, string indent)
    {
        var blockOffsetById = new Dictionary<int, int>(ir.Blocks.Length);
        foreach (var b in ir.Blocks) blockOffsetById[b.Id] = b.StartOffset;

        sb.Append(indent).Append("const $regions = [\n");
        foreach (var r in ir.ExceptionRegions)
        {
            var kind = r.Kind switch
            {
                ExceptionRegionKind.Catch => "catch",
                ExceptionRegionKind.Filter => "filter",
                ExceptionRegionKind.Finally => "finally",
                _ => "fault",
            };
            var ct = r.CatchTypeTag is null ? "null" : JsQuote(r.CatchTypeTag);
            sb.Append(indent).Append("  { idx: ").Append(r.Index)
              .Append(", kind: \"").Append(kind)
              .Append("\", tryStart: ").Append(r.TryOffset)
              .Append(", tryEnd: ").Append(r.TryOffset + r.TryLength)
              .Append(", hStart: ").Append(r.HandlerOffset)
              .Append(", hEnd: ").Append(r.HandlerOffset + r.HandlerLength)
              .Append(", hPc: ").Append(r.HandlerBlockId)
              .Append(", fStart: ").Append(r.FilterOffset)
              .Append(", fPc: ").Append(r.FilterBlockId)
              .Append(", catchType: ").Append(ct).Append(" },\n");
        }
        sb.Append(indent).Append("];\n");
        sb.Append(indent).Append("let $pc = 0;\n");
        sb.Append(indent).Append("let $ex = null;\n");
        sb.Append(indent).Append("let $curOff = 0;\n");
        sb.Append(indent).Append("const $pending = [];\n");
        sb.Append(indent).Append("const $handlerEx = [];\n");
        sb.Append(indent).Append("const $filterStack = [];\n");
        sb.Append(indent).Append("const $activeFinally = [];\n");
        sb.Append(indent).Append("const $enterCatch = (ex, match) => {\n");
        sb.Append(indent).Append("  const r = $regions[match];\n");
        sb.Append(indent).Append("  $handlerEx.push({ ex, hStart: r.hStart, hEnd: r.hEnd });\n");
        sb.Append(indent).Append("  $ex = ex;\n");
        sb.Append(indent).Append("  $pc = r.hPc;\n");
        sb.Append(indent).Append("};\n");
        sb.Append(indent).Append("const $queueFinally = (fins, terminalFrame) => {\n");
        sb.Append(indent).Append("  const baseLen = $pending.length;\n");
        sb.Append(indent).Append("  $pending.push(terminalFrame);\n");
        sb.Append(indent).Append("  for (let k = fins.length - 1; k >= 1; k--)\n");
        sb.Append(indent).Append("    $pending.push({ kind: \"finally\", r: fins[k], basePendingLen: baseLen });\n");
        sb.Append(indent).Append("  $activeFinally.push({ hStart: fins[0].hStart, hEnd: fins[0].hEnd, basePendingLen: baseLen });\n");
        sb.Append(indent).Append("  $pc = fins[0].hPc;\n");
        sb.Append(indent).Append("};\n");
        sb.Append(indent).Append("const $unwindAndEnter = (ex, match, off) => {\n");
        sb.Append(indent).Append("  while ($activeFinally.length > 0) {\n");
        sb.Append(indent).Append("    const af = $activeFinally[$activeFinally.length - 1];\n");
        sb.Append(indent).Append("    if (match >= 0 && $regions[match].hStart >= af.hStart && $regions[match].hStart < af.hEnd) break;\n");
        sb.Append(indent).Append("    $activeFinally.pop();\n");
        sb.Append(indent).Append("    $pending.length = af.basePendingLen;\n");
        sb.Append(indent).Append("  }\n");
        sb.Append(indent).Append("  while ($handlerEx.length > 0) {\n");
        sb.Append(indent).Append("    const h = $handlerEx[$handlerEx.length - 1];\n");
        sb.Append(indent).Append("    if (match >= 0 && $regions[match].hStart >= h.hStart && $regions[match].hStart < h.hEnd) break;\n");
        sb.Append(indent).Append("    $handlerEx.pop();\n");
        sb.Append(indent).Append("  }\n");
        sb.Append(indent).Append("  const fins = [];\n");
        sb.Append(indent).Append("  for (let i = 0; i < $regions.length; i++) {\n");
        sb.Append(indent).Append("    const r = $regions[i];\n");
        sb.Append(indent).Append("    if ((r.kind === \"finally\" || r.kind === \"fault\") && off >= r.tryStart && off < r.tryEnd && (match < 0 || r.idx < match))\n");
        sb.Append(indent).Append("      fins.push(r);\n");
        sb.Append(indent).Append("  }\n");
        sb.Append(indent).Append("  if (fins.length === 0) {\n");
        sb.Append(indent).Append("    if (match < 0) throw ex;\n");
        sb.Append(indent).Append("    $enterCatch(ex, match);\n");
        sb.Append(indent).Append("    return;\n");
        sb.Append(indent).Append("  }\n");
        sb.Append(indent).Append("  $queueFinally(fins, { kind: \"enter\", ex, match });\n");
        sb.Append(indent).Append("};\n");
        sb.Append(indent).Append("const $dispatch = (err, off, startIdx) => {\n");
        sb.Append(indent).Append("  const activeF = $filterStack.length > 0 ? $filterStack[$filterStack.length - 1] : null;\n");
        sb.Append(indent).Append("  const inFilter = activeF !== null && off >= activeF.fStart && off < activeF.fEnd;\n");
        sb.Append(indent).Append("  for (let i = startIdx; i < $regions.length; i++) {\n");
        sb.Append(indent).Append("    const r = $regions[i];\n");
        sb.Append(indent).Append("    if (inFilter && (r.tryStart < activeF.fStart || r.tryEnd > activeF.fEnd)) continue;\n");
        sb.Append(indent).Append("    if (off < r.tryStart || off >= r.tryEnd) continue;\n");
        sb.Append(indent).Append("    if (r.kind === \"catch\") {\n");
        sb.Append(indent).Append("      if (r.catchType === null || __sjs_isInst(err, r.catchType) !== null) {\n");
        sb.Append(indent).Append("        $unwindAndEnter(err, i, off);\n");
        sb.Append(indent).Append("        return;\n");
        sb.Append(indent).Append("      }\n");
        sb.Append(indent).Append("    } else if (r.kind === \"filter\") {\n");
        sb.Append(indent).Append("      $filterStack.push({ ex: err, off, rIdx: i, fStart: r.fStart, fEnd: r.hStart });\n");
        sb.Append(indent).Append("      $ex = err;\n");
        sb.Append(indent).Append("      $pc = r.fPc;\n");
        sb.Append(indent).Append("      return;\n");
        sb.Append(indent).Append("    }\n");
        sb.Append(indent).Append("  }\n");
        sb.Append(indent).Append("  if (inFilter) {\n");
        sb.Append(indent).Append("    while ($activeFinally.length > 0) {\n");
        sb.Append(indent).Append("      const af = $activeFinally[$activeFinally.length - 1];\n");
        sb.Append(indent).Append("      if (af.hStart < activeF.fStart || af.hEnd > activeF.fEnd) break;\n");
        sb.Append(indent).Append("      $activeFinally.pop();\n");
        sb.Append(indent).Append("      $pending.length = af.basePendingLen;\n");
        sb.Append(indent).Append("    }\n");
        sb.Append(indent).Append("    while ($handlerEx.length > 0) {\n");
        sb.Append(indent).Append("      const h = $handlerEx[$handlerEx.length - 1];\n");
        sb.Append(indent).Append("      if (h.hStart < activeF.fStart || h.hEnd > activeF.fEnd) break;\n");
        sb.Append(indent).Append("      $handlerEx.pop();\n");
        sb.Append(indent).Append("    }\n");
        sb.Append(indent).Append("    const fins = [];\n");
        sb.Append(indent).Append("    for (let i = 0; i < $regions.length; i++) {\n");
        sb.Append(indent).Append("      const r = $regions[i];\n");
        sb.Append(indent).Append("      if ((r.kind === \"finally\" || r.kind === \"fault\") && r.tryStart >= activeF.fStart && r.tryEnd <= activeF.fEnd && off >= r.tryStart && off < r.tryEnd)\n");
        sb.Append(indent).Append("        fins.push(r);\n");
        sb.Append(indent).Append("    }\n");
        sb.Append(indent).Append("    if (fins.length === 0) { $endFilter(0); return; }\n");
        sb.Append(indent).Append("    $queueFinally(fins, { kind: \"filterFail\" });\n");
        sb.Append(indent).Append("    return;\n");
        sb.Append(indent).Append("  }\n");
        sb.Append(indent).Append("  $unwindAndEnter(err, -1, off);\n");
        sb.Append(indent).Append("};\n");
        sb.Append(indent).Append("const $endFilter = (val) => {\n");
        sb.Append(indent).Append("  const ft = $filterStack.pop();\n");
        sb.Append(indent).Append("  if ((val | 0) !== 0) $unwindAndEnter(ft.ex, ft.rIdx, ft.off);\n");
        sb.Append(indent).Append("  else $dispatch(ft.ex, ft.off, ft.rIdx + 1);\n");
        sb.Append(indent).Append("};\n");
        sb.Append(indent).Append("const $endFinally = () => {\n");
        sb.Append(indent).Append("  $activeFinally.pop();\n");
        sb.Append(indent).Append("  const frame = $pending.pop();\n");
        sb.Append(indent).Append("  if (frame.kind === \"finally\") {\n");
        sb.Append(indent).Append("    $activeFinally.push({ hStart: frame.r.hStart, hEnd: frame.r.hEnd, basePendingLen: frame.basePendingLen });\n");
        sb.Append(indent).Append("    $pc = frame.r.hPc;\n");
        sb.Append(indent).Append("  } else if (frame.kind === \"leave\") {\n");
        sb.Append(indent).Append("    $pc = frame.pc;\n");
        sb.Append(indent).Append("  } else if (frame.kind === \"filterFail\") {\n");
        sb.Append(indent).Append("    $endFilter(0);\n");
        sb.Append(indent).Append("  } else {\n");
        sb.Append(indent).Append("    if (frame.match < 0) throw frame.ex;\n");
        sb.Append(indent).Append("    $enterCatch(frame.ex, frame.match);\n");
        sb.Append(indent).Append("  }\n");
        sb.Append(indent).Append("};\n");
        sb.Append(indent).Append("const $leave = (targetPc, targetOff, leaveOff) => {\n");
        sb.Append(indent).Append("  while ($handlerEx.length > 0) {\n");
        sb.Append(indent).Append("    const h = $handlerEx[$handlerEx.length - 1];\n");
        sb.Append(indent).Append("    if (leaveOff >= h.hStart && leaveOff < h.hEnd && (targetOff < h.hStart || targetOff >= h.hEnd)) $handlerEx.pop();\n");
        sb.Append(indent).Append("    else break;\n");
        sb.Append(indent).Append("  }\n");
        sb.Append(indent).Append("  const fins = [];\n");
        sb.Append(indent).Append("  for (let i = 0; i < $regions.length; i++) {\n");
        sb.Append(indent).Append("    const r = $regions[i];\n");
        sb.Append(indent).Append("    if (r.kind === \"finally\" && leaveOff >= r.tryStart && leaveOff < r.tryEnd && (targetOff < r.tryStart || targetOff >= r.tryEnd))\n");
        sb.Append(indent).Append("      fins.push(r);\n");
        sb.Append(indent).Append("  }\n");
        sb.Append(indent).Append("  if (fins.length === 0) { $pc = targetPc; return; }\n");
        sb.Append(indent).Append("  $queueFinally(fins, { kind: \"leave\", pc: targetPc });\n");
        sb.Append(indent).Append("};\n");

        sb.Append(indent).Append("while (true) {\n");
        sb.Append(indent).Append("  try {\n");
        sb.Append(indent).Append("    switch ($pc) {\n");
        foreach (var block in ir.Blocks)
        {
            sb.Append(indent).Append("      case ").Append(block.Id).Append(": {\n");
            sb.Append(indent).Append("        $curOff = ").Append(block.StartOffset).Append(";\n");
            foreach (var op in block.Ops) RenderOp(sb, op, indent + "        ");
            var lastOp = block.Ops.Length > 0 ? block.Ops[^1] : null;
            if (lastOp is IrEndFinally or IrEndFilter)
                sb.Append(indent).Append("        break;\n");
            else if (lastOp is not (IrThrow or IrRethrow))
                RenderTerminator(sb, block.Terminator, ir.ReturnMarshal, isExport, indent + "        ", inDispatcher: true, blockOffsetById);
            sb.Append(indent).Append("      }\n");
        }
        sb.Append(indent).Append("    }\n");
        sb.Append(indent).Append("  } catch ($err) {\n");
        sb.Append(indent).Append("    $dispatch($err, $curOff, 0);\n");
        sb.Append(indent).Append("  }\n");
        sb.Append(indent).Append("}\n");
    }

    private static void RenderOp(StringBuilder sb, IrOp op, string indent)
    {
        static string MaybeClone(string expr, bool clone) => clone ? $"__sjs_clone({expr})" : expr;

        switch (op)
        {
            case IrLoadConst c:
                sb.Append(indent).Append('s').Append(c.Slot).Append(" = ").Append(c.JsLiteral).Append(";\n");
                break;
            case IrLoadArg a:
                sb.Append(indent).Append('s').Append(a.Slot).Append(" = ").Append(MaybeClone(a.ArgName, a.NeedsClone)).Append(";\n");
                break;
            case IrStoreArg a:
                sb.Append(indent).Append(a.ArgName).Append(" = ").Append(MaybeClone("s" + a.SourceSlot, a.NeedsClone)).Append(";\n");
                break;
            case IrLoadLocal l:
                sb.Append(indent).Append('s').Append(l.Slot).Append(" = ").Append(MaybeClone("l" + l.Index, l.NeedsClone)).Append(";\n");
                break;
            case IrStoreLocal l:
                sb.Append(indent).Append('l').Append(l.Index).Append(" = ").Append(MaybeClone("s" + l.SourceSlot, l.NeedsClone)).Append(";\n");
                break;
            case IrMakeRef r:
                sb.Append(indent).Append('s').Append(r.Slot).Append(" = __sjs_ref(").Append(r.GetterExpr).Append(", ").Append(r.SetterExpr).Append(");\n");
                break;
            case IrMakeModuleFieldRef r:
                sb.Append(indent).Append('s').Append(r.Slot).Append(" = __sjs_ref(() => ").Append(FieldAlias(r.FromModulePath, r.JsName))
                  .Append(", ").Append(r.SetterName is { } setter ? FieldAlias(r.FromModulePath, setter) : "undefined").Append(");\n");
                break;
            case IrMakeFieldRef mf:
            {
                // Capture receiver into a block-scoped const so chained ldflda reusing the same slot never self-references.
                var recvObj = mf.ReceiverIsByRef ? $"s{mf.ObjectSlot}.get()" : (mf.ReceiverIsValueType ? $"s{mf.ObjectSlot}" : $"__sjs_nullCheck(s{mf.ObjectSlot})");
                var setterVal = mf.FieldIsStruct ? "__sjs_clone(v)" : MarshallingTable.CoerceForField("v", mf.Marshal);
                sb.Append(indent).Append("{ const $r = ").Append(recvObj).Append("; s").Append(mf.Slot)
                  .Append(" = __sjs_ref(() => $r.").Append(mf.FieldJsName)
                  .Append(", v => { $r.").Append(mf.FieldJsName).Append(" = ").Append(setterVal).Append("; }); }\n");
                break;
            }
            case IrLoadIndirect l:
                sb.Append(indent).Append('s').Append(l.Slot).Append(" = ").Append(MaybeClone($"s{l.RefSlot}.get()", l.NeedsClone)).Append(";\n");
                break;
            case IrStoreIndirect s:
                var sv = s.NeedsClone ? $"__sjs_clone(s{s.ValueSlot})" : MarshallingTable.CoerceForField("s" + s.ValueSlot, s.Marshal);
                sb.Append(indent).Append('s').Append(s.RefSlot).Append(".set(").Append(sv).Append(");\n");
                break;
            case IrCopy c:
                sb.Append(indent).Append('s').Append(c.Slot).Append(" = s").Append(c.SourceSlot).Append(";\n");
                break;
            case IrLoadStaticField f:
                var sfExpr = f.IsInternalTypeField ? $"{f.InternalTypeJsName}.{f.JsName}"
                    : f.FromModulePath is { } from ? FieldAlias(from, f.JsName) : f.JsName;
                sb.Append(indent).Append('s').Append(f.Slot).Append(" = ").Append(MaybeClone(sfExpr, f.NeedsClone)).Append(";\n");
                break;
            case IrStoreStaticField f:
                var fv = f.NeedsClone ? $"__sjs_clone(s{f.SourceSlot})" : MarshallingTable.CoerceForField("s" + f.SourceSlot, f.FieldMarshal);
                if (f.IsInternalTypeField)
                    sb.Append(indent).Append(f.InternalTypeJsName).Append('.').Append(f.JsName).Append(" = ").Append(fv).Append(";\n");
                else if (f.FromModulePath is { } target)
                    sb.Append(indent).Append(FieldAlias(target, JsNaming.SetterName(f.FieldName))).Append("(s").Append(f.SourceSlot).Append(");\n");
                else
                    sb.Append(indent).Append(f.JsName).Append(" = ").Append(fv).Append(";\n");
                break;
            case IrLoadField f:
                var lRecv = f.ReceiverIsByRef ? $"s{f.ObjectSlot}.get()" : (f.ReceiverIsValueType ? $"s{f.ObjectSlot}" : $"__sjs_nullCheck(s{f.ObjectSlot})");
                sb.Append(indent).Append('s').Append(f.Slot).Append(" = ").Append(MaybeClone($"{lRecv}.{f.FieldJsName}", f.NeedsClone)).Append(";\n");
                break;
            case IrStoreField f:
                var sRecv = f.ReceiverIsByRef ? $"s{f.ObjectSlot}.get()" : (f.ReceiverIsValueType ? $"s{f.ObjectSlot}" : $"__sjs_nullCheck(s{f.ObjectSlot})");
                var wVal = f.NeedsClone ? $"__sjs_clone(s{f.ValueSlot})" : MarshallingTable.CoerceForField("s" + f.ValueSlot, f.FieldMarshal);
                sb.Append(indent).Append(sRecv).Append('.').Append(f.FieldJsName).Append(" = ").Append(wVal).Append(";\n");
                break;
            case IrNewObj n:
                sb.Append(indent).Append('s').Append(n.Slot).Append(" = ").Append(n.TypeJsName).Append('.').Append(n.FactoryName)
                  .Append('(').Append(string.Join(", ", n.ArgSlots.Select(static s => "s" + s))).Append(");\n");
                break;
            case IrInitObj i:
                if (i.IsRefCell)
                    sb.Append(indent).Append('s').Append(i.TargetSlot).Append(".set(new ").Append(i.TypeJsName).Append("());\n");
                else
                    sb.Append(indent).Append('s').Append(i.TargetSlot).Append(" = new ").Append(i.TypeJsName).Append("();\n");
                break;
            case IrBox b:
                sb.Append(indent).Append('s').Append(b.Slot).Append(" = __sjs_box(").Append(JsQuote(b.TypeTag)).Append(", s").Append(b.SourceSlot).Append(", ").Append(b.IsValueType ? "true" : "false").Append(");\n");
                break;
            case IrUnboxAny u:
                sb.Append(indent).Append('s').Append(u.Slot).Append(" = __sjs_unboxAny(s").Append(u.SourceSlot).Append(", ").Append(JsQuote(u.TypeTag)).Append(", ").Append(u.IsValueType ? "true" : "false").Append(");\n");
                break;
            case IrIsInst ii:
                sb.Append(indent).Append('s').Append(ii.Slot).Append(" = __sjs_isInst(s").Append(ii.SourceSlot).Append(", ").Append(JsQuote(ii.TypeTag)).Append(");\n");
                break;
            case IrCastClass cc:
                sb.Append(indent).Append('s').Append(cc.Slot).Append(" = __sjs_castClass(s").Append(cc.SourceSlot).Append(", ").Append(JsQuote(cc.TypeTag)).Append(");\n");
                break;
            case IrBinary b:
                sb.Append(indent).Append('s').Append(b.Slot).Append(" = ").Append(RenderBinary(b)).Append(";\n");
                break;
            case IrUnary u:
                sb.Append(indent).Append('s').Append(u.Slot).Append(" = ").Append(RenderUnary(u)).Append(";\n");
                break;
            case IrConv cv:
                sb.Append(indent).Append('s').Append(cv.Slot).Append(" = ").Append(RenderConv(cv)).Append(";\n");
                break;
            case IrThrow t:
                sb.Append(indent).Append("throw s").Append(t.ExceptionSlot).Append(";\n");
                break;
            case IrLoadException le:
                sb.Append(indent).Append('s').Append(le.Slot).Append(" = $ex;\n");
                break;
            case IrNewException ne:
            {
                var msgExpr = ne.MessageSlot is { } ms ? "s" + ms : "null";
                var innerExpr = ne.InnerSlot is { } ins ? "s" + ins : "null";
                sb.Append(indent).Append('s').Append(ne.Slot).Append(" = __sjs_newEx(").Append(JsQuote(ne.TypeName)).Append(", ").Append(msgExpr).Append(", ").Append(innerExpr).Append(");\n");
                break;
            }
            case IrGetExceptionMessage gm:
                sb.Append(indent).Append('s').Append(gm.Slot).Append(" = __sjs_exMessage(s").Append(gm.ExceptionSlot).Append(");\n");
                break;
            case IrGetExceptionInner gi:
                sb.Append(indent).Append('s').Append(gi.Slot).Append(" = __sjs_exInner(s").Append(gi.ExceptionSlot).Append(");\n");
                break;
            case IrRethrow:
                sb.Append(indent).Append("throw $handlerEx[$handlerEx.length - 1].ex;\n");
                break;
            case IrEndFinally:
                sb.Append(indent).Append("$endFinally();\n");
                break;
            case IrEndFilter ef:
                sb.Append(indent).Append("$endFilter(s").Append(ef.ValueSlot).Append(");\n");
                break;
            case IrCall c:
                RenderCall(sb, c, indent);
                break;
            case IrRuntimeCall rc:
            {
                var expr = $"{rc.HelperName}({string.Join(", ", rc.ArgSlots.Select(static s => "s" + s))})";
                if (rc.CloneReturn) expr = $"__sjs_clone({expr})";
                sb.Append(indent);
                if (rc.ResultSlot is { } rr) sb.Append('s').Append(rr).Append(" = ");
                sb.Append(expr).Append(";\n");
                break;
            }
            case IrLoadFunction lf:
            {
                if (lf.IsVirtual && lf.VirtualReceiverSlot is { } vr)
                    sb.Append(indent).Append("__sjs_nullCheck(s").Append(vr).Append(");\n");
                sb.Append(indent).Append('s').Append(lf.Slot).Append(" = { fn: ").Append(lf.FunctionExpr).Append(", key: ").Append(JsQuote(lf.MethodKey)).Append(" };\n");
                break;
            }
            case IrNewDelegate nd:
                sb.Append(indent).Append('s').Append(nd.Slot).Append(" = __sjs_delCreate(s").Append(nd.TargetSlot).Append(", s").Append(nd.FnSlot).Append(".fn, s").Append(nd.FnSlot).Append(".key, ").Append(JsQuote(nd.TypeTag)).Append(");\n");
                break;
            case IrInvokeDelegate id:
            {
                var expr = $"__sjs_nullCheck(s{id.DelegateSlot})({string.Join(", ", id.ArgSlots.Select(static s => "s" + s))})";
                if (id.CloneReturn) expr = $"__sjs_clone({expr})";
                sb.Append(indent);
                if (id.ResultSlot is { } irs) sb.Append('s').Append(irs).Append(" = ");
                sb.Append(expr).Append(";\n");
                break;
            }
            case IrNewArray na:
            {
                var ctor = na.TypedArrayCtor ?? "null";
                var factory = na.StructTypeJs is { } sj ? $"() => new {sj}()" : "null";
                sb.Append(indent).Append('s').Append(na.Slot).Append(" = __sjs_newArr(").Append(ctor).Append(", s").Append(na.LengthSlot).Append(", ").Append(JsQuote(na.ElemTypeTag)).Append(", ").Append(factory).Append(");\n");
                break;
            }
            case IrArrayLength al:
                sb.Append(indent).Append('s').Append(al.Slot).Append(" = __sjs_arrLen(s").Append(al.ArraySlot).Append(");\n");
                break;
            case IrLoadElem le:
            {
                var raw = $"__sjs_arrGet(s{le.ArraySlot}, s{le.IndexSlot}, {(le.CloneStruct ? "true" : "false")})";
                var wrapped = le.CoerceKind switch
                {
                    "i1" => $"(({raw}) << 24) >> 24",
                    "u1" => $"({raw}) & 255",
                    "i2" => $"(({raw}) << 16) >> 16",
                    "u2" => $"({raw}) & 65535",
                    "i4" => $"({raw}) | 0",
                    "i64" => $"BigInt.asIntN(64, {raw})",
                    "f32" => $"Math.fround({raw})",
                    _ => raw,
                };
                sb.Append(indent).Append('s').Append(le.Slot).Append(" = ").Append(wrapped).Append(";\n");
                break;
            }
            case IrStoreElem se:
            {
                var valExpr = se.CloneStruct ? $"s{se.ValueSlot}" : MarshallingTable.CoerceForField("s" + se.ValueSlot, se.Marshal);
                sb.Append(indent).Append("__sjs_arrSet(s").Append(se.ArraySlot).Append(", s").Append(se.IndexSlot).Append(", ").Append(valExpr).Append(", ").Append(se.CloneStruct ? "true" : "false").Append(");\n");
                break;
            }
            case IrArrayElemRef ae:
                sb.Append(indent).Append('s').Append(ae.Slot).Append(" = __sjs_arrElemRef(s").Append(ae.ArraySlot).Append(", s").Append(ae.IndexSlot).Append(", ").Append(ae.CloneStruct ? "true" : "false").Append(");\n");
                break;
        }
    }

    private static void RenderCall(StringBuilder sb, IrCall c, string indent)
    {
        string expr;
        switch (c.Target)
        {
            case IrBoundCallTarget b:
                expr = $"{b.Binding.RuntimeExport}({string.Join(", ", c.ArgSlots.Select(static s => "s" + s))})";
                break;
            case IrImportCallTarget imp:
                expr = $"{imp.ExportName}({string.Join(", ", c.ArgSlots.Select(static s => "s" + s))})";
                break;
            case IrInlineCallTarget inl:
                expr = InlineArgRegex.Replace(inl.Template, m =>
                {
                    var idx = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) - 1;
                    return idx >= 0 && idx < c.ArgSlots.Length ? "s" + c.ArgSlots[idx] : m.Value;
                });
                break;
            case IrModuleCallTarget m:
                expr = $"{m.JsName}({string.Join(", ", c.ArgSlots.Select(static s => "s" + s))})";
                break;
            case IrInternalStaticCallTarget isc:
                expr = $"{isc.TypeJsName}.{isc.MethodJsName}({string.Join(", ", c.ArgSlots.Select(static s => "s" + s))})";
                break;
            case IrInstanceCallTarget inst:
            {
                var recvExpr = inst.ReceiverIsByRef ? $"s{c.ArgSlots[0]}.get()" : $"s{c.ArgSlots[0]}";
                var rest = string.Join(", ", c.ArgSlots.Skip(1).Select(static s => "s" + s));
                if (inst.ConstrainedNeedsBox)
                    expr = $"__sjs_box({JsQuote(inst.ConstrainedTypeTag!)}, {recvExpr}, true).{inst.MethodJsName}({rest})";
                else if (inst.IsVirtual)
                    expr = $"{(inst.ReceiverIsValueType ? recvExpr : $"__sjs_nullCheck({recvExpr})")}.{inst.MethodJsName}({rest})";
                else
                    expr = rest.Length == 0
                        ? $"{inst.DeclaringTypeJsName}.prototype.{inst.MethodJsName}.call({recvExpr})"
                        : $"{inst.DeclaringTypeJsName}.prototype.{inst.MethodJsName}.call({recvExpr}, {rest})";
                break;
            }
            default:
                expr = "/* unknown */";
                break;
        }

        if (c.CloneReturn) expr = $"__sjs_clone({expr})";
        sb.Append(indent);
        if (c.ResultSlot is { } r) sb.Append('s').Append(r).Append(" = ");
        sb.Append(expr).Append(";\n");
    }

    private static string RenderBinary(IrBinary b)
    {
        if (BinaryHelperName(b) is { } helper)
            return $"{helper}(s{b.LeftSlot}, s{b.RightSlot})";

        var l = "s" + b.LeftSlot;
        var r = "s" + b.RightSlot;
        if (b.Op is IrBinaryOp.Ceq or IrBinaryOp.Cgt or IrBinaryOp.CgtUn or IrBinaryOp.Clt or IrBinaryOp.CltUn)
            return $"({RenderComparison(l, r, b.Type, b.Op)}) ? 1 : 0";

        return b.Type switch
        {
            StackType.Int32 => b.Op switch
            {
                IrBinaryOp.Add => $"({l} + {r}) | 0",
                IrBinaryOp.Sub => $"({l} - {r}) | 0",
                IrBinaryOp.Mul => $"Math.imul({l}, {r})",
                IrBinaryOp.And => $"({l} & {r}) | 0",
                IrBinaryOp.Or => $"({l} | {r}) | 0",
                IrBinaryOp.Xor => $"({l} ^ {r}) | 0",
                IrBinaryOp.Shl => $"({l} << ({r} & 31)) | 0",
                IrBinaryOp.Shr => $"({l} >> ({r} & 31)) | 0",
                IrBinaryOp.ShrUn => $"({l} >>> ({r} & 31)) | 0",
                _ => $"({l} + {r}) | 0",
            },
            StackType.Int64 or StackType.NativeInt => b.Op switch
            {
                IrBinaryOp.Add => $"BigInt.asIntN(64, {l} + {r})",
                IrBinaryOp.Sub => $"BigInt.asIntN(64, {l} - {r})",
                IrBinaryOp.Mul => $"BigInt.asIntN(64, {l} * {r})",
                IrBinaryOp.And => $"BigInt.asIntN(64, {l} & {r})",
                IrBinaryOp.Or => $"BigInt.asIntN(64, {l} | {r})",
                IrBinaryOp.Xor => $"BigInt.asIntN(64, {l} ^ {r})",
                IrBinaryOp.Shl => $"BigInt.asIntN(64, {l} << (BigInt({r}) & 63n))",
                IrBinaryOp.Shr => $"BigInt.asIntN(64, {l} >> (BigInt({r}) & 63n))",
                IrBinaryOp.ShrUn => $"BigInt.asIntN(64, BigInt.asUintN(64, {l}) >> (BigInt({r}) & 63n))",
                _ => $"BigInt.asIntN(64, {l} + {r})",
            },
            StackType.Float64 => b.Op switch
            {
                IrBinaryOp.Add => b.IsFloat32 ? $"Math.fround({l} + {r})" : $"{l} + {r}",
                IrBinaryOp.Sub => b.IsFloat32 ? $"Math.fround({l} - {r})" : $"{l} - {r}",
                IrBinaryOp.Mul => b.IsFloat32 ? $"Math.fround({l} * {r})" : $"{l} * {r}",
                IrBinaryOp.Div => b.IsFloat32 ? $"Math.fround({l} / {r})" : $"{l} / {r}",
                IrBinaryOp.Rem => b.IsFloat32 ? $"Math.fround({l} % {r})" : $"{l} % {r}",
                _ => $"{l} + {r}",
            },
            _ => $"{l} + {r}",
        };
    }

    private static string RenderComparison(string l, string r, StackType type, IrBinaryOp op) => (type, op) switch
    {
        (StackType.Int32, IrBinaryOp.Ceq) => $"({l} | 0) === ({r} | 0)",
        (StackType.Int32, IrBinaryOp.Cgt) => $"({l} | 0) > ({r} | 0)",
        (StackType.Int32, IrBinaryOp.Clt) => $"({l} | 0) < ({r} | 0)",
        (StackType.Int32, IrBinaryOp.CgtUn) => $"({l} >>> 0) > ({r} >>> 0)",
        (StackType.Int32, IrBinaryOp.CltUn) => $"({l} >>> 0) < ({r} >>> 0)",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Ceq) => $"BigInt.asIntN(64, {l}) === BigInt.asIntN(64, {r})",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Cgt) => $"BigInt.asIntN(64, {l}) > BigInt.asIntN(64, {r})",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Clt) => $"BigInt.asIntN(64, {l}) < BigInt.asIntN(64, {r})",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.CgtUn) => $"BigInt.asUintN(64, {l}) > BigInt.asUintN(64, {r})",
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.CltUn) => $"BigInt.asUintN(64, {l}) < BigInt.asUintN(64, {r})",
        (StackType.Float64, IrBinaryOp.Ceq) => $"{l} === {r}",
        (StackType.Float64, IrBinaryOp.Cgt) => $"{l} > {r}",
        (StackType.Float64, IrBinaryOp.Clt) => $"{l} < {r}",
        (StackType.Float64, IrBinaryOp.CgtUn) => $"!({l} <= {r})",
        (StackType.Float64, IrBinaryOp.CltUn) => $"!({l} >= {r})",
        (_, IrBinaryOp.Ceq) => $"{l} === {r}",
        (_, IrBinaryOp.CgtUn) => $"{l} !== null && {r} === null",
        _ => $"{l} === {r}",
    };

    private static string RenderUnary(IrUnary u)
    {
        var s = "s" + u.SourceSlot;
        return (u.Type, u.Op) switch
        {
            (StackType.Int32, IrUnaryOp.Neg) => $"(-{s}) | 0",
            (StackType.Int32, IrUnaryOp.Not) => $"(~{s}) | 0",
            (StackType.Int64 or StackType.NativeInt, IrUnaryOp.Neg) => $"BigInt.asIntN(64, -{s})",
            (StackType.Int64 or StackType.NativeInt, IrUnaryOp.Not) => $"BigInt.asIntN(64, ~{s})",
            (StackType.Float64, IrUnaryOp.Neg) => u.IsFloat32 ? $"Math.fround(-{s})" : $"-{s}",
            _ => $"-{s}",
        };
    }

    private static string RenderConv(IrConv cv)
    {
        var s = "s" + cv.SourceSlot;
        var fromBig = cv.SourceType is StackType.Int64 or StackType.NativeInt;
        var fromFloat = cv.SourceType == StackType.Float64;
        var numExpr = fromBig ? $"Number(BigInt.asIntN(32, {s}))" : (fromFloat ? $"__sjs_floatToI32({s})" : $"({s} | 0)");
        return cv.Kind switch
        {
            IrConvKind.I1 => $"(({numExpr}) << 24) >> 24",
            IrConvKind.U1 => $"({numExpr}) & 255",
            IrConvKind.I2 => $"(({numExpr}) << 16) >> 16",
            IrConvKind.U2 => $"({numExpr}) & 65535",
            IrConvKind.I4 => $"{numExpr} | 0",
            IrConvKind.U4 => $"{numExpr} | 0",
            IrConvKind.I8 or IrConvKind.I => fromBig ? $"BigInt.asIntN(64, {s})" : (fromFloat ? $"__sjs_floatToI64({s})" : $"BigInt({s} | 0)"),
            IrConvKind.U8 or IrConvKind.U => fromBig ? $"BigInt.asIntN(64, BigInt.asUintN(64, {s}))" : (fromFloat ? $"__sjs_floatToU64({s})" : $"BigInt({s} >>> 0)"),
            IrConvKind.R4 => fromBig ? $"Math.fround(Number(BigInt.asIntN(64, {s})))" : $"Math.fround({s})",
            IrConvKind.R8 => fromBig ? $"Number(BigInt.asIntN(64, {s}))" : $"Number({s})",
            IrConvKind.RUn => fromBig ? $"Number(BigInt.asUintN(64, {s}))" : $"Number({s} >>> 0)",
            IrConvKind.OvfI1 => $"__sjs_convOvf({s}, -128, 127, false)",
            IrConvKind.OvfU1 => $"__sjs_convOvf({s}, 0, 255, false)",
            IrConvKind.OvfI2 => $"__sjs_convOvf({s}, -32768, 32767, false)",
            IrConvKind.OvfU2 => $"__sjs_convOvf({s}, 0, 65535, false)",
            IrConvKind.OvfI4 => $"__sjs_convOvf({s}, -2147483648, 2147483647, false)",
            IrConvKind.OvfU4 => $"__sjs_convOvf({s}, 0, 4294967295, false)",
            IrConvKind.OvfI8 or IrConvKind.OvfI => $"__sjs_convOvf({s}, -9223372036854775808n, 9223372036854775807n, true)",
            IrConvKind.OvfU8 or IrConvKind.OvfU => $"__sjs_convOvf({s}, 0n, 18446744073709551615n, true)",
            IrConvKind.OvfI1Un => $"__sjs_convOvf({(fromBig ? $"BigInt.asUintN(64, {s})" : $"({s} >>> 0)")}, -128, 127, false)",
            IrConvKind.OvfU1Un => $"__sjs_convOvf({(fromBig ? $"BigInt.asUintN(64, {s})" : $"({s} >>> 0)")}, 0, 255, false)",
            IrConvKind.OvfI2Un => $"__sjs_convOvf({(fromBig ? $"BigInt.asUintN(64, {s})" : $"({s} >>> 0)")}, -32768, 32767, false)",
            IrConvKind.OvfU2Un => $"__sjs_convOvf({(fromBig ? $"BigInt.asUintN(64, {s})" : $"({s} >>> 0)")}, 0, 65535, false)",
            IrConvKind.OvfI4Un => $"__sjs_convOvf({(fromBig ? $"BigInt.asUintN(64, {s})" : $"({s} >>> 0)")}, -2147483648, 2147483647, false)",
            IrConvKind.OvfU4Un => $"__sjs_convOvf({(fromBig ? $"BigInt.asUintN(64, {s})" : $"({s} >>> 0)")}, 0, 4294967295, false)",
            IrConvKind.OvfI8Un or IrConvKind.OvfIUn => $"__sjs_convOvf({(fromBig ? $"BigInt.asUintN(64, {s})" : $"BigInt({s} >>> 0)")}, -9223372036854775808n, 9223372036854775807n, true)",
            IrConvKind.OvfU8Un or IrConvKind.OvfUUn => $"__sjs_convOvf({(fromBig ? $"BigInt.asUintN(64, {s})" : $"BigInt({s} >>> 0)")}, 0n, 18446744073709551615n, true)",
            _ => numExpr,
        };
    }

    private static void RenderTerminator(StringBuilder sb, IrTerminator terminator, MarshalSpec returnMarshal, bool isExport, string indent, bool inDispatcher, IReadOnlyDictionary<int, int>? blockOffsetById)
    {
        switch (terminator)
        {
            case IrReturn { ValueSlot: null }:
                sb.Append(indent).Append("return;\n");
                break;
            case IrReturn { ValueSlot: { } v }:
                var expr = isExport ? MarshallingTable.WrapOutbound("s" + v, returnMarshal) : "s" + v;
                sb.Append(indent).Append("return ").Append(expr).Append(";\n");
                break;
            case IrJump j when inDispatcher:
                sb.Append(indent).Append("$pc = ").Append(j.TargetBlockId).Append("; break;\n");
                break;
            case IrLeave l when inDispatcher:
                var targetOff = blockOffsetById is not null && blockOffsetById.TryGetValue(l.TargetBlockId, out var off) ? off : 0;
                sb.Append(indent).Append("$leave(").Append(l.TargetBlockId).Append(", ").Append(targetOff).Append(", ").Append(l.LeaveOffset).Append("); break;\n");
                break;
            case IrBranchIf b when inDispatcher:
                var cond = b.ConditionType == StackType.Object
                    ? (b.BranchWhenTrue ? $"(s{b.ConditionSlot} !== null && s{b.ConditionSlot} !== undefined)" : $"(s{b.ConditionSlot} === null || s{b.ConditionSlot} === undefined)")
                    : (b.BranchWhenTrue ? $"s{b.ConditionSlot}" : $"!s{b.ConditionSlot}");
                sb.Append(indent).Append("$pc = ").Append(cond).Append(" ? ").Append(b.TrueBlockId).Append(" : ").Append(b.FalseBlockId).Append("; break;\n");
                break;
            case IrBranchCmp bc when inDispatcher:
                var cmp = RenderBranchCmp(bc);
                sb.Append(indent).Append("$pc = ").Append(cmp).Append(" ? ").Append(bc.TrueBlockId).Append(" : ").Append(bc.FalseBlockId).Append("; break;\n");
                break;
            case IrSwitch sw when inDispatcher:
                sb.Append(indent).Append("switch (s").Append(sw.ValueSlot).Append(" >>> 0) {\n");
                for (var i = 0; i < sw.TargetBlockIds.Length; i++)
                    sb.Append(indent).Append("  case ").Append(i.ToString(CultureInfo.InvariantCulture)).Append(": $pc = ").Append(sw.TargetBlockIds[i]).Append("; break;\n");
                sb.Append(indent).Append("  default: $pc = ").Append(sw.FallthroughBlockId).Append("; break;\n");
                sb.Append(indent).Append("}\n");
                sb.Append(indent).Append("break;\n");
                break;
        }
    }

    private static string RenderBranchCmp(IrBranchCmp bc)
    {
        var l = "s" + bc.LeftSlot;
        var r = "s" + bc.RightSlot;
        var (op, invert) = bc.Kind switch
        {
            IrCmpKind.Eq => (IrBinaryOp.Ceq, false),
            IrCmpKind.NeUn => (IrBinaryOp.Ceq, true),
            IrCmpKind.Ge => (IrBinaryOp.Clt, true),
            IrCmpKind.GeUn => (IrBinaryOp.CltUn, true),
            IrCmpKind.Gt => (IrBinaryOp.Cgt, false),
            IrCmpKind.GtUn => (IrBinaryOp.CgtUn, false),
            IrCmpKind.Le => (IrBinaryOp.Cgt, true),
            IrCmpKind.LeUn => (IrBinaryOp.CgtUn, true),
            IrCmpKind.Lt => (IrBinaryOp.Clt, false),
            _ => (IrBinaryOp.CltUn, false),
        };
        var expr = RenderComparison(l, r, bc.OperandType, op);
        return invert ? $"!({expr})" : expr;
    }

    private static string RenderDts(List<FieldPlan> fields, List<(IrMethod Ir, bool IsExport)> methods)
    {
        var sb = new StringBuilder();
        foreach (var field in fields)
        {
            if (!field.IsPublic) continue;
            var kw = field.IsLiteral ? "const" : "let";
            sb.Append("export ").Append(kw).Append(' ').Append(field.JsName).Append(": ").Append(field.Marshal.DtsType).Append(";\n");
        }
        foreach (var (ir, isExport) in methods)
        {
            if (!isExport) continue;
            sb.Append("export function ").Append(ir.JsName);
            if (ir.GenericParameterCount > 0)
            {
                sb.Append('<');
                for (var g = 0; g < ir.GenericParameterCount; g++)
                {
                    if (g > 0) sb.Append(", ");
                    sb.Append('T').Append(g);
                }
                sb.Append('>');
            }
            sb.Append('(');
            for (var i = 0; i < ir.Parameters.Length; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(ir.Parameters[i].Name).Append(": ").Append(ir.Parameters[i].Marshal.DtsType);
            }
            sb.Append("): ").Append(ir.ReturnMarshal.DtsType).Append(";\n");
        }
        return sb.ToString();
    }

    private static string EmitRuntime(IEnumerable<BindingEntry> bindings, IEnumerable<string> helpers)
    {
        var sb = new StringBuilder();
        var first = true;
        foreach (var binding in bindings.OrderBy(static b => b.RuntimeExport, StringComparer.Ordinal))
        {
            if (!first) sb.Append('\n');
            first = false;
            AppendBindingJsDoc(sb, binding);
            sb.Append(binding.RuntimeCode);
        }
        foreach (var helper in helpers.OrderBy(static h => h, StringComparer.Ordinal))
        {
            if (!first) sb.Append('\n');
            first = false;
            sb.Append(RuntimeHelpers.CodeOf(helper));
        }
        return sb.ToString();
    }

    private static readonly Regex InlineArgRegex = new(@"__arg(\d+)\b", RegexOptions.Compiled);

    private static string JsQuote(string text)
    {
        var sb = new StringBuilder(text.Length + 2).Append('"');
        foreach (var c in text)
        {
            switch (c)
            {
                case '\\': sb.Append("\\\\"); break;
                case '"': sb.Append("\\\""); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default: sb.Append(c); break;
            }
        }
        return sb.Append('"').ToString();
    }

    private sealed record FieldPlan(string RawName, string JsName, SharpJs.Compiler.Metadata.TypeInfo Type, MarshalSpec Marshal, bool IsPublic, bool IsReadOnly, bool IsLiteral, bool IsStruct, string? StructTypeJs);

    private sealed record InternalFieldPlan(string RawName, string JsName, SharpJs.Compiler.Metadata.TypeInfo Type, bool IsStruct, string InitExpr);

    private sealed record ModuleEmitPlan(
        string ModulePath,
        string FullName,
        List<FieldPlan> Fields,
        List<(IrMethod Ir, bool IsExport)> Methods,
        IrMethod? Cctor,
        SortedSet<string> RuntimeImports,
        ModuleImports Imports,
        SortedSet<string> TypeImports,
        HashSet<string> CctorFieldReads,
        bool HasTopLevelAwait);
}
