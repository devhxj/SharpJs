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
                ObserveRuntime();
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
                foreach (var file in catalog.Files.OrderBy(f => f[0].OutputPath, StringComparer.Ordinal))
                {
                    var module = file[0];
                    var entry = !bindings.IsProducer(module.Assembly);
                    var definition = module.Assembly.Metadata.GetTypeDefinition(module.TypeHandle);
                    if (!entry && !definition.GetMethods().Any(h => reachedPrivateMethods.Contains((module.Assembly, h))) &&
                        !definition.GetFields().Any(h => fields.Contains((module.Assembly, h)))) continue;
                    var plan = PlanModule(file, entry, entry && tlaPaths.Contains(module.OutputPath), fields);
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
                        if (method.StateMachine?.Kind == StateMachineKind.Async &&
                            frontend.PrepareAsync(method, export && plan.IsEntry, formatter, NewScope(), lowered) is { } candidate)
                            plan.Imports.CollectStateMachine(method, candidate);
                        plan.Imports.CollectIterator(method, export);
                    }
                foreach (var type in types)
                    foreach (var (method, _, _) in type.Methods)
                    {
                        if (method.StateMachine?.Kind == StateMachineKind.Async &&
                            frontend.PrepareAsync(method, false, formatter, NewScope(), lowered) is { } candidate)
                            type.Imports.CollectStateMachine(method, candidate);
                        type.Imports.CollectIterator(method, false);
                    }
            } while (!diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error) && graph.Include(
                requirements.Requested, requirements.Structures.Values, requirements.InboundVectors));

            requirements.PrimitiveInterfaces = TypeFacts.PrimitiveInterfaces(set, formatter, reachability.TypeTests);

            // 初始化有可观察行为时，即便所有调用都能内联也不能省去模块求值。
            foreach (var plan in plans.Where(p => !p.IsEntry && !p.HasInitializer))
                foreach (var (ir, _) in plan.Methods)
                {
                    frontend.ObserveImplementation(ir);
                    foreach (var entry in declared[(ir.Assembly!, ir.MethodHandle)])
                        frontend.Bindings.Observe(entry, ir);
                }
            return (plans, types);
        }

        /// <summary>每次闭包扩张后重查可达的运行时实现。原生 await 无法切换托管环境，
        /// 写入既可能经框架绑定进入，也可能由后发现的自举方法直接调用。</summary>
        private void ObserveRuntime()
        {
            bool Reaches(RuntimeOp operation) => bindings.Operations.TryGetValue(operation, out var implementation) &&
                reachability.Methods.Any(method => method.Assembly == implementation.Assembly && method.Handle == implementation.Handle);
            frontend.Bindings.Runtime!.RequiresContext = Reaches(RuntimeOp.SetAsyncLocal) ||
                Reaches(RuntimeOp.SetSynchronizationContext) || Reaches(RuntimeOp.SuppressExecutionFlow);
            requirements.Workers = Reaches(RuntimeOp.DispatchWorker);
            frontend.Bindings.Runtime.ComparesAddresses = Reaches(RuntimeOp.SameStorage);

            // 只有实际构造一次性源时，导出的 ValueTask 才可能需要主动转换为 Promise。
            // 先分配所有托管入口，避免跨文件调用按模块访问顺序看到不同的名字。
            if (frontend.UsesTaskSources ||
                !reachability.BoundReferences.Any(r => r.Binding.ExtraArguments.Payload == ImportPayload.ValueTaskSource)) return;
            frontend.UsesTaskSources = true;
            foreach (var file in catalog.Files.Where(f => !bindings.IsProducer(f[0].Assembly)))
            {
                var assembly = file[0].Assembly;
                file[0].Symbols.DeclareManagedEntries(file.SelectMany(m => m.Exports.Keys)
                    .Where(h => h.Kind == HandleKind.MethodDefinition).Select(h => (MethodDefinitionHandle)h)
                    .Where(h => SuspensionShape.Classify(assembly.Metadata.GetMethodDefinition(h)
                        .DecodeSignature(formatter, Instantiation.Empty).ReturnType) is { Kind: StateMachineKind.Async, IsTask: false }
                        && (assembly.Metadata.GetMethodDefinition(h).ImplAttributes & MethodImplAttributes.Async) == 0
                        && StateMachineDeclaration.Read(assembly, h, formatter) == null));
            }
        }

        private ModuleEmitPlan? PlanModule(ModuleRecord[] file, bool entryModule, bool hasTopLevelAwait,
            HashSet<(LoadedAssembly, FieldDefinitionHandle)> reachedFields)
        {
            var assembly = file[0].Assembly;
            var metadata = assembly.Metadata;
            var symbols = file[0].Symbols;
            var fields = new List<FieldPlan>();
            var methodsToEmit = new List<(ModuleRecord Owner, MethodDefinitionHandle Handle, string JsName, Instantiation Inst, bool IsExport)>();
            var constructors = new List<(ModuleRecord Owner, MethodDefinitionHandle Handle)>();
            var emittedPrivateKeys = new HashSet<(MethodDefinitionHandle, string)>();
            foreach (var module in file)
            {
                var typeDef = metadata.GetTypeDefinition(module.TypeHandle);
                if (!PlanFields(module, entryModule ? null : reachedFields, fields)) return null;
                foreach (var handle in typeDef.GetMethods())
                {
                    var method = metadata.GetMethodDefinition(handle);
                    var rawName = metadata.GetString(method.Name);
                    if (rawName == ".cctor")
                    {
                        constructors.Add((module, handle));
                        continue;
                    }
                    if (entryModule && ModuleRecord.IsExport(method))
                    {
                        var jsName = symbols.Local(handle);
                        methodsToEmit.Add((module, handle, jsName, Instantiation.Empty, true));
                        continue;
                    }

                    foreach (var rm in reachedPrivateMethods[(assembly, handle)])
                    {
                        if (!emittedPrivateKeys.Add((handle, rm.Inst.Key))) continue;
                        var jsName = symbols.Method(handle, rm.Inst.MethodArgs);
                        methodsToEmit.Add((module, handle, jsName, rm.Inst, false));
                    }
                }
            }

            fields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            methodsToEmit.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            var moduleImports = CreateModuleScope(file[0].OutputPath, reachability.UncheckedReceivers);
            // 在分配导入别名之前预留全部成员，包括由字段隐式产生的 setter。
            foreach (var field in fields)
            {
                moduleImports.Reserve(field.JsName);
                if (field.SetterName != null) moduleImports.Reserve(field.SetterName);
            }
            foreach (var entry in methodsToEmit)
            {
                moduleImports.Reserve(entry.JsName);
                if (symbols.ManagedEntry(entry.Handle) is { } managed) moduleImports.Reserve(managed);
            }
            if (entryModule)
                foreach (var (_, entry) in symbols.Overloads) moduleImports.Reserve(entry.Name);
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
            var initializers = new List<IrMethod>();
            foreach (var (owner, handle) in constructors)
            {
                var initializer = Lower(scope, owner, assembly, handle);
                if (initializer is null) return null;
                initializers.Add(initializer);
                moduleImports.CollectImports(initializer);
                if (entryModule) moduleImports.UseHelper(RuntimeOp.TypeInitializationError);
            }

            foreach (var entry in methodsToEmit)
            {
                var ir = Lower(scope, entry.Owner, assembly, entry.Handle, entry.Inst);
                if (ir is null) return null;
                loweredMethods.Add((ir, entry.IsExport));
            }
            moduleImports.LocalCandidates = Ir.ILAst.LocalFunctions.Discover(loweredMethods);
            foreach (var (method, export) in loweredMethods)
            {
                moduleImports.CollectImports(method, export);
                if (symbols.ManagedEntry(method.MethodHandle) != null)
                    moduleImports.UseInMethod(method, RuntimeOp.ValueTaskPromise);
            }

            var plan = new ModuleEmitPlan(file[0].OutputPath, fields, loweredMethods, initializers, moduleImports,
                hasTopLevelAwait, IsEntry: entryModule, ConstructsDefault: constructsDefault)
            {
                Declarations = file,
                Overloads = entryModule ? PlanOverloads(symbols, loweredMethods) : []
            };
            if (entryModule && reachability.DynamicMembers is { } candidates)
                foreach (var module in file) PlanDynamicModule(plan, module, candidates);
            return plan;
        }

        private bool PlanFields(ModuleRecord module,
            HashSet<(LoadedAssembly, FieldDefinitionHandle)>? reachedFields, List<FieldPlan> fields)
        {
            var assembly = module.Assembly;
            var metadata = assembly.Metadata;
            var typeDef = metadata.GetTypeDefinition(module.TypeHandle);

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
                        return false;
                    }
                }
                fields.Add(new FieldPlan(assembly, handle, jsName, type, MarshallingTable.Field(type, formatter, isPublic && !bindings.IsProducer(assembly)),
                    isPublic, module.Symbols.Setter(handle), literal, isStruct));
            }
            return true;
        }
    }
}
