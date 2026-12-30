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
        private readonly Dictionary<string, SortedSet<string>> internalExportsByModule = new(StringComparer.Ordinal);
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
            var (modulePlans, types) = PlanDependencies(topLevelAwaitModules);
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];
            AssignTypes(modulePlans, types);
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];

            // 先登记包括类方法在内的跨模块访问。被外部引用的私有成员不能再折叠为局部函数。
            foreach (var plan in modulePlans)
                plan.Imports.CollectRequiredExports(internalExportsByModule);

            var documents = new List<ModuleDocument>();
            string? globalModule = null;
            string RequestGlobalModule() => globalModule ??= generatedPaths.Claim("globalThis.js");
            foreach (var plan in modulePlans)
            {
                internalExportsByModule.TryGetValue(plan.ModulePath, out var requiredExports);
                documents.Add(BuildModule(plan, requiredExports, RequestGlobalModule));
            }
            if (globalModule != null) documents.Add(GlobalModule(globalModule));

            // ILSpy 恢复和表达式改写都可能消除最后一处引用，按实际归属核对最终 ESTree。
            var entries = modulePlans.Where(p => p.IsEntry).Select(p => p.ModulePath).ToHashSet(StringComparer.Ordinal);
            ModulePruning.PruneTypes(documents, catalog.TypeOwners.Values.ToHashSet(),
                catalog.EmittedMembers(frontend.RewrittenMethods));
            ModulePruning.PruneDependencies(documents, entries);
            var planned = new GeneratedModules(documents.Select(d => d.Path).Where(p => !entries.Contains(p)));
            dependencies = ModuleGraph.Link(documents, diagnostics, planned);
            catalog.Outputs = new(documents.Select(d => d.Path).Where(p => !entries.Contains(p)));
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];
            return Serialize(documents, modulePlans);
        }
    }
}
