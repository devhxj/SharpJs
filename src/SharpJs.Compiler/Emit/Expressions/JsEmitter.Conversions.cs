using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>Builds the default initializer for a typed slot/local/field directly as an AST node.</summary>
    private static Expression DefaultValue(MarshalSpec spec) => spec.Kind switch
    {
        ValueKind.Void => new Identifier("undefined"),
        ValueKind.Other when spec.TextEnum != null => ProjectEnum(Integer(0), spec, inbound: false),
        ValueKind.Boolean => ExprBoolean(false),
        ValueKind.Int32 or ValueKind.UInt32 or ValueKind.Char or ValueKind.Float32 or ValueKind.Float64 => Integer(0),
        ValueKind.Int64 or ValueKind.UInt64 or ValueKind.NativeInt or ValueKind.NativeUInt => BigIntegerValue(0),
        _ => Null(),
    };

    /// <summary>返回导出入口所需的转换。无需转换时返回 null，避免生成多余的参数自赋值。</summary>
    private static Expression? WrapInboundExpr(Expression value, MarshalSpec spec) => spec.Kind switch
    {
        _ when spec.ProjectsEnum => ProjectEnum(value, spec, inbound: true),
        // Internal callers already hold the UTF-16 code unit, while boundary callers pass a 1-char string.
        // Making the unwrap idempotent lets exported methods be called from inside the same module.
        ValueKind.Char => new ConditionalExpression(
            Binary(Operator.StrictEquality, Unary(Operator.TypeOf, value), Literal("string")),
            Invoke(Member(value, "charCodeAt"), Integer(0)),
            value),
        _ => CoerceNumericInput(value, spec.Kind),
    };

    // 参数与字段的 JS 数值都要收窄到 CIL 存储宽度。Char 只在导出入口解包，
    // 字段 setter 接收的已经是内部 UTF-16 码元。
    private static Expression? CoerceNumericInput(Expression value, ValueKind kind) => kind switch
    {
        ValueKind.Int32 or ValueKind.UInt32 => Int32Value(value),
        ValueKind.Int64 or ValueKind.NativeInt or ValueKind.UInt64 or ValueKind.NativeUInt => BigIntAsIntN(64, value),
        ValueKind.Float32 => MathMethod("fround", value),
        _ => null,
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
        _ => Invoke(new Identifier("Boolean"), value)
    };

    /// <summary>依据最终 JS 运算符判断结果是否必为 boolean，供边界转换与 ESTree 简化共用。</summary>
    internal static bool IsBooleanExpression(Expression value) => value switch
    {
        BooleanLiteral or UnaryExpression { Operator: Operator.LogicalNot } => true,
        BinaryExpression { Operator: Operator.StrictEquality or Operator.StrictInequality or
            Operator.GreaterThan or Operator.LessThan or Operator.GreaterThanOrEqual or Operator.LessThanOrEqual } => true,
        LogicalExpression logical => IsBooleanExpression(logical.Left) && IsBooleanExpression(logical.Right),
        ConditionalExpression conditional => IsBooleanExpression(conditional.Consequent) && IsBooleanExpression(conditional.Alternate),
        _ => false
    };

    private static Expression WrapOutbound(Expression value, MarshalSpec spec) => spec.Kind switch
    {
        _ when spec.ProjectsEnum => ProjectEnum(value, spec, inbound: false),
        ValueKind.Boolean => BooleanValue(value),
        ValueKind.Char => Invoke(Member(new Identifier("String"), "fromCharCode"), value),
        ValueKind.UInt32 => Binary(Operator.UnsignedRightShift, value, Integer(0)),
        ValueKind.UInt64 or ValueKind.NativeUInt => BigIntMethod("asUintN", Integer(64), value),
        ValueKind.Float32 => MathMethod("fround", value),
        _ => value,
    };

    private static Expression CoerceForField(Expression value, MarshalSpec spec) => spec.Kind switch
    {
        _ when spec.TextEnum != null => ProjectEnum(value, spec, inbound: false),
        ValueKind.Boolean => BooleanValue(value),
        _ => CoerceNumericInput(value, spec.Kind) ?? value,
    };
}
