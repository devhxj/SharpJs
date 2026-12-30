using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.DateTime 绑定：用 UTC ticks (BigInt) 表示公历 1–9999 年时间点。</summary>
[Jazor(Op.Allowed, "System.DateTime", Carrier = ValueCarrier.BigInt)]
[SharpJs.Web.Chunk("bcl/DateTimeModule.js")]
internal static class DateTimeModule
{
    // 默认时间是零 ticks，不能用 null 占位，否则 DateTime? 无法区分无值和 MinValue。
    [Jazor(Op.Import, "ldsfld System.DateTime System.DateTime::MinValue", DefaultValueFor = "System.DateTime",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    [Jazor(Op.Import, "ldsflda System.DateTime System.DateTime::MinValue",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    public static object MinValue() => BigInt.Zero;

    [Jazor(Op.Import, "instance void System.DateTime::.ctor(int32, int32, int32)",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    public static object CreateDate3(int year, int month, int day)
        => CreateDate7(year, month, day, 0, 0, 0, 0);

    [Jazor(Op.Import, "instance void System.DateTime::.ctor(int32, int32, int32, int32, int32, int32)",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static object CreateDate6(int year, int month, int day, int hour, int minute, int second)
        => CreateDate7(year, month, day, hour, minute, second, 0);

    [Jazor(Op.Import, "instance int64 System.DateTime::get_Ticks()",
        DifferentialCase = "language:m13-text/M13DateFraction.cs")]
    public static double GetTicks(object? date)
        => JsRuntime.ToNumber(RuntimeModule.Deref(date));

    [Jazor(Op.Import, "instance int32 System.DateTime::GetHashCode()", DifferentialCase = "language:bcl/ValueHashes.cs")]
    public static int GetHash(object? receiver) => HashCodeModule.WideHash(receiver);

    [Jazor(Op.Import, "bool System.DateTime::op_Equality(System.DateTime, System.DateTime)",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    [Jazor(Op.Import, "instance bool System.DateTime::Equals(System.DateTime)",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    public static bool DateEquals(object? a, object? b) => RuntimeModule.ScalarEquals(a, b);

    [Jazor(Op.Import, "bool System.DateTime::op_Inequality(System.DateTime, System.DateTime)",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    public static bool DateNotEquals(object? a, object? b) => !DateEquals(a, b);

    [Jazor(Op.Import, "instance bool System.DateTime::Equals(object)",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    public static bool DateEqualsObject(object? a, object? b) =>
        RuntimeModule.ScalarEqualsObject(a, b, "System.DateTime");

    // DateTime 覆盖公历 1 到 9999 年，最后一个合法 tick 紧邻第 10000 年。
    private const int DaysToYear10000 = 3_652_059;

    private static BigInt MaxDateTicks() => BigInt.From(DaysToYear10000) * BigInt.From(TimeSpan.TicksPerDay) - BigInt.One;

    [Jazor(Op.Import, "ldsfld System.DateTime System.DateTime::MaxValue",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    [Jazor(Op.Import, "ldsflda System.DateTime System.DateTime::MaxValue",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    public static object MaxValue() => MaxDateTicks();

    [Jazor(Op.Import, "instance System.DateTime System.DateTime::AddDays(float64)",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static object AddDays(object? receiver, double value)
    {
        // .NET 11 对 NaN 的范围比较均为假，两次截断到 Int64 都得到零。
        // 正负无穷仍由下面的范围检查拒绝。
        if (value < -DaysToYear10000 || value > DaysToYear10000)
            throw new ArgumentOutOfRangeException("value");
        // Split days before scaling. Multiplying the full double loses ticks
        // for dates more than a few decades apart.
        double days = JsRuntime.Trunc(value);
        var ticks = JsRuntime.ToBigInt(RuntimeModule.Deref(receiver)) + BigInt.From((double)(long)days) * BigInt.From(TimeSpan.TicksPerDay)
            + BigInt.From((double)(long)((value - days) * TimeSpan.TicksPerDay));
        if (ticks < BigInt.Zero || ticks > MaxDateTicks()) throw new ArgumentOutOfRangeException("value");
        return ticks;
    }

    [Jazor(Op.Import, "instance void System.DateTime::.ctor(int32, int32, int32, int32, int32, int32, int32)",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static object CreateDate7(int year, int month, int day, int hour, int minute, int second, int millisecond)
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

    [Jazor(Op.Import, "instance void System.DateTime::.ctor(int64)",
        DifferentialCase = "language:m13-text/M13DateFraction.cs")]
    public static object FromTicks(long ticks)
    {
        if (ticks < 0 || ticks > BigInt.ToNumber(MaxDateTicks())) throw new ArgumentOutOfRangeException("ticks");
        return ticks == BigInt.ToNumber(MaxDateTicks()) ? MaxDateTicks() : BigInt.From(ticks);
    }

    private static double Milliseconds(object? date) => JsRuntime.DateMilliseconds(RuntimeModule.Deref(date));

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Year()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetYear(object? date) =>
        JsRuntime.UtcYear(Milliseconds(date));

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Month()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetMonth(object? date) =>
        JsRuntime.UtcMonth(Milliseconds(date));

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Day()",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    public static int GetDay(object? date) =>
        JsRuntime.UtcDay(Milliseconds(date));

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Hour()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetHour(object? date) =>
        JsRuntime.UtcHour(Milliseconds(date));

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Minute()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetMinute(object? date) =>
        JsRuntime.UtcMinute(Milliseconds(date));

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Second()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetSecond(object? date) =>
        JsRuntime.UtcSecond(Milliseconds(date));

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Millisecond()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetMillisecond(object? date) =>
        JsRuntime.UtcMillisecond(Milliseconds(date));

    [Jazor(Op.Import, "instance System.DayOfWeek System.DateTime::get_DayOfWeek()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetDayOfWeek(object? date) =>
        JsRuntime.UtcDayOfWeek(GetYear(date), GetMonth(date), GetDay(date));

    [Jazor(Op.Import, "instance int32 System.DateTime::get_DayOfYear()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetDayOfYear(object? date) =>
        JsRuntime.UtcDayOfYear(GetYear(date), GetMonth(date), GetDay(date));
}
