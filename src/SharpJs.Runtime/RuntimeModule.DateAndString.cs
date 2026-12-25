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
    [RuntimeIntrinsic(RuntimeOp.AddDateDays)]
    public static object AddDateDays(object? receiver, double value)
    {
        if (!JsRuntime.IsFinite(value) || value < -3652059 || value > 3652059)
            throw new ArgumentOutOfRangeException("value");
        // Split days before scaling. Multiplying the full double loses ticks
        // for dates more than a few decades apart.
        double days = JsRuntime.Trunc(value);
        long ticks = JsRuntime.ReadTicks(DateTimeTicks(receiver)) + (long)days * 864000000000L
            + (long)((value - days) * 864000000000d);
        if (ticks < 0 || ticks > 3155378975999999999L) throw new ArgumentOutOfRangeException("value");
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

    [RuntimeIntrinsic(RuntimeOp.ContainsStringComparison)]
    public static bool ContainsStringComparison(string text, string value, int comparison)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(value)) throw new ArgumentNullException("value");
        if (comparison == 4) return Text.Includes(text, value);
        if (comparison == 5) return Text.Includes(OrdinalUpper(text), OrdinalUpper(value));
        if (comparison < 0 || comparison > 5) throw new ArgumentException("Invalid comparison type.");
        throw new NotSupportedException("Culture-sensitive string search.");
    }
}
