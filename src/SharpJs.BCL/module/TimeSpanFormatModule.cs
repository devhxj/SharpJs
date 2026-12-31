using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>保留 TimeSpan 的托管字段、构造器和接口分派，只接管依赖原生字符缓冲区的格式化。</summary>
/// <remarks>固定区域性下 c 的小数部分为零时省略，g 省略末尾的零，G 始终保留七位。</remarks>
[Chunk("bcl/TimeSpanFormatModule.js")]
internal static class TimeSpanFormatModule
{
    private const string Case = "language:bcl/IntervalText.cs";

    [Jazor(Op.Import, "string System.Globalization.TimeSpanFormat::FormatC(System.TimeSpan)", DifferentialCase = Case)]
    public static string Constant(TimeSpan value) => Render(value, 'c');

    [Jazor(Op.Import, "string System.Globalization.TimeSpanFormat::Format(System.TimeSpan, string, System.IFormatProvider)",
        DifferentialCase = Case)]
    public static string Format(TimeSpan value, string? format, object? provider)
    {
        if (format == null || JsRuntime.StringLength(format) == 0) return Constant(value);
        if (JsRuntime.StringLength(format) != 1)
            throw new NotSupportedException("Custom TimeSpan formats are not supported.");
        int code = JsRuntime.StringCharCodeAt(format, 0);
        if (code == 't' || code == 'T' || code == 'c') return Constant(value);
        if (code != 'g' && code != 'G') throw new FormatException("Input string was not in a correct format.");
        CultureInfoModule.RequireInvariant(provider);
        return Render(value, code);
    }

    [Snippet("String(__arg1).padStart(__arg2, '0')")]
    private static extern string Digits(double value, int width);

    private static string Render(TimeSpan value, int code)
    {
        double ticks = value.Ticks;
        var text = ticks < 0 ? "-" : "";
        if (ticks < 0) ticks = -ticks;
        var days = JsRuntime.Trunc(ticks / TimeSpan.TicksPerDay);
        if (days != 0 || code == 'G')
            text += Digits(days, 1) + (code == 'c' ? "." : ":");
        var hours = JsRuntime.Trunc(ticks % TimeSpan.TicksPerDay / TimeSpan.TicksPerHour);
        var minutes = JsRuntime.Trunc(ticks % TimeSpan.TicksPerHour / TimeSpan.TicksPerMinute);
        var seconds = JsRuntime.Trunc(ticks % TimeSpan.TicksPerMinute / TimeSpan.TicksPerSecond);
        text += Digits(hours, code == 'g' ? 1 : 2) + ":";
        text += Digits(minutes, 2) + ":" + Digits(seconds, 2);
        double fraction = ticks % TimeSpan.TicksPerSecond;
        if (fraction == 0 && code != 'G') return text;
        int width = 7;
        if (code == 'g')
        {
            while (fraction % 10 == 0)
            {
                fraction /= 10;
                width--;
            }
        }
        return text + "." + Digits(fraction, width);
    }
}
