using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class NumericModule
{
    internal static bool IsUnsignedWide(string tag) => JsRuntime.Equal(tag, "System.UInt64") || JsRuntime.Equal(tag, "System.UIntPtr");

    internal static bool IsSignedWide(string tag) => JsRuntime.Equal(tag, "System.Int64") || JsRuntime.Equal(tag, "System.IntPtr");

    /// <summary>格式化和泛型数学在恢复窄整数位模式时共用 CLR 存储宽度。</summary>
    internal static int IntegerWidth(string tag)
    {
        if (IsSignedWide(tag) || IsUnsignedWide(tag)) return 64;
        if (JsRuntime.Equal(tag, "System.Int32") || JsRuntime.Equal(tag, "System.UInt32")) return 32;
        if (JsRuntime.Equal(tag, "System.Int16") || JsRuntime.Equal(tag, "System.UInt16")) return 16;
        if (JsRuntime.Equal(tag, "System.SByte") || JsRuntime.Equal(tag, "System.Byte")) return 8;
        return 0;
    }

    internal static bool IsUnsignedInteger(string tag) => IsUnsignedWide(tag) ||
        JsRuntime.Equal(tag, "System.UInt32") || JsRuntime.Equal(tag, "System.UInt16") || JsRuntime.Equal(tag, "System.Byte");

    internal static object UnsignedWide(object? value) => JsRuntime.RawNumber(Unsigned(JsRuntime.ToNumber(value)));

    [Jazor(Op.Import, RuntimeOp.GenericMathIdentity)]
    public static object? GenericMathIdentity(int kind, string tag)
    {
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
            if (IsSignedWide(tag) && JsRuntime.ToNumber(value) == long.MinValue ||
                JsRuntime.Equal(tag, "System.Int32") && JsRuntime.IntegerValue(value) == int.MinValue ||
                JsRuntime.Equal(tag, "System.Int16") && JsRuntime.IntegerValue(value) == short.MinValue ||
                JsRuntime.Equal(tag, "System.SByte") && JsRuntime.IntegerValue(value) == sbyte.MinValue)
                throw new OverflowException();
        }
        var one = GenericMathIdentity(1, tag);
        var result = op == (int)NumericUnary.Increment ? JsRuntime.AddNumbers(value, one) :
            op == (int)NumericUnary.Decrement ? JsRuntime.AddNumbers(value, JsRuntime.Negated(one)) : JsRuntime.Negated(value);
        if (IsSignedWide(tag) || IsUnsignedWide(tag)) return result;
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
