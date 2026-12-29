using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class StringModule
{
    internal static string OrdinalUpper(string text)
    {
        var result = "";
        for (int i = 0; i < JsRuntime.StringLength(text);)
        {
            string scalar = JsRuntime.ScalarAt(text, i);
            string upper = JsRuntime.ToUpperCase(scalar);
            // Ordinal comparison never expands a character into multiple
            // characters and keeps non-ASCII scalars distinct from ASCII.
            if (JsRuntime.StringLength(scalar) != JsRuntime.StringLength(upper) ||
                JsRuntime.StringCharCodeAt(scalar, 0) >= 128 && JsRuntime.StringCharCodeAt(upper, 0) < 128)
                upper = scalar;
            result = JsRuntime.Concat2(result, upper);
            i += JsRuntime.StringLength(scalar);
        }
        return result;
    }

    [Jazor(Op.Import, "instance bool System.String::Contains(string, System.StringComparison)",
        DifferentialCase = "language:audit/text/StringOrdinal.cs")]
    public static bool ContainsComparison(string text, string value, int comparison)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(value)) throw new ArgumentNullException("value");
        if (comparison == (int)StringComparison.Ordinal) return JsRuntime.Includes(text, value);
        if (comparison == (int)StringComparison.OrdinalIgnoreCase) return JsRuntime.Includes(OrdinalUpper(text), OrdinalUpper(value));
        if (comparison < 0 || comparison > (int)StringComparison.OrdinalIgnoreCase)
            throw new ArgumentException("Invalid comparison type.");
        throw new NotSupportedException("Culture-sensitive string search.");
    }
}
