using System.Globalization;
using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Bindings;

/// <summary>Shared by the metadata compiler and the source analyzer. No Roslyn or assembly state.</summary>
internal sealed class InlineTemplate(Expression root)
{
    private const string ArgumentPrefix = "__arg";
    private const string FirstArgument = ArgumentPrefix + "1";
    private const string SecondArgument = ArgumentPrefix + "2";
    private readonly Dictionary<Identifier, int> _references = new();
    private bool _capture;
    private bool _conditional;
    private bool _directInput;
    private readonly List<int> _argumentOrder = [];

    private static Identifier Placeholder(int position) =>
        new(ArgumentPrefix + position.ToString(CultureInfo.InvariantCulture));

    /// <summary>按 ES2022 表达式解析声明，检查从 1 开始的占位符。别名先展开为按原顺序传参的调用。</summary>
    public static bool TryParse(string source, int argumentCount, out InlineTemplate template, out string error, bool alias = false)
    {
        template = null!;
        try
        {
            var parser = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 });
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
            error = template.Analyze(expression, argumentCount) ?? string.Empty;
            return error.Length == 0;
        }
        catch (ParseErrorException exception)
        {
            error = exception.Message;
            return false;
        }
    }

    private string? Analyze(Node node, int count)
    {
        var pending = new Stack<(Node, bool)>();
        pending.Push((node, false));
        while (pending.Count > 0)
        {
            var (current, nested) = pending.Pop();
            if (!nested && current is AwaitExpression)
                return "内联表达式不能在同步方法中使用 await";
            if (current is Identifier id && id.Name.StartsWith(ArgumentPrefix, StringComparison.Ordinal))
            {
                var digits = id.Name.Substring(ArgumentPrefix.Length);
                if (digits.Length == 0 || digits.Any(static c => c < '0' || c > '9')) continue;
                if (digits[0] == '0' || !int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var n) || n > count)
                    return $"占位符 {id.Name} 无效，实参数量为 {count}，编号从 1 开始";
                _references[id] = n - 1;
                _argumentOrder.Add(n - 1);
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
            if (current is ConditionalExpression or LogicalExpression) _conditional = true;

            foreach (var child in current.ChildNodes.Reverse())
            {
                if (current is MemberExpression { Computed: false } member && child == member.Property ||
                    current is Property { Computed: false, Shorthand: false } property && child == property.Key ||
                    current is ClassProperty { Computed: false } field && child == field.Key)
                    continue;
                pending.Push((child, nested || current is ArrowFunctionExpression or FunctionExpression));
            }
        }
        // 第一个实参按原序且无条件读一次时，成员查找不会提前到它之前。
        // 后续实参仍须独立判断，例如 getTarget().bind(null, change()) 要先保存 change() 的结果，
        // 这时实参翻译器也会在 change() 之前保存 getTarget()。
        _directInput = count > 0 && _argumentOrder.Count == count &&
            _argumentOrder.SequenceEqual(Enumerable.Range(0, count)) && StartsWithInput(root);
        return null;
    }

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
                // 只允许接收者位置。直接用成员访问替换 fn() 中的 fn 会意外绑定 this。
                case CallExpression { Callee: MemberExpression method }: expression = method.Object; break;
                default: return false;
            }
        }
    }

    // Match the parsed operand tree, including null handling and order.
    internal bool MatchesIntegerSelection(bool greater) => root is ConditionalExpression
    {
        Test: BinaryExpression { Left: Identifier { Name: FirstArgument }, Right: Identifier { Name: SecondArgument } } test,
        Consequent: Identifier { Name: FirstArgument },
        Alternate: Identifier { Name: SecondArgument }
    } && test.Operator == (greater ? Operator.GreaterThanOrEqual : Operator.LessThanOrEqual);

    internal bool IsNumberNaN => root is CallExpression { Optional: false,
        Callee: MemberExpression { Computed: false, Optional: false, Object: Identifier { Name: "Number" },
            Property: Identifier { Name: "isNaN" } }, Arguments.Count: 1 } call &&
        call.Arguments[0] is Identifier { Name: FirstArgument };

    internal bool MatchesInfinity(bool negative) => root is BinaryExpression
        { Operator: Operator.StrictEquality, Left: Identifier { Name: FirstArgument } } comparison &&
        (negative ? comparison.Right is UnaryExpression { Operator: Operator.UnaryNegation, Argument: Identifier { Name: "Infinity" } }
                  : comparison.Right is Identifier { Name: "Infinity" });

    /// <summary>核实实例模板按原序读取每个显式形参一次。接收者和附加常量的消去由调用方证明。</summary>
    internal InlineTemplate? ScalarComparison(bool hash)
    {
        if (root is not BinaryExpression { Left: Identifier { Name: SecondArgument } } binary ||
            (hash ? binary is not { Operator: Operator.BitwiseOr, Right: NumericLiteral { Value: 0 } }
                  : binary is not { Operator: Operator.StrictEquality, Right: Identifier { Name: "__arg3" } }))
            return null;
        // 重建占位符编号，保持通用模板的求值与捕获约定。不要把已删去的工厂藏到未使用的实参中。
        var expression = new NonLogicalBinaryExpression(binary.Operator, Placeholder(1), hash ? binary.Right : Placeholder(2));
        var projected = new InlineTemplate(expression);
        return projected.Analyze(expression, hash ? 1 : 2) == null ? projected : null;
    }

    internal bool IsStringLength => root is BinaryExpression
    {
        Operator: Operator.BitwiseOr, Right: NumericLiteral { Value: 0 },
        Left: MemberExpression { Computed: false, Optional: false, Object: Identifier { Name: FirstArgument },
            Property: Identifier { Name: "length" } }
    };

    internal bool IsCharCodeAt => root is BinaryExpression
    {
        Operator: Operator.BitwiseOr, Right: NumericLiteral { Value: 0 },
        Left: CallExpression { Optional: false, Callee: MemberExpression { Computed: false, Optional: false,
            Object: Identifier { Name: FirstArgument }, Property: Identifier { Name: "charCodeAt" } },
            Arguments.Count: 1 } call
    } && call.Arguments[0] is BinaryExpression { Operator: Operator.BitwiseOr, Left: Identifier { Name: SecondArgument },
        Right: NumericLiteral { Value: 0 } };

    internal bool IsOrdinalStringEquality => root is BinaryExpression
    {
        Operator: Operator.StrictEquality,
        Left: LogicalExpression { Operator: Operator.NullishCoalescing, Left: Identifier { Name: FirstArgument }, Right: NullLiteral },
        Right: LogicalExpression { Operator: Operator.NullishCoalescing, Left: Identifier { Name: SecondArgument }, Right: NullLiteral }
    };

    internal bool IsStringConcat => root is BinaryExpression
    {
        Operator: Operator.Addition,
        Left: LogicalExpression { Operator: Operator.NullishCoalescing, Left: Identifier { Name: FirstArgument }, Right: StringLiteral { Value: "" } },
        Right: LogicalExpression { Operator: Operator.NullishCoalescing, Left: Identifier { Name: SecondArgument }, Right: StringLiteral { Value: "" } }
    };

    // Closure/writable templates already use an eager arrow invocation.
    // For a direct binary operation JS evaluates both operands left-to-right
    // before coercion. A member lookup or call can run code between operands.
    internal bool NeedsSnapshot(int arity, int index)
    {
        if (_capture || index == 0 && _directInput) return false;
        if (_conditional || _argumentOrder.Count != arity || _argumentOrder[index] != index) return true;
        return root switch
        {
            BinaryExpression { Left: Identifier, Right: Identifier } when arity == 2 => false,
            MemberExpression { Object: Identifier, Property: Identifier, Optional: false, Computed: true } when arity == 2 => false,
            _ => true
        };
    }

    public Expression Expand(Expression[] arguments)
    {
        // The IL stack has eagerly evaluated every argument, including unused placeholders.
        if (arguments.Length == 1 && arguments[0] is ObjectExpression record && root is MemberExpression
            { Computed: false, Optional: false, Object: Identifier { Name: FirstArgument }, Property: Identifier field }
            && ImmediateField(record, field.Name) is { } value) return value;
        var eager = arguments.Length == 1 && _directInput ||
            !_conditional && _argumentOrder.SequenceEqual(Enumerable.Range(0, arguments.Length));
        // 仅包含常量和局部读取的模板没有隐式用户转换。带调用的插值仍须在进入模板前求值一次。
        var capture = _capture || !eager && arguments.Any(static a => a is not (Literal or Identifier or ThisExpression)
            && !(a is TemplateLiteral text && text.Expressions.All(static x => x is Literal or Identifier)));
        if (!capture) return (Expression)new Substitute(_references, arguments).Visit(root)!;

        var parameters = Enumerable.Range(1, arguments.Length).Select(static i => (Node)Placeholder(i));
        var arrow = new ArrowFunctionExpression(NodeList.From(parameters), root, expression: true, async: false);
        return new CallExpression(arrow, NodeList.From(arguments), optional: false);
    }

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
