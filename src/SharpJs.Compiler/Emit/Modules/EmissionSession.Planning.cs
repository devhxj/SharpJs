using System.Reflection;
using System.Reflection.Metadata;
using Acornima.Ast;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Reachability;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>直接调用由可达性队列发现。布局、隐式操作和恢复出的迭代器可再请求同一队列中的实现。</summary>
        /// <remarks>仅应用入口自动导出公开方法。自举方法按方法身份参与规划，最终公开性由跨模块引用决定。</remarks>
        private (List<ModuleEmitPlan> Modules, List<InternalTypePlan> Types) PlanDependencies(
            IReadOnlySet<string>? topLevelAwaitModules)
        {
            var tlaPaths = new HashSet<string>(ModuleOutputPath.Comparer);
            if (topLevelAwaitModules is not null)
            {
                var roots = catalog.Roots.Select(static module => module.OutputPath).ToHashSet(ModuleOutputPath.Comparer);
                foreach (var path in topLevelAwaitModules.Order(StringComparer.Ordinal))
                {
                    if (ModuleOutputPath.TryNormalize(path, out var normalized, out var reason) && roots.Contains(normalized))
                        tlaPaths.Add(normalized);
                    else
                        diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error,
                            $"顶层 await 声明必须指向入口模块 {path}（{reason ?? "未找到模块"}）。"));
                }
            }

            var declared = bindings.Entries.Where(e => e.SelfHosted != null)
                .ToLookup(e => (e.SelfHosted!.Assembly, e.SelfHosted.Handle));
            List<ModuleEmitPlan> plans;
            List<InternalTypePlan> types;
            do
            {
                var graphView = reachability;
                // 新发现的入站布局可能增加数组变体目标。保留方法 IR，只重算依赖目标集合的标签。
                requirements.TypeTests = graphView.TypeTests;
                requirements.VectorTags.Clear();
                frontend.DelegateConversions = graphView.DelegateConversions;
                dispatchBridges = graphView.DispatchBridges.ToLookup(static b => b.Slot, static b => b.Receiver, StringComparer.Ordinal);
                reachedPrivateMethods = graphView.Methods
                    .Where(static m => m.Reason != "export" && !TypeFacts.IsOpenGeneric(m.Inst.TypeArgs) &&
                        !TypeFacts.IsOpenGeneric(m.Inst.MethodArgs))
                    .ToLookup(static m => (m.Assembly, m.Handle));
                var closed = reachedPrivateMethods.SelectMany(static group => group)
                    .Where(static method => !method.Inst.MethodArgs.IsDefaultOrEmpty)
                    .GroupBy(static method => (method.Assembly, method.Assembly.Metadata.GetMethodDefinition(method.Handle).GetDeclaringType()));
                foreach (var group in closed)
                {
                    var (image, type) = group.Key;
                    if (catalog.ByType.TryGetValue((set.IndexOf(image), System.Reflection.Metadata.Ecma335.MetadataTokens.GetToken(type)), out var owner))
                        owner.Symbols.DeclareInstances(group.Select(static m => (m.Handle, m.Inst.MethodArgs)));
                }
                var fields = graphView.Fields.Select(f => (f.Assembly, f.Handle)).ToHashSet();
                plans = [];
                foreach (var module in catalog.Roots.Concat(catalog.Producers).OrderBy(m => m.OutputPath, StringComparer.Ordinal))
                {
                    var entry = !bindings.IsProducer(module.Assembly);
                    var definition = module.Assembly.Metadata.GetTypeDefinition(module.TypeHandle);
                    if (!entry && !definition.GetMethods().Any(h => reachedPrivateMethods.Contains((module.Assembly, h))) &&
                        !definition.GetFields().Any(h => fields.Contains((module.Assembly, h)))) continue;
                    var plan = PlanModule(module, entry, entry && tlaPaths.Contains(module.OutputPath), fields);
                    if (plan == null) return (plans, []);
                    if (graphView.IteratorImplementations != null)
                        plan.Imports.ReferencedTypes.ExceptWith(graphView.IteratorImplementations);
                    plans.Add(plan);
                }

                types = PlanInternalTypes(plans);
                // 接口调用可能来自其他模块、内部类或委托，必须先看完本轮所有使用方。
                foreach (var plan in plans)
                    foreach (var (method, export) in plan.Methods)
                    {
                        if (export && method.StateMachine?.Kind == StateMachineKind.Async &&
                            frontend.PrepareAsync(method, formatter, NewScope(), lowered) is { } candidate)
                            plan.Imports.CollectStateMachine(method, candidate);
                        plan.Imports.CollectIterator(method, export);
                    }
                foreach (var type in types)
                    foreach (var (method, _, _) in type.Methods)
                        type.Imports.CollectIterator(method, false);
            } while (!diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error) && graph.Include(
                requirements.Requested, requirements.Structures.Values, requirements.InboundVectors));

            requirements.PrimitiveInterfaces = TypeFacts.PrimitiveInterfaces(set, formatter, reachability.TypeTests);

            // 初始化有可观察行为时，即便所有调用都能内联也不能省去模块求值。
            foreach (var plan in plans.Where(p => !p.IsEntry && !p.HasInitializer))
                foreach (var (ir, _) in plan.Methods)
                {
                    frontend.ObserveReferenceRead(ir);
                    foreach (var entry in declared[(ir.Assembly!, ir.MethodHandle)])
                        frontend.Bindings.Observe(entry, ir);
                }
            return (plans, types);
        }

        private ModuleEmitPlan? PlanModule(ModuleRecord module, bool entryModule, bool hasTopLevelAwait,
            HashSet<(LoadedAssembly, FieldDefinitionHandle)> reachedFields)
        {
            var assembly = module.Assembly;
            var metadata = assembly.Metadata;
            var typeDef = metadata.GetTypeDefinition(module.TypeHandle);

            var fields = PlanFields(module, entryModule ? null : reachedFields);
            if (fields is null) return null;
            var methodsToEmit = new List<(MethodDefinitionHandle Handle, string JsName, Instantiation Inst, bool IsExport)>();
            MethodDefinitionHandle? cctorHandle = null;
            var emittedPrivateKeys = new HashSet<(MethodDefinitionHandle, string)>();

            foreach (var handle in typeDef.GetMethods())
            {
                var method = metadata.GetMethodDefinition(handle);
                var rawName = metadata.GetString(method.Name);
                if (rawName == ".cctor")
                {
                    cctorHandle = handle;
                    continue;
                }
                if (entryModule && ModuleRecord.IsExport(method))
                {
                    var jsName = module.Symbols.Local(handle);
                    methodsToEmit.Add((handle, jsName, Instantiation.Empty, true));
                    continue;
                }

                foreach (var rm in reachedPrivateMethods[(assembly, handle)])
                {
                    if (!emittedPrivateKeys.Add((handle, rm.Inst.Key))) continue;
                    var jsName = module.Symbols.Method(handle, rm.Inst.MethodArgs);
                    methodsToEmit.Add((handle, jsName, rm.Inst, false));
                }
            }

            methodsToEmit.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            var moduleImports = CreateModuleScope(module.OutputPath, reachability.UncheckedReceivers);
            // 在分配导入别名之前预留全部成员，包括由字段隐式产生的 setter。
            foreach (var field in fields)
            {
                moduleImports.Reserve(field.JsName);
                if (field.SetterName != null) moduleImports.Reserve(field.SetterName);
            }
            foreach (var entry in methodsToEmit) moduleImports.Reserve(entry.JsName);
            if (entryModule)
                foreach (var (_, entry) in module.Symbols.Overloads) moduleImports.Reserve(entry.Name);
            var loweredMethods = new List<(IrMethod Ir, bool IsExport)>();

            var constructsDefault = false;
            foreach (var field in fields)
            {
                if (field.Literal is null) constructsDefault |= moduleImports.CollectDefault(field.Type).RequiresConstruction;
                if (field.IsStruct && field.SetterName != null)
                    moduleImports.UseHelper(RuntimeOp.CopyValue);
            }

            // 后续还会为导入保留各函数的形参。兄弟函数的参数名互不影响。
            var scope = NewScope(moduleImports.Declarations.ToHashSet(StringComparer.Ordinal));
            IrMethod? cctorIr = null;
            if (cctorHandle is { } ch)
            {
                cctorIr = Lower(scope, module, assembly, ch);
                if (cctorIr is null) return null;
                moduleImports.CollectImports(cctorIr);
                if (entryModule) moduleImports.UseHelper(RuntimeOp.TypeInitializationError);
            }

            foreach (var entry in methodsToEmit)
            {
                var ir = Lower(scope, module, assembly, entry.Handle, entry.Inst);
                if (ir is null) return null;
                loweredMethods.Add((ir, entry.IsExport));
            }
            moduleImports.LocalCandidates = Ir.ILAst.LocalFunctions.Discover(loweredMethods);
            foreach (var (method, export) in loweredMethods)
                moduleImports.CollectImports(method, export);

            var plan = new ModuleEmitPlan(module.OutputPath, fields, loweredMethods, cctorIr, moduleImports, entryModule ? module.TypeName : null,
                hasTopLevelAwait, IsEntry: entryModule, ConstructsDefault: constructsDefault)
            {
                Declaration = module,
                Overloads = entryModule ? PlanOverloads(module, loweredMethods) : []
            };
            if (entryModule && reachability.DynamicMembers is { } candidates) PlanDynamicModule(plan, module, candidates);
            return plan;
        }

        private List<FieldPlan>? PlanFields(ModuleRecord module,
            HashSet<(LoadedAssembly, FieldDefinitionHandle)>? reachedFields)
        {
            var assembly = module.Assembly;
            var metadata = assembly.Metadata;
            var typeDef = metadata.GetTypeDefinition(module.TypeHandle);

            var fields = new List<FieldPlan>();
            foreach (var handle in typeDef.GetFields())
            {
                if (reachedFields != null && !reachedFields.Contains((assembly, handle))) continue;
                var field = metadata.GetFieldDefinition(handle);
                if (!field.Attributes.HasFlag(FieldAttributes.Static)) continue;
                var jsName = module.Symbols.Local(handle);
                var isPublic = (field.Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Public;
                var isLiteral = field.Attributes.HasFlag(FieldAttributes.Literal);
                var type = field.DecodeSignature(formatter, Instantiation.Empty);
                var isStruct = TypeFacts.NeedsValueCopy(set, type, formatter);
                Expression? literal = null;
                if (isLiteral)
                {
                    try
                    {
                        var constantHandle = field.GetDefaultValue();
                        if (constantHandle.IsNil) throw new BadImageFormatException("缺少 Constant 行");
                        literal = Constant(ConstantValue.Read(metadata, constantHandle));
                    }
                    catch (Exception ex) when (ex is BadImageFormatException or ArgumentOutOfRangeException)
                    {
                        diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error,
                            $"模块 {module.TypeName} 的常量字段 {jsName} 无法解码：{ex.Message}"));
                        return null;
                    }
                }
                fields.Add(new FieldPlan(assembly, handle, jsName, type, MarshallingTable.Field(type, formatter, isPublic && !bindings.IsProducer(assembly)),
                    isPublic, module.Symbols.Setter(handle), literal, isStruct));
            }
            fields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            return fields;
        }
    }
}
