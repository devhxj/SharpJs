using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.Box)]
    public static object? Box(string typeName, object? value, bool isValueType)
    {
        if (!isValueType) return value;
        // A generated struct already carries its closed type, interface tags
        // and dispatch prototype. The fresh copy is the box. Mutations via
        // two interface references share this copy, never the source local.
        if (value is not null && JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone")))
            return Clone(value);
        var boxed = JsRuntime.NewObject();
        JsRuntime.Set(boxed, "$type", typeName);
        JsRuntime.Set(boxed, "value", Clone(value));
        return boxed;
    }

    [RuntimeIntrinsic(RuntimeOp.UnboxReference)]
    public static object? UnboxReference(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (!SharpJs.Web.String.Equal(JsRuntime.TypeOf(value), "object") ||
            !SharpJs.Web.String.Equal(JsRuntime.GetText(value, "$type"), typeName))
            throw new InvalidCastException();
        return CreateReference(
            JsRuntime.BindReceiver(new Func<object?, object?>(ReadBox), value),
            JsRuntime.BindReceiver(new Action<object?, object?>(WriteBox), value));
    }

    private static object? ReadBox(object? box) => JsRuntime.IsNotNullish(JsRuntime.Get(box, "$clone"))
        ? box : JsRuntime.Get(box, "value");

    private static void WriteBox(object? box, object? value)
    {
        if (JsRuntime.IsNotNullish(JsRuntime.Get(box, "$clone")))
            JsRuntime.CopyFields(box, Clone(value));
        else
            JsRuntime.Set(box, "value", value);
    }

    [RuntimeIntrinsic(RuntimeOp.UnboxAny)]
    public static object? UnboxAny(object? value, string typeName, bool isValueType)
    {
        if (isValueType)
        {
            if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
            if (!SharpJs.Web.String.Equal(JsRuntime.TypeOf(value), "object") ||
                !SharpJs.Web.String.Equal(JsRuntime.GetText(value, "$type"), typeName))
                throw new InvalidCastException();

            return JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone"))
                ? Clone(value) : Clone(JsRuntime.Get(value, "value"));
        }

        return CastClass(value, typeName);
    }

    [RuntimeIntrinsic(RuntimeOp.IsInst)]
    public static object? IsInstance(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (SharpJs.Web.String.Equal(typeName, "System.Object")) return value;
        if (SharpJs.Web.String.Equal(typeName, "System.Type") &&
            SharpJs.Web.String.Equal(JsRuntime.GetText(value, "$type"), "System.RuntimeType")) return value;
        if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(value), "string"))
            return SharpJs.Web.String.Equal(typeName, "System.String") ? value : null;

        var status = JsRuntime.Get(value, "$status");
        if (SharpJs.Web.String.Equal(JsRuntime.TypeOf(status), "string") &&
            SharpJs.Web.String.Equal(typeName, "System.Threading.Tasks.Task"))
            return value;
        if (JsRuntime.GetBoolean(value, "$isRefArray") && JsRuntime.IsNullish(JsRuntime.Get(value, "$dimensions")) &&
            SharpJs.Web.String.Equal(typeName, "System.Object[]"))
            return value;
        if (JsRuntime.IsArray(value) || JsRuntime.IsTypedArray(value))
        {
            if (MatchesCollection(value, typeName)) return value;
        }
        var types = JsRuntime.Get(value, "$types");
        if (types is not null && JsRuntime.ArrayIncludes(types, typeName)) return value;
        return SharpJs.Web.String.Equal(JsRuntime.GetText(value, "$type"), typeName) ? value : null;
    }

    [RuntimeIntrinsic(RuntimeOp.CastClass)]
    public static object? CastClass(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (IsInstance(value, typeName) is not null) return value;
        throw new InvalidCastException();
    }

    [RuntimeIntrinsic(RuntimeOp.CopyValue)]
    public static object? Clone(object? value)
    {
        if (value is not null && JsRuntime.IsArray(value))
        {
            if (!JsRuntime.GetBoolean(value, "$inlineArray"))
                return JsRuntime.ArraySlice(value, 0, JsRuntime.Length(value));
            // JS slice 不保留自定义属性。复用切片的结构元素复制，并仅在值复制时恢复内联数组身份；
            // Span.ToArray 返回普通数组。漏掉任一标记都会让下一次复制共享可变元素。
            var copy = CopyArraySlice(value, 0, JsRuntime.Length(value));
            JsRuntime.SetBoolean(copy, "$inlineArray", true);
            return copy;
        }
        if (value is not null && SharpJs.Web.String.Equal(JsRuntime.TypeOf(value), "object") &&
            JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone")))
            return JsRuntime.InvokeMethod0(value, "$clone");
        return value;
    }

    [RuntimeIntrinsic(RuntimeOp.ManagedReference)]
    public static object? CreateReference(object? get, object? set)
    {
        var cell = JsRuntime.NewObject();
        JsRuntime.SetBoolean(cell, "$isRef", true);
        JsRuntime.Set(cell, "get", get);
        JsRuntime.Set(cell, "set", set);
        return cell;
    }

    public static object? Deref(object? value)
        => value is not null && JsRuntime.GetBoolean(value, "$isRef")
            ? JsRuntime.InvokeMethod0(value, "get") : value;

    [RuntimeIntrinsic(RuntimeOp.NewArr)]
    public static object? CreateArray(object? ctor, int length, string elemTag, object? structFactory)
    {
        if (length < 0) throw new OverflowException();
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

    [RuntimeIntrinsic(RuntimeOp.LdLen)]
    public static BigInt GetArrayLength(object? arr) => BigInt.From(JsRuntime.Length(EnsureNotNull(arr)));

    public static int CheckArrayIndex(object? arr, object? idx)
    {
        EnsureNotNull(arr);
        var raw = JsRuntime.ToNumber(idx);
        if (!JsRuntime.IsInteger(raw) || raw < 0 || raw >= JsRuntime.Length(arr))
            throw new IndexOutOfRangeException();
        return JsRuntime.ToInt32(raw);
    }

    [RuntimeIntrinsic(RuntimeOp.LdElem)]
    public static object? GetArrayElement(object? arr, object? idx, bool cloneStruct)
    {
        var value = JsRuntime.GetIndex(arr, CheckArrayIndex(arr, idx));
        return cloneStruct ? Clone(value) : value;
    }

    [RuntimeIntrinsic(RuntimeOp.StElem)]
    public static object? SetArrayElement(object? arr, object? idx, object? value, bool cloneStruct)
    {
        StoreElement(arr, CheckArrayIndex(arr, idx), cloneStruct, value);
        return null;
    }

    private static void StoreElement(object? arr, int i, bool cloneStruct, object? value)
    {
        if (JsRuntime.GetBoolean(arr, "$isRefArray") && JsRuntime.IsNotNullish(value) &&
            !SharpJs.Web.String.Equal(JsRuntime.GetText(arr, "$elemType"), "System.Object") &&
            IsInstance(value, JsRuntime.GetText(arr, "$elemType")) is null)
            throw new ArrayTypeMismatchException();
        JsRuntime.SetIndex(arr, i, cloneStruct ? Clone(value) : value);
    }

    [RuntimeIntrinsic(RuntimeOp.LdElemA)]
    public static object? GetArrayElementReference(object? arr, object? idx, bool cloneStruct, string? expectedElementType = null)
    {
        int index = CheckArrayIndex(arr, idx);
        if (JsRuntime.IsNotNullish(expectedElementType) && JsRuntime.GetBoolean(arr, "$isRefArray") &&
            !SharpJs.Web.String.Equal(JsRuntime.GetText(arr, "$elemType"), expectedElementType!))
            throw new ArrayTypeMismatchException();
        return ElementRef(arr, index, cloneStruct, false);
    }

    private static object? ElementRef(object? array, int index, bool cloneStruct, bool readOnlyText)
    {
        var get = JsRuntime.BindElement(new Func<object?, int, bool, object?>(ReadElement), array, index, readOnlyText);
        var set = readOnlyText
            ? new Action<object?>(RejectTextWrite)
            : JsRuntime.BindElement(new Action<object?, int, bool, object?>(StoreElement), array, index, cloneStruct);
        var cell = CreateReference(get, set);
        JsRuntime.Set(cell, "$arr", array);
        JsRuntime.SetInt32(cell, "$index", index);
        return cell;
    }

    private static object? ReadElement(object? array, int index, bool readOnlyText)
        => readOnlyText ? JsRuntime.ToI32Object(JsRuntime.CharCodeAt(array, index)) : JsRuntime.GetIndex(array, index);

    private static void RejectTextWrite(object? value)
        => throw new NotSupportedException("ReadOnlySpan<char> is read-only.");
}
