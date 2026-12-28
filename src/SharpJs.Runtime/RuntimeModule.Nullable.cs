using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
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
    public static bool NullableHasValue(object? receiver) => !JsRuntime.IsNullish(Deref(receiver));

    [Jazor(Op.Import, RuntimeOp.NullableValue)]
    public static object? NullableValue(object? receiver)
    {
        var value = Deref(receiver);
        if (JsRuntime.IsNullish(value)) throw new InvalidOperationException("Nullable object must have a value.");
        return value;
    }

    [Jazor(Op.Import, RuntimeOp.NullableDefault)]
    public static object? NullableDefault(object? receiver, object? fallback)
    {
        var value = Deref(receiver);
        return JsRuntime.IsNullish(value) ? fallback : value;
    }

    [Jazor(Op.Import, RuntimeOp.NullableBox)]
    public static object? NullableBox(string tag, object? value) =>
        JsRuntime.IsNullish(value) ? null : Box(tag, value, true);

    [Jazor(Op.Import, RuntimeOp.NullableUnbox)]
    public static object? NullableUnbox(object? value, string tag) =>
        JsRuntime.IsNullish(value) ? null : UnboxAny(value, tag, true);
}
