using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class ArrayModule
{
    [Jazor(Op.Import, RuntimeOp.NewArr)]
    public static object? CreateArray(object? ctor, int length, string elemTag, object? structFactory,
        object? hostConstructor = null, bool nativeValue = false)
    {
        if (length < 0) throw new OverflowException();
        if (ctor is not null)
        {
            var array = JsRuntime.Construct(ctor, length);
            JsRuntime.Set(array, "$type", JsRuntime.Concat2(elemTag, "[]"));
            JsRuntime.Set(array, "$elementBox", elemTag);
            return array;
        }
        if (structFactory is not null)
        {
            var array = JsRuntime.ArrayFromFactory(length, structFactory);
            JsRuntime.Set(array, "$type", JsRuntime.Concat2(elemTag, "[]"));
            JsRuntime.Set(array, "$elementBox", elemTag);
            JsRuntime.SetBoolean(array, "$elemIsStruct", true);
            return array;
        }
        if (JsRuntime.Equal(elemTag, "System.Boolean"))
        {
            var array = JsRuntime.BooleanArray(length);
            JsRuntime.Set(array, "$type", "System.Boolean[]");
            JsRuntime.Set(array, "$elementBox", elemTag);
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
    public static BigInt GetArrayLength(object? arr) => BigInt.From(JsRuntime.Length(RuntimeModule.EnsureNotNull(arr)));

    private static int CheckArrayIndex(object? arr, object? idx)
    {
        RuntimeModule.EnsureNotNull(arr);
        var raw = JsRuntime.ToNumber(idx);
        if (!JsRuntime.IsInteger(raw) || raw < 0 || raw >= JsRuntime.Length(arr))
            throw new IndexOutOfRangeException();
        return JsRuntime.ToInt32(raw);
    }

    [Jazor(Op.Import, RuntimeOp.LdElem)]
    public static object? GetArrayElement(object? arr, object? idx, bool cloneStruct)
    {
        var value = JsRuntime.GetIndex(arr, CheckArrayIndex(arr, idx));
        return cloneStruct ? RuntimeModule.Clone(value) : value;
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
        return RuntimeModule.IsInstance(value, JsRuntime.GetText(array, "$elemType")) is not null;
    }

    internal static void StoreElement(object? arr, int i, bool cloneStruct, object? value)
    {
        if (JsRuntime.GetBoolean(arr, "$isRefArray") && !AcceptsReference(arr, value))
            throw new ArrayTypeMismatchException();
        WriteElement(arr, i, cloneStruct, value);
    }

    /// <summary>完成调用方的类型和范围检查后，单元素、窗口和数组复制共享同一写回规则。</summary>
    /// <remarks>结构体元素可能正作为 this 执行。引用数组中的箱只拥有对象身份，不能作为写回目标。</remarks>
    internal static void WriteElement(object? array, int index, bool copy, object? value)
    {
        if (copy) value = RuntimeModule.Clone(value, JsRuntime.GetBoolean(array, "$isRefArray") ? null : JsRuntime.GetIndex(array, index));
        JsRuntime.SetIndex(array, index, value);
    }

    [Jazor(Op.Import, RuntimeOp.LdElemA)]
    public static object? GetArrayElementReference(object? arr, object? idx, bool cloneStruct, string? expectedElementType = null)
    {
        int index = CheckArrayIndex(arr, idx);
        CheckWritableElement(arr, expectedElementType);
        return ElementRef(arr, index, cloneStruct, false);
    }

    // 协变数组可以向上读取。交出可写地址或整个可写窗口时，必须先核对实际元素类型。
    internal static void CheckWritableElement(object? arr, string? expectedElementType)
    {
        if (JsRuntime.IsNotNullish(expectedElementType) && JsRuntime.GetBoolean(arr, "$isRefArray") &&
            !JsRuntime.Equal(JsRuntime.GetText(arr, "$elemType"), expectedElementType!))
            throw new ArrayTypeMismatchException();
    }

    internal static unsafe object? ElementRef(object? array, int index, bool cloneStruct, bool readOnlyText)
    {
        // Span 与内联数组的取址经过擦除，复制事实仍在底层存储上。元组的每个字段则有自己的标记。
        if (!cloneStruct && !readOnlyText) cloneStruct = JsRuntime.GetBoolean(array, "$elemIsStruct");
        var get = JsRuntime.BindElement(JsRuntime.Function(&ReadElement), array, index, readOnlyText);
        var set = readOnlyText
            ? JsRuntime.Function(&RejectTextWrite)
            : JsRuntime.BindElement(JsRuntime.Function(&StoreElement), array, index, cloneStruct);
        var cell = RuntimeModule.CreateReference(get, set);
        JsRuntime.Set(cell, "$arr", array);
        JsRuntime.SetInt32(cell, "$index", index);
        return cell;
    }

    private static object? ReadElement(object? array, int index, bool readOnlyText)
        => readOnlyText ? JsRuntime.ToI32Object(JsRuntime.CharCodeAt(array, index)) : JsRuntime.GetIndex(array, index);

    private static void RejectTextWrite(object? value)
        => throw new NotSupportedException("ReadOnlySpan<char> is read-only.");

    [Jazor(Op.Import, RuntimeOp.TagArray)]
    public static object? TagArray(object? array, object? tags, object? box = null)
    {
        // 引用数组才有协变别名。值数组可能用不同于声明类型的标签装箱，例如 Nullable<T>。
        if (JsRuntime.IsNotNullish(tags)) JsRuntime.Set(array, "$types", tags);
        if (JsRuntime.IsNotNullish(box))
        {
            // CreateArray 已登记元素本身。只有 Nullable<T> 的装箱载荷类型与声明不同，
            // 普通枚举换成声明表后类型身份保持不变。多维数组也复用这份信息。
            if (!JsRuntime.Equal(JsRuntime.GetText(array, "$elementBox"), RuntimeModule.BoxType(box)))
                JsRuntime.SetBoolean(array, "$nullableElement", true);
            JsRuntime.Set(array, "$elementBox", box);
        }
        return array;
    }
}
