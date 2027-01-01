using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class NumericModule
{
    internal static bool IsBigIntegerSlot(string tag) =>
        JsRuntime.Equal(tag, "System.Int64") || JsRuntime.Equal(tag, "System.UInt64");

    internal static bool IsUnsignedWide(string tag) => JsRuntime.Equal(tag, "System.UInt64") || JsRuntime.Equal(tag, "System.UIntPtr");

    internal static bool IsSignedWide(string tag) => JsRuntime.Equal(tag, "System.Int64") || JsRuntime.Equal(tag, "System.IntPtr");

    /// <summary>SharpJs 采用 number 表示的两个 IEEE 浮点类型，按运行时标签区分整数。</summary>
    internal static bool IsFloatingPoint(string tag) => JsRuntime.Equal(tag, "System.Single") || JsRuntime.Equal(tag, "System.Double");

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

    [Snippet(StringExpressions.NativeBits)]
    internal static extern BigInt NativeSignedBits(object? value);

    internal static BigInt UnsignedWide(object? value) => BigInt.AsUintN(64, NativeSignedBits(value));

    [Jazor(Op.Import, RuntimeOp.GenericMathIdentity)]
    public static object? GenericMathIdentity(int kind, string tag)
    {
        return IsBigIntegerSlot(tag) ? BigInt.From(kind) : JsRuntime.ToI32Object(kind);
    }

    [Jazor(Op.Import, RuntimeOp.GenericMathUnary)]
    public static object? GenericMathUnary(int op, string tag, object? value)
    {
        if (op == (int)NumericUnary.IsZero) return JsRuntime.LiftBool(JsRuntime.IsZero(value));
        if (op == (int)NumericUnary.IsOne) return JsRuntime.LiftBool(JsRuntime.IsOne(value));
        if (op == (int)NumericUnary.IsNaN) return JsRuntime.LiftBool(!JsRuntime.IsSelfEqual(value));
        if (op == (int)NumericUnary.IsNegative)
        {
            if (IsFloatingPoint(tag))
                return JsRuntime.LiftBool(UnsafeModule.DoubleSign(JsRuntime.ToNumber(value)));
            return JsRuntime.LiftBool(!IsUnsignedInteger(tag) && JsRuntime.ToNumber(value) < 0);
        }
        if (op == (int)NumericUnary.Plus) return value;
        if (op == (int)NumericUnary.Abs)
        {
            if (JsRuntime.Equal(tag, "System.UInt32") || IsUnsignedWide(tag)) return value;
            if (IsFloatingPoint(tag)) return JsRuntime.AbsoluteNumber(value);
            if (!JsRuntime.PrimitiveLess(value, JsRuntime.ToI32Object(0))) return value;
            if (IsSignedWide(tag) && JsRuntime.ToBigInt(value) == BigInt.Int64Min ||
                JsRuntime.Equal(tag, "System.Int32") && JsRuntime.IntegerValue(value) == int.MinValue ||
                JsRuntime.Equal(tag, "System.Int16") && JsRuntime.IntegerValue(value) == short.MinValue ||
                JsRuntime.Equal(tag, "System.SByte") && JsRuntime.IntegerValue(value) == sbyte.MinValue)
                throw new OverflowException();
        }
        var one = GenericMathIdentity(1, tag);
        var result = op == (int)NumericUnary.Increment ? JsRuntime.AddNumbers(value, one) :
            op == (int)NumericUnary.Decrement ? JsRuntime.AddNumbers(value, JsRuntime.Negated(one)) : JsRuntime.Negated(value);
        if (IsBigIntegerSlot(tag)) return BigInt.AsIntN(64, JsRuntime.ToBigInt(result));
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
