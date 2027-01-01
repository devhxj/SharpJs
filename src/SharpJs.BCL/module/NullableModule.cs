using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>区分可空值的空状态、正常值和装箱语义。</summary>
[SharpJs.Web.Chunk("bcl/NullableModule.js")]
internal static class NullableModule
{
    [Jazor(Op.Import, RuntimeOp.NullableCompareTyped)]
    public static int NullableCompareTyped(object? left, object? right, string tag)
    {
        if (JsRuntime.IsNullish(left) || JsRuntime.IsNullish(right)) return NullableCompare(left, right);
        if (JsRuntime.Equal(tag, DecimalLayout.TypeName)) return DecimalModule.CompareDecimal(left, right);
        if (JsRuntime.Equal(tag, "System.UInt32")) return NullableCompare(JsRuntime.UnsignedNumber(left), JsRuntime.UnsignedNumber(right));
        if (NumericModule.IsUnsignedWide(tag)) return NullableCompare(NumericModule.UnsignedWide(left), NumericModule.UnsignedWide(right));
        // 两个窄整数相减总能装入 Int32。CompareTo 的调用者可以观察差值的大小。
        if (NumericModule.IntegerWidth(tag) is 8 or 16 || JsRuntime.Equal(tag, "System.Char"))
            return JsRuntime.IntegerValue(left) - JsRuntime.IntegerValue(right);
        return NullableCompare(left, right);
    }

    [Jazor(Op.Import, RuntimeOp.NullableEqualsTyped)]
    public static bool NullableEqualsTyped(object? left, object? right, string tag) => RuntimeModule.ValueEquals(left, right, tag);

    // The caller restricts this to CLR primitives whose ordering matches
    // JS relational comparison. Keep BigInt operands intact. NaN sorts below
    // all numbers and two NaNs are equal under the default CLR comparer.
    [Jazor(Op.Import, RuntimeOp.NullableCompare)]
    public static int NullableCompare(object? left, object? right)
    {
        if (JsRuntime.IsNullish(left)) return JsRuntime.IsNullish(right) ? 0 : -1;
        if (JsRuntime.IsNullish(right)) return 1;
        if (JsRuntime.StrictEquals(left, right)) return 0;
        if (JsRuntime.PrimitiveLess(left, right)) return -1;
        if (JsRuntime.PrimitiveLess(right, left)) return 1;
        if (JsRuntime.StrictEquals(left, left)) return 1;
        return JsRuntime.StrictEquals(right, right) ? -1 : 0;
    }

    [Jazor(Op.Import, RuntimeOp.NullableEquals)]
    public static bool NullableEquals(object? left, object? right) => NullableCompare(left, right) == 0;

    // A missing nullable is null. A present value has the representation
    // of T. Never distinguish those two cases using JS truthiness.
    [Jazor(Op.Import, RuntimeOp.NullableHasValue)]
    public static bool NullableHasValue(object? receiver) => !JsRuntime.IsNullish(RuntimeModule.Deref(receiver));

    [Jazor(Op.Import, RuntimeOp.NullableValue)]
    public static object? NullableValue(object? receiver)
    {
        var value = RuntimeModule.Deref(receiver);
        if (JsRuntime.IsNullish(value)) throw new InvalidOperationException("Nullable object must have a value.");
        return value;
    }

    [Jazor(Op.Import, RuntimeOp.NullableDefault)]
    public static object? NullableDefault(object? receiver, object? fallback)
    {
        var value = RuntimeModule.Deref(receiver);
        return JsRuntime.IsNullish(value) ? fallback : value;
    }

    [Jazor(Op.Import, RuntimeOp.NullableBox)]
    public static object? NullableBox(string tag, object? value) =>
        JsRuntime.IsNullish(value) ? null : RuntimeModule.Box(tag, value, true);

    [Jazor(Op.Import, RuntimeOp.NullableUnbox)]
    public static object? NullableUnbox(object? value, string tag) =>
        JsRuntime.IsNullish(value) ? null : RuntimeModule.UnboxAny(value, tag, true);

    [Jazor(Op.Import, RuntimeOp.NullableRead)]
    public static object? NullableRead(object? input, bool refInput, bool refOutput, bool copy, object marker)
    {
        var value = refInput ? RuntimeModule.Deref(input) : input;
        if (JsRuntime.IsNullish(value)) throw JsRuntime.AsException(marker);
        return refOutput ? input : copy ? RuntimeModule.Clone(value) : value;
    }

    [Jazor(Op.Import, RuntimeOp.LiftedAnd)]
    public static object? LiftedAnd(object? a, object? b)
    {
        if (JsRuntime.IsNotNullish(a) && !JsRuntime.Truthy(a) ||
            JsRuntime.IsNotNullish(b) && !JsRuntime.Truthy(b)) return JsRuntime.LiftBool(false);
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) return null;
        return JsRuntime.LiftBool(true);
    }

    [Jazor(Op.Import, RuntimeOp.LiftedOr)]
    public static object? LiftedOr(object? a, object? b)
    {
        if (JsRuntime.Truthy(a) || JsRuntime.Truthy(b)) return JsRuntime.LiftBool(true);
        if (JsRuntime.IsNullish(a) || JsRuntime.IsNullish(b)) return null;
        return JsRuntime.LiftBool(false);
    }
}
