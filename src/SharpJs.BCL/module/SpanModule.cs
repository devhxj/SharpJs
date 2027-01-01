using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>数组、字符串与内联存储的 Span 视图。切片共享底层存储，写入时保留只读约束。</summary>
[SharpJs.Web.Chunk("bcl/SpanModule.js")]
internal static partial class SpanModule
{
    // 只有字符串和数组带有内联元素。MemoryManager 即使公开 length 也必须走虚调用 GetSpan。
    [Jazor(Op.Import, "bool System.Runtime.CompilerServices.RuntimeHelpers::ObjectHasComponentSize(object)",
        DifferentialCase = "MemoryWindows.Alias")]
    public static bool HasComponents(object? instance) =>
        RuntimeModule.IsString(instance) || JsRuntime.IsArray(instance) || JsRuntime.IsBufferView(instance);

    [Jazor(Op.Import, "generic<1> T& System.Runtime.InteropServices.MemoryMarshal::GetArrayDataReference(T[])",
        DifferentialCase = "MemoryWindows.Alias")]
    public static object? ArrayData(object? array) =>
        ArrayModule.ElementRef(RuntimeModule.EnsureNotNull(array), 0, false, false);

    [Jazor(Op.Import, RuntimeOp.InlineArrayCreate)]
    public static object? CreateInlineArray(int length, object? defaultValue, bool cloneElements)
    {
        var array = JsRuntime.ArrayFilled(length, null);
        MetadataModule.Define(array).InlineArray = true;
        MetadataModule.Define(array).CopyElements = cloneElements;
        for (var i = 0; i < length; i++)
            JsRuntime.SetIndex(array, i, cloneElements ? RuntimeModule.Clone(defaultValue) : defaultValue);
        return array;
    }

