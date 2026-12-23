using SharpJs.Web;

namespace SharpJs.Runtime.Core;

public static partial class RuntimeModule
{
    public static object? __sjs_box(string typeName, object? value, bool isValueType)
    {
        if (!isValueType) return value;
        var boxed = JsRuntime.NewObject();
        JsRuntime.Set(boxed, "$type", typeName);
        JsRuntime.Set(boxed, "value", __sjs_clone(value));
        return boxed;
    }

    public static object? __sjs_unboxAny(object? value, string typeName, bool isValueType)
    {
        if (isValueType)
        {
            if (JsRuntime.IsNullish(value)) __sjs_throw("System.NullReferenceException", "Object reference not set to an instance of an object.", null);
            if (!SharpJs.Web.String.Equal(JsRuntime.TypeOf(value), "object") ||
                !SharpJs.Web.String.Equal(JsRuntime.GetText(value, "$type"), typeName))
                __sjs_throw("System.InvalidCastException", "Specified cast is not valid.", null);

            return __sjs_clone(JsRuntime.Get(value, "value"));
        }

        return __sjs_castClass(value, typeName);
    }

    public static object? __sjs_isInst(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (SharpJs.Web.String.Equal(typeName, "System.Object")) return value;
        if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(value), "string"))
            return SharpJs.Web.String.Equal(typeName, "System.String") ? value : null;

        var status = JsRuntime.Get(value, "$status");
        if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(status), "string") &&
            SharpJs.Web.String.StartsWith(typeName, "System.Threading.Tasks.Task"))
            return value;

        var types = JsRuntime.Get(value, "$types");
        if (types is not null && JsRuntime.ArrayIncludes(types, typeName)) return value;
        return SharpJs.Web.String.Equal(JsRuntime.GetText(value, "$type"), typeName) ? value : null;
    }

    public static object? __sjs_castClass(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (__sjs_isInst(value, typeName) is not null) return value;
        __sjs_throw("System.InvalidCastException", "Specified cast is not valid.", null);
        return null;
    }

    public static object? __sjs_clone(object? value)
    {
        if (value is not null && SharpJs.Web.String.Equal(JsRuntime.TypeOf(value), "object") &&
            JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone")))
            return JsRuntime.InvokeMethod0(value, "$clone");
        return value;
    }

    public static object? __sjs_ref(object? get, object? set)
    {
        var cell = JsRuntime.NewObject();
        JsRuntime.SetBoolean(cell, "$isRef", true);
        JsRuntime.Set(cell, "get", get);
        JsRuntime.Set(cell, "set", set);
        return cell;
    }

    private static object? Deref(object? value)
        => value is not null && JsRuntime.GetBoolean(value, "$isRef")
            ? JsRuntime.InvokeMethod0(value, "get") : value;

    public static object? __sjs_newArr(object? ctor, int length, string elemTag, object? structFactory)
    {
        if (length < 0) __sjs_throw("System.OverflowException", "Arithmetic operation resulted in an overflow.", null);
        if (ctor is not null)
        {
            var array = JsRuntime.Construct(ctor, length);
            JsRuntime.Set(array, "$type", SharpJs.Web.String.Concat2(elemTag, "[]"));
            return array;
        }
        if (structFactory is not null)
        {
            var array = JsRuntime.ArrayFromFactory(length, structFactory);
            JsRuntime.Set(array, "$type", SharpJs.Web.String.Concat2(elemTag, "[]"));
            JsRuntime.SetBoolean(array, "$elemIsStruct", true);
            return array;
        }
        if (SharpJs.Web.String.Equal(elemTag, "System.Boolean"))
        {
            var array = JsRuntime.BooleanArray(length);
            JsRuntime.Set(array, "$type", "System.Boolean[]");
            return array;
        }
        var refArray = JsRuntime.ArrayFilled(length, null);
        JsRuntime.Set(refArray, "$type", SharpJs.Web.String.Concat2(elemTag, "[]"));
        JsRuntime.Set(refArray, "$elemType", elemTag);
        JsRuntime.SetBoolean(refArray, "$isRefArray", true);
        return refArray;
    }

    public static JsBigInt __sjs_arrLen(object? arr) => JsBigInt.From(JsRuntime.Length(__sjs_nullCheck(arr)));

    public static int __sjs_arrCheckIdx(object? arr, object? idx)
    {
        __sjs_nullCheck(arr);
        var raw = JsRuntime.ToNumber(idx);
        if (!JsRuntime.IsInteger(raw) || raw < 0 || raw >= JsRuntime.Length(arr))
            __sjs_throw("System.IndexOutOfRangeException", "Index was outside the bounds of the array.", null);
        return JsRuntime.ToInt32(raw);
    }

    public static object? __sjs_arrGet(object? arr, object? idx, bool cloneStruct)
    {
        var value = JsRuntime.GetIndex(arr, __sjs_arrCheckIdx(arr, idx));
        return cloneStruct ? __sjs_clone(value) : value;
    }

    public static object? __sjs_arrSet(object? arr, object? idx, object? value, bool cloneStruct)
    {
        StoreElement(arr, __sjs_arrCheckIdx(arr, idx), cloneStruct, value);
        return null;
    }

    private static void StoreElement(object? arr, int i, bool cloneStruct, object? value)
    {
        if (JsRuntime.GetBoolean(arr, "$isRefArray") && JsRuntime.IsNotNullish(value) &&
            !SharpJs.Web.String.Equal(JsRuntime.GetText(arr, "$elemType"), "System.Object") &&
            __sjs_isInst(value, JsRuntime.GetText(arr, "$elemType")) is null)
            __sjs_throw("System.ArrayTypeMismatchException", "Attempted to access an element as a type incompatible with the array.", null);
        JsRuntime.SetIndex(arr, i, cloneStruct ? __sjs_clone(value) : value);
    }

    public static object? __sjs_arrElemRef(object? arr, object? idx, bool cloneStruct)
    {
        return ElementRef(arr, __sjs_arrCheckIdx(arr, idx), cloneStruct, false);
    }

    private static object? ElementRef(object? array, int index, bool cloneStruct, bool readOnlyText)
    {
        var get = JsRuntime.BindElement(new Func<object?, int, bool, object?>(ReadElement), array, index, readOnlyText);
        var set = readOnlyText
            ? new Action<object?>(RejectTextWrite)
            : JsRuntime.BindElement(new Action<object?, int, bool, object?>(StoreElement), array, index, cloneStruct);
        return __sjs_ref(get, set);
    }

    private static object? ReadElement(object? array, int index, bool readOnlyText)
        => readOnlyText ? JsRuntime.ToI32Object(JsRuntime.CharCodeAt(array, index)) : JsRuntime.GetIndex(array, index);

    private static void RejectTextWrite(object? value)
        => __sjs_throw("System.NotSupportedException", "ReadOnlySpan<char> is read-only.");
}
