using System.Globalization;
using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Bindings;

/// <summary>只标记由宿主路径、编译器操作或模板自由变量产生的全局引用。业务绑定即使同名也没有标记。</summary>
internal static class JsGlobal
{
    private static readonly object Marker = new();
    internal static Identifier Mark(Identifier name)
    {
        name.UserData = Marker;
        return name;
    }

    internal static bool IsReference(Identifier name) => name.UserData == Marker;

    /// <summary>内建标量转换成功时必定产生原始值。只有被词法分析标为全局的名字具有此保证。</summary>
    internal static bool ConvertsToPrimitive(Expression expression) => expression is
        CallExpression { Optional: false, Callee: Identifier { Name: "String" or "Number" or "Boolean" or "BigInt" } id }
            && IsReference(id) ||
        expression is CallExpression { Optional: false, Callee: MemberExpression { Computed: false, Optional: false,
            Object: Identifier { Name: "String" } text, Property: Identifier { Name: "fromCharCode" or "fromCodePoint" } } }
            && IsReference(text);
}

/// <summary>Shared by the metadata compiler and the source analyzer. No Roslyn or assembly state.</summary>
internal sealed class InlineTemplate(Expression root)
{
    internal bool? BooleanConstant => root is BooleanLiteral literal ? literal.Value : null;
    internal bool IsIdentity => root is Identifier { Name: FirstArgument };
    internal bool ProducesPrimitive => JsGlobal.ConvertsToPrimitive(root);
    /// <summary>模板已将缺失值归一化为字面量。结果可能为 null，不能据此省去判空。</summary>
    internal bool CoalescesUndefined => root is LogicalExpression
        { Operator: Operator.NullishCoalescing, Right: Literal };
    private const string ArgumentPrefix = "__arg";
    private const string FirstArgument = ArgumentPrefix + "1";
    private readonly Dictionary<Identifier, int> _references = new();
    private bool _capture;
    private int _directInputs;

    private static Identifier Placeholder(int position) =>
        new(ArgumentPrefix + position.ToString(CultureInfo.InvariantCulture));

    /// <summary>按 ES2022 表达式解析声明，检查从 1 开始的占位符。别名先展开为按原顺序传参的调用。</summary>
    public static bool TryParse(string source, int argumentCount, out InlineTemplate template, out string error, bool alias = false)
    {
        template = null!;
        try
        {
            var scopes = new Dictionary<Node, HashSet<string>>();
            var parser = new Parser(new ParserOptions
            {
                EcmaVersion = EcmaVersion.ES2022,
                // 按解析器已处理提升和解构的声明表读取作用域。模板闭包里的 Math 参数不能当作全局 Math。
                OnNode = (Node node, in OnNodeContext context) =>
                {
                    if (!context.HasScope) return;
                    var names = new HashSet<string>(StringComparer.Ordinal);
                    foreach (var id in context.Scope.VarVariables) names.Add(id.Name);
                    foreach (var id in context.Scope.LexicalVariables) names.Add(id.Name);
                    foreach (var id in context.Scope.Functions) names.Add(id.Name);
                    if (node is IFunction { Id: { } function }) names.Add(function.Name);
                    if (node is IClass { Id: { } type }) names.Add(type.Name);
                    if (names.Count != 0) scopes[node] = names;
                }
            });
            var expression = parser.ParseExpression(source, null, true);
            if (alias)
            {
                if (expression is not (Identifier or MemberExpression))
                {
                    error = "别名必须是函数名或成员访问表达式";
                    return false;
                }
                var args = Enumerable.Range(1, argumentCount).Select(static n => (Expression)Placeholder(n));
                expression = new CallExpression(expression, NodeList.From(args), optional: false);
            }
            template = new InlineTemplate(expression);
            error = template.Analyze(expression, argumentCount, scopes) ?? string.Empty;
            return error.Length == 0;
        }
        catch (ParseErrorException exception)
        {
            error = exception.Message;
            return false;
        }
    }

    private sealed class Locals(HashSet<string> names, Locals? parent)
    {
        public bool Contains(string name) => names.Contains(name) || parent?.Contains(name) == true;
    }

