using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>Host primitives used by the BCL runtime helpers added for the M12 review set.</summary>
internal static partial class JsRuntime
{
    [ESInline("' '.repeat(__arg1)")]
    internal static extern string Spaces(int count);

    [ESInline("String(__arg1)")]
    internal static extern string NumberString(double value);

    [ESInline("Number(BigInt(__arg1) / 10000n) - 62135596800000")]
    public static extern double DateMilliseconds(object? ticks);

    [ESInline("BigInt(__arg1 + 62135596800000) * 10000n")]
    public static extern object DateTicks(double milliseconds);

    [ESInline("Number(__arg1) | 0")]
    public static extern int IntegerValue(object? value);

    [ESInline("BigInt(__arg1)")]
    public static extern object AsTicks(long ticks);

    [ESInline("(/^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$/).test(__arg1)")]
    public static extern bool IsGuid(string value);
    [ESInline("Number(__arg1).toFixed((__arg2) | 0)")]
    public static extern string ToFixed(double value, int digits);

    [ESInline("Number(__arg1).toExponential((__arg2) | 0)")]
    public static extern string ToExponential(double value, int digits);

    [ESInline("Object.is(__arg1, __arg2)")]
    public static extern bool SameValue(object? left, object? right);

    [ESInline("(__arg1).get()")]
    public static extern object? GetRef(object? cell);

    [ESInline("(__arg1).set(__arg2)")]
    public static extern void SetRef(object? cell, object? value);

    [ESInline("JSON.stringify(__arg1)")]
    public static extern string? JsonStringify(object? value);

    [ESInline("crypto.randomUUID()")]
    public static extern string RandomUuid();

    [ESInline("Date.UTC(__arg1, __arg2 - 1, __arg3, __arg4, __arg5, __arg6, __arg7)")]
    public static extern double UtcMilliseconds(int year, int month, int day, int hour, int minute, int second, int millisecond);

    [ESInline("new Date(__arg1).getUTCFullYear()")]
    public static extern int UtcYear(double milliseconds);

    [ESInline("new Date(__arg1).getUTCMonth() + 1")]
    public static extern int UtcMonth(double milliseconds);

    [ESInline("new Date(__arg1).getUTCDate()")]
    public static extern int UtcDay(double milliseconds);

    [ESInline("new Date(__arg1).getUTCHours()")]
    public static extern int UtcHour(double milliseconds);

    [ESInline("new Date(__arg1).getUTCMinutes()")]
    public static extern int UtcMinute(double milliseconds);

    [ESInline("new Date(__arg1).getUTCSeconds()")]
    public static extern int UtcSecond(double milliseconds);

    [ESInline("new Date(__arg1).getUTCMilliseconds()")]
    public static extern int UtcMillisecond(double milliseconds);

    [ESInline("new Date(Date.UTC(__arg1 < 100 ? __arg1 + 400 : __arg1, __arg2 - 1, __arg3)).getUTCDay()")]
    public static extern int UtcDayOfWeek(int year, int month, int day);

    [ESInline("(Math.floor((Date.UTC(__arg1 < 100 ? __arg1 + 400 : __arg1, __arg2 - 1, __arg3) - Date.UTC(__arg1 < 100 ? __arg1 + 400 : __arg1, 0, 1)) / 86400000) + 1)")]
    public static extern int UtcDayOfYear(int year, int month, int day);

    [ESInline("new Date(Date.UTC(__arg1, __arg2, 0)).getUTCDate()")]
    public static extern int UtcDaysInMonth(int year, int month);
}
