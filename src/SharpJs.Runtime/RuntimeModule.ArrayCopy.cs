using SharpJs.Web;
using Text = SharpJs.Web.String;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.InitializeArray, RawStack = true, CilCall = "void System.Runtime.CompilerServices.RuntimeHelpers::InitializeArray(System.Array, System.RuntimeFieldHandle)")]
    public static void InitializeArray(object? array, string field)
    {
        if (JsRuntime.IsNullish(array)) throw new ArgumentNullException("array");
        int start = Text.IndexOf(field, "\0") + 1;
        bool boolean = Text.Equal(JsRuntime.GetText(array, "$type"), "System.Boolean[]");
        if (start == 0 || !boolean && JsRuntime.ElementWidth(array) == 0)
            throw new ArgumentException("Expected primitive array and RVA field.");
        var view = boolean ? array : JsRuntime.AsBytes(array);
        int length = JsRuntime.Length(view);
        if (length > Text.Length(field) - start) throw new ArgumentException("RVA field too small.");
        for (int i = 0; i < length; i++)
        {
            int octet = JsRuntime.CharCodeAt(field, start + i);
            if (boolean) JsRuntime.SetIndex(view, i, JsRuntime.LiftBool(octet != 0));
            else JsRuntime.SetIndexInt32(view, i, octet);
        }
    }

    [RuntimeIntrinsic(RuntimeOp.TupleArray)]
    public static object? TupleArray(int length, object initial)
    {
        if (length < 0) throw new OverflowException();
        var array = JsRuntime.ArrayFilled(length, null);
        JsRuntime.Set(array, "$type", Text.Concat2(JsRuntime.GetText(initial, "$type"), "[]"));
        JsRuntime.SetBoolean(array, "$elemIsStruct", true);
        for (int i = 0; i < length; ++i) JsRuntime.SetIndex(array, i, Clone(initial));
        return array;
    }

    [RuntimeIntrinsic(RuntimeOp.ListFind, PassResultPolicy = true, CilCall = "instance !0 System.Collections.Generic.List`1::Find(System.Predicate<!0>)")]
    public static object? FindInList(object? list, object? predicate, object? fallback, int copy)
    {
        if (JsRuntime.IsNullish(list)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(predicate)) throw new ArgumentNullException("match");
        for (int i = 0; i < JsRuntime.Length(list); ++i)
        {
            var value = JsRuntime.GetIndex(list, i);
            if (JsRuntime.Truthy(JsRuntime.Invoke1(predicate, copy == 0 ? value : Clone(value))))
                return JsRuntime.GetIndex(list, i);
        }
        return fallback;
    }

    [RuntimeIntrinsic(RuntimeOp.CopyArray, CilCall = "void System.Array::Copy(System.Array, System.Array, int32)")]
    public static void CopyArray(object? source, object? destination, int length) =>
        CopyArrayRange(source, 0, destination, 0, length);

    [RuntimeIntrinsic(RuntimeOp.CopyArrayRange, CilCall = "void System.Array::Copy(System.Array, int32, System.Array, int32, int32)")]
    public static void CopyArrayRange(object? source, int sourceIndex, object? destination, int destinationIndex, int length)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("sourceArray");
        if (JsRuntime.IsNullish(destination)) throw new ArgumentNullException("destinationArray");
        if (length < 0) throw new ArgumentOutOfRangeException("length");
        if (sourceIndex < 0) throw new ArgumentOutOfRangeException("sourceIndex");
        if (destinationIndex < 0) throw new ArgumentOutOfRangeException("destinationIndex");
        if (length > JsRuntime.Length(source) - sourceIndex || length > JsRuntime.Length(destination) - destinationIndex)
            throw new ArgumentException("Invalid array range.");
        bool backwards = JsRuntime.StrictEquals(source, destination) && destinationIndex > sourceIndex;
        bool clone = JsRuntime.GetBoolean(destination, "$elemIsStruct");
        bool srcReference = JsRuntime.GetBoolean(source, "$isRefArray");
        bool dstReference = JsRuntime.GetBoolean(destination, "$isRefArray");
        var src = JsRuntime.GetText(source, "$type");
        var dst = JsRuntime.GetText(destination, "$type");
        if (!srcReference && !dstReference && !Text.Equal(src, dst)) throw new ArrayTypeMismatchException();
        for (int i = 0; i < length; ++i)
        {
            int offset = backwards ? length - 1 - i : i;
            var value = JsRuntime.GetIndex(source, sourceIndex + offset);
            if (srcReference && !dstReference) value = UnboxAny(value, Text.Slice(dst, 0, Text.Length(dst) - 2), true);
            if (!srcReference && dstReference) value = Box(Text.Slice(src, 0, Text.Length(src) - 2), value, true);
            if (dstReference && JsRuntime.IsNotNullish(value) && !Text.Equal(dst, "System.Object[]") &&
                IsInstance(value, JsRuntime.GetText(destination, "$elemType")) is null)
                throw new InvalidCastException();
            JsRuntime.SetIndex(destination, destinationIndex + offset, clone ? Clone(value) : value);
        }
    }
}
