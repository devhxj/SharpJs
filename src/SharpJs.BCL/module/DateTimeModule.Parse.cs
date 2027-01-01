using System.Globalization;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class DateTimeModule
{
    private const string ParseCase = "CalendarDates.Parse";

    [Jazor(Op.Import, "bool System.DateTime::TryParse(string, System.DateTime&)", DifferentialCase = ParseCase)]
    public static bool TryParse(string? text, object result) =>
        TryParseWithProvider(text, null, DateTimeStyles.None, result);

    /// <summary>解析完整的公历日期和可选的时分秒。保留七位小数，拒绝 JS Date 自动滚动到下月的非法日期。</summary>
    /// <remarks>支持数字日期、月份名称和无时区的 ISO 文本。没有地区或时间信息时不交给 Date.parse 猜测。</remarks>
    [Jazor(Op.Import, "bool System.DateTime::TryParse(string, System.IFormatProvider, System.Globalization.DateTimeStyles, System.DateTime&)",
        DifferentialCase = ParseCase)]
    public static bool TryParseWithProvider(string? text, IFormatProvider? provider, DateTimeStyles styles, object result)
    {
        if ((styles & ~DateTimeStyles.AllowWhiteSpaces) != 0)
            throw new NotSupportedException("Only DateTimeStyles.AllowWhiteSpaces and its component flags are supported.");
        var data = CultureInfoModule.ResolveDates(provider);
        if (data.Calendar is not (null or GregorianCalendar))
            throw new NotSupportedException("Parsing requires a Gregorian calendar.");
        var ticks = text == null ? null : ParseDate(StringModule.Trim(text), data);
        JsRuntime.SetRef(result, ticks ?? BigInt.Zero);
        return ticks != null;
    }

    private static RegExp? _dateParts;

    private static object? ParseDate(string text, CalendarData data)
    {
        // 三段日期在日历中解释。先分离时刻，避免把年份、小时或月名中的字母相互误认。
        const string part = @"(\d{1,4}|[^\s,./\d-]+\.?)";
        const string separator = @"(?:\s*[-./]\s*|,?\s+)";
        const string time = @"(?:(?:[Tt]|\s+)(\d{1,2}):(\d{1,2})(?::(\d{1,2})(?:\.(\d{1,7}))?)?(?:\s*([AaPp][Mm]))?)?";
        var tokens = (_dateParts ??= new RegExp("^" + part + separator + part + separator + part + time + "$")).Exec(text);
        if (tokens == null) return null;
        string a = tokens[1]!, b = tokens[2]!, c = tokens[3]!;
        int year, month, day;
        if (IsDigit(a[0]) && (a.Length >= 3 || data.ShortDate[0] == 'y'))
        {
            year = ReadYear(a);
            month = ReadMonth(b, data);
            day = JsRuntime.IntegerValue(c);
        }
        else
        {
            year = ReadYear(c);
            bool firstMonth = !IsDigit(a[0]) || IsDigit(b[0]) && data.ShortDate[0] == 'M';
            day = JsRuntime.IntegerValue(firstMonth ? b : a);
            month = ReadMonth(firstMonth ? a : b, data);
        }
        if (year < 1 || year > 9999 || month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            return null;
        int hour = JsRuntime.IntegerValue(tokens[4]);
        int minute = JsRuntime.IntegerValue(tokens[5]);
        int second = JsRuntime.IntegerValue(tokens[6]);
        if (tokens[8] is { } marker)
        {
            if (hour > 12) return null;
            hour = hour % 12 + (marker[0] is 'p' or 'P' ? 12 : 0);
        }
        if (hour > 23 || minute > 59 || second > 59) return null;
        var ticks = JsRuntime.ToBigInt(CreateDate7(year, month, day, hour, minute, second, 0));
        var fraction = JsRuntime.SliceText((tokens[7] ?? "") + "0000000", 0, 7);
        return ticks + BigInt.From(JsRuntime.IntegerValue(fraction));
    }

    private static bool IsDigit(char value) => value >= '0' && value <= '9';

    private static int ReadYear(string part)
    {
        if (!IsDigit(part[0])) return -1;
        int year = JsRuntime.IntegerValue(part);
        // .NET 11 的默认 GregorianCalendar.TwoDigitYearMax 是 2049。四位 0001 不能走两位数规则。
        return part.Length > 2 ? year : year + (year <= 49 ? 2000 : 1900);
    }

    private static int ReadMonth(string part, CalendarData data)
    {
        if (IsDigit(part[0])) return JsRuntime.IntegerValue(part);
        var name = JsRuntime.ToLowerCase(part);
        for (int i = 0; i < 12; i++)
            if (JsRuntime.Equal(name, JsRuntime.ToLowerCase(data.Months[i])) ||
                JsRuntime.Equal(name, JsRuntime.ToLowerCase(data.ShortMonths[i]))) return i + 1;
        return 0;
    }
}
