using SharpJs.Web;
using Text = SharpJs.Web.String;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    [ESInline("__arg1")]
    internal static extern long ReadTicks(object? ticks);

    [ESInline("String.fromCodePoint(__arg1.codePointAt(__arg2))")]
    internal static extern string ScalarAt(string text, int index);
}

public static partial class RuntimeModule
{
    // DateTime 覆盖公历 1 到 9999 年，最后一个合法 tick 紧邻第 10000 年。
    private const int DaysToYear10000 = 3_652_059;
    private const long MaxDateTicks = DaysToYear10000 * TimeSpan.TicksPerDay - 1;

    [RuntimeIntrinsic(RuntimeOp.AddDateDays, CilCall = "instance System.DateTime System.DateTime::AddDays(float64)")]
    public static object AddDateDays(object? receiver, double value)
    {
        if (!JsRuntime.IsFinite(value) || value < -DaysToYear10000 || value > DaysToYear10000)
            throw new ArgumentOutOfRangeException("value");
        // Split days before scaling. Multiplying the full double loses ticks
        // for dates more than a few decades apart.
        double days = JsRuntime.Trunc(value);
        long ticks = JsRuntime.ReadTicks(DateTimeTicks(receiver)) + (long)days * TimeSpan.TicksPerDay
            + (long)((value - days) * TimeSpan.TicksPerDay);
        if (ticks < 0 || ticks > MaxDateTicks) throw new ArgumentOutOfRangeException("value");
        return JsRuntime.AsTicks(ticks);
    }

    private static string OrdinalUpper(string text)
    {
        var result = "";
        for (int i = 0; i < Text.Length(text);)
        {
            string scalar = JsRuntime.ScalarAt(text, i);
            string upper = Text.ToUpperCase(scalar);
            // Ordinal comparison never expands a character into multiple
            // characters and keeps non-ASCII scalars distinct from ASCII.
            if (Text.Length(scalar) != Text.Length(upper) ||
                Text.CharCodeAt(scalar, 0) >= 128 && Text.CharCodeAt(upper, 0) < 128)
                upper = scalar;
            result = Text.Concat2(result, upper);
            i += Text.Length(scalar);
        }
        return result;
    }

    [RuntimeIntrinsic(RuntimeOp.ContainsStringComparison, CilCall = "instance bool System.String::Contains(string, System.StringComparison)")]
    public static bool ContainsStringComparison(string text, string value, int comparison)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(value)) throw new ArgumentNullException("value");
        if (comparison == (int)StringComparison.Ordinal) return Text.Includes(text, value);
        if (comparison == (int)StringComparison.OrdinalIgnoreCase) return Text.Includes(OrdinalUpper(text), OrdinalUpper(value));
        if (comparison < 0 || comparison > (int)StringComparison.OrdinalIgnoreCase)
            throw new ArgumentException("Invalid comparison type.");
        throw new NotSupportedException("Culture-sensitive string search.");
    }
}
