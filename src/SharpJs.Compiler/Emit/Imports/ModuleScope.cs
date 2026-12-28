using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>按实现身份收集自举方法及运行时入口。</summary>
    private sealed class RuntimeRequirements
    {
        public HashSet<(LoadedAssembly, MethodDefinitionHandle)> SelfHosted { get; } = [];
        // 多条声明可以共享同一个方法。保留真正降到 ESTree 的行，避免被内联的调用冒用其他重载的证据。
        public HashSet<BindingEntry> EmittedBindings { get; } = new(ReferenceEqualityComparer.Instance);
        public SortedSet<string> Helpers { get; } = new(StringComparer.Ordinal);
    }

    /// <summary>一个输出模块的符号、依赖及方法级发射决策。</summary>
    /// <remarks>收集阶段使用输出路径和原始导出名，渲染时才解析为编码后的 specifier 和局部别名。</remarks>
    private sealed partial class ModuleScope(string fromModulePath, ModuleCatalog catalog, AssemblySet set, BindingTable bindings,
        bool hasFilters, StructuredMethodPipeline frontend, RuntimeRequirements requirements)
    {
        public HashSet<string> ReferencedTypes { get; } = new(StringComparer.Ordinal);
        internal HashSet<string>? RuntimeFields { get; init; }
        public Ir.ILAst.LocalFunctions? NestedFunctions { get; set; }
        public List<string> RecoveredMachines { get; } = [];
        public IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? UncheckedReceivers { get; init; }
        public StructuredMethodPipeline Frontend => frontend;
        public GeneratedModules Outputs => catalog.Outputs;
        public Dictionary<IrMethod, ExceptionPlan?> ExceptionPlans { get; } = new(ReferenceEqualityComparer.Instance);
        private readonly ModuleImports _imports = new(fromModulePath);
        public HashSet<string> LocalReferences => _imports.LocalReferences;
        public bool HasImports => _imports.HasImports;
        public bool Reserved(string name) => _imports.Reserved(name);
        public void Reserve(string name) => _imports.Reserve(name);
        public void CollectRequiredExports(Dictionary<string, SortedSet<string>> required) => _imports.CollectRequiredExports(required);
        public string ModuleMember(string? path, string name) => _imports.ModuleMember(path, name);

        private void UseSelfHosted(BindingEntry entry)
        {
            var source = entry.SelfHosted!;
            _imports.AddPeer(source.ModulePath, source.ExportName);
            if (source.IsRuntime) requirements.Helpers.Add(source.ExportName);
            else requirements.SelfHosted.Add((source.Assembly, source.Handle));
        }

        public string BindingMember(BindingEntry entry)
        {
            requirements.EmittedBindings.Add(entry);
            return ModuleMember(entry.SelfHosted!.ModulePath, entry.SelfHosted.ExportName);
        }

        public void Include(ModuleScope type)
        {
            _imports.Include(type._imports);
            ReferencedTypes.UnionWith(type.ReferencedTypes);
            foreach (var pair in type.ExceptionPlans) ExceptionPlans.Add(pair.Key, pair.Value);
        }

        public void CollectDefault(TypeInfo type)
        {
            if (bindings.TryGetDefaultValue(set, type, out var factory))
                UseSelfHosted(factory);
        }

        public Expression Initializer(TypeInfo type, MarshalSpec spec) =>
            bindings.TryGetDefaultValue(set, type, out var factory)
                ? Helper(BindingMember(factory))
                : DefaultValue(spec);

        // 内部类名在编译单元内唯一，跨文件时按最终归属合并导入。
        public bool WriteImports(ModuleDocument.Builder output)
        {
            var any = false;
            foreach (var group in ReferencedTypes.Where(catalog.TypeOwners.ContainsKey)
                .GroupBy(name => catalog.TypeOwners[name]).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                if (group.Key == fromModulePath) continue;
                WriteImport(output, JsNaming.RelativeSpecifier(fromModulePath, group.Key), group.Order(StringComparer.Ordinal));
                any = true;
            }
            foreach (var (specifier, names) in _imports.Declarations())
                WriteImport(output, specifier, names);
            return any || HasImports;
        }

        public void UseHelper(RuntimeOp operation)
        {
            var name = Resolve(operation);
            _imports.AddPeer(Outputs.Runtime, name);
            requirements.Helpers.Add(name);
            if (RegistersMemory(operation))
            {
                UseHelper(RuntimeOp.MemoryMark);
                UseHelper(RuntimeOp.MemoryRelease);
            }
        }

        public string Resolve(RuntimeOp operation) =>
            catalog.Runtime?.Resolve(operation) ?? throw new MissingIntrinsicException(operation);

        public CallExpression RuntimeCall(RuntimeOp operation, params Expression[] arguments) =>
            Helper(ModuleMember(catalog.Outputs.Runtime, Resolve(operation)), arguments);
    }

    // 仅这三类操作会调用运行时的 RegisterBytes。普通 Span 视图和托管引用无需回收地址区间。
    private static bool RegistersMemory(RuntimeOp operation) =>
        operation is RuntimeOp.MemoryLocAlloc or RuntimeOp.MemoryPinnedReference or RuntimeOp.MemoryRvaPointer;

    private static void WriteImport(ModuleDocument.Builder output, string specifier, IEnumerable<ImportDeclarationSpecifier> bindings)
    {
        var declaration = new ImportDeclaration(NodeList.From(bindings), Literal(specifier), NodeList.Empty<ImportAttribute>());
        output.Add(declaration);
    }

    private static void WriteImport(ModuleDocument.Builder output, string specifier, IEnumerable<string> names) =>
        WriteImport(output, specifier, names.Select(static name => new ImportSpecifier(new Identifier(name))));
}
