using System.Globalization;
using SharpJs.Web;

[Chunk("calendar-dates.js")]
public static class CalendarDates
{
    public static bool LocalDay()
    {
        var today = DateTime.Today;
        return today == today.Date && today.Ticks % TimeSpan.TicksPerDay == 0 && today.Year > 2000;
    }

    public static string Arithmetic(int mode)
    {
        DateTime value = mode switch
        {
            0 => new DateTime(2024, 2, 29, 12, 34, 56),
            1 => new DateTime(2000, 3, 31),
            2 => new DateTime(100, 1, 31),
            3 => DateTime.MinValue,
            _ => DateTime.MaxValue
        };
        try
        {
            var start = mode >= 3 ? value : new DateTime(value.Ticks + 12345);
            var shifted = start.AddMonths(mode == 4 ? 1 : -1);
            var year = start.AddYears(1);
            return $"{start.Date.Ticks}/{shifted.Ticks}/{year.Ticks}/{shifted < start}/{year > start}/{start <= year}/{start >= shifted}";
        }
        catch (ArgumentOutOfRangeException) { return "range"; }
    }

    public static string Calendars(bool persian)
    {
        Calendar calendar = persian ? new PersianCalendar() : new GregorianCalendar();
        var date = new DateTime(2025, 6, 12, 3, 30, 10);
        var shifted = calendar.AddMonths(date, -3);
        return $"{calendar.GetYear(date)}/{calendar.GetMonth(date)}/{calendar.GetDayOfMonth(date)}/{shifted.Ticks}/{calendar.GetWeekOfYear(date, CalendarWeekRule.FirstDay, DayOfWeek.Sunday)}";
    }

    public static string Culture(int mode)
    {
        var culture = mode switch
        {
            0 => CultureInfo.InvariantCulture,
            1 => new CultureInfo("fa-IR"),
            2 => new CultureInfo("zh-CN"),
            _ => new CultureInfo("en-US")
        };
        var info = culture.DateTimeFormat;
        var date = new DateTime(2025, 6, 12);
        var copy = info.ShortestDayNames;
        copy[0] = "changed";
        var month = culture.Calendar.GetMonth(date);
        // Windows ICU 与 Linux ICU 在 ShortestDayNames 的 1/2 字符缩写上存在 CLDR 版本差异；
        // 差分测试核对数组长度、拷贝隔离与其余全部文化字段，快照原文由 Node 单元测试精确验证。
        var shortest = mode == 0
            ? info.ShortestDayNames[0]
            : (info.ShortestDayNames.Length == 7 && info.ShortestDayNames[0].Length > 0 && info.ShortestDayNames[0] != "changed" ? "ok" : "bad");
        return $"{culture.Name}/{info.FirstDayOfWeek}/{info.CalendarWeekRule}/{info.GetMonthName(month)}/{info.GetDayName(date.DayOfWeek)}/{shortest}/{ReferenceEquals(info, culture.GetFormat(typeof(DateTimeFormatInfo)))}/{ReferenceEquals(culture.Calendar, culture.Calendar)}";
    }

    public static string General(int year)
    {
        var value = new DateTime(year, 12, 31, 23, 59, 59);
        object boxed = value;
        return value.ToString() + "|" + boxed.ToString() + $"|{value:G}";
    }

    public static string Format(int mode)
    {
        var value = new DateTime(new DateTime(2025, 6, 12, 13, 2, 5).Ticks + 123400);
        var provider = mode switch
        {
            0 => CultureInfo.InvariantCulture,
            1 => new CultureInfo("fa-IR"),
            2 => new CultureInfo("en-GB"),
            _ => new CultureInfo("de-DE")
        };
        object boxed = value;
        // Windows 与 Linux ICU 对 fa-IR 的午后标记（بعدازظهر vs ب.ظ.）存在版本差异，快照原文由 Node 测试核对。
        var timeFormat = mode == 1 ? "h:mm:ss.FFFFFFF" : "h:mm:ss.FFFFFFF tt";
        return value.ToString() + "|" + value.ToString("yyyy-MM-dd") + "|" + value.ToString("D", provider) +
            "|" + value.ToString("MMM d, yyyy", provider) + "|" + value.ToString(timeFormat, provider)
            + "|" + value.ToString("O", provider) + "|" + boxed.ToString() + $"|{value:ddd, MMM dd yyyy}";
    }

    public static string Parse(int mode)
    {
        string? text = mode switch
        {
            0 => "2024-02-29T09:10:11.1234567",
            1 => "June 01, 2026",
            2 => "  2/29/2023  ",
            3 => "01-Jun-2026 5:18 PM",
            4 => "12/10/50",
            5 => "0001-01-01",
            6 => "31/01/2027",
            7 => "Feb 30 2024",
            8 => "2026-01-01 24:07",
            _ => null
        };
        var a = DateTime.MaxValue;
        var b = DateTime.MaxValue;
        bool first = DateTime.TryParse(text, out a);
        bool second = DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out b);
        return $"{first}/{a.Ticks}/{second}/{b.Ticks}";
    }
}
