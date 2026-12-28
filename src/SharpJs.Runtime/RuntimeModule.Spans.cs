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

    private static void CheckSlice(int size, int start, int length)
    {
        if (start < 0 || length < 0 || start > size - length)
            throw new ArgumentOutOfRangeException("length");
    }

    [Jazor(Op.Import, RuntimeOp.SpanEmpty, "System.Span`1", DefaultValueFor = "System.Span`1")]
    [Jazor(Op.Import, RuntimeOp.SpanEmpty, "System.ReadOnlySpan`1", DefaultValueFor = "System.ReadOnlySpan`1")]
    public static object? CreateEmptySpan() => MakeSpan(JsRuntime.NewArray(), 0, 0, false);

    [Jazor(Op.Import, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[])", DifferentialCase = "AsyncM12.WhenAllSpan")]
    [Jazor(Op.Import, "instance void System.Span<T>::.ctor(T[])", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, "instance void System.ReadOnlySpan<T>::.ctor(T[])", DifferentialCase = "Ranges.ReadOnlyWindow")]
    [Jazor(Op.Import, "System.Span<T> System.Span<T>::op_Implicit(T[])", DifferentialCase = "Ranges.SharedView")]
    [Jazor(Op.Import, "System.ReadOnlySpan<T> System.ReadOnlySpan<T>::op_Implicit(T[])", DifferentialCase = "Ranges.SpanRangeSum")]
    public static object? SpanFromArray(object? array)
        => JsRuntime.IsNullish(array) ? CreateEmptySpan() : MakeSpan(array, 0, JsRuntime.Length(array), false);

    [Jazor(Op.Import, "generic<1> System.Span<T> System.MemoryExtensions::AsSpan(T[], int32, int32)", DifferentialCase = "SliceCases.SharedSlice")]
    [Jazor(Op.Import, "instance void System.Span<T>::.ctor(T[], int32, int32)", DifferentialCase = "Ranges.MutableWindow")]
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
        if (start < 0 || start > size) throw new ArgumentOutOfRangeException("start");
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

    [Jazor(Op.Import, RuntimeOp.SpanToArray, "instance T[] System.Span<T>::ToArray()", DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Import, RuntimeOp.SpanToArray, "instance T[] System.ReadOnlySpan<T>::ToArray()", DifferentialCase = "Ranges.CharSpanSliceAndToArray")]
    public static object? SpanToArray(object? span)
    {
        var s = Deref(span);
        if (JsRuntime.IsNullish(s)) return JsRuntime.NewArray();
        var source = JsRuntime.Get(s, "$arr");
        var start = JsRuntime.GetInt32(s, "$start");
        var length = JsRuntime.GetInt32(s, "$len");
        if (!JsRuntime.GetBoolean(s, "$str")) return CopyArraySlice(source, start, start + length);
        var chars = JsRuntime.NewUint16Array(length);
        JsRuntime.Set(chars, "$type", "System.Char[]");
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
        CheckSlice(JsRuntime.IsNullish(text) ? 0 : JsRuntime.Length(text), start, length);
        return MakeSpan(text ?? "", start, length, true);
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

    [Jazor(Op.Import, RuntimeOp.ArraySlice, "generic<1> T[] System.Runtime.CompilerServices.RuntimeHelpers::GetSubArray(T[], System.Range)", DifferentialCase = "Ranges.ArrayRange")]
    public static object? GetSubArray(object? array, object? range)
    {
        if (JsRuntime.IsNullish(array)) throw new ArgumentNullException("array");
        var length = JsRuntime.Length(array);
        var r = Deref(range);
        var start = GetIndexOffset(GetRangeStart(r), length);
        var end = GetIndexOffset(GetRangeEnd(r), length);
        if (start < 0 || end < start || end > length)
            throw new ArgumentOutOfRangeException("length");
        return CopyArraySlice(array, start, end);
    }
}