    [Jazor(Op.Import, RuntimeOp.InlineArrayElementRef, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayElementRef(TBuffer&, int32)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    [Jazor(Op.Import, RuntimeOp.InlineArrayReadOnlyElementRef, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayElementRefReadOnly(TBuffer&, int32)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    public static object? GetInlineArrayElementReference(object? buffer, int index)
        => ArrayModule.ElementRef(RuntimeModule.Deref(buffer), index, false, false);

    [Jazor(Op.Import, RuntimeOp.InlineArrayFirstRef, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayFirstElementRef(TBuffer&)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    [Jazor(Op.Import, RuntimeOp.InlineArrayReadOnlyFirstRef, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayFirstElementRefReadOnly(TBuffer&)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    public static object? GetInlineArrayFirstElementReference(object? buffer)
        => ArrayModule.ElementRef(RuntimeModule.Deref(buffer), 0, false, false);

    [Jazor(Op.Import, RuntimeOp.InlineArrayMutableSpan, "generic<2> System.Span<TElement> <PrivateImplementationDetails>::InlineArrayAsSpan(TBuffer&, int32)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    public static object? InlineArrayAsSpan(object? buffer, int length)
        => SpanFromSlice(RuntimeModule.Deref(buffer), 0, length);

    [Jazor(Op.Import, RuntimeOp.InlineArrayReadOnlySpan, "generic<2> System.ReadOnlySpan<TElement> <PrivateImplementationDetails>::InlineArrayAsReadOnlySpan(TBuffer&, int32)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    public static object? InlineArrayAsReadOnlySpan(object? buffer, int length)
        => SpanFromSlice(RuntimeModule.Deref(buffer), 0, length);

    internal static object? MakeSpan(object? array, int start, int length, bool text)
    {
        // Span 和 ReadOnlySpan 是不可装箱的 ref struct。窗口本身没有可观察的对象身份，
        // 实际元素类型、协变和读写布局由底层数组记录。不要为每个临时切片登记 WeakMap。
        var span = JsRuntime.NewObject();
        JsRuntime.Set(span, "$arr", array);
        JsRuntime.SetInt32(span, "$start", start);
        JsRuntime.SetInt32(span, "$len", length);
        JsRuntime.SetBoolean(span, "$str", text);
        return span;
    }

    private static void CheckSlice(int size, int start, int length, string? parameter = null)
    {
        if (start < 0 || length < 0 || start > size - length)
            throw new ArgumentOutOfRangeException(parameter);
    }

    [Jazor(Op.Import, RuntimeOp.SpanEmpty, "System.Span`1", DefaultValueFor = "System.Span`1")]
    [Jazor(Op.Import, RuntimeOp.SpanEmpty, "System.ReadOnlySpan`1", DefaultValueFor = "System.ReadOnlySpan`1")]
    public static object? CreateEmptySpan() => MakeSpan(null, 0, 0, false);

    /// <summary>按引用创建单元素窗口。局部和字段没有底层数组，用访问器保留后续写回和地址身份。</summary>
    [Jazor(Op.Import, "instance void System.Span<T>::.ctor(T&)", DifferentialCase = "TextWindows.Alias")]
    [Jazor(Op.Import, "instance void System.ReadOnlySpan<T>::.ctor(T&)", DifferentialCase = "TextWindows.Alias")]
    public static object? Single(object? address)
    {
        if (address == null) return MakeSpan(null, 0, 1, false);
        var storage = JsRuntime.Get(address, "$arr");
        if (storage != null)
            return MakeSpan(storage, JsRuntime.GetInt32(address, "$index"), 1, JsRuntime.Equal(JsRuntime.TypeOf(storage), "string"));
        var array = JsRuntime.NewArray();
        JsRuntime.DefineStorageField(array, "0", JsRuntime.Get(address, "get")!, JsRuntime.Get(address, "set")!);
        MetadataModule.Define(array).SingleReference = address;
        return MakeSpan(array, 0, 1, false);
    }

    private const string WindowCase = "language:arrays/ArrayWindows.cs";

    /// <summary>Roslyn 可把栈数组初值放进 RVA 字段。用闭合向量的真实字节宽度解释数据，保留浮点位模式。</summary>
    [Jazor(Op.Import, RuntimeOp.InitializeSpan,
        "generic<1> System.ReadOnlySpan<T> System.Runtime.CompilerServices.RuntimeHelpers::CreateSpan(System.RuntimeFieldHandle)",
        Context = ImportContext.GenericVector, DifferentialCase = "language:arrays/StaticSpan.cs")]
    public static object? InitializeSpan(string field, string type, object factory)
    {
        int start = JsRuntime.StringIndexOf(field, "\0") + 1;
        var sample = ArrayModule.Empty(type, factory);
        int width = JsRuntime.ElementWidth(sample);
        if (width == 0 && JsRuntime.Equal(type, "System.Boolean[]")) width = 1;
        if (start == 0 || width == 0) throw new ArgumentException("Expected primitive elements and an RVA field.");
        var array = JsRuntime.AllocateVector(factory, (JsRuntime.StringLength(field) - start) / width);
        ArrayModule.InitializeArray(array, field);
        return SpanFromArray(array);
    }

    // 可写窗口在范围校验之前拒绝引用数组协变。ReadOnlySpan<T> 可以安全读取同一数组。
    [Jazor(Op.Import, RuntimeOp.SpanWritable, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[])", Context = ImportContext.ArrayElement, DifferentialCase = WindowCase)]
    [Jazor(Op.Import, RuntimeOp.SpanWritable, "instance void System.Span<T>::.ctor(T[])", Context = ImportContext.ArrayElement, DifferentialCase = WindowCase)]
    [Jazor(Op.Import, RuntimeOp.SpanWritable, "System.Span<T> System.Span<T>::op_Implicit(T[])", Context = ImportContext.ArrayElement, DifferentialCase = WindowCase)]
    public static object? WritableSpan(object? array, string? element)
    {
        if (JsRuntime.IsNotNullish(array)) ArrayModule.CheckWritableElement(array, element);
        return SpanFromArray(array);
    }

    [Jazor(Op.Import, RuntimeOp.SpanFromArray, "instance void System.ReadOnlySpan<T>::.ctor(T[])", DifferentialCase = "Ranges.ReadOnlyWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanFromArray, "System.ReadOnlySpan<T> System.ReadOnlySpan<T>::op_Implicit(T[])", DifferentialCase = "Ranges.SpanRangeSum")]
    public static object? SpanFromArray(object? array)
        => JsRuntime.IsNullish(array) ? CreateEmptySpan() : MakeSpan(array, 0, JsRuntime.Length(array), false);

    [Jazor(Op.Import, RuntimeOp.SpanWritableSlice, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[], int32, int32)", Context = ImportContext.ArrayElement, DifferentialCase = WindowCase)]
    [Jazor(Op.Import, RuntimeOp.SpanWritableSlice, "instance void System.Span<T>::.ctor(T[], int32, int32)", Context = ImportContext.ArrayElement, DifferentialCase = WindowCase)]
    public static object? WritableSlice(object? array, int start, int length, string? element)
    {
        if (JsRuntime.IsNotNullish(array)) ArrayModule.CheckWritableElement(array, element);
        return SpanFromSlice(array, start, length);
    }

    [Jazor(Op.Import, RuntimeOp.SpanWritableFrom, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[], int32)", Context = ImportContext.ArrayElement, DifferentialCase = WindowCase)]
    public static object? WritableFrom(object? array, int start, string? element)
    {
        int length = JsRuntime.IsNullish(array) ? 0 : JsRuntime.Length(array);
        return WritableSlice(array, start, length - start, element);
    }

    [Jazor(Op.Import, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[], System.Index)", Context = ImportContext.ArrayElement, DifferentialCase = WindowCase)]
    public static object? WritableFromIndex(object? array, object? start, string? element)
    {
        if (JsRuntime.IsNullish(array))
        {
            if (!IsStartIndex(start)) throw new ArgumentNullException("array");
            return CreateEmptySpan();
        }
        return WritableFrom(array, IndexModule.GetOffset(start, JsRuntime.Length(array)), element);
    }

    [Jazor(Op.Import, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[], System.Range)", Context = ImportContext.ArrayElement, DifferentialCase = WindowCase)]
    public static object? WritableRange(object? array, object? range, string? element)
    {
        if (JsRuntime.IsNotNullish(array)) ArrayModule.CheckWritableElement(array, element);
        return RangeModule.RangeWindow(array, range, false);
    }

    [Jazor(Op.Import, RuntimeOp.SpanFromSlice, "instance void System.ReadOnlySpan<T>::.ctor(T[], int32, int32)", DifferentialCase = "SliceCases.ArrayWindow")]
    public static object? SpanFromSlice(object? array, int start, int length)
    {
        if (JsRuntime.IsNullish(array))
        {
            CheckSlice(0, start, length);
            return CreateEmptySpan();
        }
        CheckSlice(JsRuntime.Length(array), start, length);
        return MakeSpan(array, start, length, false);
    }

    [Jazor(Op.Import, RuntimeOp.SpanLength, "instance int32 System.Span<T>::get_Length()", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanLength, "instance int32 System.ReadOnlySpan<T>::get_Length()", DifferentialCase = "SliceCases.ArrayWindow")]
    public static int GetSpanLength(object? span)
    {
        var s = RuntimeModule.Deref(span);
        return JsRuntime.IsNullish(s) ? 0 : JsRuntime.GetInt32(s, "$len");
    }

    [Jazor(Op.Import, "instance bool System.Span<T>::get_IsEmpty()", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, "instance bool System.ReadOnlySpan<T>::get_IsEmpty()", DifferentialCase = "Ranges.CharSpanNullEmpty")]
    public static bool IsSpanEmpty(object? span) => GetSpanLength(span) == 0;

    [Jazor(Op.Import, RuntimeOp.SpanSliceFrom, "instance System.Span<T> System.Span<T>::Slice(int32)", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanSliceFrom, "instance System.ReadOnlySpan<T> System.ReadOnlySpan<T>::Slice(int32)", DifferentialCase = "Ranges.ReadOnlyWindow")]
    public static object? SliceSpanFrom(object? span, int start)
    {
        var s = RuntimeModule.Deref(span);
        var size = GetSpanLength(s);
        if (start < 0 || start > size) throw new ArgumentOutOfRangeException();
        return SliceSpan(s, start, size - start);
    }

    [Jazor(Op.Import, RuntimeOp.SpanSlice, "instance System.Span<T> System.Span<T>::Slice(int32, int32)", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanSlice, "instance System.ReadOnlySpan<T> System.ReadOnlySpan<T>::Slice(int32, int32)", DifferentialCase = "Ranges.CharSpanSliceAndToArray")]
    public static object? SliceSpan(object? span, int start, int length)
    {
        var s = RuntimeModule.Deref(span);
        CheckSlice(GetSpanLength(s), start, length);
        if (JsRuntime.IsNullish(s)) return CreateEmptySpan();
        return MakeSpan(JsRuntime.Get(s, "$arr"), JsRuntime.GetInt32(s, "$start") + start, length,
            JsRuntime.GetBoolean(s, "$str"));
    }

    [Jazor(Op.Import, RuntimeOp.SpanItemRef, "instance T& System.Span<T>::get_Item(int32)", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanItemRef, "instance T& System.ReadOnlySpan<T>::get_Item(int32)", DifferentialCase = "Ranges.CharFromStringSpan")]
    public static object? GetSpanItemReference(object? span, int index)
    {
        var s = RuntimeModule.Deref(span);
        if (index < 0 || index >= GetSpanLength(s))
            throw new IndexOutOfRangeException();
        return ArrayModule.ElementRef(JsRuntime.Get(s, "$arr"), JsRuntime.GetInt32(s, "$start") + index,
            false, JsRuntime.GetBoolean(s, "$str"));
    }

    /// <summary>返回切片的起始位置。空切片仍可保留数组末端的地址，default 则是 null 引用。</summary>
    [Jazor(Op.Import, "generic<1> T& System.Runtime.InteropServices.MemoryMarshal::GetReference(System.Span<T>)",
        DifferentialCase = "BinaryExamples.Offsets")]
    [Jazor(Op.Import, "generic<1> T& System.Runtime.InteropServices.MemoryMarshal::GetReference(System.ReadOnlySpan<T>)",
        DifferentialCase = "BinaryExamples.Offsets")]
    public static object? FirstReference(object? span)
    {
        var s = RuntimeModule.Deref(span);
        if (JsRuntime.IsNullish(s)) return null;
        var array = JsRuntime.Get(s, "$arr");
        if (JsRuntime.IsNullish(array)) return null;
        return ArrayModule.ElementRef(array, JsRuntime.GetInt32(s, "$start"), false, JsRuntime.GetBoolean(s, "$str"));
    }

    internal static object? CopyArraySlice(object? source, int start, int end)
    {
        var copy = JsRuntime.ArraySlice(source, start, end);
        MetadataModule.CopyLayout(source, copy);
        if (MetadataModule.Read(source).CopyElements)
        {
            for (var i = 0; i < end - start; i++)
                JsRuntime.SetIndex(copy, i, RuntimeModule.Clone(JsRuntime.GetIndex(copy, i)));
        }
        return copy;
    }

    [Jazor(Op.Import, RuntimeOp.SpanToArray, "instance T[] System.Span<T>::ToArray()", Context = ImportContext.Sequence, DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanToArray, "instance T[] System.ReadOnlySpan<T>::ToArray()", Context = ImportContext.Sequence, DifferentialCase = "Ranges.CharSpanSliceAndToArray")]
    public static object SpanToArray(object? span, string type, object factory)
    {
        var s = RuntimeModule.Deref(span);
        if (JsRuntime.IsNullish(s)) return ArrayModule.Empty(type, factory);
        var source = JsRuntime.Get(s, "$arr");
        var start = JsRuntime.GetInt32(s, "$start");
        var length = JsRuntime.GetInt32(s, "$len");
        // ReadOnlySpan<Base> 可以来自 Derived[]，返回的 Base[] 必须允许存入其他子类。
        if (length == 0) return ArrayModule.Empty(type, factory);
        if (!JsRuntime.GetBoolean(s, "$str")) return ArrayModule.CopyVector(source, start, length, type, factory);
        var chars = JsRuntime.AllocateVector(factory, length);
        for (var i = 0; i < length; i++)
            JsRuntime.SetIndexInt32(chars, i, JsRuntime.CharCodeAt(source, start + i));
        return chars;
    }

    [Jazor(Op.Import, "System.ReadOnlySpan<char> System.MemoryExtensions::AsSpan(string)", DifferentialCase = "Ranges.CharSpanNullEmpty")]
    [Jazor(Op.Import, "System.ReadOnlySpan<char> System.String::op_Implicit(string)", DifferentialCase = "TextWindows.Concat")]
    public static object? StringAsSpan(string? text)
        => StringAsSpanFrom(text, 0);

    [Jazor(Op.Import, "System.ReadOnlySpan<char> System.MemoryExtensions::AsSpan(string, int32)", DifferentialCase = "Ranges.SliceStringSpan1")]
    public static object? StringAsSpanFrom(string? text, int start)
    {
        var size = JsRuntime.IsNullish(text) ? 0 : JsRuntime.Length(text);
        if (start < 0 || start > size) throw new ArgumentOutOfRangeException("start");
        return MakeSpan(text ?? "", start, size - start, true);
    }

    [Jazor(Op.Import, "System.ReadOnlySpan<char> System.MemoryExtensions::AsSpan(string, int32, int32)", DifferentialCase = "Ranges.SliceStringSpan")]
    public static object? StringAsSpanSlice(string? text, int start, int length)
    {
        CheckSlice(JsRuntime.IsNullish(text) ? 0 : JsRuntime.Length(text), start, length, "start");
        return MakeSpan(text ?? "", start, length, true);
    }

    [Jazor(Op.Import, "System.ReadOnlySpan<char> System.MemoryExtensions::AsSpan(string, System.Index)", DifferentialCase = WindowCase)]
    public static object? StringAsSpanIndex(string? text, object? start)
    {
        int length = JsRuntime.IsNullish(text) ? 0 : JsRuntime.Length(text);
        int offset = IndexModule.GetOffset(start, length);
        if (offset < 0 || offset > length || JsRuntime.IsNullish(text) && !IsStartIndex(start))
            throw new ArgumentOutOfRangeException("startIndex");
        return MakeSpan(text ?? "", offset, length - offset, true);
    }

    [Jazor(Op.Import, "System.ReadOnlySpan<char> System.MemoryExtensions::AsSpan(string, System.Range)", DifferentialCase = WindowCase)]
    public static object? StringAsSpanRange(string? text, object? range) => RangeModule.RangeWindow(text, range, true);

    // 对 null，只有默认 Index 和 Range 合法。^0 和 0 在空源上偏移相同，方向仍然可观察。
    internal static bool IsStartIndex(object? index) => IndexModule.Value(index) == 0 && !IndexModule.IsFromEnd(index);

    [Jazor(Op.Import, "instance string System.Span<char>::ToString()", DifferentialCase = "Ranges.CharWindow")]
    [Jazor(Op.Import, "instance string System.ReadOnlySpan<char>::ToString()", DifferentialCase = "Ranges.SliceStringSpan")]
    [Jazor(Op.Import, "instance void System.String::.ctor(System.ReadOnlySpan<char>)", DifferentialCase = "Ranges.SliceStringSpan1")]
    public static string SpanToString(object? span)
    {
        var s = RuntimeModule.Deref(span);
        var length = GetSpanLength(s);
        if (length == 0) return "";
        var start = JsRuntime.GetInt32(s, "$start");
        var source = JsRuntime.Get(s, "$arr");
        if (JsRuntime.GetBoolean(s, "$str")) return JsRuntime.SliceText(source, start, length);
        var result = "";
        for (var i = 0; i < length; i++)
        {
            var code = JsRuntime.ToInt32(JsRuntime.ToNumber(ArrayModule.ReadElement(source, start + i, false)));
            result = JsRuntime.Concat2(result, JsRuntime.FromCharCode(code));
        }
        return result;
    }
}
