using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    // Array.Empty<T>() 和 List<T> 各自持有一个空数组。跨模块调用必须复用同一个闭合类型的对象。
    private static object? _emptyArrays, _emptyListArrays;

    private static object CachedVector(object cache, string type, object factory)
    {
        var array = JsRuntime.LookupIdentity(cache, type);
        if (JsRuntime.IsNotNullish(array)) return array!;
        array = JsRuntime.AllocateVector(factory, 0);
        JsRuntime.RecordIdentity(cache, type, array);
        return array;
    }

    /// <summary>按闭合结果签名缓存空向量，保留枚举、可空值、结构体及引用数组的类型身份。</summary>
    public static object EmptyVector(string type, object factory) =>
        CachedVector(_emptyArrays ??= JsRuntime.NewMonitorTable(), type, factory);

    /// <summary>从已核对范围的同类型窗口分配新向量。源也可以是协变引用数组或已按值收集的缓冲区。</summary>
    private static object CopyVector(object? source, int start, int length, string type, object factory, bool owned = false)
    {
        if (length == 0) return EmptyVector(type, factory);
        var result = JsRuntime.AllocateVector(factory, length);
        if (JsRuntime.IsTypedArray(source) && JsRuntime.IsTypedArray(result))
        {
            JsRuntime.CopyView(result, 0, source, start, start + length);
            return result;
        }
        // 缓冲区已在推进游标前保留独立的值副本，转移到新数组时可以直接使用。
        bool copy = !owned && JsRuntime.GetBoolean(result, "$elemIsStruct");
        for (int i = 0; i < length; i++)
            WriteElement(result, i, copy, JsRuntime.GetIndex(source, start + i));
        return result;
    }

    /// <summary>列表已知长度，直接填充目标数组。实例方法的空接收者按 callvirt 诊断。</summary>
    public static object ListToArray(object? list, string type, object factory)
    {
        if (JsRuntime.IsNullish(list)) throw new NullReferenceException();
        var length = JsRuntime.Length(list);
        if (length == 0) return CachedVector(_emptyListArrays ??= JsRuntime.NewMonitorTable(), type, factory);
        return CopyVector(list, 0, length, type, factory);
    }

    /// <summary>未知长度的查询只枚举一次。数组与列表没有外部迭代器，无需中间缓冲。</summary>
    public static object SequenceToArray(object? source, string type, object factory)
    {
        RequireSequence(source);
        var items = UnwrapCollectionView(source);
        if (IsSequenceCarrier(items)) return CopyVector(items, 0, JsRuntime.Length(items), type, factory);
        var values = ReadValues(source);
        return CopyVector(values, 0, values.Length, type, factory, true);
    }

    [Jazor(Op.Import, RuntimeOp.InitializeArray, "void System.Runtime.CompilerServices.RuntimeHelpers::InitializeArray(System.Array, System.RuntimeFieldHandle)", DifferentialCase = "language:m13-types/M13RvaArrays.cs")]
    public static void InitializeArray(object? array, string field)
    {
        if (JsRuntime.IsNullish(array)) throw new ArgumentNullException("array");
        int start = JsRuntime.StringIndexOf(field, "\0") + 1;
        bool boolean = JsRuntime.Equal(JsRuntime.GetText(array, "$type"), "System.Boolean[]");
        if (start == 0 || !boolean && JsRuntime.ElementWidth(array) == 0)
            throw new ArgumentException("Expected primitive array and RVA field.");
        var view = boolean ? array : JsRuntime.AsBytes(array);
        int length = JsRuntime.Length(view);
        if (length > JsRuntime.StringLength(field) - start) throw new ArgumentException("RVA field too small.");
        for (int i = 0; i < length; i++)
        {
            int octet = JsRuntime.CharCodeAt(field, start + i);
            if (boolean) JsRuntime.SetIndex(view, i, JsRuntime.LiftBool(octet != 0));
            else JsRuntime.SetIndexInt32(view, i, octet);
        }
    }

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
        if (!srcReference && !dstReference && !JsRuntime.Equal(src, dst)) throw new ArrayTypeMismatchException();
        var elements = !srcReference && dstReference ? ManagedElements(source) : source;
        // 逐项拆箱使用声明元素的装箱身份。Array.Copy 遇到 null 写入非可空元素时
        // 抛 InvalidCastException，且保留此前已写入的元素。
        string? unbox = null;
        bool optional = false;
        if (srcReference && !dstReference)
        {
            var box = JsRuntime.Get(destination, "$elementBox");
            if (JsRuntime.IsNullish(box)) throw new ArrayTypeMismatchException();
            unbox = BoxType(box);
            optional = JsRuntime.GetBoolean(destination, "$nullableElement");
        }
        for (int i = 0; i < length; ++i)
        {
            int offset = backwards ? length - 1 - i : i;
            var value = JsRuntime.GetIndex(elements, sourceIndex + offset);
            if (unbox != null && !(optional && JsRuntime.IsNullish(value)))
            {
                if (!IsBoxOf(value, unbox)) throw new InvalidCastException();
                value = ReadBox(value);
            }
            if (!srcReference && dstReference) value = BoxElement(source, value);
            WriteCopiedElement(destination, destinationIndex + offset, clone, dstReference, value);
        }
    }

    // Array.Copy 的逐项类型失败是 InvalidCastException。普通 stelem 和 HashSet.CopyTo 使用 ArrayTypeMismatchException。
    private static void WriteCopiedElement(object? array, int index, bool copy, bool reference, object? value)
    {
        if (reference && !AcceptsReference(array, value)) throw new InvalidCastException();
        WriteElement(array, index, copy, value);
    }
}
