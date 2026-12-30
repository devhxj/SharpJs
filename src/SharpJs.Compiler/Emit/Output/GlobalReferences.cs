using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

/// <summary>按实际 JS 词法作用域限定被遮蔽的宿主引用。保留所有业务声明、属性名和未被遮蔽的原生拼写。</summary>
/// <remarks>模板先由解析器识别自由变量。只有原生引用带标记，不能按标识符文本批量替换模块中的 Math。
/// 同一模板会在不同作用域反复使用，替换时必须保留原节点。</remarks>
internal sealed class GlobalReferences(Module program) : AstRewriter
{
    internal const string RootExport = "globalObject";
    private const string Root = HostDeclaration.GlobalObject;
    private readonly Dictionary<string, int> visible = new(StringComparer.Ordinal);
    private readonly Stack<string> bindings = [];
    internal string? RootImport { get; private set; }

    public override object Visit(Node node)
    {
        var saved = bindings.Count;
        switch (node)
        {
            case Module module:
                foreach (var statement in module.Body) Declare(statement);
                break;
            case IFunction function:
                if (function.Id != null) Bind(function.Id);
                foreach (var parameter in function.Params) Bind(parameter);
                break;
            case BlockStatement block:
                foreach (var statement in block.Body) Declare(statement);
                break;
            case IClass { Id: { } name }: Bind(name); break;
            case CatchClause { Param: { } error }: Bind(error); break;
            case ForStatement { Init: VariableDeclaration init }: Declare(init); break;
            case ForInStatement { Left: VariableDeclaration key }: Declare(key); break;
            case ForOfStatement { Left: VariableDeclaration item }: Declare(item); break;
        }
        var result = (Node)base.Visit(node)!;
        while (bindings.Count > saved)
        {
            var name = bindings.Pop();
            if (--visible[name] == 0) visible.Remove(name);
        }
        if (result != node && result.UserData == null && node.UserData is SourcePosition origin)
            result.UserData = origin;
        return result;
    }

    private void Declare(Statement statement)
    {
        switch (statement)
        {
            case ExportNamedDeclaration { Declaration: { } declaration }: Declare(declaration); break;
            case ImportDeclaration import:
                foreach (var specifier in import.Specifiers) Bind(specifier.Local);
                break;
            case FunctionDeclaration { Id: { } function }: Bind(function); break;
            case ClassDeclaration { Id: { } type }: Bind(type); break;
            case VariableDeclaration variables:
                foreach (var variable in variables.Declarations) Bind(variable.Id);
                break;
        }
    }

    private void Bind(Node pattern)
    {
        switch (pattern)
        {
            case Identifier id:
                bindings.Push(id.Name);
                visible[id.Name] = visible.GetValueOrDefault(id.Name) + 1;
                break;
            case AssignmentPattern assignment: Bind(assignment.Left); break;
            case RestElement rest: Bind(rest.Argument); break;
            case AssignmentProperty property: Bind(property.Value); break;
            case ArrayPattern or ObjectPattern:
                foreach (var part in pattern.ChildNodes) Bind(part);
                break;
        }
    }

    protected override object VisitIdentifier(Identifier node)
    {
        if (!JsGlobal.IsReference(node) || !visible.ContainsKey(node.Name)) return node;
        // 当 globalThis 自身也被遮蔽时，从不依赖业务模块的叶文件取得全局对象，避免动态求值和初始化环。
        var root = new Identifier(visible.ContainsKey(Root) ? RootImport ??= AllocateRoot() : Root);
        return node.Name == Root ? root : new MemberExpression(root, new Identifier(node.Name), false, false);
    }

    private string AllocateRoot()
    {
        var names = new JsNameScope();
        var nodes = new Stack<Node>();
        nodes.Push(program);
        while (nodes.TryPop(out var current))
        {
            if (current is Identifier id) names.Reserve(id.Name);
            foreach (var child in current.ChildNodes) nodes.Push(child);
        }
        return names.AllocateNumbered(RootExport);
    }

    // 自由函数调用和标签模板不能因限定全局名而给 this 绑定一个新接收者。
    protected override object VisitCallExpression(CallExpression node)
    {
        var result = (CallExpression)base.VisitCallExpression(node)!;
        return node.Callee is Identifier && result.Callee is MemberExpression member
            ? new CallExpression(Unbound(member), result.Arguments, result.Optional) : result;
    }

    protected override object VisitTaggedTemplateExpression(TaggedTemplateExpression node)
    {
        var result = (TaggedTemplateExpression)base.VisitTaggedTemplateExpression(node)!;
        return node.Tag is Identifier && result.Tag is MemberExpression member
            ? new TaggedTemplateExpression(Unbound(member), result.Quasi) : result;
    }

    private static SequenceExpression Unbound(MemberExpression member) =>
        new(NodeList.From<Expression>(new NumericLiteral(0, "0"), member));

    protected override object VisitObjectProperty(ObjectProperty node)
    {
        if (node is { Shorthand: true, Value: Identifier id } && VisitIdentifier(id) is Expression value && value != id)
            return new ObjectProperty(node.Kind, node.Key, value, false, false, false);
        return base.VisitObjectProperty(node)!;
    }
}
