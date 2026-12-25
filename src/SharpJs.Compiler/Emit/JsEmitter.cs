using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using static SharpJs.Compiler.Ir.MethodStructurer;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Emit;

public sealed record EmittedFile(string RelativePath, string Content);

/// <summary>
/// Pipeline stage [7] (GOAL §4.2–§4.4, §5.2–§5.4, §6.1–§6.4, §7.4): emits deterministic ES2022 modules,
/// companion <c>.d.ts</c> declarations, shared internal ES2022 classes/structs (<c>types.mjs</c>),
/// and on-demand <c>runtime.mjs</c>.
/// </summary>
public static partial class JsEmitter
{
    private static readonly System.Diagnostics.DiagnosticListener MethodEvents = new("SharpJs.Compiler.ESTree");

    public static ImmutableArray<EmittedFile> Emit(
        AssemblySet set,
        ReachabilityResult reachability,
        TypeNameFormatter formatter,
        BindingTable bindings,
        List<Diagnostic> diagnostics,
        IReadOnlySet<string>? topLevelAwaitModules = null)
        => EmitCore(set, reachability, formatter, bindings, diagnostics, topLevelAwaitModules, out _,
            ModuleCatalog.Discover(set, formatter, diagnostics));

    internal static ImmutableArray<EmittedFile> EmitCore(
        AssemblySet set, ReachabilityResult reachability, TypeNameFormatter formatter,
        BindingTable bindings, List<Diagnostic> diagnostics, IReadOnlySet<string>? topLevelAwaitModules,
        out ImmutableArray<ModuleDependency> dependencies, ModuleCatalog catalog, bool sourceMap = false, List<MethodTranslation>? translations = null)
    {
        try
        {
            return EmitModules(set, reachability, formatter, bindings, diagnostics, topLevelAwaitModules, out dependencies, catalog, sourceMap, translations);
        }
        catch (StructuredMethodPipeline.TranslationFailure error)
        {
            dependencies = [];
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnsupportedIL, DiagnosticSeverity.Error, error.Message));
            return [];
        }
        catch (MissingIntrinsicException error)
        {
            dependencies = [];
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, error.Message));
            return [];
        }
    }

    private sealed class MissingIntrinsicException(RuntimeOp operation)
        : Exception($"运行时缺少操作 {operation} 的实现。");

    private static ImmutableArray<EmittedFile> EmitModules(
        AssemblySet set, ReachabilityResult reachability, TypeNameFormatter formatter,
        BindingTable bindings, List<Diagnostic> diagnostics, IReadOnlySet<string>? topLevelAwaitModules,
        out ImmutableArray<ModuleDependency> dependencies, ModuleCatalog catalog, bool sourceMap, List<MethodTranslation>? translations)
    {
        using var symbols = new SourceSymbols(diagnostics, includePositions: sourceMap);
        using var frontend = new StructuredMethodPipeline(set, bindings, sourceMap ? symbols : null)
        {
            DelegateConversions = reachability.DelegateConversions
        };
        var moduleByType = new Dictionary<(int Assembly, int Type), ModuleRecord>();
        foreach (var module in reachability.Modules)
            moduleByType[(set.IndexOf(module.Assembly), module.TypeToken)] = module;

        var runtimeCatalog = catalog.Runtime;
        if (runtimeCatalog is not null)
            moduleByType[(set.IndexOf(runtimeCatalog.Module.Assembly), runtimeCatalog.Module.TypeToken)] = runtimeCatalog.Module;

        var reachedPrivateMethods = reachability.Methods
            .Where(static m => m.Reason != "export" && !TypePlan.IsOpenGeneric(m.Inst.TypeArgs) && !TypePlan.IsOpenGeneric(m.Inst.MethodArgs))
            .ToLookup(static m => (m.Assembly, m.Handle));

        var documents = new List<ModuleDocument>();
        var usedBindings = new SortedDictionary<string, BindingEntry>(StringComparer.Ordinal);
        var usedSelfHosted = new SortedDictionary<string, BindingEntry>(StringComparer.Ordinal);
        var usedHelpers = new SortedSet<string>(StringComparer.Ordinal);
        var modulePlans = new List<ModuleEmitPlan>();
        var tlaPaths = new HashSet<string>(ModuleOutputPath.Comparer);
        if (topLevelAwaitModules is not null)
        {
            foreach (var path in topLevelAwaitModules)
                if (ModuleOutputPath.TryNormalize(path, out var normalized, out _, catalog.Outputs.Paths))
                    tlaPaths.Add(normalized);
        }

        foreach (var module in reachability.Modules.OrderBy(static m => JsNaming.NormalizePosix(m.OutputPath), StringComparer.Ordinal))
        {
            if (string.IsNullOrEmpty(module.OutputPath)) continue;
            var normalizedPath = JsNaming.NormalizePosix(module.OutputPath);
            var isTla = tlaPaths.Contains(normalizedPath);
            var plan = PlanModule(set, module, normalizedPath, isTla, moduleByType, reachedPrivateMethods, formatter, bindings, usedBindings, usedSelfHosted, usedHelpers, diagnostics, symbols, reachability.HasExceptionFilters, catalog, frontend);
            if (plan is null) continue;
            if (reachability.IteratorImplementations != null)
                plan.TypeImports.ExceptWith(reachability.IteratorImplementations);
            modulePlans.Add(plan);
        }

        var internalExportsByModule = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        foreach (var plan in modulePlans)
            plan.Imports.CollectRequiredExports(internalExportsByModule);

        var internalTypes = CollectInternalTypes(set, reachability, moduleByType, formatter, bindings);
        if (internalTypes.Count > 0 && EmitInternalTypes(set, internalTypes, reachability, moduleByType, reachedPrivateMethods,
            formatter, bindings, usedBindings, usedSelfHosted, usedHelpers, internalExportsByModule, diagnostics, symbols, reachability.HasExceptionFilters, catalog, frontend) is { } types)
            documents.Add(types);

        if (usedSelfHosted.Count > 0 && EmitSelfHostedBindings(set, moduleByType, formatter, bindings,
            usedBindings, usedSelfHosted, usedHelpers, internalExportsByModule, diagnostics, symbols, reachability.HasExceptionFilters, catalog, frontend) is { } bindingsModule)
            documents.Add(bindingsModule);

        foreach (var plan in modulePlans)
        {
            internalExportsByModule.TryGetValue(plan.ModulePath, out var requiredExports);
            documents.Add(BuildModule(plan, requiredExports));
        }
        RuntimeImports.RemoveRecoveredMachines(documents, catalog.Outputs.Types,
            modulePlans.SelectMany(static plan => plan.Imports.RecoveredMachines));
        if (internalExportsByModule.TryGetValue(catalog.Outputs.Runtime, out var requested))
            usedHelpers.UnionWith(requested);
        RuntimeImports.Prune(documents, catalog.Outputs.Runtime, usedHelpers, usedBindings.Values);
        if ((usedBindings.Count > 0 || usedHelpers.Count > 0) && EmitRuntime(set, moduleByType, formatter,
            bindings, usedBindings.Values, usedHelpers, catalog, diagnostics, symbols, frontend) is { } runtime)
            documents.Add(runtime);

        // Analyze the final ESTree modules before serializing any JavaScript or declarations.
        dependencies = ModuleGraph.Analyze(documents, diagnostics, catalog.Outputs);
        if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];

        var files = new List<EmittedFile>(documents.Count + modulePlans.Count);
        foreach (var document in documents)
        {
            var map = sourceMap ? new SourceMapWriter() : null;
            var js = document.Print(map);
            if (map?.Serialize(document.Path, js) is { } content)
            {
                var mapPath = document.Path + ".map";
                files.Add(new EmittedFile(mapPath, content));
                js += "//# sourceMappingURL=" + Uri.EscapeDataString(Path.GetFileName(mapPath)) + "\n";
            }
            files.Add(new EmittedFile(document.Path, js));
        }
        foreach (var plan in modulePlans)
            files.Add(new EmittedFile(DtsPathFor(plan.ModulePath), RenderDts(plan.Fields, plan.Methods, frontend.NativeIterators)));
        if (sourceMap)
        {
            var paths = files.Select(static f => f.RelativePath).ToHashSet(ModuleOutputPath.Comparer);
            var seen = new HashSet<string>(ModuleOutputPath.Comparer);
            foreach (var file in files)
            {
                var path = file.RelativePath;
                var conflict = !seen.Add(path);
                for (var slash = path.IndexOf('/'); !conflict && slash >= 0; slash = path.IndexOf('/', slash + 1))
                    conflict = paths.Contains(path[..slash]);
                if (!conflict) continue;
                diagnostics.Add(new Diagnostic(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error,
                    $"源码映射与其他输出路径冲突：{path}。"));
                return [];
            }
        }
        translations?.AddRange(frontend.Translations);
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
            if (bindings.IsRuntimeInterceptedType(type.DisplayName)) continue;
            if (reachability.IteratorImplementations?.Contains(
                TypePlan.InternalTypeJsName(type.Assembly, type.Handle, type.TypeArgs)) == true) continue;
            if (TypePlan.IsInterfaceDefinition(type.Assembly, type.Handle) &&
                !reachability.InterfaceBridges.Any(b => b.DefaultOwner != null &&
                    b.DefaultOwner == TypePlan.InternalTypeJsName(type.Assembly, type.Handle, type.TypeArgs)) &&
                reachability.StaticInterfaceTypes?.Contains(
                    TypePlan.InternalTypeJsName(type.Assembly, type.Handle, type.TypeArgs)) != true) continue;
            if (TypePlan.IsDelegateDefinition(set, type.Assembly, type.Handle, formatter)) continue;
            if (TypeShape.IsInlineArray(type.Assembly, type.Handle, formatter)) continue;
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

    private static ModuleDocument? EmitInternalTypes(
        AssemblySet set,
        List<ReachedType> types,
        ReachabilityResult reachability,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        ILookup<(LoadedAssembly, MethodDefinitionHandle), ReachedMethod> reachedPrivateMethods,
        TypeNameFormatter formatter,
        BindingTable bindings,
        SortedDictionary<string, BindingEntry> usedBindings,
        SortedDictionary<string, BindingEntry> usedSelfHosted,
        SortedSet<string> usedHelpers,
        Dictionary<string, SortedSet<string>> internalExportsByModule,
        List<Diagnostic> diagnostics, SourceSymbols? symbols, bool hasFilters, ModuleCatalog catalog, StructuredMethodPipeline frontend)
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

        var moduleImports = new ModuleScope(catalog.Outputs.Types, catalog, bindings, hasFilters, frontend)
        {
            UncheckedReceivers = reachability.UncheckedReceivers
        };
        var scope = new IrBuilder.LoweringScope(emittingInternalTypes: true, symbols: symbols);
        // Internal methods are printed as they are lowered. Reserve parameter names
        // across classes first so later methods cannot shadow an earlier import.
        foreach (var type in ordered)
        {
            var metadata = type.Assembly.Metadata;
            foreach (var method in metadata.GetTypeDefinition(type.Handle).GetMethods())
                foreach (var handle in metadata.GetMethodDefinition(method).GetParameters())
                    moduleImports.Reserve(JsNaming.EscapeIdentifier(metadata.GetString(metadata.GetParameter(handle).Name)));
        }
        var typeStatements = new List<Statement>();
        var interfaceMap = reachability.InterfaceBridges.ToLookup(static bridge => bridge.Class, StringComparer.Ordinal);
        var initializerReads = new HashSet<string>(StringComparer.Ordinal);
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
                Expression initExpr;
                if (isVt && TypePlan.TryResolve(set, asm, fType, out var fAsm, out var fDef) &&
                    !TypePlan.IsFrameworkAssembly(fAsm.Name))
                    initExpr = NewExpressionOf(TypePlan.InternalTypeJsName(fAsm, fDef, fType.Args));
                else
                {
                    moduleImports.CollectDefault(fType, usedSelfHosted);
                    initExpr = moduleImports.Initializer(fType, MarshallingTable.For(fType));
                }
                var plan = new InternalFieldPlan(name, f.Attributes.HasFlag(FieldAttributes.Static) ? TypePlan.MangledStaticFieldName(name) : TypePlan.MangledInstanceFieldName(name), fType, isVt, initExpr);
                if (f.Attributes.HasFlag(FieldAttributes.Static)) staticFields.Add(plan);
                else instanceFields.Add(plan);
            }

            instanceFields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            staticFields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));

            var displayTag = typeTags[0];
            var preciseInitialization = TypePlan.HasPreciseInitializer(metadata, def);
            var members = new List<Node>
            {
                FieldOf("$type", Literal(displayTag), isStatic: false),
                FieldOf("$types", new ArrayExpression(NodeList.From<Expression?>(typeTags.Select(static t => (Expression?)Literal(t)).ToArray())), isStatic: false),
            };
            foreach (var sf in staticFields)
            {
                if (preciseInitialization) AddInitializedField(members, jsClass, sf);
                else members.Add(FieldOf(sf.JsName, sf.InitExpression, isStatic: true));
            }
            foreach (var inf in instanceFields)
                members.Add(FieldOf(inf.JsName, inf.InitExpression, isStatic: false));

            if (isStruct)
            {
                var cloneBody = new StatementBuilder();
                cloneBody.Add(new VariableDeclaration(
                    VariableDeclarationKind.Const,
                    NodeList.From(new[] { new VariableDeclarator(new Identifier("$c"), NewExpressionOf(jsClass)) })));
                foreach (var inf in instanceFields)
                {
                    Expression cloneValue = inf.IsStruct
                        ? Invoke(Member(Member(new ThisExpression(), inf.JsName), "$clone"))
                        : Member(new ThisExpression(), inf.JsName);
                    cloneBody.Add(new NonSpecialExpressionStatement(
                        Assign(Member(new Identifier("$c"), inf.JsName), cloneValue)));
                }
                cloneBody.Add(new ReturnStatement(new Identifier("$c")));
                members.Add(MethodOf("$clone", [], BodyOf(cloneBody.Items), isStatic: false));
                if (reachability.FieldEquality.Contains(jsClass))
                {
                    if (instanceFields.Count != 0)
                    {
                        var equals = moduleImports.Resolve(RuntimeOp.ValueEquals);
                        moduleImports.AddPeer(catalog.Outputs.Runtime, equals);
                        usedHelpers.Add(equals);
                    }
                    var checks = new StatementBuilder();
                    foreach (var field in instanceFields)
                    {
                        var comparison = moduleImports.RuntimeCall(RuntimeOp.ValueEquals,
                            Member(new ThisExpression(), field.JsName), Member(new Identifier("$other"), field.JsName),
                            Literal(TypePlan.RuntimeTypeTag(field.Type)));
                        checks.Add(new IfStatement(Unary(Operator.LogicalNot, comparison),
                            new ReturnStatement(ExprBoolean(false)), null));
                    }
                    checks.Add(new ReturnStatement(ExprBoolean(true)));
                    members.Add(MethodOf("$equals", ["$other"], BodyOf(checks.Items), isStatic: false));
                }
            }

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
                    foreach (var rm in reachedPrivateMethods[(asm, mh)])
                    {
                        var rmTypeKey = rm.Inst.TypeArgs.IsDefaultOrEmpty ? string.Empty : string.Join(",", rm.Inst.TypeArgs.Select(static a => a.Display));
                        if (rmTypeKey != typeInstKey) continue;
                        instantiations.Add(rm.Inst);
                    }
                }

                foreach (var mInst in instantiations)
                {
                    if (!emittedMethodKeys.Add($"{mToken:X8}|{mInst.Key}")) continue;
                    var ir = IrBuilder.BuildInScope(set, null, asm, moduleByType, mh, formatter, bindings, diagnostics, scope, mInst);
                    if (ir is null)
                    {
                        failed = true;
                        continue;
                    }

                    CollectImports(catalog.Outputs.Types, ir, moduleImports, usedBindings, usedSelfHosted, usedHelpers,
                        out _, isCctor && !preciseInitialization ? initializerReads : null);

                    if (isCctor)
                    {
                        var initializer = RenderIrBody(ir, moduleImports, isExport: false);
                        if (preciseInitialization)
                        {
                            var createException = moduleImports.Resolve(RuntimeOp.NewException);
                            moduleImports.AddPeer(catalog.Outputs.Runtime, createException);
                            usedHelpers.Add(createException);
                            AddTypeInitializer(members, jsClass, displayTag, staticFields, initializer, moduleImports);
                            continue;
                        }
                        var arrow = new ArrowFunctionExpression(NodeList.Empty<Node>(), initializer, expression: false, async: false);
                        members.Add(new StaticBlock(NodeList.From<Statement>(new Statement[] { new NonSpecialExpressionStatement(Invoke(arrow)) })));
                        continue;
                    }

                    var jsParams = ir.IsInstance ? ir.Parameters.Skip(1).ToList() : ir.Parameters.ToList();
                    var jsParamNames = jsParams.Select(static p => p.Name).ToList();
                    var sig = mDef.DecodeSignature(formatter, mInst);
                    if (isCtor)
                    {
                        var factory = TypePlan.MangledFactoryName(sig);
                        var factoryBody = new StatementBuilder();
                        factoryBody.Add(new VariableDeclaration(
                            VariableDeclarationKind.Const,
                            NodeList.From(new[] { new VariableDeclarator(new Identifier("$o"), NewExpressionOf(jsClass)) })));
                        factoryBody.Add(new NonSpecialExpressionStatement(
                            Invoke(Member(new Identifier("$o"), ir.JsName), jsParamNames.Select(static n => (Expression)new Identifier(n)).ToArray())));
                        factoryBody.Add(new ReturnStatement(new Identifier("$o")));
                        members.Add(MethodOf(factory, jsParamNames, BodyOf(factoryBody.Items), isStatic: true));
                    }

                    var methodBody = RenderIrBody(ir, moduleImports, isExport: false);
                    if (preciseInitialization && (!ir.IsInstance || isCtor || isStruct))
                        methodBody = BodyOf([InitializeType(jsClass), .. methodBody.Body]);
                    members.Add(MethodOf(ir.JsName, jsParamNames, methodBody, isStatic: !ir.IsInstance));

                    // The async builder invokes MoveNext through a fixed runtime protocol.
                    if (rawName == "System.Runtime.CompilerServices.IAsyncStateMachine.MoveNext" && ir.IsInstance)
                    {
                        members.Add(MethodOf("MoveNext__", [], BodyOf([new ReturnStatement(
                            Invoke(Member(new ThisExpression(), ir.JsName)))]), isStatic: false));
                    }
                }
            }

            if (reachability.JsonGetters.TryGetValue(jsClass, out var getters))
            {
                var properties = new List<Node>();
                foreach (var getter in getters)
                {
                    Expression read = Invoke(Member(new ThisExpression(), getter.Method));
                    if (getter.Boolean) read = Unary(Operator.LogicalNot, Unary(Operator.LogicalNot, read));
                    properties.Add(new ObjectProperty(PropertyKind.Init, Literal(getter.Name), read,
                        computed: getter.Name == "__proto__", shorthand: false, method: false));
                }
                members.Add(MethodOf("toJSON", [], BodyOf([new ReturnStatement(
                    new ObjectExpression(NodeList.From<Node>(properties)))]), isStatic: false));
            }

            foreach (var bridge in interfaceMap[jsClass])
            {
                var parameters = Enumerable.Range(0, bridge.Arity).Select(static i => "$a" + i).ToArray();
                var args = parameters.Select(static name => (Expression)new Identifier(name)).ToArray();
                var call = bridge.DefaultOwner is { } owner
                    ? Invoke(PrototypeCall(owner, bridge.Method), [new ThisExpression(), .. args])
                    : Invoke(Member(new ThisExpression(), bridge.Method), args);
                members.Add(MethodOf(bridge.Slot, parameters, BodyOf([new ReturnStatement(call)]), isStatic: false));
            }

            typeStatements.Add(ExportDeclaration(ClassOf(
                jsClass,
                hasBase ? TypePlan.InternalTypeJsName(baseAsm, baseDef, baseArgs) : null,
                members)));
            if (reachability.DynamicTypes?.Contains(type.DisplayName) == true)
            {
                var register = moduleImports.Resolve(RuntimeOp.DynamicRegisterType);
                moduleImports.AddPeer(catalog.Outputs.Runtime, register);
                usedHelpers.Add(register);
                typeStatements.Add(new NonSpecialExpressionStatement(moduleImports.RuntimeCall(
                    RuntimeOp.DynamicRegisterType, Literal(typeTags[0]), new Identifier(jsClass))));
            }
        }

        if (failed) return null;

        var output = new ModuleDocument.Builder();
        moduleImports.CollectRequiredExports(internalExportsByModule);
        moduleImports.WriteImports(output);
        var separate = moduleImports.HasImports;
        foreach (var statement in typeStatements)
        {
            if (separate) output.BlankLine();
            output.Add(statement);
            separate = true;
        }
        return output.Build(catalog.Outputs.Types, initializerReads);
    }

    private static ModuleEmitPlan? PlanModule(
        AssemblySet set,
        ModuleRecord module,
        string modulePath,
        bool hasTopLevelAwait,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        ILookup<(LoadedAssembly, MethodDefinitionHandle), ReachedMethod> reachedPrivateMethods,
        TypeNameFormatter formatter,
        BindingTable bindings,
        SortedDictionary<string, BindingEntry> usedBindings,
        SortedDictionary<string, BindingEntry> usedSelfHosted,
        SortedSet<string> usedHelpers,
        List<Diagnostic> diagnostics, SourceSymbols? symbols, bool hasFilters, ModuleCatalog catalog, StructuredMethodPipeline frontend)
    {
        var assembly = module.Assembly;
        var metadata = assembly.Metadata;
        var typeDef = metadata.GetTypeDefinition(module.TypeHandle);

        var fields = new List<FieldPlan>();
        var memberNames = new Dictionary<string, string>(StringComparer.Ordinal);
        var hasOverloadError = false;
        void ReserveMember(string jsName, string display)
        {
            if (memberNames.TryAdd(jsName, display)) return;
            diagnostics.Add(new Diagnostic(DiagnosticIds.ExportedMethodOverload, DiagnosticSeverity.Error,
                $"模块 {assembly.Name}::{module.TypeName} 存在同名方法重载或转义冲突：{memberNames[jsName]} 与 {display}（JS 标识符 '{jsName}'）。"));
            hasOverloadError = true;
        }
        foreach (var handle in typeDef.GetFields())
        {
            var field = metadata.GetFieldDefinition(handle);
            if (!field.Attributes.HasFlag(FieldAttributes.Static)) continue;
            var name = module.NameOf(handle, metadata.GetString(field.Name));
            var isPublic = field.Attributes.HasFlag(FieldAttributes.Public);
            var isReadOnly = field.Attributes.HasFlag(FieldAttributes.InitOnly);
            var isLiteral = field.Attributes.HasFlag(FieldAttributes.Literal);
            var type = field.DecodeSignature(formatter, Instantiation.Empty);
            var isStruct = TypePlan.IsStructType(set, type, formatter);
            string? structTypeJs = null;
            if (isStruct && TypePlan.TryResolve(set, assembly, type, out var fAsm, out var fDef))
                structTypeJs = TypePlan.InternalTypeJsName(fAsm, fDef, type.Args);
            var jsName = JsNaming.EscapeModuleMember(name);
            ReserveMember(jsName, name);
            Expression? literal = null;
            if (isLiteral)
            {
                try
                {
                    var constantHandle = field.GetDefaultValue();
                    if (constantHandle.IsNil) throw new BadImageFormatException("缺少 Constant 行");
                    var constant = metadata.GetConstant(constantHandle);
                    literal = Constant(metadata.GetBlobReader(constant.Value).ReadConstant(constant.TypeCode));
                }
                catch (Exception ex) when (ex is BadImageFormatException or ArgumentOutOfRangeException)
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error,
                        $"模块 {module.TypeName} 的常量字段 {name} 无法解码：{ex.Message}"));
                    return null;
                }
            }
            fields.Add(new FieldPlan(name, jsName, type, MarshallingTable.For(type), isPublic, isReadOnly, literal, isStruct, structTypeJs));
        }
        fields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));

        var methodsToEmit = new List<(MethodDefinitionHandle Handle, string RawName, string JsName, Instantiation Inst, bool IsExport)>();
        MethodDefinitionHandle? cctorHandle = null;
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
            if (ModuleRecord.IsExport(method))
            {
                var jsName = TypePlan.ModuleMethodName(module, handle, rawName, [], formatter);
                var sigText = assembly.MethodDisplayName(handle, formatter, Instantiation.Empty);
                ReserveMember(jsName, sigText);
                methodsToEmit.Add((handle, rawName, jsName, Instantiation.Empty, true));
                continue;
            }

            var token = MetadataTokens.GetToken(handle);
            foreach (var rm in reachedPrivateMethods[(assembly, handle)])
            {
                if (!emittedPrivateKeys.Add($"{token:X8}|{rm.Inst.Key}")) continue;
                var jsName = TypePlan.ModuleMethodName(module, handle, rawName, rm.Inst.MethodArgs, formatter);
                ReserveMember(jsName, rm.DisplayName);
                methodsToEmit.Add((handle, rawName, jsName, rm.Inst, false));
            }
        }

        if (hasOverloadError) return null;
        methodsToEmit.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));

        var moduleImports = new ModuleScope(modulePath, catalog, bindings, hasFilters, frontend);
        foreach (var field in fields)
        {
            moduleImports.Reserve(field.JsName);
            if (!field.IsReadOnly && !field.IsLiteral) moduleImports.Reserve(JsNaming.SetterName(field.RawName));
        }
        foreach (var entry in methodsToEmit) moduleImports.Reserve(entry.JsName);
        var typeImports = new SortedSet<string>(StringComparer.Ordinal);
        var loweredMethods = new List<(IrMethod Ir, bool IsExport)>();
        var cctorFieldReads = new HashSet<string>(StringComparer.Ordinal);

        foreach (var field in fields)
        {
            if (field.StructTypeJs is { } stj)
                typeImports.Add(stj);
            else if (field.Literal is null)
                moduleImports.CollectDefault(field.Type, usedSelfHosted);
            if (field.IsStruct && !field.IsReadOnly && !field.IsLiteral)
            {
                var clone = moduleImports.Resolve(RuntimeOp.CopyValue);
                moduleImports.AddPeer(catalog.Outputs.Runtime, clone);
                usedHelpers.Add(clone);
            }
        }

        var scope = new IrBuilder.LoweringScope(memberNames.Keys.ToHashSet(StringComparer.Ordinal), symbols: symbols);
        IrMethod? cctorIr = null;
        if (cctorHandle is { } ch)
        {
            cctorIr = IrBuilder.BuildInScope(set, module, assembly, moduleByType, ch, formatter, bindings, diagnostics, scope);
            if (cctorIr is null) return null;
            CollectImports(modulePath, cctorIr, moduleImports, usedBindings, usedSelfHosted, usedHelpers, out var cctorTypes, cctorFieldReads);
            foreach (var ti in cctorTypes) typeImports.Add(ti);
        }

        foreach (var entry in methodsToEmit)
        {
            var ir = IrBuilder.BuildInScope(set, module, assembly, moduleByType, entry.Handle, formatter, bindings, diagnostics, scope, entry.Inst);
            if (ir is null) return null;
            CollectImports(modulePath, ir, moduleImports, usedBindings, usedSelfHosted, usedHelpers, out var mTypes);
            foreach (var ti in mTypes) typeImports.Add(ti);
            loweredMethods.Add((ir, entry.IsExport));
        }

        return new ModuleEmitPlan(modulePath, fields, loweredMethods, cctorIr, moduleImports, typeImports, cctorFieldReads, hasTopLevelAwait);
    }

    private static ModuleDocument? EmitSelfHostedBindings(
        AssemblySet set,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        TypeNameFormatter formatter,
        BindingTable bindings,
        SortedDictionary<string, BindingEntry> usedBindings,
        SortedDictionary<string, BindingEntry> usedSelfHosted,
        SortedSet<string> usedHelpers,
        Dictionary<string, SortedSet<string>> internalExportsByModule,
        List<Diagnostic> diagnostics, SourceSymbols? symbols, bool hasFilters, ModuleCatalog catalog, StructuredMethodPipeline frontend)
    {
        var compiled = new SortedDictionary<string, (BindingEntry Entry, IrMethod Ir)>(StringComparer.Ordinal);
        var queue = new Queue<BindingEntry>(usedSelfHosted.Values);
        var queued = new HashSet<string>(usedSelfHosted.Keys, StringComparer.Ordinal);
        var moduleImports = new ModuleScope(catalog.Outputs.Bindings, catalog, bindings, hasFilters, frontend);
        var scope = new IrBuilder.LoweringScope(symbols: symbols);
        var typeImports = new SortedSet<string>(StringComparer.Ordinal);
        var failed = false;

        while (queue.Count > 0)
        {
            var entry = queue.Dequeue();
            if (entry.SelfHosted is not { } sh) continue;
            var ir = IrBuilder.BuildInScope(set, null, sh.Assembly, moduleByType, sh.Handle, formatter, bindings, diagnostics, scope);
            if (ir is null)
            {
                failed = true;
                continue;
            }
            var before = usedSelfHosted.Count;
            moduleImports.Reserve(entry.RuntimeExport);
            CollectImports(catalog.Outputs.Bindings, ir, moduleImports, usedBindings, usedSelfHosted, usedHelpers, out var mTypes);
            foreach (var ti in mTypes) typeImports.Add(ti);
            if (usedSelfHosted.Count > before)
            {
                foreach (var (exp, added) in usedSelfHosted)
                    if (queued.Add(exp))
                        queue.Enqueue(added);
            }
            frontend.Bindings.Observe(entry, ir);
            compiled[entry.RuntimeExport] = (entry, ir);
        }

        if (failed) return null;

        var output = new ModuleDocument.Builder();
        if (typeImports.Count > 0)
            WriteImport(output, JsNaming.RelativeSpecifier(catalog.Outputs.Bindings, catalog.Outputs.Types), typeImports);
        moduleImports.CollectRequiredExports(internalExportsByModule);
        moduleImports.WriteImports(output);
        var separate = typeImports.Count > 0 || moduleImports.HasImports;
        foreach (var (exportName, (entry, ir)) in compiled)
        {
            if (separate) output.BlankLine();
            separate = true;
            var function = FunctionOf(exportName, ir.Parameters.Select(static p => p.Name), RenderIrBody(ir, moduleImports, isExport: false));
            output.Add(ExportDeclaration(function), RenderBindingJsDoc(entry, ir));
        }
        return output.Build(catalog.Outputs.Bindings);
    }

    private static string RenderBindingJsDoc(BindingEntry entry, IrMethod? ir = null)
    {
        var sb = new StringBuilder();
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
        return sb.ToString();
    }

    private static string EscapeJsDoc(string text)
        => text.Replace("\r\n", " ", StringComparison.Ordinal)
            .Replace("\r", " ", StringComparison.Ordinal)
            .Replace("\n", " ", StringComparison.Ordinal)
            .Replace("*/", "*\\/", StringComparison.Ordinal);

    private static void CollectImports(
        string fromModulePath,
        IrMethod ir,
        ModuleScope moduleImports,
        SortedDictionary<string, BindingEntry> usedBindings,
        SortedDictionary<string, BindingEntry> usedSelfHosted,
        SortedSet<string> usedHelpers,
        out HashSet<string> typeImports,
        HashSet<string>? cctorFieldReads = null)
    {
        typeImports = new HashSet<string>(StringComparer.Ordinal);
        foreach (var parameter in ir.Parameters) moduleImports.Reserve(parameter.Name);

        void UseHelper(RuntimeOp operation)
        {
            var name = moduleImports.Resolve(operation);
            moduleImports.AddPeer(moduleImports.Outputs.Runtime, name);
            usedHelpers.Add(name);
        }

        if (ir.Assembly != null && StateMachineAdoption.Classify(ir.Assembly.Metadata, ir.MethodHandle).Kind == StateMachineKind.AsyncIterator)
            UseHelper(RuntimeOp.AsyncIterable);
        foreach (var local in ir.Locals)
            if (local.StructInitJsType is { } initType)
                typeImports.Add(initType);
            else
                moduleImports.CollectDefault(local.Type, usedSelfHosted);

        if (!ir.ExceptionRegions.IsDefaultOrEmpty &&
            ir.ExceptionRegions.Any(static r => r.Kind == ExceptionRegionKind.Catch && r.CatchTypeTag is not null))
            UseHelper(RuntimeOp.IsInst);

        if (!ir.ExceptionRegions.IsDefaultOrEmpty)
        {
            // The import list and the emitted body must agree on CLR search and cleanup policy.
            var plan = PlanExceptionScopes(ir, moduleImports.HasFilters);
            moduleImports.ExceptionPlans.Add(ir, plan);
            if (plan.Register)
            {
                UseHelper(RuntimeOp.HandlerEnter);
                UseHelper(RuntimeOp.HandlerLeave);
                UseHelper(RuntimeOp.HandlerMatch);
            }
            if (plan is { SearchBeforeCleanup: true })
            {
                UseHelper(RuntimeOp.UnwindSearch);
                UseHelper(RuntimeOp.UnwindResume);
            }
        }

        void UseMemoryScope()
        {
            if (!moduleImports.MemoryScopes.Add(ir)) return;
            UseHelper(RuntimeOp.MemoryMark);
            UseHelper(RuntimeOp.MemoryRelease);
        }
        foreach (var helper in moduleImports.Frontend.RecoveredHelpers(ir))
        {
            UseHelper(helper);
            if (helper is RuntimeOp.MemoryPinnedReference or RuntimeOp.MemoryGetPinnableReference) UseMemoryScope();
        }
        foreach (var site in moduleImports.Frontend.Prepare(ir).Sites.Values)
        {
            foreach (var op in site)
            {
                if (op is BoundCall { Target: IrModuleCallTarget referenced }) moduleImports.Frontend.ObserveCall(referenced);
                if (op is BoundLoadFunction pointer) moduleImports.Frontend.ObservePointer(pointer);
                switch (op)
                {
                    case BoundLoadArg { NeedsClone: true }:
                    case BoundStoreArg { NeedsClone: true }:
                    case BoundLoadLocal { NeedsClone: true }:
                    case BoundStoreLocal { NeedsClone: true }:
                    case BoundLoadIndirect { NeedsClone: true }:
                    case BoundStoreIndirect { NeedsClone: true }:
                    case BoundLoadField { NeedsClone: true }:
                    case BoundStoreField { NeedsClone: true }:
                    case BoundMakeRef { NeedsClone: true }:
                    case BoundLoadStaticField { NeedsClone: true }:
                    case BoundStoreStaticField { NeedsClone: true, IsCrossModule: false }:
                    case BoundCall { CloneReturn: true }:
                        UseHelper(RuntimeOp.CopyValue);
                        break;
                }

                switch (op)
                {
                    case BoundMakeRef r:
                        UseHelper(RuntimeOp.ManagedReference);
                        if (r.NeedsTypesImport && r.TypeJsName is { } rtj) typeImports.Add(rtj);
                        break;
                    case BoundMakeModuleFieldRef r:
                        UseHelper(RuntimeOp.ManagedReference);
                        moduleImports.AddPeer(r.FromModulePath, r.JsName);
                        if (r.SetterName is { } setter)
                            moduleImports.AddPeer(r.FromModulePath, setter);
                        break;
                    case BoundMakeFieldRef mf:
                        UseHelper(RuntimeOp.ManagedReference);
                        if (mf.FieldIsStruct) UseHelper(RuntimeOp.CopyValue);
                        if (!mf.ReceiverIsByRef && !mf.ReceiverIsValueType) UseHelper(RuntimeOp.NullCheck);
                        break;
                    case BoundLoadStaticField { IsInternalTypeField: true, InternalTypeJsName: { } lti }:
                        typeImports.Add(lti);
                        break;
                    case BoundStoreStaticField { IsInternalTypeField: true, InternalTypeJsName: { } sti }:
                        typeImports.Add(sti);
                        break;
                    case BoundLoadStaticField { IsCrossModule: true, FromModulePath: { } target, JsName: var name }:
                        moduleImports.AddPeer(target, name);
                        cctorFieldReads?.Add(target);
                        break;
                    case BoundStoreStaticField { IsCrossModule: true, FromModulePath: { } target, FieldName: var name }:
                        moduleImports.AddPeer(target, JsNaming.SetterName(name));
                        break;
                    case BoundLoadField { ReceiverIsByRef: false, ReceiverIsValueType: false }:
                    case BoundStoreField { ReceiverIsByRef: false, ReceiverIsValueType: false }:
                        UseHelper(RuntimeOp.NullCheck);
                        break;
                    case BoundNewObj n:
                        typeImports.Add(n.TypeJsName);
                        break;
                    case BoundInitObj i:
                        typeImports.Add(i.TypeJsName);
                        break;
                    case BoundBox { Nullable: true }:
                        UseHelper(RuntimeOp.NullableBox);
                        break;
                    case BoundUnboxAny { Nullable: true }:
                        UseHelper(RuntimeOp.NullableUnbox);
                        break;
                    case BoundBox { ReferenceIdentity: false }:
                        UseHelper(RuntimeOp.Box);
                        break;
                    case BoundUnboxAny { Type: StackType.ManagedRef }:
                        UseHelper(RuntimeOp.UnboxReference);
                        break;
                    case BoundUnboxAny:
                        UseHelper(RuntimeOp.UnboxAny);
                        break;
                    case BoundIsInst:
                        UseHelper(RuntimeOp.IsInst);
                        break;
                    case BoundCastClass:
                        UseHelper(RuntimeOp.CastClass);
                        break;
                    case BoundNewException:
                        UseHelper(RuntimeOp.NewException);
                        break;
                    case BoundBinary b:
                        if (b.RequiredHelper is { } bh) UseHelper(bh);
                        break;
                    case BoundConv c:
                        if (c.RequiredHelper is { } ch) UseHelper(ch);
                        break;
                    case BoundCall { Target: IrBoundCallTarget { Binding: var binding } }:
                        if (binding.Kind is BindingKind.Inline or BindingKind.Alias)
                            break;
                        if (binding.SelfHosted is not null)
                        {
                            if (fromModulePath != moduleImports.Outputs.Bindings)
                                moduleImports.AddNamed(JsNaming.RelativeSpecifier(fromModulePath, moduleImports.Outputs.Bindings), binding.RuntimeExport);
                            usedSelfHosted.TryAdd(binding.RuntimeExport, binding);
                        }
                        else
                        {
                            moduleImports.AddNamed(JsNaming.RelativeSpecifier(fromModulePath, moduleImports.Outputs.Runtime), binding.RuntimeExport);
                            usedBindings.TryAdd(binding.RuntimeExport, binding);
                            if (binding.HelperDependencies is { Length: > 0 } deps)
                                usedHelpers.UnionWith(deps);
                        }
                        break;
                    case BoundCall { Target: IrModuleCallTarget { IsCrossModule: true, FromModulePath: { } target, JsName: var name } }:
                        moduleImports.AddPeer(target, name);
                        break;
                    case BoundCall { Target: IrInternalStaticCallTarget { TypeJsName: var tj, NeedsTypesImport: true } }:
                        typeImports.Add(tj);
                        break;
                    case BoundCall { Target: IrInstanceCallTarget inst }:
                        if (inst.NeedsTypesImport && (!inst.UseMemberAccess || inst.ConstrainedNeedsBox)) typeImports.Add(inst.DeclaringTypeJsName);
                        if (inst.ConstrainedNeedsBox) UseHelper(RuntimeOp.Box);
                        else if (inst.RequiresNullCheck && !inst.ReceiverIsValueType) UseHelper(RuntimeOp.NullCheck);
                        break;
                    case BoundRuntimeCall rc:
                        UseHelper(rc.Operation);
                        if (rc.Operation is RuntimeOp.MemoryLocAlloc or RuntimeOp.MemoryPinnedReference or RuntimeOp.MemoryRvaPointer)
                            UseMemoryScope();
                        if (rc.StructFactory is { } factoryType) typeImports.Add(factoryType);
                        if (rc.TaskType != null) UseHelper(RuntimeOp.TagTask);
                        if (rc.CloneReturn) UseHelper(RuntimeOp.CopyValue);
                        break;
                    case BoundLoadFunction lf:
                        if (lf.IsCrossModule && lf.FromModulePath is { } lfTarget && lf.MethodJsName is { } lfName)
                        {
                            moduleImports.AddPeer(lfTarget, lfName);
                        }
                        if (lf.NeedsTypesImport && lf.InternalTypeJsName is { } lfType) typeImports.Add(lfType);
                        if (lf.IsVirtual) UseHelper(RuntimeOp.NullCheck);
                        break;
                    case BoundNewDelegate:
                        UseHelper(RuntimeOp.DelegateCreate);
                        break;
                    case BoundInvokeDelegate id:
                        UseHelper(RuntimeOp.NullCheck);
                        if (id.CloneReturn) UseHelper(RuntimeOp.CopyValue);
                        break;
                    case BoundNewArray na:
                        UseHelper(RuntimeOp.NewArr);
                        if (!na.CovariantTags.IsDefaultOrEmpty) UseHelper(RuntimeOp.TagArray);
                        if (na.StructTypeJs is { } nast) typeImports.Add(nast);
                        break;
                    case BoundArrayLength:
                        UseHelper(RuntimeOp.LdLen);
                        break;
                    case BoundLoadElem:
                        UseHelper(RuntimeOp.LdElem);
                        break;
                    case BoundStoreElem:
                        UseHelper(RuntimeOp.StElem);
                        break;
                    case BoundArrayElemRef:
                        UseHelper(RuntimeOp.LdElemA);
                        break;
                }
            }
        }
    }

    // Keep module paths and export names separate from URL-encoded specifiers and local aliases.
    private sealed class ModuleScope(string fromModulePath, ModuleCatalog catalog, BindingTable bindings, bool hasFilters, StructuredMethodPipeline frontend)
    {
        internal readonly HashSet<IrMethod> MemoryScopes = new(ReferenceEqualityComparer.Instance);
        public Ir.ILAst.LocalFunctions? NestedFunctions { get; set; }
        public List<string> RecoveredMachines { get; } = [];
        public IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? UncheckedReceivers { get; init; }
        public StructuredMethodPipeline Frontend => frontend;
        public GeneratedModules Outputs => catalog.Outputs;
        public bool HasFilters { get; } = hasFilters;
        public Dictionary<IrMethod, ExceptionPlan?> ExceptionPlans { get; } = new(ReferenceEqualityComparer.Instance);
        private readonly ModuleImports _imports = new(fromModulePath);
        public bool HasImports => _imports.HasImports;
        public bool Reserved(string name) => _imports.Reserved(name);
        public void Reserve(string name) => _imports.Reserve(name);
        public void AddNamed(string specifier, string symbol) => _imports.AddNamed(specifier, symbol);
        public void AddPeer(string path, string symbol) => _imports.AddPeer(path, symbol);
        public void CollectRequiredExports(Dictionary<string, SortedSet<string>> required) => _imports.CollectRequiredExports(required);
        public string ModuleMember(string? path, string name) => _imports.ModuleMember(path, name);
        public void CollectDefault(TypeInfo type, SortedDictionary<string, BindingEntry> usedSelfHosted)
        {
            if (!bindings.TryGetDefaultValue(type.Display, out var factory)) return;
            if (fromModulePath != Outputs.Bindings)
                AddNamed(JsNaming.RelativeSpecifier(fromModulePath, Outputs.Bindings), factory.RuntimeExport);
            usedSelfHosted.TryAdd(factory.RuntimeExport, factory);
        }

        public Expression Initializer(TypeInfo type, MarshalSpec spec) =>
            bindings.TryGetDefaultValue(type.Display, out var factory)
                ? Helper(ModuleMember(Outputs.Bindings, factory.RuntimeExport))
                : DefaultValue(spec);
        public void WriteImports(ModuleDocument.Builder output)
        {
            foreach (var (specifier, names) in _imports.Declarations()) WriteImport(output, specifier, names);
        }

        public string Resolve(RuntimeOp operation) =>
            catalog.Runtime?.Resolve(operation) ?? throw new MissingIntrinsicException(operation);

        public CallExpression RuntimeCall(RuntimeOp operation, params Expression[] arguments) =>
            Helper(ModuleMember(catalog.Outputs.Runtime, Resolve(operation)), arguments);
    }

    private static ModuleDocument BuildModule(ModuleEmitPlan plan, SortedSet<string>? requiredExports)
    {
        var output = new ModuleDocument.Builder();
        var exportedSymbols = new HashSet<string>(StringComparer.Ordinal);
        var nested = Ir.ILAst.LocalFunctions.Analyze(plan.Methods, plan.Cctor, requiredExports,
            name => plan.Imports.Reserved(name) || plan.TypeImports.Contains(name), plan.Imports.Frontend.Inspect);
        plan.Imports.NestedFunctions = nested;
        foreach (var name in nested.Names.Values) plan.Imports.Reserve(name);
        if (plan.TypeImports.Count > 0)
            WriteImport(output, JsNaming.RelativeSpecifier(plan.ModulePath, plan.Imports.Outputs.Types), plan.TypeImports);
        plan.Imports.WriteImports(output);
        var hasImports = plan.TypeImports.Count > 0 || plan.Imports.HasImports;
        if (hasImports) output.BlankLine();

        foreach (var field in plan.Fields)
        {
            Expression init = field.Literal ?? (field.StructTypeJs is { } stj
                ? NewExpressionOf(stj)
                : plan.Imports.Initializer(field.Type, field.Marshal));
            var declaration = new VariableDeclaration(
                field.IsLiteral ? VariableDeclarationKind.Const : VariableDeclarationKind.Let,
                NodeList.From(new[] { new VariableDeclarator(new Identifier(field.JsName), init) }));
            if (field.IsPublic)
            {
                exportedSymbols.Add(field.JsName);
                output.Add(ExportDeclaration(declaration));
            }
            else
            {
                output.Add(declaration);
            }

            var setterName = JsNaming.SetterName(field.RawName);
            var publicSetter = field.IsPublic && !field.IsReadOnly && !field.IsLiteral;
            var internalSetter = !publicSetter && requiredExports is not null && requiredExports.Contains(setterName);
            if (publicSetter || internalSetter)
            {
                Expression assigned = field.IsStruct
                    ? plan.Imports.RuntimeCall(RuntimeOp.CopyValue, new Identifier("$v"))
                    : CoerceForField(new Identifier("$v"), field.Marshal);
                var body = BodyOf([new NonSpecialExpressionStatement(Assign(new Identifier(field.JsName), assigned))]);
                var setter = FunctionOf(setterName, ["$v"], body);
                if (publicSetter)
                {
                    exportedSymbols.Add(setterName);
                    output.Add(ExportDeclaration(setter));
                }
                else
                {
                    output.Add(setter);
                }
            }
        }

        var hasBody = plan.Fields.Count > 0 || plan.Cctor is not null || plan.HasTopLevelAwait;
        if (hasImports && plan.Fields.Count == 0 && hasBody) output.BlankLine();
        if (plan.Cctor is { } cctor)
        {
            var arrow = new ArrowFunctionExpression(
                NodeList.Empty<Node>(),
                RenderIrBody(cctor, plan.Imports, isExport: false),
                expression: false,
                async: plan.HasTopLevelAwait);
            Expression call = Invoke(arrow);
            if (plan.HasTopLevelAwait) call = new AwaitExpression(call);
            output.Add(new NonSpecialExpressionStatement(call));
        }
        else if (plan.HasTopLevelAwait)
        {
            output.Add(new NonSpecialExpressionStatement(
                new AwaitExpression(Invoke(Member(new Identifier("Promise"), "resolve")))));
        }

        for (var i = 0; i < plan.Methods.Count; i++)
        {
            if (i == 0 && hasBody) output.BlankLine();
            var (ir, isExport) = plan.Methods[i];
            if (nested.Names.ContainsKey(ir.JsName) || nested.Forwarders.Contains(ir)) continue;
            var body = RenderIrBody(ir, plan.Imports, isExport, out var nativeAsync);
            var function = new FunctionDeclaration(new Identifier(ir.JsName),
                NodeList.From(ir.Parameters.Select(static p => (Node)new Identifier(p.Name)).ToArray()),
                body, generator: false, async: nativeAsync);
            if (isExport)
            {
                exportedSymbols.Add(ir.JsName);
                output.Add(ExportDeclaration(function));
            }
            else
            {
                output.Add(function);
            }
        }

        if (requiredExports is not null)
        {
            var extras = requiredExports.Where(symbol => !exportedSymbols.Contains(symbol)).ToList();
            if (extras.Count > 0)
            {
                var specifiers = NodeList.From(extras.Select(static symbol => (ExportSpecifier)new ExportSpecifier(new Identifier(symbol))).ToArray());
                output.BlankLine();
                output.Add(new ExportNamedDeclaration(null, specifiers, null, NodeList.Empty<ImportAttribute>()));
            }
        }

        return output.Build(plan.ModulePath, plan.CctorFieldReads, plan.HasTopLevelAwait);
    }

    private static FunctionBody RenderIrBody(IrMethod ir, ModuleScope imports, bool isExport) =>
        RenderIrBody(ir, imports, isExport, out _);

    private static FunctionBody RenderIrBody(IrMethod ir, ModuleScope imports, bool isExport, out bool nativeAsync)
    {
        nativeAsync = false;
        var w = new StatementBuilder();
        if (isExport)
        {
            foreach (var p in ir.Parameters)
            {
                if (p.Marshal.Kind is ValueKind.Char or ValueKind.Int32 or ValueKind.UInt32 or ValueKind.Int64 or ValueKind.UInt64 or ValueKind.NativeInt or ValueKind.NativeUInt or ValueKind.Float32)
                    w.Add(new NonSpecialExpressionStatement(Assign(new Identifier(p.Name), WrapInboundExpr(new Identifier(p.Name), p.Marshal))));
            }
        }

        if (imports.NestedFunctions is { } nested && nested.Children.TryGetValue(ir, out var children))
            foreach (var child in children)
            {
                var count = child.Parameters.Length;
                if (nested.Projections.TryGetValue(child, out var projection) && projection.OmitFrameParameter) count--;
                w.Add(FunctionOf(nested.Names[child.JsName], child.Parameters.Take(count).Select(p => p.Name),
                    RenderIrBody(child, imports, isExport: false)));
            }

        var plan = ir.ExceptionRegions.IsDefaultOrEmpty ? null : imports.ExceptionPlans[ir];
        var function = imports.Frontend.Run(ir, plan, imports.NestedFunctions?.Projections.GetValueOrDefault(ir), isExport);
        nativeAsync = function.Suspension == StateMachineKind.Async;
        var iterator = function.Suspension is StateMachineKind.Iterator or StateMachineKind.AsyncIterator;
        var scoped = !iterator && imports.MemoryScopes.Contains(ir);
        var body = iterator || scoped ? new StatementBuilder() : w;
        var writer = new MethodWriter(function, imports, isExport && !iterator)
        {
            NonNullThis = ir.IsInstance && ir.Assembly != null &&
                imports.UncheckedReceivers?.Contains((ir.Assembly, ir.MethodHandle)) == false
        };
        writer.DeclareVariables(body);
        writer.RenderFlow(body, function.Body!);
        if (scoped)
        {
            var mark = new Identifier("$memoryMark");
            w.Add(new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                new VariableDeclarator(mark, imports.RuntimeCall(RuntimeOp.MemoryMark)))));
            w.Add(new TryStatement(Block([.. body.Items]), null, Block(
                new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.MemoryRelease, mark)))));
        }
        if (iterator)
        {
            var asynchronous = function.Suspension == StateMachineKind.AsyncIterator;
            var reusable = ir.ReturnType.Display.Contains("Enumerable<", StringComparison.Ordinal);
            // A new parameter environment on each call prevents interleaved
            // cursors sharing a parameter mutated by the generator.
            var parameters = reusable
                ? NodeList.From(ir.Parameters.Select(static p => (Node)new Identifier(p.Name)).ToArray())
                : NodeList.Empty<Node>();
            var generator = new FunctionExpression(null, parameters, BodyOf(body.Items), generator: true, async: asynchronous);
            Expression cursor = Invoke(generator, reusable
                ? ir.Parameters.Select(static p => (Expression)new Identifier(p.Name)).ToArray() : []);
            if (reusable)
            {
                var key = Member(new Identifier("Symbol"), asynchronous ? "asyncIterator" : "iterator");
                var factory = new ArrowFunctionExpression(NodeList.Empty<Node>(), cursor, expression: true, async: false);
                cursor = new ObjectExpression(NodeList.From<Node>(new ObjectProperty(PropertyKind.Init, key,
                    factory, computed: true, shorthand: false, method: false)));
                if (asynchronous && imports.Frontend.HasManagedCaller(ir))
                {
                    Expression Slot(string name) => Literal(MethodDispatch.AsyncSlot(ir.Context!, ir.ReturnType.Args[0], name));
                    cursor = imports.RuntimeCall(RuntimeOp.AsyncIterable, cursor, Slot("GetAsyncEnumerator"),
                        Slot("MoveNextAsync"), Slot("get_Current"), Slot("DisposeAsync"));
                }
            }
            w.Add(new ReturnStatement(cursor));
        }
        else if (nativeAsync && ir.Assembly != null)
        {
            var metadata = ir.Assembly.Metadata;
            var definition = metadata.GetMethodDefinition(ir.MethodHandle);
            foreach (var handle in definition.GetCustomAttributes())
            {
                var attribute = metadata.GetCustomAttribute(handle);
                if (StateMachineAdoption.AttributeTypeName(metadata, attribute.Constructor) != StateMachineAdoption.AsyncAttribute)
                    continue;
                var blob = metadata.GetBlobReader(attribute.Value);
                if (blob.RemainingBytes >= 3 && blob.ReadUInt16() == 1 && blob.ReadSerializedString() is { } nestedName &&
                    ir.Assembly.FindNestedType(definition.GetDeclaringType(), nestedName[(nestedName.LastIndexOf('+') + 1)..]) is { } state)
                    imports.RecoveredMachines.Add(TypePlan.InternalTypeJsName(ir.Assembly, state));
            }
        }
        var result = BodyOf(w.Items);
        // A lifted local function can change both JS name and arity. Report
        // the actual body with its metadata identity before printing.
        if (MethodEvents.IsEnabled("MethodBody"))
            MethodEvents.Write("MethodBody", (imports.Frontend.Translations[^1], result));
        return result;
    }

    private static Expression ObjectCondition(Predicate branch, Expression value)
    {
        var isNull = Binary(Operator.StrictEquality, value, new NullLiteral("null"));
        var isUndefined = Binary(Operator.StrictEquality, value, new Identifier("undefined"));
        if (branch.BranchWhenTrue)
        {
            return Logical(
                Operator.LogicalAnd,
                Binary(Operator.StrictInequality, value, new NullLiteral("null")),
                Binary(Operator.StrictInequality, value, new Identifier("undefined")));
        }
        return Logical(Operator.LogicalOr, isNull, isUndefined);
    }

    private static Expression BranchComparison(Comparison branch, Expression left, Expression right)
    {
        // With NaN, ordered >= is not the complement of ordered < (likewise for <=).
        if (branch.OperandType == StackType.Float64)
        {
            switch (branch.Kind)
            {
                case IrCmpKind.Ge: return Binary(Operator.GreaterThanOrEqual, left, right);
                case IrCmpKind.Le: return Binary(Operator.LessThanOrEqual, left, right);
                case IrCmpKind.GeUn: return Unary(Operator.LogicalNot, Binary(Operator.LessThan, left, right));
                case IrCmpKind.LeUn: return Unary(Operator.LogicalNot, Binary(Operator.GreaterThan, left, right));
            }
        }
        var (op, invert) = branch.Kind switch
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
        var comparison = RenderComparison(left, right, branch.OperandType, op);
        return invert ? Unary(Operator.LogicalNot, comparison) : comparison;
    }

    private static string RenderDts(List<FieldPlan> fields, List<(IrMethod Ir, bool IsExport)> methods, HashSet<IrMethod> iterators)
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
            var result = ir.ReturnMarshal.DtsType;
            if (iterators.Contains(ir) && ir.ReturnType.Args is [var element])
            {
                var wrapper = ir.ReturnType.DefinitionName switch
                {
                    "System.Collections.Generic.IAsyncEnumerable`1" => "AsyncIterable",
                    "System.Collections.Generic.IAsyncEnumerator`1" => "AsyncIterableIterator",
                    "System.Collections.Generic.IEnumerable`1" => "Iterable",
                    _ => "IterableIterator"
                };
                result = $"{wrapper}<{MarshallingTable.For(element).DtsType}>";
            }
            sb.Append("): ").Append(result).Append(";\n");
        }
        return sb.ToString();
    }

    private static ModuleDocument? EmitRuntime(
        AssemblySet set,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        TypeNameFormatter formatter,
        BindingTable bindings,
        IEnumerable<BindingEntry> bindingEntries,
        IEnumerable<string> helperNames,
        ModuleCatalog catalog,
        List<Diagnostic> diagnostics, SourceSymbols? symbols, StructuredMethodPipeline frontend)
    {
        var runtimeCatalog = catalog.Runtime;
        var roots = new SortedSet<string>(helperNames, StringComparer.Ordinal);
        var pending = new Queue<string>(roots);
        var compiled = new SortedDictionary<string, IrMethod>(StringComparer.Ordinal);
        var fields = new HashSet<string>(StringComparer.Ordinal);
        var imports = new ModuleScope(catalog.Outputs.Runtime, catalog, bindings, false, frontend);
        var scope = new IrBuilder.LoweringScope(symbols: symbols);
        while (pending.TryDequeue(out var name))
        {
            if (compiled.ContainsKey(name)) continue;
            if (runtimeCatalog is null || !runtimeCatalog.TryGetMethod(name, out var handle) ||
                (roots.Contains(name) && !runtimeCatalog.IsExport(name)))
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"找不到运行时方法 '{name}' 的 C# 实现或导出。"));
                return null;
            }
            var module = runtimeCatalog.Module;
            var ir = IrBuilder.BuildInScope(set, module, module.Assembly, moduleByType, handle, formatter, bindings, diagnostics, scope);
            if (ir is null) return null;
            compiled.Add(name, ir);

            // Include implicit IL helpers as well as direct C# calls and callback method pointers.
            var dependencies = new SortedSet<string>(StringComparer.Ordinal);
            var externalBindings = new SortedDictionary<string, BindingEntry>(StringComparer.Ordinal);
            var selfHosted = new SortedDictionary<string, BindingEntry>(StringComparer.Ordinal);
            CollectImports(module.OutputPath, ir, imports, externalBindings, selfHosted,
                dependencies, out var types);
            if (types.Count > 0 || imports.HasImports || selfHosted.Count > 0 || externalBindings.Count > 0)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"运行时方法 '{name}' 依赖外部模块、绑定或内部类型。请使用静态模块方法及宿主原语。" +
                    $" types=[{string.Join(", ", types)}] bindings=[{string.Join(", ", externalBindings.Keys)}]" +
                    $" selfHosted=[{string.Join(", ", selfHosted.Keys)}] moduleImports={imports.HasImports}"));
                return null;
            }
            foreach (var op in frontend.Prepare(ir).Sites.Values.SelectMany(static site => site))
            {
                if (op is BoundCall { Target: IrModuleCallTarget call }) dependencies.Add(call.JsName);
                if (op is BoundLoadFunction { InternalTypeJsName: null } pointer) dependencies.Add(pointer.MethodJsName);
                if (op is BoundLoadStaticField { IsInternalTypeField: false } load) fields.Add(load.JsName);
                if (op is BoundStoreStaticField { IsInternalTypeField: false } store) fields.Add(store.JsName);
            }
            foreach (var dependency in dependencies)
                if (!compiled.ContainsKey(dependency)) pending.Enqueue(dependency);
        }

        var output = new ModuleDocument.Builder();
        if (fields.Count > 0)
        {
            var module = runtimeCatalog!.Module;
            var metadata = module.Assembly.Metadata;
            foreach (var handle in metadata.GetTypeDefinition(module.TypeHandle).GetFields())
            {
                var field = metadata.GetFieldDefinition(handle);
                var name = JsNaming.EscapeModuleMember(module.NameOf(handle, metadata.GetString(field.Name)));
                if (!fields.Contains(name)) continue;
                var spec = MarshallingTable.For(field.DecodeSignature(formatter, Instantiation.Empty));
                output.Add(new VariableDeclaration(VariableDeclarationKind.Let, NodeList.From(
                    new VariableDeclarator(new Identifier(name), DefaultValue(spec)))));
            }
            output.BlankLine();
        }
        var separate = false;
        foreach (var binding in bindingEntries.OrderBy(static b => b.RuntimeExport, StringComparer.Ordinal))
        {
            if (separate) output.BlankLine();
            separate = true;
            var asset = ParseJsAsset(binding, diagnostics);
            if (asset is null) return null;
            output.AddAsset(asset, RenderBindingJsDoc(binding));
        }

        foreach (var (name, ir) in compiled)
        {
            if (separate) output.BlankLine();
            separate = true;
            var function = FunctionOf(name, ir.Parameters.Select(static p => p.Name), RenderIrBody(ir, imports, isExport: false));
            output.Add(roots.Contains(name) ? ExportDeclaration(function) : function);
        }
        return output.Build(catalog.Outputs.Runtime);
    }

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
                default:
                    if (c < ' ' || char.IsSurrogate(c) || c is '\u2028' or '\u2029')
                        sb.Append("\\u").Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
                    else sb.Append(c);
                    break;
            }
        }
        return sb.Append('"').ToString();
    }

    private sealed record FieldPlan(string RawName, string JsName, SharpJs.Compiler.Metadata.TypeInfo Type, MarshalSpec Marshal, bool IsPublic, bool IsReadOnly, Expression? Literal, bool IsStruct, string? StructTypeJs)
    {
        public bool IsLiteral => Literal is not null;
    }

    private sealed record InternalFieldPlan(string RawName, string JsName, SharpJs.Compiler.Metadata.TypeInfo Type, bool IsStruct, Expression InitExpression);

    private sealed record ModuleEmitPlan(
        string ModulePath,
        List<FieldPlan> Fields,
        List<(IrMethod Ir, bool IsExport)> Methods,
        IrMethod? Cctor,
        ModuleScope Imports,
        SortedSet<string> TypeImports,
        HashSet<string> CctorFieldReads,
        bool HasTopLevelAwait);
}
