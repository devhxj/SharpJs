using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [ESName("__sjs_inlineArrNew")]
    public static object? CreateInlineArray() => JsRuntime.NewArray();

    [ESName("__sjs_inlineArrElemRef")]
    public static object? GetInlineArrayElementReference(object? buffer, int index)
        => ElementRef(Deref(buffer), index, false, false);

    [ESName("__sjs_inlineArrAsReadOnlySpan")]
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
            ThrowException("System.ArgumentOutOfRangeException", "length");
    }

    [ESName("__sjs_spanEmpty")]
    public static object? CreateEmptySpan() => MakeSpan(JsRuntime.NewArray(), 0, 0, false);

    [ESName("__sjs_spanFromArray")]
    public static object? SpanFromArray(object? array)
        => JsRuntime.IsNullish(array) ? CreateEmptySpan() : MakeSpan(array, 0, JsRuntime.Length(array), false);

    [ESName("__sjs_spanFromSlice")]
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

    [ESName("__sjs_spanLen")]
    public static int GetSpanLength(object? span)
    {
        var s = Deref(span);
        return JsRuntime.IsNullish(s) ? 0 : JsRuntime.GetInt32(s, "$len");
    }

    [ESName("__sjs_spanIsEmpty")]
    public static bool IsSpanEmpty(object? span) => GetSpanLength(span) == 0;

    [ESName("__sjs_spanSlice1")]
    public static object? SliceSpanFrom(object? span, int start)
    {
        var s = Deref(span);
        var size = GetSpanLength(s);
        if (start < 0 || start > size) ThrowException("System.ArgumentOutOfRangeException", "start");
        return SliceSpan(s, start, size - start);
    }

    [ESName("__sjs_spanSlice2")]
    public static object? SliceSpan(object? span, int start, int length)
    {
        var s = Deref(span);
        CheckSlice(GetSpanLength(s), start, length);
        if (JsRuntime.IsNullish(s)) return CreateEmptySpan();
        return MakeSpan(JsRuntime.Get(s, "$arr"), JsRuntime.GetInt32(s, "$start") + start, length,
            JsRuntime.GetBoolean(s, "$str"));
    }

    [ESName("__sjs_spanItemRef")]
    public static object? GetSpanItemReference(object? span, int index)
    {
        var s = Deref(span);
        if (index < 0 || index >= GetSpanLength(s))
            ThrowException("System.IndexOutOfRangeException", "Index was outside the bounds of the array.");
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

    [ESName("__sjs_spanToArray")]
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

    [ESName("__sjs_strAsSpan")]
    public static object? StringAsSpan(string? text)
        => StringAsSpanFrom(text, 0);

    [ESName("__sjs_strAsSpan1")]
    public static object? StringAsSpanFrom(string? text, int start)
    {
        var size = JsRuntime.IsNullish(text) ? 0 : JsRuntime.Length(text);
        if (start < 0 || start > size) ThrowException("System.ArgumentOutOfRangeException", "start");
        return MakeSpan(text ?? "", start, size - start, true);
    }

    [ESName("__sjs_strAsSpan2")]
    public static object? StringAsSpanSlice(string? text, int start, int length)
    {
        CheckSlice(JsRuntime.IsNullish(text) ? 0 : JsRuntime.Length(text), start, length);
        return MakeSpan(text ?? "", start, length, true);
    }

    [ESName("__sjs_spanToString")]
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

    [ESName("__sjs_indexDefault")]
    public static object? DefaultIndex() => CreateIndex(0, false);
    [ESName("__sjs_indexEnd")]
    public static object? EndIndex() => CreateIndex(0, true);
    [ESName("__sjs_indexFromStart")]
    public static object? IndexFromStart(int value) => CreateIndex(value, false);

    [ESName("__sjs_indexNew")]
    public static object? CreateIndex(int value, bool fromEnd)
    {
        if (value < 0) ThrowException("System.ArgumentOutOfRangeException", "value");
        var index = JsRuntime.NewObject();
        JsRuntime.Set(index, "$type", "System.Index");
        JsRuntime.SetInt32(index, "$val", value);
        JsRuntime.SetBoolean(index, "$fromEnd", fromEnd);
        return index;
    }

    [ESName("__sjs_indexValue")]
    public static int GetIndexValue(object? index)
    {
        var x = Deref(index);
        return JsRuntime.IsNullish(x) ? 0 : JsRuntime.GetInt32(x, "$val");
    }

    [ESName("__sjs_indexIsFromEnd")]
    public static bool IsIndexFromEnd(object? index)
    {
        var x = Deref(index);
        return JsRuntime.IsNotNullish(x) && JsRuntime.GetBoolean(x, "$fromEnd");
    }

    [ESName("__sjs_indexGetOffset")]
    public static int GetIndexOffset(object? index, int length)
    {
        var x = Deref(index);
        var value = GetIndexValue(x);
        return IsIndexFromEnd(x) ? length - value : value;
    }

    [ESName("__sjs_rangeDefault")]
    public static object? DefaultRange() => CreateRange(DefaultIndex(), DefaultIndex());
    [ESName("__sjs_rangeAll")]
    public static object? FullRange() => CreateRange(DefaultIndex(), EndIndex());

    [ESName("__sjs_rangeNew")]
    public static object? CreateRange(object? start, object? end)
    {
        var range = JsRuntime.NewObject();
        JsRuntime.Set(range, "$type", "System.Range");
        JsRuntime.Set(range, "$start", start);
        JsRuntime.Set(range, "$end", end);
        return range;
    }

    [ESName("__sjs_rangeStart")]
    public static object? GetRangeStart(object? range)
    {
        var r = Deref(range);
        return JsRuntime.IsNullish(r) ? DefaultIndex() : JsRuntime.Get(r, "$start");
    }

    [ESName("__sjs_rangeEnd")]
    public static object? GetRangeEnd(object? range)
    {
        var r = Deref(range);
        return JsRuntime.IsNullish(r) ? DefaultIndex() : JsRuntime.Get(r, "$end");
    }

    [ESName("__sjs_getSubArray")]
    public static object? GetSubArray(object? array, object? range)
    {
        if (JsRuntime.IsNullish(array)) ThrowException("System.ArgumentNullException", "array");
        var length = JsRuntime.Length(array);
        var r = Deref(range);
        var start = GetIndexOffset(GetRangeStart(r), length);
        var end = GetIndexOffset(GetRangeEnd(r), length);
        if (start < 0 || end < start || end > length)
            ThrowException("System.ArgumentOutOfRangeException", "length");
        return CopyArraySlice(array, start, end);
    }
}
