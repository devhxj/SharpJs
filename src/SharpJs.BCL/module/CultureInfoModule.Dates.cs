using System.Globalization;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>CoreCLR 的日期格式快照，日历运算由实际的托管 Calendar 派生类型完成。</summary>
/// <remarks>生成器从同一个 DateTimeFormatInfo 读取模式、名称和日历，避免混用不同日历的月份索引。</remarks>
internal sealed class CalendarData(string name, Calendar? calendar, DayOfWeek firstDay, CalendarWeekRule rule,
    string shortDate, string longDate, string shortTime, string longTime, string monthDay, string yearMonth,
    string dateSeparator, string timeSeparator, string am, string pm, string[] days, string[] shortDays,
    string[] shortestDays, string[] months, string[] shortMonths, string[]? genitive, string[]? shortGenitive) : IShapeObject
{
    public string Name { get; } = name;
    /// <summary>空值表示尚未请求公历对象。DateTime 分量已采用公历，普通插值无需引入日历实现。</summary>
    public Calendar? Calendar { get; set; } = calendar;
    public DayOfWeek FirstDay { get; } = firstDay;
    public CalendarWeekRule Rule { get; } = rule;
    public string ShortDate { get; } = shortDate;
    public string LongDate { get; } = longDate;
    public string ShortTime { get; } = shortTime;
    public string LongTime { get; } = longTime;
    public string MonthDay { get; } = monthDay;
    public string YearMonth { get; } = yearMonth;
    public string DateSeparator { get; } = dateSeparator;
    public string TimeSeparator { get; } = timeSeparator;
    public string AM { get; } = am;
    public string PM { get; } = pm;
    public string[] Days { get; } = days;
    public string[] ShortDays { get; } = shortDays;
    public string[] ShortestDays { get; } = shortestDays;
    public string[] Months { get; } = months;
    public string[] ShortMonths { get; } = shortMonths;
    public string[]? Genitive { get; } = genitive;
    public string[]? ShortGenitive { get; } = shortGenitive;
}

[Jazor(Op.Allowed, "System.Globalization.DateTimeFormatInfo")]
internal static partial class CultureInfoModule
{
    private const string DatesCase = "CalendarDates.Culture";
    private static CalendarData? _invariantDates;

    [Jazor(Op.Import, "instance void System.Globalization.CultureInfo::.ctor(string)",
        Context = ImportContext.ResultType, DifferentialCase = DatesCase)]
    public static object Create(string name, string types)
    {
        if (name == null) throw new ArgumentNullException("name");
        var culture = JsRuntime.NewObject();
        MetadataModule.TagResult(culture, types);
        JsRuntime.Set(culture, "$dates", TagDates(NamedDates(name)));
        return culture;
    }

    private static CalendarData TagDates(CalendarData value)
    {
        MetadataModule.TagResult(value, "System.Globalization.DateTimeFormatInfo|System.IFormatProvider");
        return value;
    }

    // 类型标签由 TagDates 写入。宿主记录与托管对象共用 IFormatProvider 的格式请求入口。
    [Snippet("__arg1")]
    private static extern CalendarData AsDates(object value);

    internal static CalendarData DefaultDates() => _invariantDates ??= TagDates(InvariantDates());

    [Jazor(Op.Import, "instance System.Globalization.DateTimeFormatInfo System.Globalization.CultureInfo::get_DateTimeFormat()",
        DifferentialCase = DatesCase)]
    public static CalendarData Dates(object? culture)
    {
        var value = RuntimeModule.EnsureNotNull(culture);
        if (JsRuntime.StrictEquals(value, _invariant)) return DefaultDates();
        if (JsRuntime.Equal(MetadataModule.Read(value).TypeName, "System.Globalization.DateTimeFormatInfo"))
            return AsDates(value!);
        if (JsRuntime.Get(value, "$dates") is { } data) return AsDates(data);
        throw new NotSupportedException("Unsupported date format provider.");
    }

    internal static CalendarData ResolveDates(IFormatProvider? provider)
    {
        if (provider == null || JsRuntime.StrictEquals(provider, _invariant)) return DefaultDates();
        var format = provider.GetFormat(typeof(DateTimeFormatInfo));
        return format is DateTimeFormatInfo ? AsDates(format) : DefaultDates();
    }

    [Jazor(Op.Import, "instance System.Globalization.Calendar System.Globalization.CultureInfo::get_Calendar()", DifferentialCase = DatesCase)]
    public static Calendar Calendar(object culture) => Dates(culture).Calendar ??= new GregorianCalendar();

    [Jazor(Op.Import, "instance System.DayOfWeek System.Globalization.DateTimeFormatInfo::get_FirstDayOfWeek()", DifferentialCase = DatesCase)]
    public static DayOfWeek FirstDay(CalendarData dates) => dates.FirstDay;

    [Jazor(Op.Import, "instance System.Globalization.CalendarWeekRule System.Globalization.DateTimeFormatInfo::get_CalendarWeekRule()", DifferentialCase = DatesCase)]
    public static CalendarWeekRule Rule(CalendarData dates) => dates.Rule;

    [Jazor(Op.Import, "instance string System.Globalization.DateTimeFormatInfo::GetDayName(System.DayOfWeek)", DifferentialCase = DatesCase)]
    public static string DayName(CalendarData dates, int day)
    {
        if (day < 0 || day > 6) throw new ArgumentOutOfRangeException("dayofweek");
        return dates.Days[day];
    }

    [Jazor(Op.Import, "instance string System.Globalization.DateTimeFormatInfo::GetMonthName(int32)", DifferentialCase = DatesCase)]
    public static string MonthName(CalendarData dates, int month)
    {
        if (month < 1 || month > 13) throw new ArgumentOutOfRangeException("month");
        return dates.Months[month - 1];
    }

    // .NET 每次返回新数组。控件可以修改本地星期标题，不能影响后续调用者。
    [Jazor(Op.Import, "instance string[] System.Globalization.DateTimeFormatInfo::get_ShortestDayNames()", DifferentialCase = DatesCase)]
    public static string[] ShortestDays(CalendarData dates) => (string[])dates.ShortestDays.Clone();
}
