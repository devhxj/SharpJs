using SharpJs.Bindings;
using SharpJs.Runtime;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.DateTime 绑定：用 UTC ticks (BigInt) 表示公历 1–9999 年时间点。</summary>
[Jazor(Op.Allowed, "System.DateTime")]
[SharpJs.Web.ESModule("clr/DateTimeModule.js")]
internal static class DateTimeModule
{
    [Jazor(Op.Import, "instance void System.DateTime::.ctor(int32, int32, int32)",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    public static object CreateDate3(int year, int month, int day)
        => RuntimeModule.CreateDate(year, month, day, 0, 0, 0, 0);

    [Jazor(Op.Import, "instance void System.DateTime::.ctor(int32, int32, int32, int32, int32, int32)",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static object CreateDate6(int year, int month, int day, int hour, int minute, int second)
        => RuntimeModule.CreateDate(year, month, day, hour, minute, second, 0);

    [Jazor(Op.Import, "instance void System.DateTime::.ctor(int32, int32, int32, int32, int32, int32, int32)",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static object CreateDate7(int year, int month, int day, int hour, int minute, int second, int millisecond)
        => RuntimeModule.CreateDate(year, month, day, hour, minute, second, millisecond);

    [Jazor(Op.Import, "instance void System.DateTime::.ctor(int64)",
        DifferentialCase = "language:m13-text/M13DateFraction.cs")]
    public static object FromTicks(long ticks)
        => RuntimeModule.DateFromTicks(ticks);

    [Jazor(Op.Import, "instance int64 System.DateTime::get_Ticks()",
        DifferentialCase = "language:m13-text/M13DateFraction.cs")]
    public static object? GetTicks(object? date)
        => RuntimeModule.DateTimeTicks(date);

    [Jazor(Op.Import, "bool System.DateTime::op_Equality(System.DateTime, System.DateTime)",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    [Jazor(Op.Import, "instance bool System.DateTime::Equals(System.DateTime)",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    [Jazor(Op.Import, "instance bool System.DateTime::Equals(object)",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static bool DateEquals(object? a, object? b)
        => RuntimeModule.DateEquals(a, b);

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Year()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetYear(object? date) => RuntimeModule.DateYear(date);

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Month()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetMonth(object? date) => RuntimeModule.DateMonth(date);

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Day()",
        DifferentialCase = "language:bcl/DateTimeProbe.cs")]
    public static int GetDay(object? date) => RuntimeModule.DateDay(date);

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Hour()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetHour(object? date) => RuntimeModule.DateHour(date);

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Minute()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetMinute(object? date) => RuntimeModule.DateMinute(date);

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Second()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetSecond(object? date) => RuntimeModule.DateSecond(date);

    [Jazor(Op.Import, "instance int32 System.DateTime::get_Millisecond()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetMillisecond(object? date) => RuntimeModule.DateMillisecond(date);

    [Jazor(Op.Import, "instance System.DayOfWeek System.DateTime::get_DayOfWeek()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetDayOfWeek(object? date) => RuntimeModule.DateDayOfWeek(date);

    [Jazor(Op.Import, "instance int32 System.DateTime::get_DayOfYear()",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static int GetDayOfYear(object? date) => RuntimeModule.DateDayOfYear(date);

    [Jazor(Op.Import, "instance System.DateTime System.DateTime::AddDays(float64)",
        DifferentialCase = "language:audit/text/DateAdd.cs")]
    public static object AddDays(object? receiver, double value) => RuntimeModule.AddDateDays(receiver, value);
}
