using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class DateTimeModule
{
    private const string FormatCase = "CalendarDates.Format";

    [Snippet("String(__arg1).padStart(__arg2, '0')")]
    private static extern string Digits(int value, int width);

    // 常规装箱文本会被任何 Object.ToString 引用。固定区域性的 G 不依赖日历表或格式解析器。
    [Jazor(Op.Import, "instance string System.DateTime::ToString()", DifferentialCase = FormatCase)]
    public static string General(object? receiver)
    {
        // DateTime 的年份限定在 0001–9999，ISO 串中的年月日和时间位置固定。
        // 只构造一次 Date。使用自举字符串原语，避免装箱文本经 String.Concat 引入
        // params 数组和 StringModule → ExceptionModule → RuntimeModule 的初始化环。
        string iso = new Date(Milliseconds(receiver)).ToISOString();
        string month = JsRuntime.Concat2(JsRuntime.SliceText(iso, 5, 2), "/");
        string day = JsRuntime.Concat2(JsRuntime.SliceText(iso, 8, 2), "/");
        string year = JsRuntime.Concat2(JsRuntime.SliceText(iso, 0, 4), " ");
        return JsRuntime.Concat2(JsRuntime.Concat2(month, day), JsRuntime.Concat2(year, JsRuntime.SliceText(iso, 11, 8)));
    }

    [Jazor(Op.Import, "instance string System.DateTime::ToString(string)", DifferentialCase = FormatCase)]
    public static string FormatDefault(object? receiver, string? format) =>
        string.IsNullOrEmpty(format) ? General(receiver) : Render(receiver, format, CultureInfoModule.DefaultDates());

    [Jazor(Op.Import, "instance string System.DateTime::ToString(string, System.IFormatProvider)", DifferentialCase = FormatCase)]
    public static string Format(object? receiver, string? format, IFormatProvider? provider) =>
        Render(receiver, string.IsNullOrEmpty(format) ? "G" : format, CultureInfoModule.ResolveDates(provider));

    private static string Pattern(char token, CalendarData data) => token switch
    {
        'd' => data.ShortDate,
        'D' => data.LongDate,
        't' => data.ShortTime,
        'T' => data.LongTime,
        'f' => data.LongDate + " " + data.ShortTime,
        'F' => data.LongDate + " " + data.LongTime,
        'g' => data.ShortDate + " " + data.ShortTime,
        'G' => data.ShortDate + " " + data.LongTime,
        'm' or 'M' => data.MonthDay,
        'y' or 'Y' => data.YearMonth,
        's' => "yyyy'-'MM'-'dd'T'HH':'mm':'ss",
        'o' or 'O' => "yyyy'-'MM'-'dd'T'HH':'mm':'ss.fffffffK",
        'R' or 'r' or 'u' or 'U' => throw new NotSupportedException("Time-zone formatting requires DateTime.Kind."),
        _ => throw new FormatException()
    };

    private static int Repeat(string pattern, int index)
    {
        int end = index + 1;
        while (end < pattern.Length && pattern[end] == pattern[index]) end++;
        return end - index;
    }

    private static bool HasDayNumber(string format)
    {
        for (int i = 0; i < format.Length; i++)
        {
            if (format[i] != 'd') continue;
            int count = Repeat(format, i);
            if (count <= 2) return true;
            i += count - 1;
        }
        return false;
    }

    /// <summary>按 .NET 自定义格式逐段读取。年月日用提供程序的日历，时分秒和七位小数仍取自原 ticks。</summary>
    private static string Render(object? receiver, string format, CalendarData data)
    {
        var date = new DateTime(JsRuntime.Int64Value(RuntimeModule.Deref(receiver)));
        if (format.Length == 1)
        {
            if (format[0] is 'o' or 'O' or 's') data = CultureInfoModule.DefaultDates();
            format = Pattern(format[0], data);
        }
        string text = "";
        for (int i = 0; i < format.Length;)
        {
            char code = format[i];
            if (code is '\'' or '"')
            {
                i++;
                while (i < format.Length && format[i] != code)
                {
                    if (format[i] == '\\' && ++i == format.Length) throw new FormatException();
                    text += JsRuntime.FromCharCode(format[i++]);
                }
                if (i++ == format.Length) throw new FormatException();
                continue;
            }
            if (code == '\\')
            {
                if (++i >= format.Length) throw new FormatException();
                text += JsRuntime.FromCharCode(format[i++]);
                continue;
            }
            bool single = code == '%';
            if (single)
            {
                if (++i >= format.Length || format[i] == '%') throw new FormatException();
                code = format[i];
            }
            int length = single ? 1 : Repeat(format, i);
            switch (code)
            {
                case 'y':
                    int year = data.Calendar?.GetYear(date) ?? date.Year;
                    text += Digits(length <= 2 ? year % 100 : year, length);
                    break;
                case 'M':
                    int month = data.Calendar?.GetMonth(date) ?? date.Month;
                    if (length < 3) text += Digits(month, length);
                    else
                    {
                        var names = length == 3 ? data.ShortMonths : data.Months;
                        var genitive = length == 3 ? data.ShortGenitive : data.Genitive;
                        if (genitive != null && HasDayNumber(format)) names = genitive;
                        text += names[month - 1];
                    }
                    break;
                case 'd':
                    text += length < 3 ? Digits(data.Calendar?.GetDayOfMonth(date) ?? date.Day, length)
                        : (length == 3 ? data.ShortDays : data.Days)[(int)date.DayOfWeek];
                    break;
                case 'H': text += Digits(date.Hour, Math.Min(2, length)); break;
                case 'h': text += Digits((date.Hour + 11) % 12 + 1, Math.Min(2, length)); break;
                case 'm': text += Digits(date.Minute, Math.Min(2, length)); break;
                case 's': text += Digits(date.Second, Math.Min(2, length)); break;
                case 'f':
                case 'F':
                    if (length > 7) throw new FormatException();
                    var fraction = Digits((int)(date.Ticks % TimeSpan.TicksPerSecond), 7);
                    int end = length;
                    if (code == 'F') while (end > 0 && fraction[end - 1] == '0') end--;
                    if (end == 0 && JsRuntime.EndsWith(text, ".")) text = JsRuntime.SliceText(text, 0, text.Length - 1);
                    text += JsRuntime.SliceText(fraction, 0, end);
                    break;
                case 't':
                    var marker = date.Hour < 12 ? data.AM : data.PM;
                    text += length == 1 ? JsRuntime.SliceText(marker, 0, 1) : marker;
                    break;
                case 'K': break; // 当前 ticks 载体只保留 Unspecified 日期的时区语义。
                case 'g':
                case 'z': throw new NotSupportedException("Era and offset tokens require additional date metadata.");
                case ':': text += data.TimeSeparator; length = 1; break;
                case '/': text += data.DateSeparator; length = 1; break;
                default: text += JsRuntime.SliceText(format, i, length); break;
            }
            i += length;
        }
        return text;
    }
}
