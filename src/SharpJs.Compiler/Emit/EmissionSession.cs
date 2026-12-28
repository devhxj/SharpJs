using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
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
        AssemblySet set, ReachabilityResult reachability, TypeNameFormatter formatter,
        BindingTable bindings, List<Diagnostic> diagnostics, ModuleCatalog catalog,
        SourceSymbols symbols, StructuredMethodPipeline frontend)
    {
        private readonly Dictionary<(int Assembly, int Type), ModuleRecord> moduleByType = [];
        private readonly ILookup<(LoadedAssembly, MethodDefinitionHandle), ReachedMethod> reachedPrivateMethods =
            reachability.Methods
                .Where(static m => m.Reason != "export" && !TypeFacts.IsOpenGeneric(m.Inst.TypeArgs) &&
                    !TypeFacts.IsOpenGeneric(m.Inst.MethodArgs))
                .ToLookup(static m => (m.Assembly, m.Handle));
        private readonly Dictionary<string, SortedSet<string>> internalExportsByModule = new(StringComparer.Ordinal);
        private readonly RuntimeRequirements requirements = new();
        // 所有降级作用域共用闭包中实际发射的接口和框架重写桥。
        private readonly IReadOnlySet<string> dispatchBridges =
            reachability.DispatchBridges.Select(static bridge => bridge.Slot).ToHashSet(StringComparer.Ordinal);

        private IrBuilder.LoweringScope NewScope(IReadOnlySet<string>? moduleNames = null) =>
            new(moduleNames, symbols)
            {
                DispatchBridges = dispatchBridges, FrameworkBodies = reachability.FrameworkBodies
            };

        private ModuleScope CreateModuleScope(string path,
            IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? uncheckedReceivers = null) =>
            new(path, catalog, set, bindings, reachability.HasExceptionFilters, frontend, requirements)
            {
                UncheckedReceivers = uncheckedReceivers
            };

        private IrMethod? Lower(IrBuilder.LoweringScope scope, ModuleRecord? owner, LoadedAssembly assembly,
            MethodDefinitionHandle handle, Instantiation? instantiation = null) =>
            IrBuilder.BuildInScope(set, owner, assembly, moduleByType, handle, formatter, bindings, diagnostics, scope, frontend, instantiation);

        public ImmutableArray<EmittedFile> EmitModules(IReadOnlySet<string>? topLevelAwaitModules, bool sourceMap,
            List<MethodTranslation>? translations, out ImmutableArray<ModuleDependency> dependencies)
        {
            foreach (var module in reachability.Modules.Concat(catalog.Producers))
                moduleByType[(set.IndexOf(module.Assembly), module.TypeToken)] = module;
            if (catalog.Runtime?.Module is { } runtimeModule)
                moduleByType[(set.IndexOf(runtimeModule.Assembly), runtimeModule.TypeToken)] = runtimeModule;

            var modulePlans = PlanModules(topLevelAwaitModules);
            var types = PlanDependencies(modulePlans);
            AssignTypes(modulePlans, types);
            dependencies = [];
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];

            // 先登记包括类方法在内的跨模块访问。被外部引用的私有成员不能再折叠为局部函数。
            foreach (var plan in modulePlans)
                plan.Imports.CollectRequiredExports(internalExportsByModule);

            var documents = new List<ModuleDocument>();
            foreach (var plan in modulePlans)
            {
                internalExportsByModule.TryGetValue(plan.ModulePath, out var requiredExports);
                documents.Add(BuildModule(plan, requiredExports));
            }

            // 恢复状态机和改写调用可能消除最后一处引用，按实际归属核对最终 ESTree。
            var entries = modulePlans.Where(p => p.IsEntry).Select(p => p.ModulePath).ToHashSet(StringComparer.Ordinal);
            RuntimeImports.PruneTypes(documents, catalog.TypeOwners, entries,
                modulePlans.SelectMany(plan => plan.Imports.RecoveredMachines),
                frontend.Optimizations?.RewrittenMethods ?? ImmutableHashSet<(string, string)>.Empty);
            foreach (var group in frontend.Bindings.VerifiedExports.GroupBy(source => source.ModulePath))
                RuntimeImports.PruneBindings(documents, group.Key, group.Select(source => source.ExportName).ToHashSet(StringComparer.Ordinal));
            if (internalExportsByModule.TryGetValue(catalog.Outputs.Runtime, out var requested))
                requirements.Helpers.UnionWith(requested);
            RuntimeImports.Prune(documents, catalog.Outputs.Runtime, requirements.Helpers);
            if (requirements.Helpers.Count > 0 && EmitRuntime(set, formatter, bindings, catalog, frontend, diagnostics,
                NewScope(), requirements.Helpers) is { } runtime)
                documents.Add(runtime);

            var runtimePath = catalog.Outputs.Runtime;
            var planned = new GeneratedModules(runtimePath, modulePlans.Where(p => !p.IsEntry).Select(p => p.ModulePath).Append(runtimePath));
            dependencies = ModuleGraph.Link(documents, diagnostics, planned);
            catalog.Outputs = new(runtimePath, documents.Select(d => d.Path).Where(p => !entries.Contains(p)));
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];
            return Serialize(documents, modulePlans, sourceMap, translations);
        }
    }
}
