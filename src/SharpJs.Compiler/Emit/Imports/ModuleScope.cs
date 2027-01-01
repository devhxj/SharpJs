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
        internal ReflectionModule Reflection { get; set; } = null!;
        public Dictionary<string, StructProjection.Layout> Structures { get; } = new(StringComparer.Ordinal);
        public HashSet<TypeInfo> InboundVectors { get; } = [];
        public IReadOnlyDictionary<string, TypeInfo> TypeTests { get; set; } = new Dictionary<string, TypeInfo>();
        public Dictionary<TypeInfo, System.Collections.Immutable.ImmutableArray<string>> VectorTags { get; } = [];
        // 多条声明可以共享同一个方法。保留真正降到 ESTree 的行，避免被内联的调用冒用其他重载的证据。
        public HashSet<BindingEntry> EmittedBindings { get; } = new(ReferenceEqualityComparer.Instance);
        public IReadOnlyDictionary<string, List<string>> PrimitiveInterfaces { get; set; } =
            new Dictionary<string, List<string>>();
        public bool OpensIterators { get; set; }
        public bool Workers { get; set; }
        public Dictionary<string, WorkerPlan> WorkerModules { get; } = new(ModuleOutputPath.Comparer);
        public HashSet<IrMethod> ManagedIterators { get; } = new(ReferenceEqualityComparer.Instance);
        // 依赖闭包收敛后，按闭合声明统一决定构造入口。跨模块的 newobj 与类声明必须同步。
        public HashSet<(string Type, string Factory)> NativeConstructors { get; } = [];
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
        public LocalFunctions? NestedFunctions { get; private set; }
        public IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? UncheckedReceivers { get; init; }
        public StructuredMethodPipeline Frontend => frontend;
        public bool UsesWorkers => requirements.Workers;
        public bool ComparesAddresses => Frontend.Bindings.Runtime!.ComparesAddresses;
        public string ModulePath => fromModulePath;
        public Dictionary<IrMethod, ExceptionPlan?> ExceptionPlans { get; } = new(ReferenceEqualityComparer.Instance);
        private readonly ModuleImports _imports = new(fromModulePath);
        public IReadOnlySet<string> Declarations => _imports.DeclaredNames;
        public HashSet<string> LocalReferences => _imports.LocalReferences;
        // MoveNext 和内部类可能在验证时跨类型，最终却与目标字段位于同一输出文件。
        public bool OwnsMember(string? module) => module == null || module == fromModulePath;
        public bool HasImports => _imports.HasImports;
        public IEnumerable<string> ModuleDependencies => _imports.Dependencies;
        public bool UsesManagedCursor(IrMethod method) => requirements.ManagedIterators.Contains(method);
        public bool UsesNativeConstructor(string type, string factory) => requirements.NativeConstructors.Contains((type, factory));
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
        public string ReflectionMember(ReflectionInput input) =>
            ModuleMember(requirements.Reflection.Path, requirements.Reflection.Name(input));
        public string ImportedName(string source, string name) => _imports.ImportedName(source, name);
        public string TypeName(string symbol) => catalog.TypeOwners.TryGetValue(symbol, out var target)
            ? ModuleMember(target.Module, target.Name) : symbol;

        public void BindImports()
        {
            foreach (var symbol in ReferencedTypes)
                if (catalog.TypeOwners.TryGetValue(symbol, out var target) && target.Module != fromModulePath)
                    _imports.AddType(target.Module, target.Name);

            _imports.BindImports(catalog.TypeOwners, NestedFunctions);
        }

        /// <summary>在导入别名绑定前固定方法的局部函数投影和最终 ILAst。</summary>
        /// <remarks>入口模块的捕获投影必须先完成，随后所有方法都由同一缓存树发射。</remarks>
        public void PrepareFunctions(ModuleEmitPlan plan, IReadOnlySet<string>? exports)
        {
            var resumed = new Dictionary<IrMethod, LocalFunctions.ResumedOwner>(ReferenceEqualityComparer.Instance);
            var required = new HashSet<string>(LocalReferences, StringComparer.Ordinal);
            foreach (var group in LocalCandidates.Values.GroupBy(candidate => candidate.Owner))
            {
                if (Frontend.PrepareOwner(group.Key, ExceptionPlans.GetValueOrDefault(group.Key)) is not { } owner) continue;
                resumed.Add(group.Key, owner);
                foreach (var candidate in group)
                    if (_imports.ReferencedOnlyBy(candidate.Method.JsName, owner.MoveNext))
                        required.Remove(candidate.Method.JsName);
            }
            // 只有原本由 MoveNext 使用的本模块引用可消去。其他文件请求的名字始终保持模块可见。
            if (exports != null) required.UnionWith(exports);
            NestedFunctions = LocalFunctions.Analyze(plan.Methods, plan.Initializers, LocalCandidates,
                required, Reserved, Frontend.Session.Inspect, resumed);
            if (plan.IsEntry)
                Frontend.PrepareModule(plan.Methods, plan.Initializers, required, NestedFunctions, ExceptionPlans);
        }

        /// <summary>完成白名单改写并把最终树中的运行时操作补入导入计划。</summary>
        public void FinalizeMethod(IrMethod method, bool isExport)
        {
            using var scope = EnterMethod(method);
            var tree = Frontend.FinalizeBody(method, ExceptionPlans.GetValueOrDefault(method),
                NestedFunctions?.Projections.GetValueOrDefault(method), isExport);
            new FinalDependencies(this, tree).Collect();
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

        /// <summary>合成调用和原方法体共用形参作用域时，也要把遮蔽关系交给导入分配器。</summary>
        public void UseInMethod(IrMethod method, RuntimeOp operation)
        {
            using var scope = EnterMethod(method);
            UseHelper(operation);
        }

        public void UseHelper(RuntimeOp operation)
        {
            if (!bindings.InlineOperations.ContainsKey(operation)) UseSelfHosted(Resolve(operation));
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

        private Expression OperationFunction(RuntimeOp operation) =>
            bindings.InlineOperations.TryGetValue(operation, out var rule)
                ? rule.Template.AsFunction(rule.Arity) : new Identifier(OperationMember(operation));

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

        /// <summary>先按操作协议封装可变实参，再选择内联模板或自举导出。两者看到同样的参数和求值顺序。</summary>
        /// <remarks>维度和元组字段在 ILAst 中仍是独立操作数。显式构造与隐式默认值共用相同的封装。</remarks>
        public Expression RuntimeCall(RuntimeOp operation, params Expression[] arguments)
        {
            arguments = operation switch
            {
                RuntimeOp.TupleCreate => [arguments[0], arguments[1], Pack(arguments[2..])],
                RuntimeOp.RectangularGet or RuntimeOp.RectangularAddress => [arguments[0], Pack(arguments[1..])],
                RuntimeOp.RectangularSet => [arguments[0], Pack(arguments[1..^1]), arguments[^1]],
                _ => arguments
            };
            if (bindings.InlineOperations.TryGetValue(operation, out var rule))
            {
                if (arguments.Length != rule.Arity)
                    throw new InvalidOperationException($"{operation} expects {rule.Arity} operands, received {arguments.Length}.");
                return rule.Template.Expand(arguments);
            }
            return Helper(OperationMember(operation), arguments);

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
