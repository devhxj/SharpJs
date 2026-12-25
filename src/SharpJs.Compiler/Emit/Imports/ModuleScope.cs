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
    /// <summary>按导出名合并各模块请求的外部资产、自托管绑定及运行时入口。</summary>
    private sealed class RuntimeRequirements
    {
        public SortedDictionary<string, BindingEntry> Bindings { get; } = new(StringComparer.Ordinal);
        public SortedDictionary<string, BindingEntry> SelfHosted { get; } = new(StringComparer.Ordinal);
        public SortedSet<string> Helpers { get; } = new(StringComparer.Ordinal);
    }

    /// <summary>一个输出模块的符号、依赖及方法级发射决策。</summary>
    /// <remarks>收集阶段使用输出路径和原始导出名，渲染时才解析为编码后的 specifier 和局部别名。</remarks>
    private sealed partial class ModuleScope(string fromModulePath, ModuleCatalog catalog, BindingTable bindings,
        bool hasFilters, StructuredMethodPipeline frontend, RuntimeRequirements requirements)
    {
        public HashSet<string> TypeImports { get; } = new(StringComparer.Ordinal);
        internal readonly HashSet<IrMethod> MemoryScopes = new(ReferenceEqualityComparer.Instance);
        public Ir.ILAst.LocalFunctions? NestedFunctions { get; set; }
        public List<string> RecoveredMachines { get; } = [];
        public IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? UncheckedReceivers { get; init; }
        public StructuredMethodPipeline Frontend => frontend;
        public GeneratedModules Outputs => catalog.Outputs;
        public Dictionary<IrMethod, ExceptionPlan?> ExceptionPlans { get; } = new(ReferenceEqualityComparer.Instance);
        private readonly ModuleImports _imports = new(fromModulePath);
        public bool HasImports => _imports.HasImports;
        public bool Reserved(string name) => _imports.Reserved(name);
        public void Reserve(string name) => _imports.Reserve(name);
        public void CollectRequiredExports(Dictionary<string, SortedSet<string>> required) => _imports.CollectRequiredExports(required);
        public string ModuleMember(string? path, string name) => _imports.ModuleMember(path, name);

        private void UseSelfHosted(BindingEntry entry)
        {
            if (fromModulePath != Outputs.Bindings)
                _imports.AddNamed(JsNaming.RelativeSpecifier(fromModulePath, Outputs.Bindings), entry.RuntimeExport);
            requirements.SelfHosted.TryAdd(entry.RuntimeExport, entry);
        }

        public void CollectDefault(TypeInfo type)
        {
            if (bindings.TryGetDefaultValue(type.Display, out var factory))
                UseSelfHosted(factory);
        }

        public Expression Initializer(TypeInfo type, MarshalSpec spec) =>
            bindings.TryGetDefaultValue(type.Display, out var factory)
                ? Helper(ModuleMember(Outputs.Bindings, factory.RuntimeExport))
                : DefaultValue(spec);

        // 类型声明位于同一模块时，内部引用无需自导入。其他模块的类型导入固定排在别名导入之前。
        public bool WriteImports(ModuleDocument.Builder output, bool includeTypes = true)
        {
            var importTypes = includeTypes && TypeImports.Count > 0;
            if (importTypes)
                WriteImport(output, JsNaming.RelativeSpecifier(fromModulePath, Outputs.Types), TypeImports.Order(StringComparer.Ordinal));
            foreach (var (specifier, names) in _imports.Declarations())
                WriteImport(output, specifier, names);
            return importTypes || HasImports;
        }

        public void UseHelper(RuntimeOp operation)
        {
            var name = Resolve(operation);
            _imports.AddPeer(Outputs.Runtime, name);
            requirements.Helpers.Add(name);
        }

        public string Resolve(RuntimeOp operation) =>
            catalog.Runtime?.Resolve(operation) ?? throw new MissingIntrinsicException(operation);

        public CallExpression RuntimeCall(RuntimeOp operation, params Expression[] arguments) =>
            Helper(ModuleMember(catalog.Outputs.Runtime, Resolve(operation)), arguments);
    }

    private static void WriteImport(ModuleDocument.Builder output, string specifier, IEnumerable<ImportDeclarationSpecifier> bindings)
    {
        var declaration = new ImportDeclaration(NodeList.From(bindings), Literal(specifier), NodeList.Empty<ImportAttribute>());
        output.Add(declaration);
    }

    private static void WriteImport(ModuleDocument.Builder output, string specifier, IEnumerable<string> names) =>
        WriteImport(output, specifier, names.Select(static name => new ImportSpecifier(new Identifier(name))));
}
