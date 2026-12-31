using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class ModuleScope
    {
        private Dictionary<ModuleRecord, Identifier>? _entries;
        private Dictionary<string, ModuleRecord>? _fieldOwners;

        /// <summary>同一文件的多个入口可在求值中途互相访问。先建立全部入口，再按实际调用触发各自的构造器。</summary>
        /// <remarks>单个初始化器直接在模块顶层运行。多入口的合成名在类和方法参数均已登记后分配。</remarks>
        internal void PrepareInitializers(ModuleEmitPlan plan)
        {
            if (plan.Initializers.Count < 2) return;
            _entries = new(ReferenceEqualityComparer.Instance);
            _fieldOwners = new(StringComparer.Ordinal);
            foreach (var initializer in plan.Initializers)
            {
                var owner = initializer.OwnerModule!;
                _entries.Add(owner, new Identifier(ReserveDeclaration("$initialize")));
                foreach (var field in owner.Assembly.Metadata.GetTypeDefinition(owner.TypeHandle).GetFields())
                    _fieldOwners.Add(owner.Symbols.Local(field), owner);
            }
        }

        internal Identifier? InitializerEntry(IrMethod method) =>
            method.OwnerModule is { } owner ? _entries?.GetValueOrDefault(owner) : null;

        internal Identifier? FieldInitializer(string? path, string name, ModuleRecord? caller)
        {
            if (_fieldOwners == null || !OwnsMember(path) ||
                !_fieldOwners.TryGetValue(name, out var owner) || ReferenceEquals(owner, caller)) return null;
            return _entries![owner];
        }
    }

    /// <summary>为每个构造器重载分配独立工厂，先创建对象，再以该对象为接收者调用对应的 .ctor。</summary>
    private static MethodDefinition ConstructorFactory(string jsClass, string factory, string constructor,
        IReadOnlyList<string> parameters)
    {
        var arguments = parameters.Select(static name => (Expression)new Identifier(name)).ToArray();
        var body = BodyOf([
            new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                new VariableDeclarator(new Identifier("$o"), NewExpressionOf(jsClass)))),
            new NonSpecialExpressionStatement(Invoke(Member(new Identifier("$o"), constructor), arguments)),
            new ReturnStatement(new Identifier("$o"))
        ]);
        return MethodOf(factory, parameters, body, isStatic: true);
    }

    // .cctor 可能含有 return，移到模块顶层时仍需保留函数边界。
    private static Statement InvokeInitializer(FunctionBody initializer, ModuleScope imports, string? typeName,
        bool awaitResult = false)
    {
        // ESM 求值失败由加载器缓存。这里保留 CLR 的异常外层和原始 cause，不再添加另一份重试状态。
        if (typeName != null)
        {
            var cause = new Identifier("$initCause");
            var error = InitializationError(imports, typeName, cause);
            initializer = BodyOf([new TryStatement(Block([.. initializer.Body]),
                new CatchClause(cause, Block(new ThrowStatement(error))), null)]);
        }
        var arrow = new ArrowFunctionExpression(NodeList.Empty<Node>(), initializer, expression: false, async: awaitResult);
        var call = Invoke(arrow);
        return new NonSpecialExpressionStatement(awaitResult ? new AwaitExpression(call) : call);
    }

    private static Expression InitializationError(ModuleScope imports, string displayTag, Identifier cause) =>
        imports.RuntimeCall(RuntimeOp.TypeInitializationError, Literal(displayTag.Replace('/', '+')), cause);

    private static Statement InitializeType(string jsClass) =>
        new NonSpecialExpressionStatement(Invoke(Member(new Identifier(jsClass), "$ensureInitialized")));

    private static string InitializedStorage(string name) => "$storage" + name;

    // Static accessors also cover indirect accesses. A setter runs after its
    // argument has been evaluated, as required for stsfld.
    private static void AddInitializedField(List<Node> members, string jsClass, InternalFieldPlan field)
    {
        var storage = InitializedStorage(field.JsName);
        var value = Member(new Identifier(jsClass), storage);
        members.Add(FieldOf(storage, field.RequiresConstruction ? Null() : field.InitExpression, isStatic: true));
        members.Add(MethodOf(field.JsName, [], BodyOf([
            InitializeType(jsClass), new ReturnStatement(value)
        ]), true, PropertyKind.Get));
        members.Add(MethodOf(field.JsName, ["$value"], BodyOf([
            InitializeType(jsClass), new NonSpecialExpressionStatement(Assign(value, new Identifier("$value")))
        ]), true, PropertyKind.Set));
    }

    // 每个闭合类型拥有自己的入口。先把入口换成空操作，递归进入只看到已经写入的字段。
    // 捕获所有 JS 异常，失败时把入口换成重抛同一个包装异常的闭包，不能重试用户代码。
    private static void AddLazyInitializer(List<Node> members, string jsClass, string displayTag,
        List<InternalFieldPlan> fields, FunctionBody body, ModuleScope imports, string? sharedKey)
    {
        var owner = new Identifier(jsClass);
        // Struct defaults may require a class declared later in the same module.
        // Allocate them on first access, before the first user instruction.
        var defaults = fields.Where(field => field.RequiresConstruction).Select(field =>
            new NonSpecialExpressionStatement(Assign(Member(owner, InitializedStorage(field.JsName)), field.InitExpression)));

        var entry = Member(owner, "$ensureInitialized");
        var initializer = BodyOf([.. defaults, .. body.Body]);
        if (sharedKey != null) initializer = imports.SharedInitializer(sharedKey, initializer);
        var once = Once(entry, displayTag, initializer, imports);
        if (sharedKey == null)
            members.Add(MethodOf("$ensureInitialized", [], once, isStatic: true));
        else
            // 缓存的 ESM 仍保留上一个宿主写入的空操作或重抛闭包。新堆必须从首次访问重新开始。
            imports.WorkerModule!.Startup.Add(new NonSpecialExpressionStatement(Assign(entry,
                new ArrowFunctionExpression(NodeList.Empty<Node>(), once, false, false))));
    }

    /// <summary>递归进入时只观察已经写入的状态。失败后保留同一个包装异常，防止再次运行用户代码。</summary>
    private static FunctionBody Once(Expression entry, string displayTag, FunctionBody body, ModuleScope imports)
    {
        var cause = new Identifier("$initCause");
        var error = new Identifier("$initError");
        var wrapped = InitializationError(imports, displayTag, cause);
        return BodyOf([
            ReplaceEntry([]),
            new TryStatement(Block([.. body.Body]), new CatchClause(cause, Block(
                new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(new VariableDeclarator(error, wrapped))),
                ReplaceEntry([new ThrowStatement(error)]),
                new ThrowStatement(error))), null)
        ]);

        Statement ReplaceEntry(Statement[] statements) => new NonSpecialExpressionStatement(Assign(entry,
            new ArrowFunctionExpression(NodeList.Empty<Node>(), BodyOf(statements), expression: false, async: false)));
    }
}
