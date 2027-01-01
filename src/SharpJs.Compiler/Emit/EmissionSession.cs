using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>一次 Emit 调用的模块索引、方法翻译管线与跨模块依赖。</summary>
    /// <remarks>
    /// 门面持有符号和前端的生命周期。所有模块共享同一个前端，保证调用点、恢复的状态机和声明
    /// 使用同一批 IR 实例。模块局部名字与导入别名由各自的 ModuleScope 隔离。
    /// </remarks>
    private sealed partial class EmissionSession(
        AssemblySet set, ReachabilityAnalyzer.State graph, TypeNameFormatter formatter,
        BindingTable bindings, List<Diagnostic> diagnostics, ModuleCatalog catalog,
        SourceSymbols symbols, StructuredMethodPipeline frontend)
    {
        private ReachabilityResult reachability => graph.Analyze();
        private ILookup<(LoadedAssembly, MethodDefinitionHandle), ReachedMethod> reachedPrivateMethods = null!;
        private ILookup<string, ReceiverLimit> dispatchBridges = null!;
        private readonly EmissionRequirements requirements = new();
        private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle, string), IrMethod> lowered = [];

        private IrBuilder.LoweringScope NewScope(IReadOnlySet<string>? moduleNames = null) =>
            new(catalog.External, catalog.ByType, bindings, diagnostics, moduleNames, symbols)
            {
                DispatchBridges = dispatchBridges, FrameworkBodies = reachability.FrameworkBodies,
                TypeTests = reachability.TypeTests
            };

        private ModuleScope CreateModuleScope(string path,
            IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? uncheckedReceivers = null) =>
            new(path, catalog, set, formatter, bindings, reachability.HasExceptionFilters, frontend, requirements)
            {
                UncheckedReceivers = uncheckedReceivers
            };

        private IrMethod? Lower(IrBuilder.LoweringScope scope, ModuleRecord? owner, LoadedAssembly assembly,
            MethodDefinitionHandle handle, Instantiation? instantiation = null)
        {
            // 一次闭包扩张只需验证新发现的方法。共享同一实例可保留已绑定的 ILSpy 树和站点。
            var key = (assembly, handle, (instantiation ?? Instantiation.Empty).Key);
            if (lowered.TryGetValue(key, out var existing)) return existing;
            var ir = IrBuilder.BuildInScope(set, owner, assembly, handle, formatter, scope, frontend, instantiation);
            if (ir != null) lowered.Add(key, ir);
            return ir;
        }

        public ImmutableArray<EmittedFile> EmitModules(IReadOnlySet<string>? topLevelAwaitModules,
            out ImmutableArray<ModuleDependency> dependencies)
        {
            dependencies = [];
            List<ModuleEmitPlan> modulePlans;
            List<InternalTypePlan> types;
            Dictionary<string, ModuleEmitPlan> plansByPath;
            GeneratedModulePaths generatedPaths;
            do
            {
                (modulePlans, types) = PlanDependencies(topLevelAwaitModules);
                if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];

                // 新增自举依赖可能改变类型归属。前一轮生成的临时文件名不能占用本轮源文件的路径。
                generatedPaths = new(symbols.IncludePositions);
                catalog.TypeOwners.Clear();
                AssignTypes(modulePlans, types, generatedPaths);
                if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];
                plansByPath = modulePlans.ToDictionary(p => p.ModulePath, ModuleOutputPath.Comparer);
                if (requirements.Workers) PrepareWorkerModules(modulePlans, types, plansByPath);
                requirements.Reflection = new(generatedPaths);
                FinalizeMethods(modulePlans, types, plansByPath);
                if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];
                // Include 仅在已知方法、类型或类型测试集合严格增长时返回 true。
            } while (graph.Include(requirements.Requested, requirements.Structures.Values, requirements.InboundVectors));

            var instances = PlanNativeConstructors(types);
            frontend.AnalyzeResults();
            // 最终树可能引入跨模块调用。绑定前重新计算生产模块实际需要提供的符号。
            var internalExportsByModule = RequiredExports(modulePlans);
            // 所有最终树的运行时依赖已经登记。现在一次性分配导入局部名，之后的类和模块
            // 发射只能读取绑定结果，不能再改变依赖集合。
            foreach (var plan in modulePlans) plan.Imports.BindImports();
            foreach (var plan in modulePlans)
                foreach (var registration in plan.Dynamic) BuildDynamicModule(plan, registration);
            var registrations = BuildClasses(types, plansByPath, instances);

            var documents = new List<ModuleDocument>();
            string? globalModule = null;
            string RequestGlobalModule() => globalModule ??= generatedPaths.Claim("globalThis.js");
            foreach (var plan in modulePlans)
            {
                internalExportsByModule.TryGetValue(plan.ModulePath, out var requiredExports);
                documents.Add(BuildModule(plan, requiredExports, RequestGlobalModule));
            }
            if (globalModule != null) documents.Add(GlobalModule(globalModule));
            if (requirements.Reflection.Requested)
            {
                try { documents.Add(requirements.Reflection.Emit(set, formatter, reachability)); }
                catch (BadImageFormatException error)
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, error.Message));
                    return [];
                }
            }

            // ILSpy 恢复和表达式改写都可能消除最后一处引用，按实际归属核对最终 ESTree。
            var entries = modulePlans.Where(p => p.IsEntry).Select(p => p.ModulePath).ToHashSet(StringComparer.Ordinal);
            ModulePruning.PruneTypes(documents, catalog.TypeOwners.Values.ToHashSet(),
                catalog.EmittedMembers(frontend.RewrittenMethods.Concat(frontend.Bindings.MethodGroups.Fields)
                    .Concat(frontend.Bindings.Lambdas.ReplacedMembers)),
                frontend.Bindings.Lambdas.InlinedOwners.Select(key => catalog.TypeOwners[key]).ToHashSet(),
                registrations);
            ModulePruning.PruneDependencies(documents, entries);
            var planned = new GeneratedModules(documents.Select(d => d.Path).Where(p => !entries.Contains(p)));
            dependencies = ModuleGraph.Link(documents, diagnostics, planned);
            catalog.Outputs = new(documents.Select(d => d.Path).Where(p => !entries.Contains(p)));
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];
            return Serialize(documents, modulePlans);
        }

        private static Dictionary<string, SortedSet<string>> RequiredExports(List<ModuleEmitPlan> plans)
        {
            var exports = new Dictionary<string, SortedSet<string>>(ModuleOutputPath.Comparer);
            foreach (var plan in plans) plan.Imports.CollectRequiredExports(exports);
            return exports;
        }

        /// <summary>先确定局部函数和捕获投影，再将最终 ILAst 新增的调用交回同一依赖图。</summary>
        private void FinalizeMethods(List<ModuleEmitPlan> modulePlans, List<InternalTypePlan> types,
            Dictionary<string, ModuleEmitPlan> plansByPath)
        {
            // 先登记包括类方法在内的跨模块访问。被外部引用的私有成员不能再折叠为局部函数。
            var internalExportsByModule = RequiredExports(modulePlans);

            // 入口方法的查询和局部委托改写读取已经验证过的回调体。
            foreach (var type in types)
            {
                if (!catalog.TypeOwners.TryGetValue(type.Key, out var owner) ||
                    !plansByPath.TryGetValue(owner.Module, out var plan)) continue;
                foreach (var (method, _, _) in type.Methods) Translate(plan, method, false);
            }
            foreach (var plan in modulePlans.Where(p => p.IsEntry))
                foreach (var (method, isExport) in plan.Methods)
                    if ((method.StateMachine?.Kind == StateMachineKind.Async || method.AsyncResult != null) &&
                        !plan.Imports.LocalCandidates.ContainsKey(method))
                        frontend.PrepareAsyncResult(method, plan.Imports.ExceptionPlans.GetValueOrDefault(method), isExport);
            foreach (var plan in modulePlans)
            {
                internalExportsByModule.TryGetValue(plan.ModulePath, out var requiredExports);
                plan.Imports.PrepareFunctions(plan, requiredExports);
            }
            foreach (var plan in modulePlans)
            {
                foreach (var initializer in plan.Initializers) Translate(plan, initializer, false);
                foreach (var (method, isExport) in plan.Methods)
                    Translate(plan, method, isExport && plan.IsEntry);
            }

            // 每个方法有独立的绑定和目标树。保留本轮所有独立的失败，不让首个
            // 不支持的表达式遮住其他方法。含错误的依赖计划不能用于闭包扩张或文件发射。
            void Translate(ModuleEmitPlan plan, IrMethod method, bool isExport)
            {
                try { plan.Imports.FinalizeMethod(method, isExport); }
                catch (StructuredMethodPipeline.TranslationFailure error)
                {
                    diagnostics.Add(new(DiagnosticIds.UnsupportedIL, DiagnosticSeverity.Error, error.Message));
                }
            }
        }
    }
}
