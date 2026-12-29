using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [Jazor(Op.Import, RuntimeOp.InlineArrayCreate)]
    public static object? CreateInlineArray(int length, object? defaultValue, bool cloneElements)
    {
        var array = JsRuntime.ArrayFilled(length, null);
        JsRuntime.SetBoolean(array, "$inlineArray", true);
        JsRuntime.SetBoolean(array, "$elemIsStruct", cloneElements);
        for (var i = 0; i < length; i++)
            JsRuntime.SetIndex(array, i, cloneElements ? Clone(defaultValue) : defaultValue);
        return array;
    }

    [Jazor(Op.Import, RuntimeOp.InlineArrayElementRef, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayElementRef(TBuffer&, int32)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    [Jazor(Op.Import, RuntimeOp.InlineArrayReadOnlyElementRef, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayElementRefReadOnly(TBuffer&, int32)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    public static object? GetInlineArrayElementReference(object? buffer, int index)
        => ElementRef(Deref(buffer), index, false, false);

    [Jazor(Op.Import, RuntimeOp.InlineArrayFirstRef, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayFirstElementRef(TBuffer&)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    [Jazor(Op.Import, RuntimeOp.InlineArrayReadOnlyFirstRef, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayFirstElementRefReadOnly(TBuffer&)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    public static object? GetInlineArrayFirstElementReference(object? buffer)
        => ElementRef(Deref(buffer), 0, false, false);

    [Jazor(Op.Import, RuntimeOp.InlineArrayMutableSpan, "generic<2> System.Span<TElement> <PrivateImplementationDetails>::InlineArrayAsSpan(TBuffer&, int32)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    public static object? InlineArrayAsSpan(object? buffer, int length)
        => SpanFromSlice(Deref(buffer), 0, length);

    [Jazor(Op.Import, RuntimeOp.InlineArrayReadOnlySpan, "generic<2> System.ReadOnlySpan<TElement> <PrivateImplementationDetails>::InlineArrayAsReadOnlySpan(TBuffer&, int32)", CompilerGenerated = true, DifferentialCase = "Strings.Concat5")]
    public static object? InlineArrayAsReadOnlySpan(object? buffer, int length)
        => SpanFromSlice(Deref(buffer), 0, length);

    private static object? MakeSpan(object? array, int start, int length, bool text)
    {
        var span = JsRuntime.NewObject();
        JsRuntime.Set(span, "$type", "System.ReadOnlySpan");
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
    public static object? CreateEmptySpan() => MakeSpan(JsRuntime.NewArray(), 0, 0, false);

    private const string WindowCase = "language:arrays/ArrayWindows.cs";

    // 可写窗口在范围校验之前拒绝引用数组协变。ReadOnlySpan<T> 可以安全读取同一数组。
    [Jazor(Op.Import, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[])", PassArrayElementType = true, DifferentialCase = WindowCase)]
    [Jazor(Op.Import, "instance void System.Span<T>::.ctor(T[])", PassArrayElementType = true, DifferentialCase = WindowCase)]
    [Jazor(Op.Import, "System.Span<T> System.Span<T>::op_Implicit(T[])", PassArrayElementType = true, DifferentialCase = WindowCase)]
    public static object? WritableSpan(object? array, string? element)
    {
        if (JsRuntime.IsNotNullish(array)) CheckWritableElement(array, element);
        return SpanFromArray(array);
    }

    [Jazor(Op.Import, "instance void System.ReadOnlySpan<T>::.ctor(T[])", DifferentialCase = "Ranges.ReadOnlyWindow")]
    [Jazor(Op.Import, "System.ReadOnlySpan<T> System.ReadOnlySpan<T>::op_Implicit(T[])", DifferentialCase = "Ranges.SpanRangeSum")]
    public static object? SpanFromArray(object? array)
        => JsRuntime.IsNullish(array) ? CreateEmptySpan() : MakeSpan(array, 0, JsRuntime.Length(array), false);

    [Jazor(Op.Import, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[], int32, int32)", PassArrayElementType = true, DifferentialCase = WindowCase)]
    [Jazor(Op.Import, "instance void System.Span<T>::.ctor(T[], int32, int32)", PassArrayElementType = true, DifferentialCase = WindowCase)]
    public static object? WritableSlice(object? array, int start, int length, string? element)
    {
        if (JsRuntime.IsNotNullish(array)) CheckWritableElement(array, element);
        return SpanFromSlice(array, start, length);
    }

    [Jazor(Op.Import, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[], int32)", PassArrayElementType = true, DifferentialCase = WindowCase)]
    public static object? WritableFrom(object? array, int start, string? element)
    {
        int length = JsRuntime.IsNullish(array) ? 0 : JsRuntime.Length(array);
        return WritableSlice(array, start, length - start, element);
    }

    [Jazor(Op.Import, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[], System.Index)", PassArrayElementType = true, DifferentialCase = WindowCase)]
    public static object? WritableFromIndex(object? array, object? start, string? element)
    {
        if (JsRuntime.IsNullish(array))
        {
            if (!IsStartIndex(start)) throw new ArgumentNullException("array");
            return CreateEmptySpan();
        }
        return WritableFrom(array, GetIndexOffset(start, JsRuntime.Length(array)), element);
    }

    [Jazor(Op.Import, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[], System.Range)", PassArrayElementType = true, DifferentialCase = WindowCase)]
    public static object? WritableRange(object? array, object? range, string? element)
    {
        if (JsRuntime.IsNotNullish(array)) CheckWritableElement(array, element);
        return RangeWindow(array, range, false);
    }

    [Jazor(Op.Import, "instance void System.ReadOnlySpan<T>::.ctor(T[], int32, int32)", DifferentialCase = "SliceCases.ArrayWindow")]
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

    [Jazor(Op.Import, "instance int32 System.Span<T>::get_Length()", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, "instance int32 System.ReadOnlySpan<T>::get_Length()", DifferentialCase = "SliceCases.ArrayWindow")]
    public static int GetSpanLength(object? span)
    {
        var s = Deref(span);
        return JsRuntime.IsNullish(s) ? 0 : JsRuntime.GetInt32(s, "$len");
    }

    [Jazor(Op.Import, "instance bool System.Span<T>::get_IsEmpty()", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, "instance bool System.ReadOnlySpan<T>::get_IsEmpty()", DifferentialCase = "Ranges.CharSpanNullEmpty")]
    public static bool IsSpanEmpty(object? span) => GetSpanLength(span) == 0;

    [Jazor(Op.Import, RuntimeOp.SpanSliceFrom, "instance System.Span<T> System.Span<T>::Slice(int32)", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanSliceFrom, "instance System.ReadOnlySpan<T> System.ReadOnlySpan<T>::Slice(int32)", DifferentialCase = "Ranges.ReadOnlyWindow")]
    public static object? SliceSpanFrom(object? span, int start)
    {
        var s = Deref(span);
        var size = GetSpanLength(s);
        if (start < 0 || start > size) throw new ArgumentOutOfRangeException();
        return SliceSpan(s, start, size - start);
    }

    [Jazor(Op.Import, RuntimeOp.SpanSlice, "instance System.Span<T> System.Span<T>::Slice(int32, int32)", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanSlice, "instance System.ReadOnlySpan<T> System.ReadOnlySpan<T>::Slice(int32, int32)", DifferentialCase = "Ranges.CharSpanSliceAndToArray")]
    public static object? SliceSpan(object? span, int start, int length)
    {
        var s = Deref(span);
        CheckSlice(GetSpanLength(s), start, length);
        if (JsRuntime.IsNullish(s)) return CreateEmptySpan();
        return MakeSpan(JsRuntime.Get(s, "$arr"), JsRuntime.GetInt32(s, "$start") + start, length,
            JsRuntime.GetBoolean(s, "$str"));
    }

    [Jazor(Op.Import, RuntimeOp.SpanItemRef, "instance T& System.Span<T>::get_Item(int32)", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanItemRef, "instance T& System.ReadOnlySpan<T>::get_Item(int32)", DifferentialCase = "Ranges.CharFromStringSpan")]
    public static object? GetSpanItemReference(object? span, int index)
    {
        var s = Deref(span);
        if (index < 0 || index >= GetSpanLength(s))
            throw new IndexOutOfRangeException();
        return ElementRef(JsRuntime.Get(s, "$arr"), JsRuntime.GetInt32(s, "$start") + index,
            false, JsRuntime.GetBoolean(s, "$str"));
    }

    private static object? CopyArraySlice(object? source, int start, int end)
    {
        var copy = JsRuntime.ArraySlice(source, start, end);
        if (JsRuntime.IsNotNullish(JsRuntime.Get(source, "$type")))
            JsRuntime.Set(copy, "$type", JsRuntime.Get(source, "$type"));
        // 范围切片保留源的实际元素类型。协变别名、枚举描述与可空装箱约定都是不可变的声明信息。
        var tags = JsRuntime.Get(source, "$types");
        if (JsRuntime.IsNotNullish(tags)) JsRuntime.Set(copy, "$types", tags);
        var box = JsRuntime.Get(source, "$elementBox");
        if (JsRuntime.IsNotNullish(box)) JsRuntime.Set(copy, "$elementBox", box);
        if (JsRuntime.GetBoolean(source, "$nullableElement")) JsRuntime.SetBoolean(copy, "$nullableElement", true);
        if (JsRuntime.GetBoolean(source, "$isRefArray"))
        {
            JsRuntime.SetBoolean(copy, "$isRefArray", true);
            JsRuntime.Set(copy, "$elemType", JsRuntime.Get(source, "$elemType"));
            var host = JsRuntime.Get(source, "$elemHost");
            if (JsRuntime.IsNotNullish(host)) JsRuntime.Set(copy, "$elemHost", host);
        }
        if (JsRuntime.GetBoolean(source, "$elemIsStruct"))
        {
            JsRuntime.SetBoolean(copy, "$elemIsStruct", true);
            for (var i = 0; i < end - start; i++)
                JsRuntime.SetIndex(copy, i, Clone(JsRuntime.GetIndex(copy, i)));
        }
        return copy;
    }

    [Jazor(Op.Import, RuntimeOp.SpanToArray, "instance T[] System.Span<T>::ToArray()", PassSequenceType = true, DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanToArray, "instance T[] System.ReadOnlySpan<T>::ToArray()", PassSequenceType = true, DifferentialCase = "Ranges.CharSpanSliceAndToArray")]
    public static object SpanToArray(object? span, string type, object factory)
    {
        var s = Deref(span);
        if (JsRuntime.IsNullish(s)) return EmptyVector(type, factory);
        var source = JsRuntime.Get(s, "$arr");
        var start = JsRuntime.GetInt32(s, "$start");
        var length = JsRuntime.GetInt32(s, "$len");
        // ReadOnlySpan<Base> 可以来自 Derived[]，返回的 Base[] 必须允许存入其他子类。
        if (length == 0) return EmptyVector(type, factory);
        if (!JsRuntime.GetBoolean(s, "$str")) return CopyVector(source, start, length, type, factory);
        var chars = JsRuntime.AllocateVector(factory, length);
        for (var i = 0; i < length; i++)
            JsRuntime.SetIndexInt32(chars, i, JsRuntime.CharCodeAt(source, start + i));
        return chars;
    }

    [Jazor(Op.Import, "System.ReadOnlySpan<char> System.MemoryExtensions::AsSpan(string)", DifferentialCase = "Ranges.CharSpanNullEmpty")]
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
        int offset = GetIndexOffset(start, length);
        if (offset < 0 || offset > length || JsRuntime.IsNullish(text) && !IsStartIndex(start))
            throw new ArgumentOutOfRangeException("startIndex");
        return MakeSpan(text ?? "", offset, length - offset, true);
    }

    [Jazor(Op.Import, "System.ReadOnlySpan<char> System.MemoryExtensions::AsSpan(string, System.Range)", DifferentialCase = WindowCase)]
    public static object? StringAsSpanRange(string? text, object? range) => RangeWindow(text, range, true);

    // 对 null，只有默认 Index 和 Range 合法。^0 和 0 在空源上偏移相同，方向仍然可观察。
    private static bool IsStartIndex(object? index) => GetIndexValue(index) == 0 && !IsIndexFromEnd(index);

    private static object? RangeWindow(object? source, object? range, bool text)
    {
        var first = GetRangeStart(range);
        var last = GetRangeEnd(range);
        if (JsRuntime.IsNullish(source))
        {
            if (!IsStartIndex(first) || !IsStartIndex(last)) throw new ArgumentNullException(text ? "text" : "array");
            return CreateEmptySpan();
        }
        int size = JsRuntime.Length(source);
        int start = GetIndexOffset(first, size);
        int end = GetIndexOffset(last, size);
        if (start < 0 || end < start || end > size) throw new ArgumentOutOfRangeException("length");
        return MakeSpan(source, start, end - start, text);
    }

    [Jazor(Op.Import, "instance string System.Span<char>::ToString()", DifferentialCase = "Ranges.CharWindow")]
    [Jazor(Op.Import, "instance string System.ReadOnlySpan<char>::ToString()", DifferentialCase = "Ranges.SliceStringSpan")]
    [Jazor(Op.Import, "instance void System.String::.ctor(System.ReadOnlySpan<char>)", DifferentialCase = "Ranges.SliceStringSpan1")]
    public static string SpanToString(object? span)
    {
        var s = Deref(span);
        var length = GetSpanLength(s);
        if (length == 0) return "";
        var start = JsRuntime.GetInt32(s, "$start");
        var source = JsRuntime.Get(s, "$arr");
        if (JsRuntime.GetBoolean(s, "$str")) return JsRuntime.SliceText(source, start, length);
        var result = "";
        for (var i = 0; i < length; i++)
        {
            var code = JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.GetIndex(source, start + i)));
            result = JsRuntime.Concat2(result, JsRuntime.FromCharCode(code));
        }
        return result;
    }

    // System.Index 与 System.Range 是普通 BCL：成员映射由 SharpJs.Bindings.Core 的 IndexModule / RangeModule 声明。
    // 下列方法只是共享的载体实现，供绑定模块与运行时内部的区间切片调用，不再导出为运行时操作。
    public static object? DefaultIndex() => CreateIndex(0, false);

    public static object? EndIndex() => CreateIndex(0, true);

    public static object? IndexFromStart(int value) => CreateIndex(value, false);

    public static object? CreateIndex(int value, bool fromEnd)
    {
        if (value < 0) throw new ArgumentOutOfRangeException("value");
        var index = JsRuntime.NewObject();
        JsRuntime.Set(index, "$type", "System.Index");
        JsRuntime.SetInt32(index, "$val", value);
        JsRuntime.SetBoolean(index, "$fromEnd", fromEnd);
        return index;
    }

    public static int GetIndexValue(object? index)
    {
        var x = Deref(index);
        return JsRuntime.IsNullish(x) ? 0 : JsRuntime.GetInt32(x, "$val");
    }

    public static bool IsIndexFromEnd(object? index)
    {
        var x = Deref(index);
        return JsRuntime.IsNotNullish(x) && JsRuntime.GetBoolean(x, "$fromEnd");
    }

    public static int GetIndexOffset(object? index, int length)
    {
        var x = Deref(index);
        var value = GetIndexValue(x);
        return IsIndexFromEnd(x) ? length - value : value;
    }

    public static object? DefaultRange() => CreateRange(DefaultIndex(), DefaultIndex());

    public static object? FullRange() => CreateRange(DefaultIndex(), EndIndex());

    public static object? CreateRange(object? start, object? end)
    {
        var range = JsRuntime.NewObject();
        JsRuntime.Set(range, "$type", "System.Range");
        JsRuntime.Set(range, "$start", start);
        JsRuntime.Set(range, "$end", end);
        return range;
    }

    public static object? GetRangeStart(object? range)
    {
        var r = Deref(range);
        return JsRuntime.IsNullish(r) ? DefaultIndex() : JsRuntime.Get(r, "$start");
    }

    public static object? GetRangeEnd(object? range)
    {
        var r = Deref(range);
        return JsRuntime.IsNullish(r) ? DefaultIndex() : JsRuntime.Get(r, "$end");
    }

    [Jazor(Op.Import, RuntimeOp.ArraySlice, "generic<1> T[] System.Runtime.CompilerServices.RuntimeHelpers::GetSubArray(T[], System.Range)",
        PassSequenceType = true, DifferentialCase = "Ranges.ArrayRange")]
    public static object? GetSubArray(object? array, object? range, string type, object factory)
    {
        if (JsRuntime.IsNullish(array)) throw new ArgumentNullException("array");
        var length = JsRuntime.Length(array);
        var r = Deref(range);
        var start = GetIndexOffset(GetRangeStart(r), length);
        var end = GetIndexOffset(GetRangeEnd(r), length);
        if (start < 0 || end < start || end > length)
            throw new ArgumentOutOfRangeException("length");
        if (start == end && JsRuntime.Equal(JsRuntime.GetText(array, "$type"), type))
            return EmptyVector(type, factory);
        return CopyArraySlice(array, start, end);
    }
}
