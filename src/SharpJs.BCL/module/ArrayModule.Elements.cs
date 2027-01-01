using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class ArrayModule
{
    /// <summary>分配需要托管身份的向量。数值视图和引用数组的初值是完整元素序列，结构体则为逐项默认值工厂。</summary>
    [Jazor(Op.Import, RuntimeOp.NewArr)]
    public static object? CreateArray(object? ctor, int length, string elemTag, object? initializer, string? memoryFormat = null,
        object? hostConstructor = null, bool nativeValue = false, object? primitiveSources = null)
    {
        CheckArrayLength(length);
        var boolean = JsRuntime.Equal(elemTag, "System.Boolean");
        // newarr 的引用初始化器由发射器生成新的数组字面量。把它当作默认值工厂会丢失引用身份和协变检查。
        // 宿主交付的既有数组走 AdoptArray，不能在这里重复附加私有槽。
        bool factory = ctor is null && initializer is not null && !JsRuntime.IsArray(initializer);
        var array = ctor is not null ? JsRuntime.Construct(ctor, length, initializer)
            : factory ? JsRuntime.ArrayFromFactory(length, initializer)
            : initializer is not null ? initializer
            : boolean ? JsRuntime.BooleanArray(length) : JsRuntime.ArrayFilled(length, null);
        var layout = MetadataModule.RegisterNew(array!);
        layout.TypeName = JsRuntime.Concat2(elemTag, "[]");
        if (ctor is not null || boolean)
        {
            layout.MemoryFormat = memoryFormat;
            layout.ElementBox = elemTag;
        }
        else if (factory)
        {
            layout.ElementBox = elemTag;
            layout.CopyElements = true;
            layout.ElementFactory = initializer;
        }
        else if (!nativeValue)
        {
            // 联合值使用原始分支。它们没有托管引用数组的协变写入规则。
            layout.HostConstructor = hostConstructor;
            layout.ReferenceType = elemTag;
            layout.PrimitiveSources = primitiveSources;
        }
        return array;
    }

    /// <summary>TypedArray 对负长度抛 RangeError。保留 newarr 的托管异常，并且只求值一次。</summary>
    [Jazor(Op.Import, RuntimeOp.CheckArrayLength)]
    public static int CheckArrayLength(int length)
    {
        if (length < 0) throw new OverflowException();
        return length;
    }

    /// <summary>仅在原生数值数组读到越界的 undefined 时执行。</summary>
    [Jazor(Op.Import, RuntimeOp.ArrayBoundsFailure)]
    public static object? ThrowIndexOutOfRange() => throw new IndexOutOfRangeException();

    /// <summary>在取址点检查位置。仅当索引有效时才会继续求值复合赋值的右操作数。</summary>
    [Jazor(Op.Import, RuntimeOp.CheckArrayIndex)]
    public static int CheckArrayIndex(object? arr, object? idx)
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
    private static bool AcceptsReference(ManagedLayout layout, object? value)
    {
        if (JsRuntime.IsNullish(value)) return true;
        var host = layout.HostConstructor;
        if (JsRuntime.IsNotNullish(host)) return JsRuntime.MatchesHostElement(value!, host!);
        return RuntimeModule.IsInstance(value, layout.ReferenceType!, layout.PrimitiveSources) is not null;
    }

    internal static void StoreElement(object? arr, int i, bool cloneStruct, object? value)
    {
        var layout = MetadataModule.Read(arr);
        if (layout.ReferenceType != null && !AcceptsReference(layout, value))
            throw new ArrayTypeMismatchException();
        WriteStorage(arr, i, cloneStruct, value, layout);
    }

    /// <summary>完成调用方的类型和范围检查后，单元素、窗口和数组复制共享同一写回规则。</summary>
    /// <remarks>结构体元素可能正作为 this 执行。引用数组中的箱只拥有对象身份，不能作为写回目标。</remarks>
    internal static void WriteElement(object? array, int index, bool copy, object? value) =>
        WriteStorage(array, index, copy, value, MetadataModule.Read(array));

    // 同一个数组的存储表示在一次写入中保持不变。协变检查和实际写回共用取得的布局。
    private static void WriteStorage(object? array, int index, bool copy, object? value, ManagedLayout layout)
    {
        if (layout.Alias != null)
        {
            JsRuntime.InvokeMethod2(array, "set", JsRuntime.RawNumber(index), value);
            return;
        }
        if (JsRuntime.IsDataWindow(array))
        {
            WriteWindow(array, index * layout.ByteStride, layout.ByteStride, layout.MemoryFormat!, value);
            return;
        }
        if (copy) value = RuntimeModule.Clone(value, layout.ReferenceType != null ? null : JsRuntime.GetIndex(array, index));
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
        if (JsRuntime.IsNotNullish(expectedElementType) && MetadataModule.Read(arr).ReferenceType is { } actual &&
            !JsRuntime.Equal(actual, expectedElementType!))
            throw new ArrayTypeMismatchException();
    }

    internal static unsafe object? ElementRef(object? array, int index, bool cloneStruct, bool readOnlyText)
    {
        // Span 与内联数组的取址经过擦除，复制事实仍在底层存储上。元组的每个字段则有自己的标记。
        if (!readOnlyText)
        {
            var layout = MetadataModule.Read(array);
            if (index == 0 && layout.SingleReference is { } single) return single;
            if (!cloneStruct) cloneStruct = layout.CopyElements;
        }
        var get = JsRuntime.BindElement(JsRuntime.Function(&ReadElement), array, index, readOnlyText);
        var set = readOnlyText
            ? JsRuntime.Function(&RejectTextWrite)
            : JsRuntime.BindElement(JsRuntime.Function(&StoreElement), array, index, cloneStruct);
        var cell = RuntimeModule.CreateReference(get, set);
        JsRuntime.Set(cell, "$arr", array);
        JsRuntime.SetInt32(cell, "$index", index);
        return cell;
    }

    /// <summary>经 ref、Span、矩形数组和指针读取时，CIL 栈要恢复有符号位模式。</summary>
    /// <remarks>以存储视图为准。枚举数组保留枚举身份，指针创建的视图则没有托管类型标签。
    /// 普通 ldelem 在编译期已知存储宽度，由 PrimitiveStorage 直接收窄。</remarks>
    internal static object? ReadElement(object? array, int index, bool readOnlyText)
    {
        if (readOnlyText) return JsRuntime.ToI32Object(JsRuntime.CharCodeAt(array, index));
        var layout = MetadataModule.Read(array);
        if (layout.Alias != null)
            return JsRuntime.InvokeMethod1(array, "get", JsRuntime.RawNumber(index));
        if (JsRuntime.IsDataWindow(array))
            return ReadWindow(array, index * layout.ByteStride, layout.ByteStride, layout.MemoryFormat!);
        var value = JsRuntime.GetIndex(array, index);
        if (!JsRuntime.IsBufferView(array)) return value;
        var width = UnsignedStackWidth(array);
        if (width == 32) return JsRuntime.ToI32Object(JsRuntime.ToNumber(value));
        if (width == 64) return BigInt.AsIntN(64, JsRuntime.ToBigInt(value));
        return value;
    }

    /// <summary>只有填满 i4 或 i8 的无符号视图要恢复有符号栈槽，较窄类型保留零扩展。</summary>
    /// <remarks>索引和迭代共用原生视图品牌。跨 realm 的视图及带自有 constructor 的实例仍然可用。</remarks>
    internal static int UnsignedStackWidth(object? view)
    {
        var brand = JsRuntime.TypedArrayName(view);
        if (JsRuntime.Equal(brand, nameof(Uint32Array))) return 32;
        return JsRuntime.Equal(brand, nameof(BigUint64Array)) ? 64 : 0;
    }

    internal static int ViewStride(object? view) =>
        JsRuntime.IsDataWindow(view) ? MetadataModule.Read(view).ByteStride : JsRuntime.ElementWidth(view);

    private static void RejectTextWrite(object? value)
        => throw new NotSupportedException("ReadOnlySpan<char> is read-only.");

    [Jazor(Op.Import, RuntimeOp.TagArray)]
    public static object? TagArray(object? array, object? tags, object? box = null)
    {
        // 引用数组才有协变别名。值数组可能用不同于声明类型的标签装箱，例如 Nullable<T>。
        if (JsRuntime.IsNullish(tags) && JsRuntime.IsNullish(box)) return array;
        var layout = MetadataModule.Define(array);
        if (JsRuntime.IsNotNullish(tags)) layout.Types = tags;
        if (JsRuntime.IsNotNullish(box))
        {
            // CreateArray 已登记元素本身。只有 Nullable<T> 的装箱载荷类型与声明不同，
            // 普通枚举换成声明表后类型身份保持不变。多维数组也复用这份信息。
            if (!JsRuntime.StrictEquals(layout.ElementBox, RuntimeModule.BoxType(box)))
                layout.NullableElement = true;
            layout.ElementBox = box;
        }
        return array;
    }
}
