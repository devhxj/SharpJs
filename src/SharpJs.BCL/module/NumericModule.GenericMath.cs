using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class NumericModule
{
    internal static bool IsUnsignedWide(string tag) => JsRuntime.Equal(tag, "System.UInt64") || JsRuntime.Equal(tag, "System.UIntPtr");

    private static bool IsSignedWide(string tag) => JsRuntime.Equal(tag, "System.Int64") || JsRuntime.Equal(tag, "System.IntPtr");

    internal static BigInt UnsignedWide(object? value) => BigInt.AsUintN(64, JsRuntime.ToBigInt(value));

    [Jazor(Op.Import, RuntimeOp.GenericMathIdentity)]
    public static object? GenericMathIdentity(int kind, string tag)
    {
        if (IsSignedWide(tag) || IsUnsignedWide(tag)) return BigInt.From(kind);
        return JsRuntime.ToI32Object(kind);
    }

    [Jazor(Op.Import, RuntimeOp.GenericMathUnary)]
    public static object? GenericMathUnary(int op, string tag, object? value)
    {
        if (op == (int)NumericUnary.IsZero) return JsRuntime.LiftBool(JsRuntime.IsZero(value));
        if (op == (int)NumericUnary.IsOne) return JsRuntime.LiftBool(JsRuntime.IsOne(value));
        if (op == (int)NumericUnary.Plus) return value;
        if (op == (int)NumericUnary.Abs)
        {
            if (JsRuntime.Equal(tag, "System.UInt32") || IsUnsignedWide(tag)) return value;
            if (JsRuntime.Equal(tag, "System.Double") || JsRuntime.Equal(tag, "System.Single")) return JsRuntime.AbsoluteNumber(value);
            if (!JsRuntime.PrimitiveLess(value, JsRuntime.ToI32Object(0))) return value;
            if (IsSignedWide(tag) && BigInt.Equal(JsRuntime.ToBigInt(value), BigInt.Int64Min) ||
                JsRuntime.Equal(tag, "System.Int32") && JsRuntime.IntegerValue(value) == int.MinValue ||
                JsRuntime.Equal(tag, "System.Int16") && JsRuntime.IntegerValue(value) == short.MinValue ||
                JsRuntime.Equal(tag, "System.SByte") && JsRuntime.IntegerValue(value) == sbyte.MinValue)
                throw new OverflowException();
        }
        var one = GenericMathIdentity(1, tag);
        var result = op == (int)NumericUnary.Increment ? JsRuntime.AddNumbers(value, one) :
            op == (int)NumericUnary.Decrement ? JsRuntime.AddNumbers(value, JsRuntime.Negated(one)) : JsRuntime.Negated(value);
        if (IsSignedWide(tag) || IsUnsignedWide(tag)) return BigInt.AsIntN(64, JsRuntime.ToBigInt(result));
        if (JsRuntime.Equal(tag, "System.Single")) return JsRuntime.RoundSingle(result);
        if (JsRuntime.Equal(tag, "System.Double")) return result;
        if (JsRuntime.Equal(tag, "System.Byte")) return JsRuntime.ToI32Object((byte)JsRuntime.IntegerValue(result));
        if (JsRuntime.Equal(tag, "System.SByte")) return JsRuntime.ToI32Object((sbyte)JsRuntime.IntegerValue(result));
        if (JsRuntime.Equal(tag, "System.UInt16") || JsRuntime.Equal(tag, "System.Char")) return JsRuntime.ToI32Object((ushort)JsRuntime.IntegerValue(result));
        if (JsRuntime.Equal(tag, "System.Int16")) return JsRuntime.ToI32Object((short)JsRuntime.IntegerValue(result));
        return JsRuntime.SignedNumber(result);
    }

    [Jazor(Op.Import, RuntimeOp.GenericMathCompare)]
    public static bool GenericMathCompare(int op, string tag, object? left, object? right)
    {
        if (JsRuntime.Equal(tag, "System.UInt32"))
        {
            left = JsRuntime.UnsignedNumber(left);
            right = JsRuntime.UnsignedNumber(right);
        }
        else if (IsUnsignedWide(tag))
        {
            left = UnsignedWide(left);
            right = UnsignedWide(right);
        }
        var equal = JsRuntime.StrictEquals(left, right);
        if (op == (int)NumericComparison.Equal) return equal;
        if (op == (int)NumericComparison.NotEqual) return !equal;
        if (op == (int)NumericComparison.Less || op == (int)NumericComparison.LessOrEqual) return JsRuntime.PrimitiveLess(left, right) || op == (int)NumericComparison.LessOrEqual && equal;
        return JsRuntime.PrimitiveLess(right, left) || op == (int)NumericComparison.GreaterOrEqual && equal;
    }
}