    private string? Analyze(Node node, int count, Dictionary<Node, HashSet<string>> scopes)
    {
        var argumentOrder = new List<int>();
        var pending = new Stack<(Node, bool, Locals?)>();
        pending.Push((node, false, null));
        while (pending.Count > 0)
        {
            var (current, nested, outer) = pending.Pop();
            var locals = scopes.TryGetValue(current, out var names) ? new Locals(names, outer) : outer;
            if (!nested && current is AwaitExpression)
                return "内联表达式不能在同步方法中使用 await";
            if (current is Identifier id)
            {
                var digits = id.Name.StartsWith(ArgumentPrefix, StringComparison.Ordinal)
                    ? id.Name.Substring(ArgumentPrefix.Length) : "";
                if (digits.Length == 0 || digits.Any(static c => c < '0' || c > '9'))
                {
                    if (locals?.Contains(id.Name) != true) JsGlobal.Mark(id);
                    continue;
                }
                if (digits[0] == '0' || !int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var n) || n > count)
                    return $"占位符 {id.Name} 无效，实参数量为 {count}，编号从 1 开始";
                _references[id] = n - 1;
                argumentOrder.Add(n - 1);
                continue;
            }

            // IL has evaluated each argument once. A closure must retain its value even after
            // the caller reuses the slot. Shorthand keys and writable bindings also need locals.
            // 对象属性写入不会改写占位符本身。仍由 NeedsSnapshot 在属性访问前保存有副作用的实参。
            // 给占位符赋值或对其自增则必须创建独立绑定，否则会改写调用方的局部。
            if (current is ArrowFunctionExpression or FunctionExpression or ClassExpression
                or AssignmentExpression and not { Left: MemberExpression, Operator: Operator.Assignment }
                or UpdateExpression or Property { Shorthand: true })
                _capture = true;

            foreach (var child in current.ChildNodes.Reverse())
            {
                if (current is MemberExpression { Computed: false } member && child == member.Property ||
                    current is Property { Computed: false, Shorthand: false } property && child == property.Key ||
                    current is ClassProperty { Computed: false } field && child == field.Key)
                    continue;
                var outside = current is SwitchStatement statement && child == statement.Discriminant;
                pending.Push((child, nested || current is ArrowFunctionExpression or FunctionExpression, outside ? outer : locals));
            }
        }
        // 第一个实参按原序且无条件读一次时，成员查找不会提前到它之前。
        // 后续实参仍须独立判断，例如 getTarget().bind(null, change()) 要先保存 change() 的结果，
        // 这时实参翻译器也会在 change() 之前保存 getTarget()。
        if (count > 0 && argumentOrder.Count == count && argumentOrder.SequenceEqual(Enumerable.Range(0, count)))
            _directInputs = count == 2 && ReadsBothInputs(root) ? 2 : StartsWithInput(root) ? 1 : 0;
        return null;
    }

    // 普通二元运算在取完左右操作数后才做类型转换。占位符左侧的空值检查总会执行，
    // 右侧若只是字面量，便不会在两个实参之间插入调用、getter 或可观察的转换。
    private static bool ReadsBothInputs(Expression expression) => expression switch
    {
        NonLogicalBinaryExpression binary => Input(binary.Left) && Input(binary.Right),
        MemberExpression { Object: Identifier, Property: Identifier, Optional: false, Computed: true } => true,
        _ => false
    };

    private static bool Input(Expression expression) => expression is Identifier or
        LogicalExpression { Operator: Operator.NullishCoalescing, Left: Identifier, Right: Literal };

    private static bool StartsWithInput(Expression expression)
    {
        while (true)
        {
            switch (expression)
            {
                case Identifier id: return id.Name == FirstArgument;
                case BinaryExpression binary: expression = binary.Left; break;
                case ConditionalExpression choice: expression = choice.Test; break;
                case NonUpdateUnaryExpression { Operator: not Operator.Delete } unary: expression = unary.Argument; break;
                case MemberExpression member: expression = member.Object; break;
                case ChainExpression chain: expression = chain.Expression; break;
                // 标为全局的单参数标量转换只读一次实参。局部同名函数和任意对象方法仍需快照。
                case CallExpression conversion when JsGlobal.ConvertsToPrimitive(conversion) &&
                    conversion.Arguments.Count == 1 && conversion.Arguments[0] is Expression argument:
                    expression = argument;
                    break;
                // 与算术降低使用的 Math 内建函数相同。只穿过全局纯运算的首实参，不把普通属性访问提前。
                case CallExpression { Optional: false,
                    Callee: MemberExpression { Object: Identifier { Name: "Math" } math, Computed: false, Optional: false,
                        Property: Identifier { Name: "min" or "max" or "sqrt" or "fround" } } } call when JsGlobal.IsReference(math) &&
                        call.Arguments.Count > 0 && call.Arguments[0] is Expression first:
                    expression = first;
                    break;
                // 只允许接收者位置。直接用成员访问替换 fn() 中的 fn 会意外绑定 this。
                case CallExpression { Callee: MemberExpression method }: expression = method.Object; break;
                default: return false;
            }
        }
    }

    /// <summary>只用于源码中固定的编译器协议，错误表示内部契约本身无效。</summary>
    internal static InlineTemplate Required(string expression, int arity) =>
        TryParse(expression, arity, out var template, out var error) ? template : throw new InvalidDataException(error);

    /// <summary>为已证明由本地原生存储提供的方法构造顺序调用。普通宿主对象的属性查找可能有副作用。</summary>
    /// <remarks>只接受单个方法名，按原顺序各读取一次。调用方必须排除代理、重写和可观察的 getter。</remarks>
    internal static InlineTemplate NativeMethod(string name, int arity)
    {
        if (arity < 1 || !JsIdentifier.IsIdentifierName(name)) throw new ArgumentException(nameof(name));
        var arguments = string.Join(", ", Enumerable.Range(2, arity - 1).Select(i => Placeholder(i).Name));
        var template = Required($"{FirstArgument}.{name}({arguments})", arity);
        template._directInputs = arity;
        return template;
    }
    /// <summary>在已知无绑定的表达式子集上比较语法。括号和排版可变，运算符、访问模式和实参顺序必须一致。</summary>
    /// <remarks>只接受已逐项比较语义字段的节点。遇到新的操作保留原调用，不能仅凭相同子节点推断等价。</remarks>
    internal bool SameOperation(InlineTemplate other) => Same(root, other.Root);

    private Expression Root => root;

    private static bool Same(Node left, Node right)
    {
        if (left.Type != right.Type) return false;
        return (left, right) switch
        {
            (Identifier a, Identifier b) => a.Name == b.Name,
            (NumericLiteral a, NumericLiteral b) => a.Value == b.Value,
            (StringLiteral a, StringLiteral b) => a.Value == b.Value,
            (NullLiteral, NullLiteral) => true,
            (BinaryExpression a, BinaryExpression b) =>
                a.Operator == b.Operator && Same(a.Left, b.Left) && Same(a.Right, b.Right),
            (MemberExpression a, MemberExpression b) =>
                a.Computed == b.Computed && a.Optional == b.Optional && Same(a.Object, b.Object) && Same(a.Property, b.Property),
            (CallExpression a, CallExpression b) =>
                a.Optional == b.Optional && Same(a.Callee, b.Callee) && SameArguments(a, b),
            _ => false
        };

        static bool SameArguments(CallExpression a, CallExpression b)
        {
            if (a.Arguments.Count != b.Arguments.Count) return false;
            for (var i = 0; i < a.Arguments.Count; i++)
                if (!Same(a.Arguments[i], b.Arguments[i])) return false;
            return true;
        }
    }

    // Closure/writable templates already use an eager arrow invocation.
    // For a direct binary operation JS evaluates both operands left-to-right
    // before coercion. A member lookup or call can run code between operands.
    internal bool NeedsSnapshot(int arity, int index) => !_capture && (index >= _directInputs || index >= arity);

    public Expression Expand(Expression[] arguments)
    {
        // The IL stack has eagerly evaluated every argument, including unused placeholders.
        if (arguments.Length == 1 && arguments[0] is ObjectExpression record && root is MemberExpression
            { Computed: false, Optional: false, Object: Identifier { Name: FirstArgument }, Property: Identifier field }
            && ImmediateField(record, field.Name) is { } value) return value;
        // 仅包含常量和局部读取的模板没有隐式用户转换。带调用的插值仍须在进入模板前求值一次。
        var capture = _capture;
        for (int i = _directInputs; i < arguments.Length && !capture; i++)
            capture = arguments[i] is not (Literal or Identifier or ThisExpression or
                NonUpdateUnaryExpression { Operator: Operator.UnaryNegation, Argument: NumericLiteral }) &&
                !(arguments[i] is TemplateLiteral text && text.Expressions.All(static x => x is Literal or Identifier));
        if (!capture) return (Expression)new Substitute(_references, arguments).Visit(root)!;

        return new CallExpression(AsFunction(arguments.Length), NodeList.From(arguments), optional: false);
    }

    /// <summary>用模板自身的形参绑定占位符。被作为值传递的操作与需要保留求值顺序的调用共用此入口。</summary>
    internal ArrowFunctionExpression AsFunction(int arity) =>
        new(NodeList.From(Enumerable.Range(1, arity).Select(static i => (Node)Placeholder(i))),
            root, expression: true, async: false);

    // 例如 ldftn 创建的 { fn, arity, key } 立即投影为函数。只消去其余字段都是常量的
    // 普通记录，保留展开项、访问器、重复定义和有副作用的初始化。选中成员访问会改变 this，故也保留。
    private static Expression? ImmediateField(ObjectExpression record, string field)
    {
        Expression? result = null;
        foreach (var entry in record.Properties)
        {
            if (entry is not ObjectProperty { Kind: PropertyKind.Init, Computed: false, Method: false,
                Key: Identifier { Name: not "__proto__" } key, Value: Expression value }) return null;
            if (key.Name == field)
            {
                if (result != null || value is not (Identifier or Literal or ArrowFunctionExpression)) return null;
                result = value;
            }
            else if (value is not Literal) return null;
        }
        return result;
    }

    private sealed class Substitute(Dictionary<Identifier, int> references, Expression[] arguments) : AstRewriter
    {
        protected override object VisitIdentifier(Identifier node) =>
            references.TryGetValue(node, out var index) ? arguments[index] : node;
    }
}
