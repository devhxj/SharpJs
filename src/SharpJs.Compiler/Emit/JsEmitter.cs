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
public static partial class JsEmitter
{
    public static ImmutableArray<EmittedFile> Emit(
        AssemblySet set,
        ReachabilityResult reachability,
        TypeNameFormatter formatter,
        BindingTable bindings,
        List<Diagnostic> diagnostics,
        IReadOnlySet<string>? topLevelAwaitModules = null)
        => EmitCore(set, reachability, formatter, bindings, diagnostics, topLevelAwaitModules, out _);

    internal static ImmutableArray<EmittedFile> EmitCore(
        AssemblySet set, ReachabilityResult reachability, TypeNameFormatter formatter,
        BindingTable bindings, List<Diagnostic> diagnostics, IReadOnlySet<string>? topLevelAwaitModules,
        out ImmutableArray<ModuleDependency> dependencies, bool sourceMap = false)
    {
        using var symbols = sourceMap ? new SourceSymbols(diagnostics) : null;
        var moduleByType = new Dictionary<(int Assembly, int Type), ModuleRecord>();
        foreach (var module in reachability.Modules)
            moduleByType[(set.IndexOf(module.Assembly), module.TypeToken)] = module;

        var runtimeCatalog = RuntimeModuleCatalog.TryLoad(set, formatter, diagnostics);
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
                if (JsNaming.TryValidateModulePath(path, out var normalized, out _))
                    tlaPaths.Add(normalized);
        }

        foreach (var module in reachability.Modules.OrderBy(static m => JsNaming.NormalizePosix(m.OutputPath), StringComparer.Ordinal))
        {
            if (string.IsNullOrEmpty(module.OutputPath)) continue;
            var normalizedPath = JsNaming.NormalizePosix(module.OutputPath);
            var isTla = tlaPaths.Contains(normalizedPath);
            var plan = PlanModule(set, module, normalizedPath, isTla, moduleByType, reachedPrivateMethods, formatter, bindings, usedBindings, usedSelfHosted, usedHelpers, diagnostics, symbols, reachability.HasExceptionFilters);
            if (plan is null) continue;
            modulePlans.Add(plan);
        }

        var internalExportsByModule = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        foreach (var plan in modulePlans)
            plan.Imports.CollectRequiredExports(internalExportsByModule);

        var internalTypes = CollectInternalTypes(set, reachability, moduleByType, formatter, bindings);
        if (internalTypes.Count > 0 && EmitInternalTypes(set, internalTypes, moduleByType, reachedPrivateMethods,
            formatter, bindings, usedBindings, usedSelfHosted, usedHelpers, internalExportsByModule, diagnostics, symbols, reachability.HasExceptionFilters) is { } types)
            documents.Add(types);

        if (usedSelfHosted.Count > 0 && EmitSelfHostedBindings(set, moduleByType, formatter, bindings,
            usedBindings, usedSelfHosted, usedHelpers, internalExportsByModule, diagnostics, symbols, reachability.HasExceptionFilters) is { } bindingsModule)
            documents.Add(bindingsModule);

        foreach (var plan in modulePlans)
        {
            internalExportsByModule.TryGetValue(plan.ModulePath, out var requiredExports);
            documents.Add(BuildModule(plan, requiredExports));
        }
        if ((usedBindings.Count > 0 || usedHelpers.Count > 0) && EmitRuntime(set, moduleByType, formatter,
            bindings, usedBindings.Values, usedHelpers, runtimeCatalog, diagnostics, symbols) is { } runtime)
            documents.Add(runtime);

        // Analyze the final ESTree modules before serializing any JavaScript or declarations.
        dependencies = ModuleGraph.Analyze(documents, diagnostics);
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
            files.Add(new EmittedFile(DtsPathFor(plan.ModulePath), RenderDts(plan.Fields, plan.Methods)));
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

