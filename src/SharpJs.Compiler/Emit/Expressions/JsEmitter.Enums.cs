using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>常量直接发射字面量。动态值只读取一次，保留 null 和已在托管域中的参数。</summary>
    private static Expression ProjectEnum(Expression value, MarshalSpec spec, bool inbound)
    {
        if (value is NullLiteral) return value;
        var input = new Identifier("$v");
        if (spec.PromiseResult is { } resultSpec)
        {
            var convert = new ArrowFunctionExpression(NodeList.From<Node>(input), ProjectEnum(input, resultSpec, inbound), true, false);
            return Invoke(Member(value, "then"), convert);
        }
        if (spec.ArrayElement is { } element)
        {
            var item = new Identifier("$item");
            var convert = new ArrowFunctionExpression(NodeList.From<Node>(item), ProjectEnum(item, element, inbound), true, false);
            // TypedArray.map 会强制把文本转回数值，Array.from 保留目标值域。
            return Once(new ConditionalExpression(Binary(Operator.StrictEquality, input, Null()), Null(),
                Invoke(Member(new Identifier("Array"), "from"), input, convert)));
        }

        var entries = spec.TextEnum!.Values;
        if (!inbound && value is NumericLiteral number)
            foreach (var entry in entries)
                if (Convert.ToDouble(entry.Number) == number.Value) return Literal(entry.Text);
        if (inbound && value is StringLiteral text)
            foreach (var entry in entries)
                if (entry.Text == text.Value) return Constant(entry.Number);

        // 计算键避免 "__proto__" 改变原型。重复数值按声明顺序选取首个拼写。
        var properties = new List<Node>
        {
            new ObjectProperty(PropertyKind.Init, new Identifier("__proto__"), Null(), computed: false, shorthand: false, method: false)
        };
        var seen = new HashSet<object>();
        foreach (var (numeric, token) in entries)
        {
            if (!seen.Add(inbound ? token : numeric)) continue;
            var key = inbound ? (Expression)Literal(token) : Constant(numeric);
            var result = inbound ? Constant(numeric) : Literal(token);
            properties.Add(new ObjectProperty(PropertyKind.Init, key, result, computed: true, shorthand: false, method: false));
        }
        var table = new ObjectExpression(NodeList.From(properties));
        var lookup = new MemberExpression(table, input, computed: true, optional: false);
        var expected = Binary(Operator.StrictEquality, Unary(Operator.TypeOf, input), Literal("string"));
        return Once(inbound ? new ConditionalExpression(expected, lookup, input) :
            new ConditionalExpression(Logical(Operator.LogicalOr, expected, Binary(Operator.Equality, input, Null())), input, lookup));

        Expression Once(Expression body) =>
            Invoke(new ArrowFunctionExpression(NodeList.From<Node>(input), body, true, false), value);
    }
}
