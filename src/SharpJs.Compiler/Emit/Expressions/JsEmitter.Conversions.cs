using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>Builds the default initializer for a typed slot/local/field directly as an AST node.</summary>
    private static Expression DefaultValue(MarshalSpec spec) => spec.Kind switch
    {
        ValueKind.Void => Global("undefined"),
        ValueKind.Other when spec.TextEnum != null => ProjectEnum(Integer(0), spec, inbound: false),
        ValueKind.Boolean => ExprBoolean(false),
        ValueKind.Char when spec.StoresBoundaryValue => Literal("\0"),
        ValueKind.Int32 or ValueKind.UInt32 or ValueKind.Char or ValueKind.Float32 or ValueKind.Float64 => Integer(0),
        ValueKind.Int64 or ValueKind.UInt64 => BigIntegerValue(0),
        ValueKind.NativeInt or ValueKind.NativeUInt => Integer(0),
        _ => Null(),
    };

    /// <summary>输入写入 CIL 槽时的实际转换。同一转换也确定普通字段的引用工厂身份。</summary>
    private enum InputConversion { Identity, Int32, SignedWide, SignedNative, Float32, Boolean }

    // Char 只在导出入口解包，字段 setter 收到的是 UTF-16 码元。
    // UInt32 和 Int32 写入同一种有符号槽，不能按外部签名重复生成工厂。
    private static InputConversion NumericInput(ValueKind kind) => kind switch
    {
        ValueKind.Int32 or ValueKind.UInt32 => InputConversion.Int32,
        ValueKind.UInt64 => InputConversion.SignedWide,
        ValueKind.NativeUInt => InputConversion.SignedNative,
        ValueKind.Float32 => InputConversion.Float32,
        _ => InputConversion.Identity,
    };

    private static InputConversion FieldInput(ValueKind kind) =>
        kind == ValueKind.Boolean ? InputConversion.Boolean : NumericInput(kind);

    private static Expression? CoerceNumericInput(Expression value, ValueKind kind) =>
        ConvertInput(value, NumericInput(kind));

    private static Expression? ConvertInput(Expression value, InputConversion conversion) => conversion switch
    {
        InputConversion.Int32 => Int32Value(value),
        InputConversion.SignedWide => SignedWide(value),
        InputConversion.SignedNative => SignedNative(value),
        InputConversion.Float32 => MathMethod("fround", value),
        InputConversion.Boolean => BooleanValue(value),
        InputConversion.Identity => null,
        _ => throw new ArgumentOutOfRangeException(nameof(conversion)),
    };

    // Comparison instructions produce an i4 on the CIL stack. At a Boolean boundary
    // the comparison itself is sufficient, including for NaN and unordered tests.
    private static Expression BooleanValue(Expression value) => value switch
    {
        _ when IsBooleanExpression(value) => value,
        NumericLiteral { Value: 0 } => ExprBoolean(false),
        NumericLiteral { Value: 1 } => ExprBoolean(true),
        ConditionalExpression { Consequent: NumericLiteral { Value: 1 }, Alternate: NumericLiteral { Value: 0 } } comparison =>
            BooleanValue(comparison.Test),
        _ => Invoke(Global("Boolean"), value)
    };

    /// <summary>char 的静态码元可直接写成字面量。JsQuote 会单独转义孤立的 UTF-16 代理项。</summary>
    private static Expression CharacterValue(Expression value) =>
        value is NumericLiteral { Value: >= char.MinValue and <= char.MaxValue } code && double.IsInteger(code.Value)
            ? Literal(((char)code.Value).ToString())
            : Invoke(Member(Global("String"), "fromCharCode"), value);

    /// <summary>依据最终 JS 运算符判断结果是否必为 boolean，供边界转换与 ESTree 简化共用。</summary>
    internal static bool IsBooleanExpression(Expression value) => value switch
    {
        BooleanLiteral or UnaryExpression { Operator: Operator.LogicalNot } => true,
        CallExpression { Optional: false, Callee: Identifier { Name: "Boolean" } callee } =>
            Bindings.JsGlobal.IsReference(callee),
        BinaryExpression { Operator: Operator.StrictEquality or Operator.StrictInequality or
            Operator.GreaterThan or Operator.LessThan or Operator.GreaterThanOrEqual or Operator.LessThanOrEqual } => true,
        LogicalExpression logical => IsBooleanExpression(logical.Left) && IsBooleanExpression(logical.Right),
        ConditionalExpression conditional => IsBooleanExpression(conditional.Consequent) && IsBooleanExpression(conditional.Alternate),
        _ => false
    };

    /// <summary>复合编组只读取一次输入。稳定的标识符和字面量直接展开，其余表达式在局部参数中捕获。</summary>
    private static Expression ConvertOnce(Expression value, Func<Expression, Expression> convert)
    {
        if (value is Identifier or Acornima.Ast.Literal) return convert(value);
        var input = new Identifier("$v");
        return Invoke(new ArrowFunctionExpression(NodeList.From<Node>(input), convert(input), true, false), value);
    }

    private sealed partial class ModuleScope
    {
        /// <summary>返回导出入口所需的转换。无需转换时返回 null，避免生成多余的参数自赋值。</summary>
        public Expression? WrapInboundExpr(Expression value, MarshalSpec spec, Expression? arrays = null) => spec.Kind switch
        {
            _ when spec.NullableValue is { } inner => ConvertOnce(value, input =>
                new ConditionalExpression(NullishTest(input), Null(), WrapInboundExpr(input, inner, arrays) ?? input)),
            _ when spec.Structure is { } layout => ProjectStruct(value, layout, inbound: true, arrays),
            _ when spec.InboundArray is { } layout => AdoptArray(value, layout, spec.ArrayElement, arrays),
            _ when spec.ArrayElement is { } element => ProjectArray(value, element, inbound: true, arrays),
            _ when spec.TextEnum != null => ProjectEnum(value, spec, inbound: true),
            // Internal callers already hold the UTF-16 code unit, while boundary callers pass a 1-char string.
            // Making the unwrap idempotent lets exported methods be called from inside the same module.
            ValueKind.Char => ConvertOnce(value, input => new ConditionalExpression(
                Binary(Operator.StrictEquality, Unary(Operator.TypeOf, input), Literal("string")),
                Invoke(Member(input, "charCodeAt"), Integer(0)),
                input)),
            ValueKind.Decimal => RuntimeCall(RuntimeOp.DecimalInput, value),
            _ => CoerceNumericInput(value, spec.Kind),
        };

        public ArrowFunctionExpression ProjectionCallback(MarshalSpec spec, bool inbound, bool shareArrays = false)
        {
            var parameter = new Identifier("$item");
            var arrays = shareArrays && spec.TracksArrays ? new Identifier("$arrays") : null;
            var body = inbound ? WrapInboundExpr(parameter, spec, arrays) ?? parameter : WrapOutbound(parameter, spec, arrays);
            var parameters = arrays == null ? NodeList.From<Node>(parameter) : NodeList.From<Node>(parameter, arrays);
            return new ArrowFunctionExpression(parameters, body, true, false);
        }

        public Expression WrapOutbound(Expression value, MarshalSpec spec, Expression? arrays = null) => spec.Kind switch
        {
            _ when spec.NullableValue is { } inner => ConvertOnce(value, input =>
                new ConditionalExpression(NullishTest(input), Null(), WrapOutbound(input, inner, arrays))),
            _ when spec.Structure is { } layout => ProjectStruct(value, layout, inbound: false, arrays),
            _ when spec.ArrayElement is { } element => ProjectArray(value, element, inbound: false, arrays),
            _ when spec.TextEnum != null => ProjectEnum(value, spec, inbound: false),
            ValueKind.Boolean => BooleanValue(value),
            ValueKind.Char => CharacterValue(value),
            ValueKind.UInt32 => Uint32Value(value),
            ValueKind.UInt64 => UnsignedWide(value),
            ValueKind.NativeUInt => UnsignedNative(value),
            ValueKind.Float32 => MathMethod("fround", value),
            _ => value,
        };

        /// <summary>普通向量只验证并登记类型。元素表示改变时由同一工厂分配实际的托管存储。</summary>
        private Expression AdoptArray(Expression value, IrArrayLayout layout, MarshalSpec? project, Expression? arrays)
        {
            Expression[] arguments = [value, Literal(layout.ElemTypeTag + "[]"), ArrayFactory(layout)];
            if ((layout.Nested ?? project) is { } element)
            {
                arguments = [.. arguments, ProjectionCallback(element, inbound: true, shareArrays: project != null)];
                if (project != null)
                {
                    arguments = [.. arguments, ExprBoolean(true)];
                    if (arrays != null || element.TracksArrays)
                        arguments = [.. arguments, arrays ?? NewExpressionOf(Global("WeakMap"))];
                }
            }
            return RuntimeCall(RuntimeOp.AdoptArray, arguments);
        }

        // TypedArray.map 会强制把文本转回数值。Array.from 保留目标值域，空数组引用原样返回。
        private Expression ProjectArray(Expression value, MarshalSpec element, bool inbound, Expression? arrays)
        {
            if (!inbound && (arrays != null || element.TracksArrays)) return ExportArray(value, element, arrays);
            return ConvertOnce(value, input => new ConditionalExpression(NullishTest(input), Null(),
                Invoke(Member(Global("Array"), "from"), input, ProjectionCallback(element, inbound))));
        }

        public Expression ExportArray(Expression value, MarshalSpec element, Expression? arrays = null)
        {
            var callback = ProjectionCallback(element, inbound: false, shareArrays: true);
            return arrays != null || element.TracksArrays
                ? RuntimeCall(RuntimeOp.ExportArray, value, callback, arrays ?? NewExpressionOf(Global("WeakMap")))
                : RuntimeCall(RuntimeOp.ExportArray, value, callback);
        }

        public Expression CoerceForField(Expression value, MarshalSpec spec) => spec.Kind switch
        {
            _ when spec.StoresBoundaryValue => WrapOutbound(value, spec),
            _ when spec.TextEnum != null => ProjectEnum(value, spec, inbound: false),
            _ => ConvertInput(value, FieldInput(spec.Kind)) ?? value,
        };
    }
}
