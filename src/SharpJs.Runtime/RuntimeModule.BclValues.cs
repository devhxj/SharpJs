using SharpJs.Web;
using Text = SharpJs.Web.String;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.BclIntTryParse)]
    public static bool TryParseInt32(string? input, object? destination)
    {
        var text = input == null ? "" : BclTrim(input);
        var length = Text.Length(text);
        var sign = length == 0 ? 0 : JsRuntime.CharCodeAt(text, 0);
        int i = sign == 45 || sign == 43 ? 1 : 0;
        var limit = sign == 45 ? 2147483648d : 2147483647d;
        double n = 0;
        bool valid = i < length;
        for (; i < length; i++)
        {
            int c = JsRuntime.CharCodeAt(text, i);
            n = n * 10 + c - 48;
            if (!BclIsDigit(c) || n > limit)
            {
                valid = false;
                break;
            }
        }
        JsRuntime.SetRef(destination, JsRuntime.ToI32Object(!valid ? 0 : sign == 45 ? -n : n));
        return valid;
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterlockedCompareExchange)]
    public static object? CompareExchange(object? cell, object? value, object? comparand)
    {
        var previous = JsRuntime.GetRef(cell);
        if (JsRuntime.SameValue(previous, comparand)) JsRuntime.SetRef(cell, value);
        return previous;
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterlockedExchange)]
    public static object? Exchange(object? cell, object? value)
    {
        var previous = JsRuntime.GetRef(cell);
        JsRuntime.SetRef(cell, value);
        return previous;
    }

    private static int AdjustInt32(object? cell, int difference)
    {
        int result = JsRuntime.IntegerValue(JsRuntime.GetRef(cell)) + difference;
        JsRuntime.SetRef(cell, JsRuntime.ToI32Object(result));
        return result;
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterlockedIncrement)]
    public static int Increment(object? cell) => AdjustInt32(cell, 1);

    [RuntimeIntrinsic(RuntimeOp.BclInterlockedDecrement)]
    public static int Decrement(object? cell) => AdjustInt32(cell, -1);

    [RuntimeIntrinsic(RuntimeOp.BclJsonSerialize)]
    public static string SerializeJson(object? value, object? options)
    {
        if (JsRuntime.IsNotNullish(options)) throw new NotSupportedException("Custom JSON options.");
        return JsRuntime.JsonStringify(JsRuntime.Payload(value)) ?? "null";
    }

    [RuntimeIntrinsic(RuntimeOp.BclGuidEmpty)]
    public static string EmptyGuid() => "00000000-0000-0000-0000-000000000000";

    [RuntimeIntrinsic(RuntimeOp.BclGuidNew)]
    public static string NewGuid() => JsRuntime.RandomUuid();

    [RuntimeIntrinsic(RuntimeOp.BclGuidParse)]
    public static string ParseGuid(string input)
    {
        if (input == null) throw new ArgumentNullException("input");
        var text = BclTrim(input);
        if (!JsRuntime.IsGuid(text)) ThrowFormat("Unrecognized Guid format.");
        return JsRuntime.Lowercase(text);
    }

    private static void ThrowFormat(string message)
    {
        var types = new Array<string>();
        types.Push("System.FormatException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        throw JsRuntime.AsException(CreateException(types, message, null, null));
    }

    [RuntimeIntrinsic(RuntimeOp.BclGuidToString)]
    public static string GuidText(object? receiver) =>
        JsRuntime.IsNullish(Deref(receiver)) ? EmptyGuid() : JsRuntime.ObjectText(Deref(receiver));

    [RuntimeIntrinsic(RuntimeOp.BclGuidEquals)]
    public static bool GuidEquals(object? left, object? right) => Text.Equal(GuidText(left), GuidText(right));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeCreate)]
    public static object CreateDate(int year, int month, int day, int hour, int minute, int second, int millisecond)
    {
        if (year < 1 || year > 9999 || month < 1 || month > 12 ||
            day < 1 || day > JsRuntime.UtcDaysInMonth(year < 100 ? year + 400 : year, month) ||
            hour < 0 || hour > 23 || minute < 0 || minute > 59 || second < 0 || second > 59 ||
            millisecond < 0 || millisecond > 999) throw new ArgumentOutOfRangeException();
        var ms = JsRuntime.UtcMilliseconds(year < 100 ? year + 400 : year, month, day, hour, minute, second, millisecond);
        // Date.UTC maps years 0–99 to 1900–1999. Use a complete Gregorian cycle.
        return JsRuntime.DateTicks(year < 100 ? ms - 12622780800000d : ms);
    }

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeFromTicks)]
    public static object DateFromTicks(long ticks)
    {
        if (ticks < 0 || ticks > 3155378975999999999L) throw new ArgumentOutOfRangeException("ticks");
        return JsRuntime.AsTicks(ticks);
    }

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeTicks)]
    public static object? DateTimeTicks(object? date) => Deref(date) ?? JsRuntime.AsTicks(0);

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeEquals)]
    public static bool DateEquals(object? a, object? b) => JsRuntime.StrictEquals(DateTimeTicks(a), DateTimeTicks(b));

    private static double Milliseconds(object? date) => JsRuntime.DateMilliseconds(DateTimeTicks(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeYear)]
    public static int DateYear(object? date) =>
        JsRuntime.UtcYear(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeMonth)]
    public static int DateMonth(object? date) =>
        JsRuntime.UtcMonth(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeDay)]
    public static int DateDay(object? date) =>
        JsRuntime.UtcDay(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeHour)]
    public static int DateHour(object? date) =>
        JsRuntime.UtcHour(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeMinute)]
    public static int DateMinute(object? date) =>
        JsRuntime.UtcMinute(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeSecond)]
    public static int DateSecond(object? date) =>
        JsRuntime.UtcSecond(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeMillisecond)]
    public static int DateMillisecond(object? date) =>
        JsRuntime.UtcMillisecond(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeDayOfWeek)]
    public static int DateDayOfWeek(object? date) =>
        JsRuntime.UtcDayOfWeek(DateYear(date), DateMonth(date), DateDay(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeDayOfYear)]
    public static int DateDayOfYear(object? date) =>
        JsRuntime.UtcDayOfYear(DateYear(date), DateMonth(date), DateDay(date));
}
