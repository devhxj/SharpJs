using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class ArrayModule
{
    /// <summary>按调用点的 T 分配新向量，复制完成后才替换调用方的数组引用。</summary>
    /// <remarks>原数组可能是协变的派生类型数组。等长时保留它的身份，其他情况下
    /// 即使新长度为零也要新建数组，否则旧别名或 Array.Empty 的共享身份会被观察到。</remarks>
    [Jazor(Op.Import, "generic<1> void System.Array::Resize(T[]&, int32)",
        Context = ImportContext.GenericVector, DifferentialCase = "language:audit/storage/ResizeVector.cs")]
    public static void Resize(ref object? array, int newSize, string type, object factory)
    {
        if (newSize < 0) throw new ArgumentOutOfRangeException("newSize");
        var source = array;
        if (source != null && JsRuntime.Length(source) == newSize) return;
        var result = JsRuntime.AllocateVector(factory, newSize);
        if (source != null)
        {
            int length = JsRuntime.Length(source);
            CopyVectorElements(source, 0, result, length < newSize ? length : newSize, false);
        }
        array = result;
    }

    [Jazor(Op.Import, RuntimeOp.ArraySlice, "generic<1> T[] System.Runtime.CompilerServices.RuntimeHelpers::GetSubArray(T[], System.Range)",
        Context = ImportContext.Sequence, DifferentialCase = "Ranges.ArrayRange")]
    public static object? GetSubArray(object? array, object? range, string type, object factory)
    {
        if (JsRuntime.IsNullish(array)) throw new ArgumentNullException("array");
        var length = JsRuntime.Length(array);
        var r = RuntimeModule.Deref(range);
        var start = IndexModule.GetOffset(RangeModule.Start(r), length);
        var end = IndexModule.GetOffset(RangeModule.End(r), length);
        if (start < 0 || end < start || end > length)
            throw new ArgumentOutOfRangeException("length");
        if (start == end && JsRuntime.Equal(MetadataModule.Read(array).TypeName, type))
            return Empty(type, factory);
        return SpanModule.CopyArraySlice(array, start, end);
    }

    // Array.Empty<T>() 和 List<T> 各自持有一个空数组。跨模块调用必须复用同一个闭合类型的对象。
    private static Map<string, object>? _emptyArrays, _emptyListArrays;

    private static object CachedVector(Map<string, object> cache, string type, object factory)
    {
        var array = cache.Get(type);
        if (JsRuntime.IsNotNullish(array)) return array!;
        array = JsRuntime.AllocateVector(factory, 0);
        cache.Set(type, array);
        return array;
    }

    /// <summary>按闭合结果签名缓存空向量，保留枚举、可空值、结构体及引用数组的类型身份。</summary>
    [Jazor(Op.Import, RuntimeOp.EmptyArray, "generic<1> T[] System.Array::Empty()",
        Context = ImportContext.Sequence, DifferentialCase = "language:arrays/SequenceArrays.cs")]
    public static object Empty(string type, object factory) =>
        CachedVector(_emptyArrays ??= new Map<string, object>(), type, factory);

    /// <summary>用闭合签名的工厂验证 JS 向量。已登记的托管向量只做类型检查，保留协变和引用身份。</summary>
    /// <remarks>直接共享的数组不能写入任何自定义键，冻结对象和跨 realm 视图也必须可读。
    /// 交错数组按层验证，全部子数组通过后再登记父数组。文本枚举和结构体的外部表示不同，
    /// 需要按真实元素布局新建存储，每个输入元素只读取一次。</remarks>
    [Jazor(Op.Import, RuntimeOp.AdoptArray)]
    public static object? AdoptArray(object? value, string type, object factory, object? project = null, bool copy = false,
        WeakMap<object, object>? arrays = null)
    {
        if (JsRuntime.IsNullish(value)) return value;
        var knownType = MetadataModule.Read(value).TypeName;
        // 重复交付的同类型向量已经完成入口验证。只有不同声明（例如 string[] 作为
        // object[] 传入）才需要继续核对协变和接口，不能给原数组重新贴上目标类型。
        if (JsRuntime.IsNotNullish(knownType))
            return JsRuntime.Equal(knownType, type) ? value : RuntimeModule.CastClass(value, type);

        if (copy)
        {
            if (!JsRuntime.IsArray(value)) throw new InvalidCastException();
            if (arrays != null)
            {
                var existing = JsRuntime.GetIdentity(arrays, value);
                if (JsRuntime.IsNotNullish(existing)) return RuntimeModule.CastClass(existing, type);
            }
            int count = JsRuntime.Length(value);
            var result = JsRuntime.AllocateVector(factory, count);
            // 结构体按值转换，数组仍是引用。先登记新向量，再访问可能指回它的元素。
            if (arrays != null) JsRuntime.SetIdentity(arrays, value!, result);
            for (int i = 0; i < count; i++)
                JsRuntime.SetIndex(result, i, JsRuntime.Invoke2(project, JsRuntime.GetIndex(value, i), arrays));
            return result;
        }

        var sample = Empty(type, factory);
        if (JsRuntime.IsArray(sample) ? !JsRuntime.IsArray(value) :
            !JsRuntime.Equal(JsRuntime.TypedArrayName(sample), JsRuntime.TypedArrayName(value)))
            throw new InvalidCastException();
        if (JsRuntime.IsNotNullish(project))
        {
            int count = JsRuntime.Length(value);
            for (int i = 0; i < count; i++) JsRuntime.Invoke1(project, JsRuntime.GetIndex(value, i));
        }
        MetadataModule.CopyLayout(sample, value);
        return value;
    }

    // 只有已知的托管直接调用才可取回原数组。JS 再次传回的快照可能已被编辑，
    // 必须走 AdoptArray 按当前元素重建，不能凭历史投影跳过读取。
    private static WeakMap<object, object>? _arraySources;

    /// <summary>投影改变元素表示的返回值。使用 Array.from 防止 TypedArray.map 把文本重新转成数值。</summary>
    [Jazor(Op.Import, RuntimeOp.ExportArray)]
    public static object? ExportArray(object? values, object project, WeakMap<object, object>? arrays = null)
    {
        if (values is null) return null;
        object view;
        if (arrays == null) view = JsRuntime.ProjectArray(values, project);
        else
        {
            var existing = JsRuntime.GetIdentity(arrays, values);
            if (JsRuntime.IsNotNullish(existing)) return existing;
            view = JsRuntime.NewArray()!;
            JsRuntime.SetIdentity(arrays, values, view);
            int count = JsRuntime.Length(values);
            for (int i = 0; i < count; i++)
                JsRuntime.SetIndex(view, i, JsRuntime.Invoke2(project, JsRuntime.GetIndex(values, i), arrays));
        }
        JsRuntime.SetIdentity(_arraySources ??= new WeakMap<object, object>(), view, values);
        return view;
    }

    /// <summary>紧随已知导出调用恢复 CIL 引用，保留跨模块别名以及数组的实际布局。</summary>
    [Jazor(Op.Import, RuntimeOp.ArraySource)]
    public static object? ArraySource(object? view) => view is null ? null : JsRuntime.GetIdentity(_arraySources!, view);

    /// <summary>从已核对范围的同类型窗口分配新向量。源也可以是协变引用数组或已按值收集的缓冲区。</summary>
    internal static object CopyVector(object? source, int start, int length, string type, object factory, bool owned = false)
    {
        if (length == 0) return Empty(type, factory);
        var result = JsRuntime.AllocateVector(factory, length);
        CopyVectorElements(source, start, result, length, owned);
        return result;
    }

    private static void CopyVectorElements(object? source, int start, object result, int length, bool owned)
    {
        if (JsRuntime.IsBufferView(source) && JsRuntime.IsBufferView(result))
        {
            CopyView(result, 0, source, start, length);
            return;
        }
        // 缓冲区已在推进游标前保留独立的值副本，转移到新数组时可以直接使用。
        bool copy = !owned && MetadataModule.Read(result).CopyElements;
        for (int i = 0; i < length; i++)
            WriteElement(result, i, copy, ReadElement(source, start + i, false));
    }

    /// <summary>同布局的视图使用重叠安全复制。本机整数在地址空间和数值向量之间按元素转换。</summary>
    internal static void CopyView(object? output, int target, object? input, int start, int count)
    {
        bool readWindow = JsRuntime.IsDataWindow(input);
        bool writeWindow = JsRuntime.IsDataWindow(output);
        if (readWindow != writeWindow &&
            JsRuntime.Equal(MetadataModule.Read(readWindow ? input : output).MemoryFormat, BinaryLayout.NativeFormat))
        {
            // 同一缓冲区可同时被固定指针和数组窗口引用。按实际字节位置决定复制方向。
            var numbers = NumberElements(readWindow ? input : output);
            bool reverse = JsRuntime.IsNotNullish(numbers) && JsRuntime.SameBuffer(numbers, readWindow ? output : input) &&
                JsRuntime.ByteOffset(output) + target * 8 > JsRuntime.ByteOffset(input) + start * 8;
            for (int i = 0; i < count; i++)
            {
                int offset = reverse ? count - i - 1 : i;
                WriteElement(output, target + offset, false, ReadElement(input, start + offset, false));
            }
        }
        else if (readWindow || writeWindow)
        {
            int stride = ViewStride(input);
            TransferBytes(input, start * stride, count * stride, false);
            TransferBytes(output, target * stride, count * stride, false);
            JsRuntime.CopyView(JsRuntime.AsBytes(output), target * stride, JsRuntime.AsBytes(input),
                start * stride, (start + count) * stride);
            TransferBytes(output, target * stride, count * stride, true);
        }
        else JsRuntime.CopyView(output, target, input, start, start + count);
    }

    /// <summary>列表已知长度，直接填充目标数组。实例方法的空接收者按 callvirt 诊断。</summary>
    internal static object ListToArray(object? list, string type, object factory)
    {
        if (JsRuntime.IsNullish(list)) throw new NullReferenceException();
        var length = JsRuntime.Length(list);
        if (length == 0) return CachedVector(_emptyListArrays ??= new Map<string, object>(), type, factory);
        return CopyVector(list, 0, length, type, factory);
    }

    /// <summary>未知长度的查询只枚举一次。数组与列表没有外部迭代器，无需中间缓冲。</summary>
    internal static object SequenceToArray(object? source, string type, object factory)
    {
        EnumerableModule.RequireSequence(source);
        var items = CollectionModule.UnwrapCollectionView(source);
        if (CollectionModule.IsSequenceCarrier(items)) return CopyVector(items, 0, JsRuntime.Length(items), type, factory);
        var values = EnumerableModule.ReadValues(source);
        return CopyVector(values, 0, values.Length, type, factory, true);
    }

    [Jazor(Op.Import, RuntimeOp.InitializeArray, "void System.Runtime.CompilerServices.RuntimeHelpers::InitializeArray(System.Array, System.RuntimeFieldHandle)", DifferentialCase = "language:m13-types/M13RvaArrays.cs")]
    public static void InitializeArray(object? array, string field)
    {
        if (JsRuntime.IsNullish(array)) throw new ArgumentNullException("array");
        int start = JsRuntime.StringIndexOf(field, "\0") + 1;
        bool boolean = JsRuntime.Equal(MetadataModule.Read(array).TypeName, "System.Boolean[]");
        if (start == 0 || !boolean && JsRuntime.ElementWidth(array) == 0)
            throw new ArgumentException("Expected primitive array and RVA field.");
        var view = boolean ? array : JsRuntime.View(JsRuntime.Uint8View(), ByteStorage(array), JsRuntime.ByteOffset(array),
            JsRuntime.Length(JsRuntime.AsBytes(array)));
        int length = JsRuntime.Length(view);
        if (length > JsRuntime.StringLength(field) - start) throw new ArgumentException("RVA field too small.");
        for (int i = 0; i < length; i++)
        {
            int octet = JsRuntime.CharCodeAt(field, start + i);
            if (boolean) JsRuntime.SetIndex(view, i, JsRuntime.LiftBool(octet != 0));
            else JsRuntime.SetIndexInt32(view, i, octet);
        }
        if (!boolean) TransferBytes(view, 0, length, true);
    }

    /// <summary>克隆保留运行时元素类型和维度。重新分配 TypedArray 的存储，逐元素复制可变值。</summary>
    [Jazor(Op.Import, "instance object System.Array::Clone()", DifferentialCase = "ArrayStorage.Copy")]
    public static object? CloneArray(object? source) => SpanModule.CopyArraySlice(source, 0, Length(source));

    [Jazor(Op.Import, "instance void System.Array::CopyTo(System.Array, int32)", DifferentialCase = "ArrayStorage.Copy")]
    public static void CopyTo(object? source, object? destination, int index)
    {
        int length = Length(source);
        if (destination == null) throw new ArgumentNullException("destinationArray");
        if (Rank(destination) != 1) throw new ArgumentException(FrameworkResources.Arg_RankMultiDimNotSupported);
        Copy5(source, 0, destination, index, length);
    }

    [Jazor(Op.Import, "void System.Array::Copy(System.Array, int32, System.Array, int32, int32)",
        DifferentialCase = "language:m13-types/M13ArrayOverlap.cs")]
    public static void Copy5(object? source, int sourceIndex, object? destination, int destinationIndex, int length)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("sourceArray");
        if (JsRuntime.IsNullish(destination)) throw new ArgumentNullException("destinationArray");
        if (Rank(source) != Rank(destination)) throw new RankException(FrameworkResources.Rank_MustMatch);
        if (length < 0) throw new ArgumentOutOfRangeException("length");
        if (sourceIndex < 0) throw new ArgumentOutOfRangeException("sourceIndex");
        if (destinationIndex < 0) throw new ArgumentOutOfRangeException("destinationIndex");
        if (length > JsRuntime.Length(source) - sourceIndex || length > JsRuntime.Length(destination) - destinationIndex)
            throw new ArgumentException("Invalid array range.");
        bool backwards = JsRuntime.StrictEquals(source, destination) && destinationIndex > sourceIndex;
        bool clone = MetadataModule.Read(destination).CopyElements;
        bool srcReference = RuntimeModule.IsReferenceArray(source);
        bool dstReference = RuntimeModule.IsReferenceArray(destination);
        var src = MetadataModule.Read(source).TypeName;
        var dst = MetadataModule.Read(destination).TypeName;
        if (!srcReference && !dstReference && !JsRuntime.Equal(src, dst)) throw new ArrayTypeMismatchException();
        var elements = !srcReference && dstReference ? CollectionModule.ManagedElements(source) : source;
        // 逐项拆箱使用声明元素的装箱身份。Array.Copy 遇到 null 写入非可空元素时
        // 抛 InvalidCastException，且保留此前已写入的元素。
        string? unbox = null;
        bool optional = false;
        if (srcReference && !dstReference)
        {
            var box = MetadataModule.Read(destination).ElementBox;
            if (JsRuntime.IsNullish(box)) throw new ArrayTypeMismatchException();
            unbox = RuntimeModule.BoxType(box);
            optional = MetadataModule.Read(destination).NullableElement;
        }
        for (int i = 0; i < length; ++i)
        {
            int offset = backwards ? length - 1 - i : i;
            var value = JsRuntime.GetIndex(elements, sourceIndex + offset);
            if (unbox != null && !(optional && JsRuntime.IsNullish(value)))
            {
                if (!RuntimeModule.IsBoxOf(value, unbox)) throw new InvalidCastException();
                value = RuntimeModule.ReadBox(value);
            }
            if (!srcReference && dstReference) value = CollectionModule.BoxElement(source, value);
            WriteCopiedElement(destination, destinationIndex + offset, clone, dstReference, value);
        }
    }

    // Array.Copy 的逐项类型失败是 InvalidCastException。普通 stelem 和 HashSet.CopyTo 使用 ArrayTypeMismatchException。
    internal static void WriteCopiedElement(object? array, int index, bool copy, bool reference, object? value)
    {
        var layout = MetadataModule.Read(array);
        if (reference && !AcceptsReference(layout, value)) throw new InvalidCastException();
        WriteStorage(array, index, copy, value, layout);
    }
}
