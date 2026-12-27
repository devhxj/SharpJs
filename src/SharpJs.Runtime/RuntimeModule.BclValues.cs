using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    // 序列化按 T 的公开属性读取对象，实现本身与 T 无关；闭合类型的属性 getter 由可达性分析
    // （DiscoverJson）纳入闭包，所以它是依赖 CIL 上下文的编译钩子，而不是普通 BCL 绑定。
    [RuntimeIntrinsic(RuntimeOp.JsonSerialize)]
    [Jazor(Op.Compile, "generic<1> string System.Text.Json.JsonSerializer::Serialize(T, System.Text.Json.JsonSerializerOptions)",
        nameof(RuntimeOp.JsonSerialize), DifferentialCase = "language:bcl/Json.cs")]
    public static string SerializeJson(object? value, object? options)
    {
        if (JsRuntime.IsNotNullish(options)) throw new NotSupportedException("Custom JSON options.");
        return JsRuntime.JsonStringify(JsRuntime.Payload(value)) ?? "null";
    }

    public static void ThrowFormat(string message)
    {
        var types = new Array<string>();
        types.Push("System.FormatException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        throw JsRuntime.AsException(CreateException(types, message, null, null));
    }

    public static object CreateDate(int year, int month, int day, int hour, int minute, int second, int millisecond)
    {
        // Date.UTC 将 0–99 年映射到 1900–1999。校验和构造共用平移后的公历年份，
        // 最后减去一个完整的 400 年周期，保留闰日和星期。
        const double cycleMilliseconds = 146_097d * (TimeSpan.TicksPerDay / TimeSpan.TicksPerMillisecond);
        var utcYear = year < 100 ? year + 400 : year;
        if (year < 1 || year > 9999 || month < 1 || month > 12 ||
            day < 1 || day > JsRuntime.UtcDaysInMonth(utcYear, month) ||
            hour < 0 || hour > 23 || minute < 0 || minute > 59 || second < 0 || second > 59 ||
            millisecond < 0 || millisecond > 999) throw new ArgumentOutOfRangeException();
        var ms = JsRuntime.UtcMilliseconds(utcYear, month, day, hour, minute, second, millisecond);
        return JsRuntime.DateTicks(year < 100 ? ms - cycleMilliseconds : ms);
    }

    public static object DateFromTicks(long ticks)
    {
        if (ticks < 0 || ticks > MaxDateTicks) throw new ArgumentOutOfRangeException("ticks");
        return JsRuntime.AsTicks(ticks);
    }

    public static object? DateTimeTicks(object? date) => Deref(date) ?? JsRuntime.AsTicks(0);

    public static bool DateEquals(object? a, object? b) => JsRuntime.StrictEquals(DateTimeTicks(a), DateTimeTicks(b));

    private static double Milliseconds(object? date) => JsRuntime.DateMilliseconds(DateTimeTicks(date));

    public static int DateYear(object? date) =>
        JsRuntime.UtcYear(Milliseconds(date));

    public static int DateMonth(object? date) =>
        JsRuntime.UtcMonth(Milliseconds(date));

    public static int DateDay(object? date) =>
        JsRuntime.UtcDay(Milliseconds(date));

    public static int DateHour(object? date) =>
        JsRuntime.UtcHour(Milliseconds(date));

    public static int DateMinute(object? date) =>
        JsRuntime.UtcMinute(Milliseconds(date));

    public static int DateSecond(object? date) =>
        JsRuntime.UtcSecond(Milliseconds(date));

    public static int DateMillisecond(object? date) =>
        JsRuntime.UtcMillisecond(Milliseconds(date));

    public static int DateDayOfWeek(object? date) =>
        JsRuntime.UtcDayOfWeek(DateYear(date), DateMonth(date), DateDay(date));

    public static int DateDayOfYear(object? date) =>
        JsRuntime.UtcDayOfYear(DateYear(date), DateMonth(date), DateDay(date));
}
