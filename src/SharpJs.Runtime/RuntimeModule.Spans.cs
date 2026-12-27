using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.InlineArrayCreate)]
    public static object? CreateInlineArray(int length, object? defaultValue, bool cloneElements)
    {
        var array = JsRuntime.ArrayFilled(length, null);
        JsRuntime.SetBoolean(array, "$inlineArray", true);
        JsRuntime.SetBoolean(array, "$elemIsStruct", cloneElements);
        for (var i = 0; i < length; i++)
            JsRuntime.SetIndex(array, i, cloneElements ? Clone(defaultValue) : defaultValue);
        return array;
    }

    [RuntimeIntrinsic(RuntimeOp.InlineArrayElementRef)]
    [RuntimeIntrinsic(RuntimeOp.InlineArrayReadOnlyElementRef)]
    [Jazor(Op.Compile, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayElementRef(TBuffer&, int32)",
        nameof(RuntimeOp.InlineArrayElementRef), DifferentialCase = "Strings.Concat5")]
    [Jazor(Op.Compile, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayElementRefReadOnly(TBuffer&, int32)",
        nameof(RuntimeOp.InlineArrayReadOnlyElementRef), DifferentialCase = "Strings.Concat5")]
    public static object? GetInlineArrayElementReference(object? buffer, int index)
        => ElementRef(Deref(buffer), index, false, false);

    [RuntimeIntrinsic(RuntimeOp.InlineArrayFirstRef)]
    [RuntimeIntrinsic(RuntimeOp.InlineArrayReadOnlyFirstRef)]
    [Jazor(Op.Compile, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayFirstElementRef(TBuffer&)",
        nameof(RuntimeOp.InlineArrayFirstRef), DifferentialCase = "Strings.Concat5")]
    [Jazor(Op.Compile, "generic<2> TElement& <PrivateImplementationDetails>::InlineArrayFirstElementRefReadOnly(TBuffer&)",
        nameof(RuntimeOp.InlineArrayReadOnlyFirstRef), DifferentialCase = "Strings.Concat5")]
    public static object? GetInlineArrayFirstElementReference(object? buffer)
        => ElementRef(Deref(buffer), 0, false, false);

    [RuntimeIntrinsic(RuntimeOp.InlineArrayMutableSpan)]
    [Jazor(Op.Compile, "generic<2> System.Span<TElement> <PrivateImplementationDetails>::InlineArrayAsSpan(TBuffer&, int32)",
        nameof(RuntimeOp.InlineArrayMutableSpan), DifferentialCase = "Strings.Concat5")]
    public static object? InlineArrayAsSpan(object? buffer, int length)
        => SpanFromSlice(Deref(buffer), 0, length);

    [RuntimeIntrinsic(RuntimeOp.InlineArrayReadOnlySpan)]
    [Jazor(Op.Compile, "generic<2> System.ReadOnlySpan<TElement> <PrivateImplementationDetails>::InlineArrayAsReadOnlySpan(TBuffer&, int32)",
        nameof(RuntimeOp.InlineArrayReadOnlySpan), DifferentialCase = "Strings.Concat5")]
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

    [RuntimeIntrinsic(RuntimeOp.SpanEmpty)]
    [Jazor(Op.Compile, "System.Span`1", nameof(RuntimeOp.SpanEmpty), DefaultValueFor = "System.Span`1")]
    [Jazor(Op.Compile, "System.ReadOnlySpan`1", nameof(RuntimeOp.SpanEmpty), DefaultValueFor = "System.ReadOnlySpan`1")]
    public static object? CreateEmptySpan() => MakeSpan(JsRuntime.NewArray(), 0, 0, false);

    [RuntimeIntrinsic(RuntimeOp.SpanFromArray)]
    [Jazor(Op.Compile, "instance void System.Span<T>::.ctor(T[])",
        nameof(RuntimeOp.SpanFromArray), DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Compile, "instance void System.ReadOnlySpan<T>::.ctor(T[])",
        nameof(RuntimeOp.SpanFromArray), DifferentialCase = "Ranges.ReadOnlyWindow")]
    [Jazor(Op.Compile, "System.Span<T> System.Span<T>::op_Implicit(T[])",
        nameof(RuntimeOp.SpanFromArray), DifferentialCase = "Ranges.SharedView")]
    [Jazor(Op.Compile, "System.ReadOnlySpan<T> System.ReadOnlySpan<T>::op_Implicit(T[])",
        nameof(RuntimeOp.SpanFromArray), DifferentialCase = "Ranges.SpanRangeSum")]
    public static object? SpanFromArray(object? array)
        => JsRuntime.IsNullish(array) ? CreateEmptySpan() : MakeSpan(array, 0, JsRuntime.Length(array), false);

    [RuntimeIntrinsic(RuntimeOp.SpanFromSlice)]
    [Jazor(Op.Compile, "instance void System.Span<T>::.ctor(T[], int32, int32)",
        nameof(RuntimeOp.SpanFromSlice), DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Compile, "instance void System.ReadOnlySpan<T>::.ctor(T[], int32, int32)",
        nameof(RuntimeOp.SpanFromSlice), DifferentialCase = "SliceCases.ArrayWindow")]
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

    [RuntimeIntrinsic(RuntimeOp.SpanLength)]
    [Jazor(Op.Compile, "instance int32 System.Span<T>::get_Length()",
        nameof(RuntimeOp.SpanLength), DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Compile, "instance int32 System.ReadOnlySpan<T>::get_Length()",
        nameof(RuntimeOp.SpanLength), DifferentialCase = "SliceCases.ArrayWindow")]
    public static int GetSpanLength(object? span)
    {
        var s = Deref(span);
        return JsRuntime.IsNullish(s) ? 0 : JsRuntime.GetInt32(s, "$len");
    }

    [RuntimeIntrinsic(RuntimeOp.SpanIsEmpty)]
    [Jazor(Op.Compile, "instance bool System.Span<T>::get_IsEmpty()",
        nameof(RuntimeOp.SpanIsEmpty), DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Compile, "instance bool System.ReadOnlySpan<T>::get_IsEmpty()",
        nameof(RuntimeOp.SpanIsEmpty), DifferentialCase = "Ranges.CharSpanNullEmpty")]
    public static bool IsSpanEmpty(object? span) => GetSpanLength(span) == 0;

    [RuntimeIntrinsic(RuntimeOp.SpanSliceFrom)]
    [Jazor(Op.Compile, "instance System.Span<T> System.Span<T>::Slice(int32)",
        nameof(RuntimeOp.SpanSliceFrom), DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Compile, "instance System.ReadOnlySpan<T> System.ReadOnlySpan<T>::Slice(int32)",
        nameof(RuntimeOp.SpanSliceFrom), DifferentialCase = "Ranges.ReadOnlyWindow")]
    public static object? SliceSpanFrom(object? span, int start)
    {
        var s = Deref(span);
        var size = GetSpanLength(s);
        if (start < 0 || start > size) throw new ArgumentOutOfRangeException("start");
        return SliceSpan(s, start, size - start);
    }

    [RuntimeIntrinsic(RuntimeOp.SpanSlice)]
    [Jazor(Op.Compile, "instance System.Span<T> System.Span<T>::Slice(int32, int32)",
        nameof(RuntimeOp.SpanSlice), DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Compile, "instance System.ReadOnlySpan<T> System.ReadOnlySpan<T>::Slice(int32, int32)",
        nameof(RuntimeOp.SpanSlice), DifferentialCase = "Ranges.CharSpanSliceAndToArray")]
    public static object? SliceSpan(object? span, int start, int length)
    {
        var s = Deref(span);
        CheckSlice(GetSpanLength(s), start, length);
        if (JsRuntime.IsNullish(s)) return CreateEmptySpan();
        return MakeSpan(JsRuntime.Get(s, "$arr"), JsRuntime.GetInt32(s, "$start") + start, length,
            JsRuntime.GetBoolean(s, "$str"));
    }

    [RuntimeIntrinsic(RuntimeOp.SpanItemRef)]
    [Jazor(Op.Compile, "instance T& System.Span<T>::get_Item(int32)",
        nameof(RuntimeOp.SpanItemRef), DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Compile, "instance T& System.ReadOnlySpan<T>::get_Item(int32)",
        nameof(RuntimeOp.SpanItemRef), DifferentialCase = "Ranges.CharFromStringSpan")]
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
        }
        if (JsRuntime.GetBoolean(source, "$elemIsStruct"))
        {
            JsRuntime.SetBoolean(copy, "$elemIsStruct", true);
            for (var i = 0; i < end - start; i++)
                JsRuntime.SetIndex(copy, i, Clone(JsRuntime.GetIndex(copy, i)));
        }
        return copy;
    }

    [RuntimeIntrinsic(RuntimeOp.SpanToArray)]
    [Jazor(Op.Compile, "instance T[] System.Span<T>::ToArray()",
        nameof(RuntimeOp.SpanToArray), DifferentialCase = "Ranges.MutableWindow")]
    [Jazor(Op.Compile, "instance T[] System.ReadOnlySpan<T>::ToArray()",
        nameof(RuntimeOp.SpanToArray), DifferentialCase = "Ranges.CharSpanSliceAndToArray")]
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

    [RuntimeIntrinsic(RuntimeOp.StringAsSpan)]
    [Jazor(Op.Compile, "System.ReadOnlySpan<char> System.MemoryExtensions::AsSpan(string)",
        nameof(RuntimeOp.StringAsSpan), DifferentialCase = "Ranges.CharSpanNullEmpty")]
    public static object? StringAsSpan(string? text)
        => StringAsSpanFrom(text, 0);

    [RuntimeIntrinsic(RuntimeOp.StringAsSpanFrom)]
    [Jazor(Op.Compile, "System.ReadOnlySpan<char> System.MemoryExtensions::AsSpan(string, int32)",
        nameof(RuntimeOp.StringAsSpanFrom), DifferentialCase = "Ranges.SliceStringSpan1")]
    public static object? StringAsSpanFrom(string? text, int start)
    {
        var size = JsRuntime.IsNullish(text) ? 0 : JsRuntime.Length(text);
        if (start < 0 || start > size) throw new ArgumentOutOfRangeException("start");
        return MakeSpan(text ?? "", start, size - start, true);
    }

    [RuntimeIntrinsic(RuntimeOp.StringAsSpanSlice)]
    [Jazor(Op.Compile, "System.ReadOnlySpan<char> System.MemoryExtensions::AsSpan(string, int32, int32)",
        nameof(RuntimeOp.StringAsSpanSlice), DifferentialCase = "Ranges.SliceStringSpan")]
    public static object? StringAsSpanSlice(string? text, int start, int length)
    {
        CheckSlice(JsRuntime.IsNullish(text) ? 0 : JsRuntime.Length(text), start, length);
        return MakeSpan(text ?? "", start, length, true);
    }

    [RuntimeIntrinsic(RuntimeOp.SpanToString)]
    [Jazor(Op.Compile, "instance string System.Span<char>::ToString()",
        nameof(RuntimeOp.SpanToString), DifferentialCase = "Ranges.CharWindow")]
    [Jazor(Op.Compile, "instance string System.ReadOnlySpan<char>::ToString()",
        nameof(RuntimeOp.SpanToString), DifferentialCase = "Ranges.SliceStringSpan")]
    [Jazor(Op.Compile, "instance void System.String::.ctor(System.ReadOnlySpan<char>)",
        nameof(RuntimeOp.SpanToString), DifferentialCase = "Ranges.SliceStringSpan1")]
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
            result = SharpJs.Web.String.Concat2(result, JsRuntime.FromCharCode(code));
        }
        return result;
    }

    [RuntimeIntrinsic(RuntimeOp.IndexDefault)]
    [Jazor(Op.Compile, "System.Index System.Index::get_Start()",
        nameof(RuntimeOp.IndexDefault), DefaultValueFor = "System.Index",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? DefaultIndex() => CreateIndex(0, false);

    [RuntimeIntrinsic(RuntimeOp.IndexEnd)]
    [Jazor(Op.Compile, "System.Index System.Index::get_End()",
        nameof(RuntimeOp.IndexEnd), DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? EndIndex() => CreateIndex(0, true);

    [RuntimeIntrinsic(RuntimeOp.IndexFromStart)]
    [Jazor(Op.Compile, "System.Index System.Index::op_Implicit(int32)",
        nameof(RuntimeOp.IndexFromStart), DifferentialCase = "Ranges.RangeWithVars")]
    public static object? IndexFromStart(int value) => CreateIndex(value, false);

    [RuntimeIntrinsic(RuntimeOp.IndexCreate)]
    [Jazor(Op.Compile, "instance void System.Index::.ctor(int32, bool)",
        nameof(RuntimeOp.IndexCreate), DifferentialCase = "Ranges.IndexNegativeThrows")]
    public static object? CreateIndex(int value, bool fromEnd)
    {
        if (value < 0) throw new ArgumentOutOfRangeException("value");
        var index = JsRuntime.NewObject();
        JsRuntime.Set(index, "$type", "System.Index");
        JsRuntime.SetInt32(index, "$val", value);
        JsRuntime.SetBoolean(index, "$fromEnd", fromEnd);
        return index;
    }

    [RuntimeIntrinsic(RuntimeOp.IndexValue)]
    [Jazor(Op.Compile, "instance int32 System.Index::get_Value()",
        nameof(RuntimeOp.IndexValue), DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static int GetIndexValue(object? index)
    {
        var x = Deref(index);
        return JsRuntime.IsNullish(x) ? 0 : JsRuntime.GetInt32(x, "$val");
    }

    [RuntimeIntrinsic(RuntimeOp.IndexIsFromEnd)]
    [Jazor(Op.Compile, "instance bool System.Index::get_IsFromEnd()",
        nameof(RuntimeOp.IndexIsFromEnd), DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static bool IsIndexFromEnd(object? index)
    {
        var x = Deref(index);
        return JsRuntime.IsNotNullish(x) && JsRuntime.GetBoolean(x, "$fromEnd");
    }

    [RuntimeIntrinsic(RuntimeOp.IndexOffset)]
    [Jazor(Op.Compile, "instance int32 System.Index::GetOffset(int32)",
        nameof(RuntimeOp.IndexOffset), DifferentialCase = "Ranges.RangeWithVars")]
    public static int GetIndexOffset(object? index, int length)
    {
        var x = Deref(index);
        var value = GetIndexValue(x);
        return IsIndexFromEnd(x) ? length - value : value;
    }

    [RuntimeIntrinsic(RuntimeOp.RangeDefault)]
    [Jazor(Op.Compile, "System.Range", nameof(RuntimeOp.RangeDefault), DefaultValueFor = "System.Range")]
    public static object? DefaultRange() => CreateRange(DefaultIndex(), DefaultIndex());

    [RuntimeIntrinsic(RuntimeOp.RangeAll)]
    [Jazor(Op.Compile, "System.Range System.Range::get_All()",
        nameof(RuntimeOp.RangeAll), DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? FullRange() => CreateRange(DefaultIndex(), EndIndex());

    [RuntimeIntrinsic(RuntimeOp.RangeCreate)]
    [Jazor(Op.Compile, "instance void System.Range::.ctor(System.Index, System.Index)",
        nameof(RuntimeOp.RangeCreate), DifferentialCase = "Ranges.RangeWithVars")]
    public static object? CreateRange(object? start, object? end)
    {
        var range = JsRuntime.NewObject();
        JsRuntime.Set(range, "$type", "System.Range");
        JsRuntime.Set(range, "$start", start);
        JsRuntime.Set(range, "$end", end);
        return range;
    }

    [RuntimeIntrinsic(RuntimeOp.RangeStart)]
    [Jazor(Op.Compile, "instance System.Index System.Range::get_Start()",
        nameof(RuntimeOp.RangeStart), DifferentialCase = "Ranges.RangeWithVars")]
    public static object? GetRangeStart(object? range)
    {
        var r = Deref(range);
        return JsRuntime.IsNullish(r) ? DefaultIndex() : JsRuntime.Get(r, "$start");
    }

    [RuntimeIntrinsic(RuntimeOp.RangeEnd)]
    [Jazor(Op.Compile, "instance System.Index System.Range::get_End()",
        nameof(RuntimeOp.RangeEnd), DifferentialCase = "Ranges.RangeWithVars")]
    public static object? GetRangeEnd(object? range)
    {
        var r = Deref(range);
        return JsRuntime.IsNullish(r) ? DefaultIndex() : JsRuntime.Get(r, "$end");
    }

    [RuntimeIntrinsic(RuntimeOp.ArraySlice)]
    [Jazor(Op.Compile, "generic<1> T[] System.Runtime.CompilerServices.RuntimeHelpers::GetSubArray(T[], System.Range)",
        nameof(RuntimeOp.ArraySlice), DifferentialCase = "Ranges.ArrayRange")]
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