    private static ModuleDocument? EmitInternalTypes(
        AssemblySet set,
        List<ReachedType> types,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        ILookup<(LoadedAssembly, MethodDefinitionHandle), ReachedMethod> reachedPrivateMethods,
        TypeNameFormatter formatter,
        BindingTable bindings,
        SortedDictionary<string, BindingEntry> usedBindings,
        SortedDictionary<string, BindingEntry> usedSelfHosted,
        SortedSet<string> usedHelpers,
        Dictionary<string, SortedSet<string>> internalExportsByModule,
        List<Diagnostic> diagnostics, SourceSymbols? symbols, bool hasFilters)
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
        var moduleImports = new ModuleImports(TypePlan.InternalTypesModulePath, hasFilters);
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
                if (isVt && TypePlan.TryResolve(set, asm, fType, out var fAsm, out var fDef))
                    initExpr = NewExpressionOf(TypePlan.InternalTypeJsName(fAsm, fDef, fType.Args));
                else
                    initExpr = DefaultValue(MarshallingTable.For(fType));
                var plan = new InternalFieldPlan(name, f.Attributes.HasFlag(FieldAttributes.Static) ? TypePlan.MangledStaticFieldName(name) : TypePlan.MangledInstanceFieldName(name), fType, isVt, initExpr);
                if (f.Attributes.HasFlag(FieldAttributes.Static)) staticFields.Add(plan);
                else instanceFields.Add(plan);
            }

            instanceFields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            staticFields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));

            var displayTag = typeArgs.IsEmpty ? asm.TypeName(type.Handle) : asm.TypeName(type.Handle) + "<" + string.Join(", ", typeArgs.Select(static a => a.Display)) + ">";
            var members = new List<Node>
            {
                FieldOf("$type", Literal(displayTag), isStatic: false),
                FieldOf("$types", new ArrayExpression(NodeList.From<Expression?>(typeTags.Select(static t => (Expression?)Literal(t)).ToArray())), isStatic: false),
            };
            foreach (var sf in staticFields)
                members.Add(FieldOf(sf.JsName, sf.InitExpression, isStatic: true));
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

                    CollectImports(TypePlan.InternalTypesModulePath, ir, runtimeImports, moduleImports, bindings, usedBindings, usedSelfHosted, usedHelpers, out _, isCctor ? initializerReads : null);

                    if (isCctor)
                    {
                        var arrow = new ArrowFunctionExpression(NodeList.Empty<Node>(), RenderIrBody(ir, moduleImports, isExport: false), expression: false, async: false);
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

                    members.Add(MethodOf(ir.JsName, jsParamNames, RenderIrBody(ir, moduleImports, isExport: false), isStatic: !ir.IsInstance));

                    // Emit alias for explicit interface implementations (e.g. IFoo.Method -> Method__).
                    var dot = rawName.LastIndexOf('.');
                    if (dot > 0 && !isCtor && !isCctor && ir.IsInstance)
                    {
                        var shortName = rawName[(dot + 1)..];
                        var alias = TypePlan.MangledMethodName(shortName, sig, mInst.MethodArgs);
                        if (alias != ir.JsName)
                        {
                            var aliasBody = BodyOf([new ReturnStatement(Invoke(Member(new ThisExpression(), ir.JsName), jsParamNames.Select(static n => (Expression)new Identifier(n)).ToArray()))]);
                            members.Add(MethodOf(alias, jsParamNames, aliasBody, isStatic: false));
                        }
                    }
                }
            }

            typeStatements.Add(ExportDeclaration(ClassOf(
                jsClass,
                hasBase ? TypePlan.InternalTypeJsName(baseAsm, baseDef, baseArgs) : null,
                members)));
        }

        if (failed) return null;

        var output = new ModuleDocument.Builder();
        WriteRuntimeImports(output, TypePlan.InternalTypesModulePath, runtimeImports);
        moduleImports.CollectRequiredExports(internalExportsByModule);
        moduleImports.WriteImports(output);
        var separate = runtimeImports.Count > 0 || moduleImports.HasImports;
        foreach (var statement in typeStatements)
        {
            if (separate) output.BlankLine();
            output.Add(statement);
            separate = true;
        }
        return output.Build(TypePlan.InternalTypesModulePath, initializerReads);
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
        List<Diagnostic> diagnostics, SourceSymbols? symbols, bool hasFilters)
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
            var name = metadata.GetString(field.Name);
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
            var isExport = method.Attributes.HasFlag(MethodAttributes.Public) && method.Attributes.HasFlag(MethodAttributes.Static);
            if (isExport)
            {
                var jsName = JsNaming.EscapeModuleMember(rawName);
                var sigText = assembly.MethodDisplayName(handle, formatter, Instantiation.Empty);
                ReserveMember(jsName, sigText);
                methodsToEmit.Add((handle, rawName, jsName, Instantiation.Empty, true));
                continue;
            }

            var token = MetadataTokens.GetToken(handle);
            foreach (var rm in reachedPrivateMethods[(assembly, handle)])
            {
                if (!emittedPrivateKeys.Add($"{token:X8}|{rm.Inst.Key}")) continue;
                var jsName = TypePlan.ModuleMethodName(assembly, handle, rawName, rm.Inst.MethodArgs, formatter);
                ReserveMember(jsName, rm.DisplayName);
                methodsToEmit.Add((handle, rawName, jsName, rm.Inst, false));
            }
        }

        if (hasOverloadError) return null;
        methodsToEmit.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));

        var runtimeImports = new SortedSet<string>(StringComparer.Ordinal);
        var moduleImports = new ModuleImports(modulePath, hasFilters);
        foreach (var field in fields) moduleImports.Reserve(field.JsName);
        foreach (var entry in methodsToEmit) moduleImports.Reserve(entry.JsName);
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

        var scope = new IrBuilder.LoweringScope(memberNames.Keys.ToHashSet(StringComparer.Ordinal), symbols: symbols);
        IrMethod? cctorIr = null;
        if (cctorHandle is { } ch)
        {
            cctorIr = IrBuilder.BuildInScope(set, module, assembly, moduleByType, ch, formatter, bindings, diagnostics, scope);
            if (cctorIr is null) return null;
            CollectImports(modulePath, cctorIr, runtimeImports, moduleImports, bindings, usedBindings, usedSelfHosted, usedHelpers, out var cctorTypes, cctorFieldReads);
            foreach (var ti in cctorTypes) typeImports.Add(ti);
        }

        foreach (var entry in methodsToEmit)
        {
            var ir = IrBuilder.BuildInScope(set, module, assembly, moduleByType, entry.Handle, formatter, bindings, diagnostics, scope, entry.Inst);
            if (ir is null) return null;
            CollectImports(modulePath, ir, runtimeImports, moduleImports, bindings, usedBindings, usedSelfHosted, usedHelpers, out var mTypes);
            foreach (var ti in mTypes) typeImports.Add(ti);
            loweredMethods.Add((ir, entry.IsExport));
        }

        return new ModuleEmitPlan(modulePath, fields, loweredMethods, cctorIr, runtimeImports, moduleImports, typeImports, cctorFieldReads, hasTopLevelAwait);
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
        List<Diagnostic> diagnostics, SourceSymbols? symbols, bool hasFilters)
    {
        var compiled = new SortedDictionary<string, (BindingEntry Entry, IrMethod Ir)>(StringComparer.Ordinal);
        var queue = new Queue<BindingEntry>(usedSelfHosted.Values);
        var queued = new HashSet<string>(usedSelfHosted.Keys, StringComparer.Ordinal);
        var runtimeImports = new SortedSet<string>(StringComparer.Ordinal);
        var moduleImports = new ModuleImports(BindingTable.SelfHostedModulePath, hasFilters);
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

        var output = new ModuleDocument.Builder();
        WriteRuntimeImports(output, BindingTable.SelfHostedModulePath, runtimeImports);
        if (typeImports.Count > 0)
            WriteImport(output, "./" + TypePlan.InternalTypesModulePath, typeImports);
        moduleImports.CollectRequiredExports(internalExportsByModule);
        moduleImports.WriteImports(output);
        var separate = runtimeImports.Count > 0 || typeImports.Count > 0 || moduleImports.HasImports;
        foreach (var (exportName, (entry, ir)) in compiled)
        {
            if (separate) output.BlankLine();
            separate = true;
            var function = FunctionOf(exportName, ir.Parameters.Select(static p => p.Name), RenderIrBody(ir, moduleImports, isExport: false));
            output.Add(ExportDeclaration(function), RenderBindingJsDoc(entry, ir));
        }
        return output.Build(BindingTable.SelfHostedModulePath);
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
        foreach (var parameter in ir.Parameters) moduleImports.Reserve(parameter.Name);

        void UseHelper(string name)
        {
            runtimeImports.Add(name);
            usedHelpers.Add(name);
        }

        foreach (var local in ir.Locals)
            if (local.StructInitJsType is { } initType)
                typeImports.Add(initType);

        if (!ir.ExceptionRegions.IsDefaultOrEmpty &&
            ir.ExceptionRegions.Any(static r => r.Kind == ExceptionRegionKind.Catch && r.CatchTypeTag is not null))
            UseHelper("__sjs_isInst");

        if (!ir.ExceptionRegions.IsDefaultOrEmpty)
        {
            // The import list and the emitted body must agree on native vs fallback handling.
            var plan = PlanExceptionScopes(ir, moduleImports.HasFilters);
            moduleImports.ExceptionPlans.Add(ir, plan);
            if (moduleImports.HasFilters && (plan is null || plan.Register))
            {
                UseHelper("__sjs_enterHandler");
                UseHelper("__sjs_leaveHandler");
                if (plan is not null) UseHelper("__sjs_matchHandler");
            }
            if (plan is { SearchBeforeCleanup: true })
            {
                UseHelper("__sjs_beforeUnwind");
                UseHelper("__sjs_resumeUnwind");
            }
        }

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
                        moduleImports.AddPeer(r.FromModulePath, r.JsName);
                        if (r.SetterName is { } setter)
                            moduleImports.AddPeer(r.FromModulePath, setter);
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
                        moduleImports.AddPeer(target, name);
                        cctorFieldReads?.Add(target);
                        break;
                    case IrStoreStaticField { IsCrossModule: true, FromModulePath: { } target, FieldName: var name }:
                        moduleImports.AddPeer(target, JsNaming.SetterName(name));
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
                                moduleImports.AddNamed(JsNaming.RelativeSpecifier(fromModulePath, BindingTable.SelfHostedModulePath), binding.RuntimeExport);
                            usedSelfHosted.TryAdd(binding.RuntimeExport, binding);
                        }
                        else
                        {
                            runtimeImports.Add(binding.RuntimeExport);
                            usedBindings.TryAdd(binding.RuntimeExport, binding);
                            if (binding.HelperDependencies is { Length: > 0 } deps)
                                usedHelpers.UnionWith(deps);
                        }
                        break;
                    case IrCall { Target: IrImportCallTarget imp }:
                        if (imp.ModuleSpecifier == BindingTable.RuntimeModulePath)
                        {
                            runtimeImports.Add(imp.ExportName);
                            if (imp.ExportName.StartsWith("__sjs_", StringComparison.Ordinal))
                                UseHelper(imp.ExportName);
                            else if (bindings.TryGetByExport(imp.ExportName, out var prim))
                            {
                                usedBindings.TryAdd(prim.RuntimeExport, prim);
                                if (prim.HelperDependencies is { Length: > 0 } primDeps)
                                    usedHelpers.UnionWith(primDeps);
                            }
                            else UseHelper(imp.ExportName);
                        }
                        else
                        {
                            moduleImports.AddNamed(imp.ModuleSpecifier, imp.ExportName);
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

    // Keep module paths and export names separate from URL-encoded specifiers and local aliases.
    private sealed class ModuleImports(string fromModulePath, bool hasFilters = false)
    {
        public bool HasFilters { get; } = hasFilters;
        public Dictionary<IrMethod, ExceptionPlan?> ExceptionPlans { get; } = new(ReferenceEqualityComparer.Instance);
        private readonly SortedDictionary<string, SortedSet<string>> _imports = new(StringComparer.Ordinal);
        private readonly Dictionary<string, SortedSet<string>> _peerExports = new(StringComparer.Ordinal);
        private readonly Dictionary<(string Specifier, string Export), string> _locals = new();
        private readonly HashSet<string> _usedNames = new(StringComparer.Ordinal);

        public bool HasImports => _imports.Count > 0;

        public void Reserve(string name) => _usedNames.Add(name);

        public void AddNamed(string specifier, string symbol)
        {
            if (!_imports.TryGetValue(specifier, out var symbols))
                _imports[specifier] = symbols = new SortedSet<string>(StringComparer.Ordinal);
            symbols.Add(symbol);
        }

        // Allocate only after declarations and parameters have been reserved.
        public string Local(string specifier, string symbol)
        {
            if (_locals.TryGetValue((specifier, symbol), out var existing)) return existing;
            var stem = JsNaming.HashName(specifier + "\0" + symbol);
            var alias = stem;
            for (var suffix = 1; !_usedNames.Add(alias); suffix++)
                alias = stem + "$" + suffix.ToString(CultureInfo.InvariantCulture);
            _locals.Add((specifier, symbol), alias);
            return alias;
        }

        public string SelfHostedMember(string symbol) =>
            fromModulePath == BindingTable.SelfHostedModulePath ? symbol
                : Local(JsNaming.RelativeSpecifier(fromModulePath, BindingTable.SelfHostedModulePath), symbol);

        public string ModuleMember(string? target, string symbol) => target is null
            ? symbol : Local(JsNaming.RelativeSpecifier(fromModulePath, target), symbol);

        public void AddPeer(string target, string symbol)
        {
            if (!_peerExports.TryGetValue(target, out var exports))
                _peerExports[target] = exports = new SortedSet<string>(StringComparer.Ordinal);
            exports.Add(symbol);
            AddNamed(JsNaming.RelativeSpecifier(fromModulePath, target), symbol);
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

        public void WriteImports(ModuleDocument.Builder output)
        {
            foreach (var (specifier, symbols) in _imports)
            {
                var named = symbols.Select(exported =>
                {
                    Expression exportName = exported.Length > 0 && !char.IsAsciiDigit(exported[0]) &&
                        exported.All(static c => char.IsAsciiLetterOrDigit(c) || c is '_' or '$')
                        ? new Identifier(exported)
                        : Literal(exported);
                    return new ImportSpecifier(exportName, new Identifier(Local(specifier, exported)));
                });
                WriteImport(output, specifier, named);
            }
        }
    }

    private static ModuleDocument BuildModule(ModuleEmitPlan plan, SortedSet<string>? requiredExports)
    {
        var output = new ModuleDocument.Builder();
        var exportedSymbols = new HashSet<string>(StringComparer.Ordinal);
        WriteRuntimeImports(output, plan.ModulePath, plan.RuntimeImports);
        if (plan.TypeImports.Count > 0)
            WriteImport(output, JsNaming.RelativeSpecifier(plan.ModulePath, TypePlan.InternalTypesModulePath), plan.TypeImports);
        plan.Imports.WriteImports(output);
        var hasImports = plan.RuntimeImports.Count > 0 || plan.TypeImports.Count > 0 || plan.Imports.HasImports;
        if (hasImports) output.BlankLine();

        foreach (var field in plan.Fields)
        {
            Expression init = field.Literal ?? (field.StructTypeJs is { } stj
                ? NewExpressionOf(stj)
                : DefaultValue(field.Marshal));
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
                    ? Helper("__sjs_clone", new Identifier("$v"))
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
            var function = FunctionOf(ir.JsName, ir.Parameters.Select(static p => p.Name), RenderIrBody(ir, plan.Imports, isExport));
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

    private static FunctionBody RenderIrBody(IrMethod ir, ModuleImports imports, bool isExport)
    {
        var w = new StatementBuilder();
        if (isExport)
        {
            foreach (var p in ir.Parameters)
            {
                if (p.Marshal.Kind is ValueKind.Char or ValueKind.Int32 or ValueKind.UInt32 or ValueKind.Int64 or ValueKind.UInt64 or ValueKind.NativeInt or ValueKind.NativeUInt or ValueKind.Float32)
                    w.Add(new NonSpecialExpressionStatement(Assign(new Identifier(p.Name), WrapInboundExpr(new Identifier(p.Name), p.Marshal))));
            }
        }

        if (ir.IsSingleBlock && ir.Locals.IsEmpty && TryRenderExpressionReturn(w, ir, isExport))
            return BodyOf(w.Items);

        foreach (var local in ir.Locals)
        {
            Expression init = local.StructInitJsType is { } stj
                ? NewExpressionOf(stj)
                : DefaultValue(local.Marshal);
            w.Add(new VariableDeclaration(
                VariableDeclarationKind.Let,
                NodeList.From(new[] { new VariableDeclarator(new Identifier("l" + local.Index), init) })));
        }
        for (var s = 0; s < ir.MaxStackSlots; s++)
            w.Add(new VariableDeclaration(
                VariableDeclarationKind.Let,
                NodeList.From(new[] { new VariableDeclarator(new Identifier("s" + s), null) })));

        if (ir.IsSingleBlock)
        {
            var block = ir.Blocks[0];
            RenderOperations(w, block, imports);
            if (!BlockOpTerminates(block))
                RenderTerminator(w, block.Terminator, ir.ReturnMarshal, isExport, inDispatcher: false, blockOffsetById: null);
        }
        else if (!ir.ExceptionRegions.IsDefaultOrEmpty)
        {
            if (imports.ExceptionPlans[ir] is { } plan)
                RenderExceptionScopes(w, ir, imports, isExport, plan);
            else
                foreach (var statement in RenderExceptionDispatcherAst(ir, imports, isExport))
                    w.Add(statement);
        }
        else if (!TryRenderStructured(w, ir, imports, isExport))
        {
            w.Add(new VariableDeclaration(
                VariableDeclarationKind.Let,
                NodeList.From(new[] { new VariableDeclarator(new Identifier("$pc"), Integer(0)) })));
            var cases = new List<SwitchCase>(ir.Blocks.Length);
            foreach (var block in ir.Blocks)
            {
                var caseWriter = new StatementBuilder();
                RenderOperations(caseWriter, block, imports);
                if (!BlockOpTerminates(block))
                    RenderTerminator(caseWriter, block.Terminator, ir.ReturnMarshal, isExport, inDispatcher: true, blockOffsetById: null);
                cases.Add(new SwitchCase(Integer(block.Id), NodeList.From<Statement>(Block([.. caseWriter.Items]))));
            }
            w.Add(new WhileStatement(
                new BooleanLiteral(true, "true"),
                Block(new SwitchStatement(new Identifier("$pc"), NodeList.From(cases)))));
        }
        return BodyOf(w.Items);
    }

    private static bool BlockOpTerminates(IrBlock block) =>
        block.Ops.Length > 0 && block.Ops[^1] is IrThrow or IrRethrow or IrEndFinally or IrEndFilter;

    private static void RenderOperations(StatementBuilder w, IrBlock block, ModuleImports imports, bool nativeExceptions = false)
    {
        for (var i = 0; i < block.Ops.Length; i++)
        {
            w.Origin = block.Origins?[i];
            switch (block.Ops[i])
            {
                case IrLoadException load when nativeExceptions:
                    w.Result(load.Slot, new Identifier(CaughtException));
                    break;
                case IrRethrow when nativeExceptions:
                    w.Add(new ThrowStatement(new Identifier(CaughtException)));
                    break;
                case IrEndFinally when nativeExceptions:
                    break;
                case IrEndFilter filter when nativeExceptions:
                    w.Add(new ReturnStatement(Slot(filter.ValueSlot)));
                    break;
                default:
                    RenderOp(w, block.Ops[i], imports);
                    break;
            }
        }
        w.Origin = block.TerminatorOrigin;
    }

    private static void RenderOp(StatementBuilder w, IrOp op, ModuleImports imports)
    {
        switch (op)
        {
            case IrLoadConst c:
                w.Result(c.Slot, Constant(c.Value));
                break;
            case IrLoadArg a:
                w.Result(a.Slot, a.ArgName == "this" ? new ThisExpression() : new Identifier(a.ArgName), a.NeedsClone);
                break;
            case IrStoreArg a:
                w.Add(new NonSpecialExpressionStatement(new AssignmentExpression(Operator.Assignment, new Identifier(a.ArgName), a.NeedsClone ? Helper("__sjs_clone", Slot(a.SourceSlot)) : Slot(a.SourceSlot))));
                break;
            case IrLoadLocal l:
                w.Result(l.Slot, new Identifier("l" + l.Index), l.NeedsClone);
                break;
            case IrStoreLocal l:
                w.Add(new NonSpecialExpressionStatement(new AssignmentExpression(Operator.Assignment, new Identifier("l" + l.Index), l.NeedsClone ? Helper("__sjs_clone", Slot(l.SourceSlot)) : Slot(l.SourceSlot))));
                break;
            case IrMakeRef r:
            {
                var getter = new ArrowFunctionExpression(NodeList.Empty<Node>(), ReferenceTargetExpression(r.Target), expression: true, async: false);
                Expression assigned = r.NeedsClone
                    ? Helper("__sjs_clone", new Identifier("$v"))
                    : CoerceForField(new Identifier("$v"), r.Marshal);
                var setterBody = new FunctionBody(
                    NodeList.From<Statement>(new NonSpecialExpressionStatement(Assign(ReferenceTargetExpression(r.Target), assigned))),
                    strict: false);
                var setter = new ArrowFunctionExpression(NodeList.From<Node>(new Identifier("$v")), setterBody,
                    expression: false, async: false);
                w.Result(r.Slot, Helper("__sjs_ref", getter, setter));
                break;
            }
            case IrMakeModuleFieldRef r:
            {
                var getter = new ArrowFunctionExpression(
                    NodeList.Empty<Node>(),
                    new Identifier(imports.ModuleMember(r.FromModulePath, r.JsName)),
                    expression: true,
                    async: false);
                var setter = r.SetterName is { } name
                    ? (Expression)new Identifier(imports.ModuleMember(r.FromModulePath, name))
                    : new Identifier("undefined");
                w.Result(r.Slot, Helper("__sjs_ref", getter, setter));
                break;
            }
            case IrMakeFieldRef mf:
            {
                // Capture receiver into a block-scoped const so chained ldflda reusing the same slot never self-references.
                Expression receiver = mf.ReceiverIsByRef
                    ? Invoke(Member(Slot(mf.ObjectSlot), "get"))
                    : mf.ReceiverIsValueType ? Slot(mf.ObjectSlot) : Helper("__sjs_nullCheck", Slot(mf.ObjectSlot));
                var getter = new ArrowFunctionExpression(
                    NodeList.Empty<Node>(),
                    Member(new Identifier("$r"), mf.FieldJsName),
                    expression: true,
                    async: false);
                var setterBody = new FunctionBody(
                    NodeList.From<Statement>(new NonSpecialExpressionStatement(
                        Assign(Member(new Identifier("$r"), mf.FieldJsName), mf.FieldIsStruct
                            ? Helper("__sjs_clone", new Identifier("v"))
                            : CoerceForField(new Identifier("v"), mf.Marshal)))),
                    strict: false);
                var setter = new ArrowFunctionExpression(
                    NodeList.From<Node>(new Identifier("v")),
                    setterBody,
                    expression: false,
                    async: false);
                var reference = new VariableDeclaration(
                    VariableDeclarationKind.Const,
                    NodeList.From(new VariableDeclarator(new Identifier("$r"), receiver)));
                var assign = new NonSpecialExpressionStatement(
                    Assign(Slot(mf.Slot), Helper("__sjs_ref", getter, setter)));
                var block = new NestedBlockStatement(
                    NodeList.From<Statement>(reference, assign));
                w.Add(block);
                break;
            }
            case IrLoadIndirect l:
                w.Result(l.Slot, Invoke(Member(Slot(l.RefSlot), "get")), l.NeedsClone);
                break;
            case IrStoreIndirect s:
                w.Add(new NonSpecialExpressionStatement(
                    Invoke(Member(Slot(s.RefSlot), "set"), s.NeedsClone
                        ? Helper("__sjs_clone", Slot(s.ValueSlot))
                        : CoerceForField(Slot(s.ValueSlot), s.Marshal))));
                break;
            case IrCopy c:
                w.Result(c.Slot, Slot(c.SourceSlot));
                break;
            case IrLoadStaticField f:
                Expression sfExpr = f.IsInternalTypeField
                    ? Member(new Identifier(f.InternalTypeJsName!), f.JsName)
                    : new Identifier(imports.ModuleMember(f.FromModulePath, f.JsName));
                w.Result(f.Slot, sfExpr, f.NeedsClone);
                break;
            case IrStoreStaticField f:
                Expression fv = f.NeedsClone ? Helper("__sjs_clone", Slot(f.SourceSlot)) : CoerceForField(Slot(f.SourceSlot), f.FieldMarshal);
                if (f.IsInternalTypeField)
                    w.Add(new NonSpecialExpressionStatement(
                        Assign(Member(new Identifier(f.InternalTypeJsName!), f.JsName), fv)));
                else if (f.FromModulePath is { } target)
                    w.Add(new NonSpecialExpressionStatement(
                        Invoke(new Identifier(imports.ModuleMember(target, JsNaming.SetterName(f.FieldName))), Slot(f.SourceSlot))));
                else
                    w.Add(new NonSpecialExpressionStatement(Assign(new Identifier(f.JsName), fv)));
                break;
            case IrLoadField f:
                Expression lRecv = f.ReceiverIsByRef
                    ? Invoke(Member(Slot(f.ObjectSlot), "get"))
                    : f.ReceiverIsValueType ? Slot(f.ObjectSlot) : Helper("__sjs_nullCheck", Slot(f.ObjectSlot));
                w.Result(f.Slot, Member(lRecv, f.FieldJsName), f.NeedsClone);
                break;
            case IrStoreField f:
                Expression sRecv = f.ReceiverIsByRef
                    ? Invoke(Member(Slot(f.ObjectSlot), "get"))
                    : f.ReceiverIsValueType ? Slot(f.ObjectSlot) : Helper("__sjs_nullCheck", Slot(f.ObjectSlot));
                Expression wVal = f.NeedsClone ? Helper("__sjs_clone", Slot(f.ValueSlot)) : CoerceForField(Slot(f.ValueSlot), f.FieldMarshal);
                w.Add(new NonSpecialExpressionStatement(Assign(Member(sRecv, f.FieldJsName), wVal)));
                break;
            case IrNewObj n:
                w.Result(n.Slot,
                    Invoke(Member(new Identifier(n.TypeJsName), n.FactoryName), n.ArgSlots.Select(static slot => (Expression)Slot(slot)).ToArray()));
                break;
            case IrInitObj i:
                if (i.IsRefCell)
                    w.Add(new NonSpecialExpressionStatement(
                        Invoke(Member(Slot(i.TargetSlot), "set"),
                            new NewExpression(new Identifier(i.TypeJsName), NodeList.Empty<Expression>()))));
                else
                    w.Result(i.TargetSlot, new NewExpression(new Identifier(i.TypeJsName), NodeList.Empty<Expression>()));
                break;
            case IrBox b:
                w.Result(b.Slot, Helper("__sjs_box", Literal(b.TypeTag), Slot(b.SourceSlot), new BooleanLiteral(b.IsValueType, b.IsValueType ? "true" : "false")));
                break;
            case IrUnboxAny u:
                w.Result(u.Slot, Helper("__sjs_unboxAny", Slot(u.SourceSlot), Literal(u.TypeTag), new BooleanLiteral(u.IsValueType, u.IsValueType ? "true" : "false")));
                break;
            case IrIsInst ii:
                w.Result(ii.Slot, Helper("__sjs_isInst", Slot(ii.SourceSlot), Literal(ii.TypeTag)));
                break;
            case IrCastClass cc:
                w.Result(cc.Slot, Helper("__sjs_castClass", Slot(cc.SourceSlot), Literal(cc.TypeTag)));
                break;
            case IrBinary b:
                w.Result(b.Slot, RenderBinary(b, Slot(b.LeftSlot), Slot(b.RightSlot)));
                break;
            case IrUnary u:
                w.Result(u.Slot, RenderUnary(u, Slot(u.SourceSlot)));
                break;
            case IrConv cv:
                w.Result(cv.Slot, RenderConv(cv, Slot(cv.SourceSlot)));
                break;
            case IrThrow t:
                w.Add(new ThrowStatement(Slot(t.ExceptionSlot)));
                break;
            case IrLoadException le:
                w.Result(le.Slot, new Identifier("$ex"));
                break;
            case IrNewException ne:
            {
                Expression msgExpr = ne.MessageSlot is { } ms ? Slot(ms) : Null();
                Expression innerExpr = ne.InnerSlot is { } ins ? Slot(ins) : Null();
                w.Result(ne.Slot, Helper("__sjs_newEx", Literal(ne.TypeName), msgExpr, innerExpr));
                break;
            }
            case IrGetExceptionMessage gm:
                w.Result(gm.Slot, Helper("__sjs_exMessage", Slot(gm.ExceptionSlot)));
                break;
            case IrGetExceptionInner gi:
                w.Result(gi.Slot, Helper("__sjs_exInner", Slot(gi.ExceptionSlot)));
                break;
            case IrRethrow:
                w.Add(new ThrowStatement(Member(
                    new MemberExpression(new Identifier("$handlerEx"),
                        Binary(Operator.Subtraction, Member(new Identifier("$handlerEx"), "length"), Integer(1)),
                        computed: true, optional: false), "ex")));
                break;
            case IrEndFinally:
                w.Add(new NonSpecialExpressionStatement(Helper("$endFinally")));
                break;
            case IrEndFilter ef:
                w.Add(new NonSpecialExpressionStatement(Helper("$endFilter", Slot(ef.ValueSlot))));
                break;
            case IrCall c:
                w.Result(c.ResultSlot, RenderCall(c, imports), c.CloneReturn);
                break;
            case IrRuntimeCall rc:
            {
                w.Result(rc.ResultSlot, Helper(rc.HelperName, rc.ArgSlots.Select(Slot).ToArray()), rc.CloneReturn);
                break;
            }
            case IrLoadFunction lf:
            {
                if (lf.IsVirtual && lf.VirtualReceiverSlot is { } vr)
                    w.Result(null, Helper("__sjs_nullCheck", Slot(vr)));
                w.Result(lf.Slot, FunctionPointer(lf, imports));
                break;
            }
            case IrNewDelegate nd:
                w.Result(nd.Slot, Helper("__sjs_delCreate", Slot(nd.TargetSlot),
                    Member(Slot(nd.FnSlot), "fn"), Member(Slot(nd.FnSlot), "key"), Literal(nd.TypeTag)));
                break;
            case IrInvokeDelegate id:
            {
                var callee = Helper("__sjs_nullCheck", Slot(id.DelegateSlot));
                var call = Invoke(callee, id.ArgSlots.Select(static slot => (Expression)Slot(slot)).ToArray());
                w.Result(id.ResultSlot, id.CloneReturn ? Helper("__sjs_clone", call) : call, clone: false);
                break;
            }
            case IrNewArray na:
            {
                Expression ctor = na.TypedArrayCtor is { } ctorName ? new Identifier(ctorName) : Null();
                Expression factory = na.StructTypeJs is { } structType
                    ? new ArrowFunctionExpression(NodeList.Empty<Node>(),
                        new NewExpression(new Identifier(structType), NodeList.Empty<Expression>()), expression: true, async: false)
                    : Null();
                w.Result(na.Slot, Helper("__sjs_newArr", ctor, Slot(na.LengthSlot), Literal(na.ElemTypeTag), factory));
                break;
            }
            case IrArrayLength al:
                w.Result(al.Slot, Helper("__sjs_arrLen", Slot(al.ArraySlot)));
                break;
            case IrLoadElem le:
            {
                Expression raw = Helper("__sjs_arrGet", Slot(le.ArraySlot), Slot(le.IndexSlot),
                    new BooleanLiteral(le.CloneStruct, le.CloneStruct ? "true" : "false"));
                Expression value = le.CoerceKind switch
                {
                    "i1" => Binary(Operator.RightShift, Binary(Operator.LeftShift, raw, Integer(24)), Integer(24)),
                    "u1" => Binary(Operator.BitwiseAnd, raw, Integer(255)),
                    "i2" => Binary(Operator.RightShift, Binary(Operator.LeftShift, raw, Integer(16)), Integer(16)),
                    "u2" => Binary(Operator.BitwiseAnd, raw, Integer(65535)),
                    "i4" => Binary(Operator.BitwiseOr, raw, Integer(0)),
                    "i64" => BigIntMethod("asIntN", Integer(64), raw),
                    "f32" => MathMethod("fround", raw),
                    _ => raw,
                };
                w.Result(le.Slot, value);
                break;
            }
            case IrStoreElem se:
            {
                Expression valExpr = se.CloneStruct ? Slot(se.ValueSlot) : CoerceForField(Slot(se.ValueSlot), se.Marshal);
                w.Add(new NonSpecialExpressionStatement(Helper("__sjs_arrSet", Slot(se.ArraySlot), Slot(se.IndexSlot), valExpr,
                    new BooleanLiteral(se.CloneStruct, se.CloneStruct ? "true" : "false"))));
                break;
            }
            case IrArrayElemRef ae:
                w.Result(ae.Slot, Helper("__sjs_arrElemRef", Slot(ae.ArraySlot), Slot(ae.IndexSlot),
                    new BooleanLiteral(ae.CloneStruct, ae.CloneStruct ? "true" : "false")));
                break;
        }
    }

    private static void RenderTerminator(StatementBuilder w, IrTerminator terminator, MarshalSpec returnMarshal, bool isExport, bool inDispatcher, IReadOnlyDictionary<int, int>? blockOffsetById)
    {
        switch (terminator)
        {
            case IrReturn { ValueSlot: null }:
                w.Add(new ReturnStatement(null));
                break;
            case IrReturn { ValueSlot: { } v }:
                Expression value = inDispatcher ? Slot(v) : w.ReturnValue(v);
                if (isExport) value = WrapOutbound(value, returnMarshal);
                w.Add(new ReturnStatement(value));
                break;
            case IrJump j when inDispatcher:
                w.Pc(Integer(j.TargetBlockId));
                w.Add(new BreakStatement(null));
                break;
            case IrLeave l when inDispatcher:
                var targetOff = blockOffsetById is not null && blockOffsetById.TryGetValue(l.TargetBlockId, out var off) ? off : 0;
                w.Add(new NonSpecialExpressionStatement(
                    Helper("$leave", Integer(l.TargetBlockId), Integer(targetOff), Integer(l.LeaveOffset))));
                w.Add(new BreakStatement(null));
                break;
            case IrBranchIf b when inDispatcher:
                w.Pc(new ConditionalExpression(
                    BranchCondition(b),
                    Integer(b.TrueBlockId),
                    Integer(b.FalseBlockId)));
                w.Add(new BreakStatement(null));
                break;
            case IrBranchCmp bc when inDispatcher:
                w.Pc(new ConditionalExpression(
                    BranchComparison(bc),
                    Integer(bc.TrueBlockId),
                    Integer(bc.FalseBlockId)));
                w.Add(new BreakStatement(null));
                break;
            case IrSwitch sw when inDispatcher:
                var cases = new SwitchCase[sw.TargetBlockIds.Length + 1];
                for (var i = 0; i < sw.TargetBlockIds.Length; i++)
                {
                    cases[i] = new SwitchCase(
                        Integer(i),
                        NodeList.From<Statement>(new Statement[]
                        {
                            new NonSpecialExpressionStatement(Assign(new Identifier("$pc"), Integer(sw.TargetBlockIds[i]))),
                            new BreakStatement(null),
                        }));
                }
                cases[^1] = new SwitchCase(
                    null,
                    NodeList.From<Statement>(new Statement[]
                    {
                        new NonSpecialExpressionStatement(Assign(new Identifier("$pc"), Integer(sw.FallthroughBlockId))),
                        new BreakStatement(null),
                    }));
                w.Add(new SwitchStatement(
                    Binary(Operator.UnsignedRightShift, Slot(sw.ValueSlot), Integer(0)),
                    NodeList.From(cases)) );
                w.Add(new BreakStatement(null));
                break;
        }
    }

    private static void Pc(this StatementBuilder w, Expression value) =>
        w.Add(new NonSpecialExpressionStatement(Assign(new Identifier("$pc"), value)));

    private static Expression BranchCondition(IrBranchIf branch)
    {
        var value = Slot(branch.ConditionSlot);
        if (branch.ConditionType != StackType.Object)
            return branch.BranchWhenTrue ? value : Unary(Operator.LogicalNot, value);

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

    private static Expression BranchComparison(IrBranchCmp branch)
    {
        // With NaN, ordered >= is not the complement of ordered < (likewise for <=).
        if (branch.OperandType == StackType.Float64)
        {
            var left = Slot(branch.LeftSlot);
            var right = Slot(branch.RightSlot);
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
        var comparison = RenderComparison(Slot(branch.LeftSlot), Slot(branch.RightSlot), branch.OperandType, op);
        return invert ? Unary(Operator.LogicalNot, comparison) : comparison;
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

    private static ModuleDocument? EmitRuntime(
        AssemblySet set,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        TypeNameFormatter formatter,
        BindingTable bindings,
        IEnumerable<BindingEntry> bindingEntries,
        IEnumerable<string> helperNames,
        RuntimeModuleCatalog? runtimeCatalog,
        List<Diagnostic> diagnostics, SourceSymbols? symbols)
    {
        var roots = new SortedSet<string>(helperNames, StringComparer.Ordinal);
        var pending = new Queue<string>(roots);
        var compiled = new SortedDictionary<string, IrMethod>(StringComparer.Ordinal);
        var fields = new HashSet<string>(StringComparer.Ordinal);
        var imports = new ModuleImports(BindingTable.RuntimeModulePath);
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
            CollectImports(module.OutputPath, ir, dependencies, imports, bindings, externalBindings, selfHosted,
                dependencies, out var types);
            if (types.Count > 0 || imports.HasImports || selfHosted.Count > 0 || externalBindings.Count > 0)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"运行时方法 '{name}' 依赖外部模块、绑定或内部类型。请使用静态模块方法及宿主原语。" +
                    $" types=[{string.Join(", ", types)}] bindings=[{string.Join(", ", externalBindings.Keys)}]" +
                    $" selfHosted=[{string.Join(", ", selfHosted.Keys)}] moduleImports={imports.HasImports}"));
                return null;
            }
            foreach (var op in ir.Blocks.SelectMany(static block => block.Ops))
            {
                if (op is IrCall { Target: IrModuleCallTarget call }) dependencies.Add(call.JsName);
                if (op is IrLoadFunction { InternalTypeJsName: null } pointer) dependencies.Add(pointer.MethodJsName);
                if (op is IrLoadStaticField { IsInternalTypeField: false } load) fields.Add(load.JsName);
                if (op is IrStoreStaticField { IsInternalTypeField: false } store) fields.Add(store.JsName);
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
                var name = JsNaming.EscapeModuleMember(metadata.GetString(field.Name));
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
        return output.Build(BindingTable.RuntimeModulePath);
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
        SortedSet<string> RuntimeImports,
        ModuleImports Imports,
        SortedSet<string> TypeImports,
        HashSet<string> CctorFieldReads,
        bool HasTopLevelAwait);
}
