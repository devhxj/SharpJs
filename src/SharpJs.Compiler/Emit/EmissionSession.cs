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
        // 闭包内由用户类型实现的接口槽。所有降级作用域共用这一份闭世界事实。
        private readonly IReadOnlySet<string> interfaceBridges =
            reachability.InterfaceBridges.Select(static bridge => bridge.Slot).ToHashSet(StringComparer.Ordinal);

        private IrBuilder.LoweringScope NewScope(IReadOnlySet<string>? moduleNames = null, bool emittingInternalTypes = false) =>
            new(moduleNames, emittingInternalTypes, symbols) { InterfaceBridges = interfaceBridges };

        private ModuleScope CreateModuleScope(string path,
            IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? uncheckedReceivers = null) =>
            new(path, catalog, bindings, reachability.HasExceptionFilters, frontend, requirements)
            {
                UncheckedReceivers = uncheckedReceivers
            };

        private IrMethod? Lower(IrBuilder.LoweringScope scope, ModuleRecord? owner, LoadedAssembly assembly,
            MethodDefinitionHandle handle, Instantiation? instantiation = null) =>
            IrBuilder.BuildInScope(set, owner, assembly, moduleByType, handle, formatter, bindings, diagnostics, scope, instantiation);

        public ImmutableArray<EmittedFile> EmitModules(IReadOnlySet<string>? topLevelAwaitModules, bool sourceMap,
            List<MethodTranslation>? translations, out ImmutableArray<ModuleDependency> dependencies)
        {
            foreach (var module in reachability.Modules)
                moduleByType[(set.IndexOf(module.Assembly), module.TypeToken)] = module;
            if (catalog.Runtime?.Module is { } runtimeModule)
                moduleByType[(set.IndexOf(runtimeModule.Assembly), runtimeModule.TypeToken)] = runtimeModule;

            // 内部类型和绑定也可能引用用户模块的私有成员。必须先收齐这些请求，
            // 再决定哪些函数可以折叠为局部函数，哪些需要额外导出。
            var modulePlans = PlanModules(topLevelAwaitModules);
            foreach (var plan in modulePlans)
                plan.Imports.CollectRequiredExports(internalExportsByModule);

            var documents = new List<ModuleDocument>();
            if (EmitInternalTypes() is { } types)
                documents.Add(types);
            if (requirements.SelfHosted.Count > 0 && EmitSelfHostedBindings() is { } bindingsModule)
                documents.Add(bindingsModule);
            foreach (var plan in modulePlans)
            {
                internalExportsByModule.TryGetValue(plan.ModulePath, out var requiredExports);
                documents.Add(BuildModule(plan, requiredExports));
            }

            // 原生 async 恢复可能消除状态机和最后一处 helper 引用。以最终 AST 确定运行时入口。
            RuntimeImports.RemoveRecoveredMachines(documents, catalog.Outputs.Types,
                modulePlans.SelectMany(static plan => plan.Imports.RecoveredMachines));
            if (internalExportsByModule.TryGetValue(catalog.Outputs.Runtime, out var requested))
                requirements.Helpers.UnionWith(requested);
            RuntimeImports.Prune(documents, catalog.Outputs.Runtime, requirements.Helpers, requirements.Bindings.Values);
            if ((requirements.Bindings.Count > 0 || requirements.Helpers.Count > 0) && EmitRuntime() is { } runtime)
                documents.Add(runtime);

            dependencies = ModuleGraph.Analyze(documents, diagnostics, catalog.Outputs);
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error)) return [];
            return Serialize(documents, modulePlans, sourceMap, translations);
        }
    }
}
