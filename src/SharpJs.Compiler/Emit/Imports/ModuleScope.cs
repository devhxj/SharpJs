using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>按实现身份收集自举方法及运行时入口。</summary>
    private sealed class EmissionRequirements
    {
        public HashSet<SelfHostedBinding> Requested { get; } = [];
        public Dictionary<string, StructProjection.Layout> Structures { get; } = new(StringComparer.Ordinal);
        public HashSet<TypeInfo> InboundVectors { get; } = [];
        public IReadOnlyDictionary<string, TypeInfo> TypeTests { get; set; } = new Dictionary<string, TypeInfo>();
        public Dictionary<TypeInfo, System.Collections.Immutable.ImmutableArray<string>> VectorTags { get; } = [];
        // 多条声明可以共享同一个方法。保留真正降到 ESTree 的行，避免被内联的调用冒用其他重载的证据。
        public HashSet<BindingEntry> EmittedBindings { get; } = new(ReferenceEqualityComparer.Instance);
        public IReadOnlyDictionary<string, List<string>> PrimitiveInterfaces { get; set; } =
            new Dictionary<string, List<string>>();
        public bool OpensIterators { get; set; }
        public HashSet<IrMethod> ManagedIterators { get; } = new(ReferenceEqualityComparer.Instance);
    }

    /// <summary>一个输出模块的符号、依赖及方法级发射决策。</summary>
    /// <remarks>收集阶段使用输出路径和原始导出名，渲染时才解析为编码后的 specifier 和局部别名。</remarks>
    private sealed partial class ModuleScope(string fromModulePath, ModuleCatalog catalog, AssemblySet set,
        TypeNameFormatter formatter, BindingTable bindings,
        bool hasFilters, StructuredMethodPipeline frontend, EmissionRequirements requirements)
    {
        public HashSet<string> ReferencedTypes { get; } = new(StringComparer.Ordinal);
        public IReadOnlyDictionary<IrMethod, LocalFunctions.Candidate> LocalCandidates { get; set; } =
            System.Collections.Immutable.ImmutableDictionary<IrMethod, LocalFunctions.Candidate>.Empty;
        public Ir.ILAst.LocalFunctions? NestedFunctions { get; set; }
        public IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? UncheckedReceivers { get; init; }
        public StructuredMethodPipeline Frontend => frontend;
        public Dictionary<IrMethod, ExceptionPlan?> ExceptionPlans { get; } = new(ReferenceEqualityComparer.Instance);
        private readonly ModuleImports _imports = new(fromModulePath);
        public IReadOnlySet<string> Declarations => _imports.DeclaredNames;
        public HashSet<string> LocalReferences => _imports.LocalReferences;
        public bool HasImports => _imports.HasImports;
        public IEnumerable<string> ModuleDependencies => _imports.Dependencies;
        public bool UsesManagedCursor(IrMethod method) => requirements.ManagedIterators.Contains(method);
        public bool Reserved(string name) => _imports.Reserved(name);
        public bool CapturesType(string key, string name) => _imports.CapturesType(key, name);
        public void Reserve(string name) => _imports.Reserve(name);

        private ModuleImports.MethodScope EnterMethod(IrMethod ir) =>
            new(_imports, ir, LocalCandidates.GetValueOrDefault(ir)?.Owner);

        private void UseType(string key)
        {
            ReferencedTypes.Add(key);
            _imports.UseType(key);
        }

        /// <summary>按最终模块分配合成声明名，避开用户导出、导入别名、类型和局部绑定。</summary>
        public string ReserveDeclaration(string stem) => _imports.ReserveDeclaration(stem);
        public void CollectRequiredExports(Dictionary<string, SortedSet<string>> required) => _imports.CollectRequiredExports(required);
        public void Evaluate(string path) => _imports.Evaluate(path);
        public string ModuleMember(string? path, string name) => _imports.ModuleMember(path, name);
        public string ImportedName(string source, string name) => _imports.ImportedName(source, name);
        public string TypeName(string symbol) => catalog.TypeOwners.TryGetValue(symbol, out var target)
            ? ModuleMember(target.Module, target.Name) : symbol;

        public void BindImports()
        {
            foreach (var symbol in ReferencedTypes)
                if (catalog.TypeOwners.TryGetValue(symbol, out var target) && target.Module != fromModulePath)
                    _imports.AddType(target.Module, target.Name);

            _imports.BindImports(catalog.TypeOwners);
        }

        private void UseSelfHosted(SelfHostedBinding source)
        {
            _imports.AddPeer(source.ModulePath, catalog.LocalName(source));
            requirements.Requested.Add(source);
        }

        public string BindingMember(BindingEntry entry)
        {
            requirements.EmittedBindings.Add(entry);
            return ModuleMember(entry.SelfHosted!.ModulePath, catalog.LocalName(entry.SelfHosted));
        }

        public void Include(ModuleScope type)
        {
            _imports.Include(type._imports);
            ReferencedTypes.UnionWith(type.ReferencedTypes);
            foreach (var pair in type.ExceptionPlans) ExceptionPlans.Add(pair.Key, pair.Value);
        }

        /// <summary>隐式存储没有单独的 initobj 站点。先登记整棵默认值的导入，等别名分配后再生成表达式。</summary>
        public DefaultValuePlan CollectDefault(TypeInfo type)
        {
            var plan = DefaultValuePlan.Resolve(set, formatter, bindings, type);
            if (plan.Factory is { } factory) UseSelfHosted(factory.SelfHosted!);
            if (plan.Layout is { } layout) UseType(layout.ClassKey);
            if (plan.Operation is { } operation) UseHelper(operation);
            foreach (var argument in plan.Arguments)
                if (argument.Type is { } input) CollectDefault(input);
            return plan;
        }

        public Expression Initializer(TypeInfo type) => Initializer(type, MarshallingTable.Storage(type, formatter));

        public Expression Initializer(TypeInfo type, MarshalSpec spec)
        {
            var plan = DefaultValuePlan.Resolve(set, formatter, bindings, type);
            if (plan.Factory is { } factory) return Helper(BindingMember(factory), plan.Arguments.Select(Argument).ToArray());
            if (plan.Layout is { } layout) return NewExpressionOf(TypeName(layout.ClassKey));
            if (plan.Operation is not { } operation) return DefaultValue(spec);
            return RuntimeCall(operation, plan.Arguments.Select(Argument).ToArray());

            Expression Argument(DefaultArgument argument) => argument.Type is not { } input
                ? Constant(argument.Constant)
                : Initializer(input);
        }

        public bool WriteImports(ModuleDocument.Builder output)
        {
            foreach (var (specifier, names) in _imports.Declarations())
                WriteImport(output, specifier, names);
            return HasImports;
        }

        public void UseHelper(RuntimeOp operation)
        {
            UseSelfHosted(Resolve(operation));
            if (RegistersMemory(operation))
            {
                UseHelper(RuntimeOp.MemoryMark);
                UseHelper(RuntimeOp.MemoryRelease);
            }
        }

        private SelfHostedBinding Resolve(RuntimeOp operation) =>
            bindings.Operations.GetValueOrDefault(operation) ?? throw new MissingIntrinsicException(operation);

        private string OperationMember(RuntimeOp operation)
        {
            var target = Resolve(operation);
            return ModuleMember(target.ModulePath, catalog.LocalName(target));
        }

        /// <summary>在运行时调用边界按协议收集可变数量的操作数，保留 CIL 的求值顺序。</summary>
        /// <remarks>维度和元组字段在 ILAst 中仍是独立操作数。显式构造与隐式默认值共用相同的封装。</remarks>
        internal Expression? PrimitiveSources(string typeName) =>
            requirements.PrimitiveInterfaces.TryGetValue(typeName, out var sources)
                ? new ArrayExpression(NodeList.From<Expression?>(sources.Select(name => (Expression?)Literal(name)).ToArray()))
                : null;

        internal Expression TestType(RuntimeOp operation, Expression value, string type, bool? unbox = null)
        {
            Expression[] args = unbox.HasValue ? [value, Literal(type), ExprBoolean(unbox.Value)] : [value, Literal(type)];
            if (PrimitiveSources(type) is { } sources) args = [.. args, sources];
            return RuntimeCall(operation, args);
        }

        public CallExpression RuntimeCall(RuntimeOp operation, params Expression[] arguments)
        {
            var name = OperationMember(operation);
            return operation switch
            {
                RuntimeOp.TupleCreate => Helper(name, arguments[0], arguments[1], Pack(arguments[2..])),
                RuntimeOp.RectangularGet or RuntimeOp.RectangularAddress => Helper(name, arguments[0], Pack(arguments[1..])),
                RuntimeOp.RectangularSet => Helper(name, arguments[0], Pack(arguments[1..^1]), arguments[^1]),
                _ => Helper(name, arguments)
            };

            static ArrayExpression Pack(Expression[] items) => new(NodeList.From<Expression?>(items));
        }
    }

    // 仅这三类操作会调用运行时的 RegisterBytes。普通 Span 视图和托管引用无需回收地址区间。
    private static bool RegistersMemory(RuntimeOp operation) =>
        operation is RuntimeOp.MemoryLocAlloc or RuntimeOp.MemoryPinnedReference or RuntimeOp.MemoryRvaPointer;

    private static void WriteImport(ModuleDocument.Builder output, string specifier, IEnumerable<ImportDeclarationSpecifier> bindings)
    {
        var declaration = new ImportDeclaration(NodeList.From(bindings), Literal(specifier), NodeList.Empty<ImportAttribute>());
        output.Add(declaration);
    }

}
