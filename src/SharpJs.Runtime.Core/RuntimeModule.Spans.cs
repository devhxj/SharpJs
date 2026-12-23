using SharpJs.Web;

namespace SharpJs.Runtime.Core;

public static partial class RuntimeModule
{
    public static object? __sjs_inlineArrNew() => JsRuntime.NewArray();

    public static object? __sjs_inlineArrElemRef(object? buffer, int index)
        => ElementRef(Deref(buffer), index, false, false);

    public static object? __sjs_inlineArrAsReadOnlySpan(object? buffer, int length)
        => __sjs_spanFromSlice(Deref(buffer), 0, length);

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
            __sjs_throw("System.ArgumentOutOfRangeException", "length");
    }

    public static object? __sjs_spanEmpty() => MakeSpan(JsRuntime.NewArray(), 0, 0, false);

    public static object? __sjs_spanFromArray(object? array)
        => JsRuntime.IsNullish(array) ? __sjs_spanEmpty() : MakeSpan(array, 0, JsRuntime.Length(array), false);

    public static object? __sjs_spanFromSlice(object? array, int start, int length)
    {
        if (JsRuntime.IsNullish(array))
        {
            CheckSlice(0, start, length);
            return __sjs_spanEmpty();
        }
        CheckSlice(JsRuntime.Length(array), start, length);
        return MakeSpan(array, start, length, false);
    }

    public static int __sjs_spanLen(object? span)
    {
        var s = Deref(span);
        return JsRuntime.IsNullish(s) ? 0 : JsRuntime.GetInt32(s, "$len");
    }

    public static bool __sjs_spanIsEmpty(object? span) => __sjs_spanLen(span) == 0;

    public static object? __sjs_spanSlice1(object? span, int start)
    {
        var s = Deref(span);
        var size = __sjs_spanLen(s);
        if (start < 0 || start > size) __sjs_throw("System.ArgumentOutOfRangeException", "start");
        return __sjs_spanSlice2(s, start, size - start);
    }

    public static object? __sjs_spanSlice2(object? span, int start, int length)
    {
        var s = Deref(span);
        CheckSlice(__sjs_spanLen(s), start, length);
        if (JsRuntime.IsNullish(s)) return __sjs_spanEmpty();
        return MakeSpan(JsRuntime.Get(s, "$arr"), JsRuntime.GetInt32(s, "$start") + start, length,
            JsRuntime.GetBoolean(s, "$str"));
    }

    public static object? __sjs_spanItemRef(object? span, int index)
    {
        var s = Deref(span);
        if (index < 0 || index >= __sjs_spanLen(s))
            __sjs_throw("System.IndexOutOfRangeException", "Index was outside the bounds of the array.");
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
                JsRuntime.SetIndex(copy, i, __sjs_clone(JsRuntime.GetIndex(copy, i)));
        }
        return copy;
    }

    public static object? __sjs_spanToArray(object? span)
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

    public static object? __sjs_strAsSpan(string? text)
        => __sjs_strAsSpan1(text, 0);

    public static object? __sjs_strAsSpan1(string? text, int start)
    {
        var size = JsRuntime.IsNullish(text) ? 0 : JsRuntime.Length(text);
        if (start < 0 || start > size) __sjs_throw("System.ArgumentOutOfRangeException", "start");
        return MakeSpan(text ?? "", start, size - start, true);
    }

    public static object? __sjs_strAsSpan2(string? text, int start, int length)
    {
        CheckSlice(JsRuntime.IsNullish(text) ? 0 : JsRuntime.Length(text), start, length);
        return MakeSpan(text ?? "", start, length, true);
    }

    public static string __sjs_spanToString(object? span)
    {
        var s = Deref(span);
        var length = __sjs_spanLen(s);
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

    public static object? __sjs_indexDefault() => __sjs_indexNew(0, false);
    public static object? __sjs_indexEnd() => __sjs_indexNew(0, true);
    public static object? __sjs_indexFromStart(int value) => __sjs_indexNew(value, false);

    public static object? __sjs_indexNew(int value, bool fromEnd)
    {
        if (value < 0) __sjs_throw("System.ArgumentOutOfRangeException", "value");
        var index = JsRuntime.NewObject();
        JsRuntime.Set(index, "$type", "System.Index");
        JsRuntime.SetInt32(index, "$val", value);
        JsRuntime.SetBoolean(index, "$fromEnd", fromEnd);
        return index;
    }

    public static int __sjs_indexValue(object? index)
    {
        var x = Deref(index);
        return JsRuntime.IsNullish(x) ? 0 : JsRuntime.GetInt32(x, "$val");
    }

    public static bool __sjs_indexIsFromEnd(object? index)
    {
        var x = Deref(index);
        return JsRuntime.IsNotNullish(x) && JsRuntime.GetBoolean(x, "$fromEnd");
    }

    public static int __sjs_indexGetOffset(object? index, int length)
    {
        var x = Deref(index);
        var value = __sjs_indexValue(x);
        return __sjs_indexIsFromEnd(x) ? length - value : value;
    }

    public static object? __sjs_rangeDefault() => __sjs_rangeNew(__sjs_indexDefault(), __sjs_indexDefault());
    public static object? __sjs_rangeAll() => __sjs_rangeNew(__sjs_indexDefault(), __sjs_indexEnd());

    public static object? __sjs_rangeNew(object? start, object? end)
    {
        var range = JsRuntime.NewObject();
        JsRuntime.Set(range, "$type", "System.Range");
        JsRuntime.Set(range, "$start", start);
        JsRuntime.Set(range, "$end", end);
        return range;
    }

    public static object? __sjs_rangeStart(object? range)
    {
        var r = Deref(range);
        return JsRuntime.IsNullish(r) ? __sjs_indexDefault() : JsRuntime.Get(r, "$start");
    }

    public static object? __sjs_rangeEnd(object? range)
    {
        var r = Deref(range);
        return JsRuntime.IsNullish(r) ? __sjs_indexDefault() : JsRuntime.Get(r, "$end");
    }

    public static object? __sjs_getSubArray(object? array, object? range)
    {
        if (JsRuntime.IsNullish(array)) __sjs_throw("System.ArgumentNullException", "array");
        var length = JsRuntime.Length(array);
        var r = Deref(range);
        var start = __sjs_indexGetOffset(__sjs_rangeStart(r), length);
        var end = __sjs_indexGetOffset(__sjs_rangeEnd(r), length);
        if (start < 0 || end < start || end > length)
            __sjs_throw("System.ArgumentOutOfRangeException", "length");
        return CopyArraySlice(array, start, end);
    }
}
