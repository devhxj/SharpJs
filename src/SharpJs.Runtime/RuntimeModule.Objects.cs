using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    // JS 对象可以合法地包含 $type 和 value，读取属性甚至会触发 getter。只拆本运行时创建的盒子。
    private static object? _boxes;

    [Jazor(Op.Import, RuntimeOp.Box)]
    public static object? Box(string typeName, object? value, bool isValueType)
    {
        if (!isValueType) return value;
        // A generated struct already carries its closed type, interface tags
        // and dispatch prototype. The fresh copy is the box. Mutations via
        // two interface references share this copy, never the source local.
        object? boxed;
        if (value is not null && JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone")))
            boxed = Clone(value);
        else
        {
            boxed = JsRuntime.NewObject();
            JsRuntime.Set(boxed, "$type", typeName);
            JsRuntime.Set(boxed, "value", Clone(value));
        }
        // 元组等自带复制操作的值也会装箱。经 object 调用比较和散列时仍要识别这些值。
        if (_boxes is null) _boxes = JsRuntime.NewWeakSet();
        JsRuntime.WeakSetAdd(_boxes!, boxed);
        return boxed;
    }

    /// <summary>原生实参使用 JS 基元。托管结构体和普通 JS 对象保留原来的身份。</summary>
    [Jazor(Op.Import, RuntimeOp.HostValue)]
    public static object? HostValue(object? value)
    {
        var boxes = _boxes;
        if (boxes is null || !JsRuntime.WeakSetHas(boxes, value)) return value;
        if (JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone"))) return value;
        var payload = JsRuntime.Get(value, "value");
        var tag = JsRuntime.GetText(value, "$type");
        if (JsRuntime.Equal(tag, "System.Boolean")) return JsRuntime.LiftBool(JsRuntime.Truthy(payload));
        if (JsRuntime.Equal(tag, "System.Char")) return CharacterString(payload);
        return payload;
    }

    /// <summary>动态 params 数组可能仍被托管代码引用。只为本次 spread 投影，不能原地修改元素。</summary>
    [Jazor(Op.Import, RuntimeOp.HostArguments)]
    public static object? HostArguments(object? values)
    {
        if (_boxes is null || JsRuntime.IsNullish(values)) return values;
        var projected = JsRuntime.NewArray();
        var length = JsRuntime.Length(values);
        for (var i = 0; i < length; i++)
            JsRuntime.Push(projected, HostValue(JsRuntime.GetIndex(values, i)));
        return projected;
    }

    [Jazor(Op.Import, RuntimeOp.UnboxReference)]
    public static object? UnboxReference(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (!JsRuntime.Equal(JsRuntime.TypeOf(value), "object") ||
            !JsRuntime.Equal(JsRuntime.GetText(value, "$type"), typeName))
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

    [Jazor(Op.Import, RuntimeOp.UnboxAny)]
    public static object? UnboxAny(object? value, string typeName, bool isValueType)
    {
        if (isValueType)
        {
            if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
            if (!JsRuntime.Equal(JsRuntime.TypeOf(value), "object") ||
                !JsRuntime.Equal(JsRuntime.GetText(value, "$type"), typeName))
                throw new InvalidCastException();

            return JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone"))
                ? Clone(value) : Clone(JsRuntime.Get(value, "value"));
        }

        return CastClass(value, typeName);
    }

    [Jazor(Op.Import, RuntimeOp.IsInst)]
    public static object? IsInstance(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (JsRuntime.Equal(typeName, "System.Object")) return value;
        if (JsRuntime.Equal(typeName, "System.Enum") && _boxes != null && JsRuntime.WeakSetHas(_boxes, value) &&
            JsRuntime.IsNotNullish(JsRuntime.Get(value, "$enum"))) return value;
        if (JsRuntime.Equal(typeName, "System.Type") &&
            JsRuntime.Equal(JsRuntime.GetText(value, "$type"), "System.RuntimeType")) return value;
        if (JsRuntime.Equal(JsRuntime.TypeOf(value), "string"))
            return JsRuntime.Equal(typeName, "System.String") ? value : null;

        var status = JsRuntime.Get(value, "$status");
        if (JsRuntime.Equal(JsRuntime.TypeOf(status), "string") &&
            JsRuntime.Equal(typeName, "System.Threading.Tasks.Task"))
            return value;
        if (JsRuntime.GetBoolean(value, "$isRefArray") && JsRuntime.IsNullish(JsRuntime.Get(value, "$dimensions")) &&
            JsRuntime.Equal(typeName, "System.Object[]"))
            return value;
        if (JsRuntime.IsArray(value) || JsRuntime.IsTypedArray(value))
        {
            if (MatchesCollection(value, typeName)) return value;
        }
        var types = JsRuntime.Get(value, "$types");
        if (types is not null && JsRuntime.ArrayIncludes(types, typeName)) return value;
        return JsRuntime.Equal(JsRuntime.GetText(value, "$type"), typeName) ? value : null;
    }

    [Jazor(Op.Import, RuntimeOp.CastClass)]
    public static object? CastClass(object? value, string typeName)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if (IsInstance(value, typeName) is not null) return value;
        throw new InvalidCastException();
    }

    [Jazor(Op.Import, RuntimeOp.CopyValue)]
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
        if (value is not null && JsRuntime.Equal(JsRuntime.TypeOf(value), "object") &&
            JsRuntime.IsNotNullish(JsRuntime.Get(value, "$clone")))
            return JsRuntime.InvokeMethod0(value, "$clone");
        return value;
    }

    [Jazor(Op.Import, RuntimeOp.ManagedReference)]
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

    [Jazor(Op.Import, RuntimeOp.NewArr)]
    public static object? CreateArray(object? ctor, int length, string elemTag, object? structFactory,
        object? hostConstructor = null, bool nativeValue = false)
    {
        if (length < 0) throw new OverflowException();
        if (ctor is not null)
        {
            var array = JsRuntime.Construct(ctor, length);
            JsRuntime.Set(array, "$type", JsRuntime.Concat2(elemTag, "[]"));
            return array;
        }
        if (structFactory is not null)
        {
            var array = JsRuntime.ArrayFromFactory(length, structFactory);
            JsRuntime.Set(array, "$type", JsRuntime.Concat2(elemTag, "[]"));
            JsRuntime.SetBoolean(array, "$elemIsStruct", true);
            return array;
        }
        if (JsRuntime.Equal(elemTag, "System.Boolean"))
        {
            var array = JsRuntime.BooleanArray(length);
            JsRuntime.Set(array, "$type", "System.Boolean[]");
            return array;
        }
        var refArray = JsRuntime.ArrayFilled(length, null);
        JsRuntime.Set(refArray, "$type", JsRuntime.Concat2(elemTag, "[]"));
        // 联合值在 JS 中使用原始分支。它们既没有引用协变，也不能像托管结构体一样复制分支对象。
        if (nativeValue) return refArray;
        if (JsRuntime.IsNotNullish(hostConstructor)) JsRuntime.Set(refArray, "$elemHost", hostConstructor);
        JsRuntime.Set(refArray, "$elemType", elemTag);
        JsRuntime.SetBoolean(refArray, "$isRefArray", true);
        return refArray;
    }

    [Jazor(Op.Import, RuntimeOp.LdLen)]
    public static BigInt GetArrayLength(object? arr) => BigInt.From(JsRuntime.Length(EnsureNotNull(arr)));

    public static int CheckArrayIndex(object? arr, object? idx)
    {
        EnsureNotNull(arr);
        var raw = JsRuntime.ToNumber(idx);
        if (!JsRuntime.IsInteger(raw) || raw < 0 || raw >= JsRuntime.Length(arr))
            throw new IndexOutOfRangeException();
        return JsRuntime.ToInt32(raw);
    }

    [Jazor(Op.Import, RuntimeOp.LdElem)]
    public static object? GetArrayElement(object? arr, object? idx, bool cloneStruct)
    {
        var value = JsRuntime.GetIndex(arr, CheckArrayIndex(arr, idx));
        return cloneStruct ? Clone(value) : value;
    }

    [Jazor(Op.Import, RuntimeOp.StElem)]
    public static object? SetArrayElement(object? arr, object? idx, object? value, bool cloneStruct)
    {
        StoreElement(arr, CheckArrayIndex(arr, idx), cloneStruct, value);
        return null;
    }

    /// <summary>普通写入和 Array.Copy 共用目标数组的元素表示，调用方保留各自的异常类型。</summary>
    private static bool AcceptsReference(object? array, object? value)
    {
        if (JsRuntime.IsNullish(value)) return true;
        var host = JsRuntime.Get(array, "$elemHost");
        if (JsRuntime.IsNotNullish(host)) return JsRuntime.MatchesHostElement(value!, host!);
        return IsInstance(value, JsRuntime.GetText(array, "$elemType")) is not null;
    }

    private static void StoreElement(object? arr, int i, bool cloneStruct, object? value)
    {
        if (JsRuntime.GetBoolean(arr, "$isRefArray") && !AcceptsReference(arr, value))
            throw new ArrayTypeMismatchException();
        JsRuntime.SetIndex(arr, i, cloneStruct ? Clone(value) : value);
    }

    [Jazor(Op.Import, RuntimeOp.LdElemA)]
    public static object? GetArrayElementReference(object? arr, object? idx, bool cloneStruct, string? expectedElementType = null)
    {
        int index = CheckArrayIndex(arr, idx);
        if (JsRuntime.IsNotNullish(expectedElementType) && JsRuntime.GetBoolean(arr, "$isRefArray") &&
            !JsRuntime.Equal(JsRuntime.GetText(arr, "$elemType"), expectedElementType!))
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
