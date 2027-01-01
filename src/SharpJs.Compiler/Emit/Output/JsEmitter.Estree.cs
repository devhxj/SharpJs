using System.Globalization;
using System.Numerics;
using System.Text;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using PrimitiveTypeCode = System.Reflection.Metadata.PrimitiveTypeCode;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private static Identifier Global(string name) => Bindings.JsGlobal.Mark(new Identifier(name));

    // CIL constants stay CLR values until their expression is built here.
    private static Expression Constant(object? value) => value switch
    {
        null => Null(),
        string s => Literal(s),
        bool b => ExprBoolean(b),
        char c => Literal(c.ToString()),
        sbyte or byte or short or ushort => Integer(Convert.ToInt32(value, CultureInfo.InvariantCulture)),
        int i => Integer(i),
        uint u => FloatingPoint(u),
        long l => BigIntegerValue(l),
        ulong u => BigIntegerValue(u),
        BigInteger n => BigIntegerValue(n),
        // ldc.r4 的常量已经舍入；先精确扩展再按 double 往返输出即可保留该值及负零。
        float f => FloatingPoint(f),
        double d => FloatingPoint(d),
        _ => throw new InvalidOperationException($"Unsupported constant type {value.GetType()}"),
    };

    private static Expression FloatingPoint(double value)
    {
        // CIL 常量的符号能通过浮点位重解释观察到。NaN 和零都要保留负号。
        var magnitude = Math.Abs(value);
        Expression result = magnitude switch
        {
            double.NaN => Global("NaN"),
            double.PositiveInfinity => Global("Infinity"),
            _ => new NumericLiteral(magnitude, magnitude.ToString("R", CultureInfo.InvariantCulture))
        };
        return double.IsNegative(value) ? Unary(Operator.UnaryNegation, result) : result;
    }

    private static Expression BigIntegerValue(BigInteger value)
    {
        var magnitude = BigInteger.Abs(value);
        var literal = new BigIntLiteral(magnitude, magnitude.ToString(CultureInfo.InvariantCulture) + "n");
        return value.Sign < 0 ? Unary(Operator.UnaryNegation, literal) : literal;
    }

    internal static StringLiteral Literal(string text) => new(text, JsQuote(text));

    /// <summary>在已完成值格式化的插值之间放置字面量，保留 UTF-16 码元并转义模板分隔符。</summary>
    private static TemplateLiteral StringTemplate(string[] literals, Expression[] holes)
    {
        var parts = new TemplateElement[literals.Length];
        for (var i = 0; i < parts.Length; i++)
        {
            var value = literals[i];
            var raw = JsQuote(value)[1..^1].Replace("`", "\\`").Replace("${", "\\${");
            parts[i] = new TemplateElement(TemplateValue.From(value, raw), i == parts.Length - 1);
        }
        return new TemplateLiteral(NodeList.From(parts), NodeList.From(holes));
    }

    private sealed partial class StructuredExpressionLowerer
    {
        private Expression Template(Ir.ILAst.InterpolatedStringValue text)
        {
            bool single = text.Literals is ["", ""];
            var holes = new Expression[text.Children.Length];
            for (int i = 0; i < holes.Length; i++)
                holes[i] = FormatHole(text.Children[i], text.Formats[i], single);
            return single ? holes[0] : StringTemplate(text.Literals, holes);
        }

        /// <summary>按 CIL 类型解释值，先按数位补零，再按 UTF-16 长度对齐。一个孔只读取一次输入。</summary>
        private Expression FormatHole(Ir.ILAst.ILInstruction value, Ir.ILAst.InterpolationFormat format, bool single)
        {
            Expression text;
            if (format.Type == PrimitiveTypeCode.String)
            {
                text = Lower(value);
                if (!KnownNonNull(value)) text = Logical(Operator.NullishCoalescing, text, Literal(""));
            }
            else if (format.Type == PrimitiveTypeCode.Char)
                text = CharacterValue(Lower(value));
            else if (format.Type == PrimitiveTypeCode.Boolean)
                text = new ConditionalExpression(LowerBoolean(value), Literal("True"), Literal("False"));
            else text = IntegerText(value, format, single || format.Alignment != 0);
            return format.Alignment == 0 ? text :
                Invoke(Member(text, format.Alignment > 0 ? "padStart" : "padEnd"), Integer(Math.Abs(format.Alignment)));
        }

        private static readonly Bindings.InlineTemplate NativeBits = Bindings.InlineTemplate.Required(StringExpressions.NativeBits, 1);

        // 非十进制输出按原存储位宽截取补码。十进制只对绝对值补零，符号和外层对齐都不计入精度。
        private Expression IntegerText(Ir.ILAst.ILInstruction value, Ir.ILAst.InterpolationFormat format, bool needsString)
        {
            int width = PrimitiveStorage.FromCode(format.Type).BitWidth;
            bool unsigned = NumericConversion.IsUnsigned(format.Type);
            Expression number;
            if (width == 64)
            {
                number = value.ResultType == StackType.Int64 ? Lower(value) : NativeBits.Expand([Lower(value)]);
                if (unsigned || format.Radix != 10) number = BigIntMethod("asUintN", Integer(width), number);
            }
            else if (format.Radix != 10 && width < 32)
                number = Binary(Operator.BitwiseAnd, Lower(value), Integer((1 << width) - 1));
            else if (width == 32 && (unsigned || format.Radix != 10)) number = Uint32Value(Lower(value));
            else number = Signed(value);

            Expression Pad(Expression text) => format.Digits <= 1 ? text :
                Invoke(Member(text, "padStart"), Integer(format.Digits), Literal("0"));
            if (format.Radix != 10)
            {
                Expression text = Invoke(Member(number, "toString"), Integer(format.Radix));
                if (format.UpperCase) text = Invoke(Member(text, "toUpperCase"));
                return Pad(text);
            }
            if (format.Digits <= 1) return needsString ? Invoke(Global("String"), number) : number;
            if (unsigned) return Pad(Invoke(Global("String"), number));
            return ConvertOnce(number, n => Binary(Operator.Addition,
                Conditional(Binary(Operator.LessThan, n, Integer(0)), Literal("-"), Literal("")),
                Pad(Invoke(Global("String"), width == 64
                    ? Conditional(Binary(Operator.LessThan, n, Integer(0)), Unary(Operator.UnaryNegation, n), n)
                    : MathMethod("abs", n)))));
        }
    }

    private static string JsQuote(string text)
    {
        var sb = new StringBuilder(text.Length + 2).Append('"');
        foreach (var c in text)
        {
            switch (c)
            {
                case '\\': sb.Append("\\\\"); break;
                case '"': sb.Append("\\\""); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    if (c < ' ' || char.IsSurrogate(c) || c is '\u2028' or '\u2029')
                        sb.Append("\\u").Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
                    else sb.Append(c);
                    break;
            }
        }
        return sb.Append('"').ToString();
    }

    private static Expression Integer(int value) => FloatingPoint(value);

    internal static BooleanLiteral ExprBoolean(bool value) => new(value, value ? "true" : "false");

    private static NullLiteral Null() => new("null");

    private static MemberExpression Member(Expression receiver, string name) =>
        new(receiver, new Identifier(name), computed: false, optional: false);

    private static CallExpression Invoke(Expression callee, params Expression[] arguments) =>
        new(callee, NodeList.From(arguments), optional: false);

    private static CallExpression Helper(string name, params Expression[] arguments) =>
        Invoke(new Identifier(name), arguments);

    private static CallExpression BigIntMethod(string name, params Expression[] arguments) =>
        Invoke(Member(Global("BigInt"), name), arguments);

    private static CallExpression NumberCall(Expression argument) =>
        Invoke(Global("Number"), argument);

    private static CallExpression MathMethod(string name, params Expression[] arguments)
    {
        // Single 算术与字段写入都要求舍入。相邻的两次全局 fround 之间没有新运算，保留内层即可。
        if (name == "fround" && arguments is [CallExpression { Optional: false, Arguments.Count: 1,
                Callee: MemberExpression { Computed: false, Optional: false, Object: Identifier { Name: "Math" } math,
                    Property: Identifier { Name: "fround" } } } rounded] && Bindings.JsGlobal.IsReference(math))
            return rounded;
        return Invoke(Member(Global("Math"), name), arguments);
    }

    /// <summary>Accumulates AST statements in emission order; no JavaScript text is concatenated here.</summary>
    private sealed class StatementBuilder
    {
        public List<Statement> Items { get; } = [];
        public Metadata.SourcePosition? Origin { get; set; }

        public void Add(Statement statement)
        {
            if (Origin is not null) statement.UserData = Origin;
            Items.Add(statement);
        }

    }

    private static Expression NewExpressionOf(string callee) => NewExpressionOf(new Identifier(callee));
    private static Expression NewExpressionOf(Expression callee) => new NewExpression(callee, NodeList.Empty<Expression>());

    private static Statement ExportDeclaration(Declaration declaration) =>
        new ExportNamedDeclaration(declaration, NodeList.Empty<ExportSpecifier>(), null, NodeList.Empty<ImportAttribute>());

    private static FunctionDeclaration FunctionOf(string name, IEnumerable<string> parameters, FunctionBody body, bool isAsync = false)
        => new(new Identifier(name), NodeList.From(parameters.Select(static p => (Node)new Identifier(p)).ToArray()), body, generator: false, async: isAsync);

    private static FunctionBody BodyOf(IEnumerable<Statement> statements) =>
        new(NodeList.From(statements.ToArray()), strict: false);

    private static MethodDefinition MethodOf(string name, IEnumerable<string> parameters, FunctionBody body, bool isStatic,
        PropertyKind kind = PropertyKind.Method) =>
        new(kind,
            // 闭合接口桥的键可以包含类型参数和命名空间，保留原始属性名供运行时按类型查找。
            name == "constructor" && kind != PropertyKind.Constructor || !JsIdentifier.IsIdentifierName(name)
                ? Literal(name) : new Identifier(name),
            new FunctionExpression(null,
                NodeList.From(parameters.Select(static p => (Node)new Identifier(p)).ToArray()),
                body, generator: false, async: false),
            computed: name == "constructor" && kind != PropertyKind.Constructor,
            isStatic,
            NodeList.Empty<Decorator>());

    // ES2022 排除非计算的 constructor 字段。计算键仍然定义同名自有属性，读写与取址无需改名。
    private static PropertyDefinition FieldOf(string name, Expression? value, bool isStatic) =>
        new(name == "constructor" ? Literal(name) : new Identifier(name), value,
            computed: name == "constructor", isStatic, NodeList.Empty<Decorator>());

    private static ClassDeclaration ClassOf(string name, string? baseName, IEnumerable<Node> members) =>
        new(new Identifier(name),
            baseName is null ? null : new Identifier(baseName),
            new ClassBody(NodeList.From(members.ToArray())),
            NodeList.Empty<Decorator>());

    private static AssignmentExpression Assign(Expression target, Expression value) =>
        new(Operator.Assignment, target, value);

    private static ConditionalExpression Conditional(Expression condition, Expression consequent, Expression alternate) =>
        condition is UnaryExpression { Operator: Operator.LogicalNot } inverted
            ? new(inverted.Argument, alternate, consequent) : new(condition, consequent, alternate);

    private static NonLogicalBinaryExpression Binary(Operator op, Expression left, Expression right) =>
        new(op, left, right);

    private static LogicalExpression Logical(Operator op, Expression left, Expression right) =>
        new(op, left, right);

    private static NonUpdateUnaryExpression Unary(Operator op, Expression argument) =>
        new(op, argument);
}
