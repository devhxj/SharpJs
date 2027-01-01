using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>Host primitives used by the BCL runtime helpers added for the M12 review set.</summary>
internal static partial class JsRuntime
{
    [Snippet("' '.repeat(__arg1)")]
    internal static extern string Spaces(int count);

    [Snippet("String(__arg1)")]
    internal static extern string NumberString(double value);

    [Snippet("Number(BigInt(__arg1) / 10000n) - 62135596800000")]
    public static extern double DateMilliseconds(object? ticks);

    [Snippet("BigInt(__arg1 + 62135596800000) * 10000n")]
    public static extern object DateTicks(double milliseconds);

    [Snippet("Number(__arg1) | 0")]
    public static extern int IntegerValue(object? value);

    [Snippet("Number(__arg1).toFixed((__arg2) | 0)")]
    public static extern string ToFixed(double value, int digits);

    [Snippet("Number(__arg1).toExponential((__arg2) | 0)")]
    public static extern string ToExponential(double value, int digits);

    [Snippet("Object.is(__arg1, __arg2)")]
    public static extern bool SameValue<T>(T left, T right);

    /// <summary>引用单元的 getter 已按目标位置还原 CIL 值。已知的标量槽可直接使用其栈类型。</summary>
    [Snippet("(__arg1).get()")]
    public static extern T GetRef<T>(object? cell);

    /// <summary>把原值交给位置的 setter 统一收窄或复制。标量写入不经过托管装箱。</summary>
    [Snippet("(__arg1).set(__arg2)")]
    public static extern void SetRef<T>(object? cell, T value);

    [Snippet("JSON.stringify(__arg1)")]
    public static extern string? JsonStringify(object? value);

    [Snippet("Object.create(null)")]
    internal static extern object NewPropertyMap();

    [Snippet("crypto.randomUUID()")]
    public static extern string RandomUuid();

    [Snippet("crypto.getRandomValues((__arg1).subarray(__arg2, __arg3))")]
    internal static extern void FillRandomBytes(object bytes, int start, int end);

    [Snippet("Date.UTC(__arg1, __arg2 - 1, __arg3, __arg4, __arg5, __arg6, __arg7)")]
    public static extern double UtcMilliseconds(int year, int month, int day, int hour, int minute, int second, int millisecond);

    [Snippet("new Date(__arg1).getUTCFullYear()")]
    public static extern int UtcYear(double milliseconds);

    [Snippet("new Date(__arg1).getUTCMonth() + 1")]
    public static extern int UtcMonth(double milliseconds);

    [Snippet("new Date(__arg1).getUTCDate()")]
    public static extern int UtcDay(double milliseconds);

    [Snippet("new Date(__arg1).getUTCHours()")]
    public static extern int UtcHour(double milliseconds);

    [Snippet("new Date(__arg1).getUTCMinutes()")]
    public static extern int UtcMinute(double milliseconds);

    [Snippet("new Date(__arg1).getUTCSeconds()")]
    public static extern int UtcSecond(double milliseconds);

    [Snippet("new Date(__arg1).getUTCMilliseconds()")]
    public static extern int UtcMillisecond(double milliseconds);

    [Snippet("new Date(Date.UTC(__arg1 < 100 ? __arg1 + 400 : __arg1, __arg2 - 1, __arg3)).getUTCDay()")]
    public static extern int UtcDayOfWeek(int year, int month, int day);

    [Snippet("(Math.floor((Date.UTC(__arg1 < 100 ? __arg1 + 400 : __arg1, __arg2 - 1, __arg3) - Date.UTC(__arg1 < 100 ? __arg1 + 400 : __arg1, 0, 1)) / 86400000) + 1)")]
    public static extern int UtcDayOfYear(int year, int month, int day);

    [Snippet("new Date(Date.UTC(__arg1, __arg2, 0)).getUTCDate()")]
    public static extern int UtcDaysInMonth(int year, int month);
}
