using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [ESName("__sjs_decStr")]
    public static string DecimalToString(object? d)
    {
        var x = Deref(d);
        var v = JsRuntime.GetBigInt(x, "v");
        var scale = JsRuntime.GetInt32(x, "s");
        var neg = v < JsBigInt.Zero;
        var digits = JsBigInt.ToText(neg ? -v : v);
        var sign = neg ? "-" : "";
        if (scale == 0) return SharpJs.Web.String.Concat2(sign, digits);
        if (SharpJs.Web.String.Length(digits) <= scale)
        {
            var zeros = JsRuntime.RepeatText("0", scale - SharpJs.Web.String.Length(digits));
            return SharpJs.Web.String.Concat2(sign,
                SharpJs.Web.String.Concat2("0.", SharpJs.Web.String.Concat2(zeros, digits)));
        }
        var split = SharpJs.Web.String.Length(digits) - scale;
        return SharpJs.Web.String.Concat2(sign,
            SharpJs.Web.String.Concat2(JsRuntime.SliceText(digits, 0, split),
                SharpJs.Web.String.Concat2(".", JsRuntime.SliceText(digits, split, scale))));
    }

    [ESName("__sjs_decRoundDrop")]
    private static JsBigInt RoundDecimalDigits(JsBigInt value, int drop)
    {
        if (drop <= 0) return value;
        var neg = value < JsBigInt.Zero;
        var abs = neg ? -value : value;
        var div = JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(drop));
        var q = abs / div;
        var r = abs % div;
        var half = div / JsBigInt.From(2);
        if (r > half || (JsBigInt.Equal(r, half) && JsBigInt.Equal(q & JsBigInt.One, JsBigInt.One)))
            q = q + JsBigInt.One;
        return neg ? -q : q;
    }

    [ESName("__sjs_decMake")]
    public static object? CreateDecimal(object? v, int scale)
    {
        var val = JsRuntime.ToBigInt(v);
        if (scale > 28)
        {
            val = RoundDecimalDigits(val, scale - 28);
            scale = 28;
        }
        while (scale > 0 && (val < -JsBigInt.DecimalMax || val > JsBigInt.DecimalMax))
        {
            val = RoundDecimalDigits(val, 1);
            scale -= 1;
        }
        if (val < -JsBigInt.DecimalMax || val > JsBigInt.DecimalMax)
            ThrowException("System.OverflowException", "Value was either too large or too small for a Decimal.", null);
        if (JsBigInt.Equal(val, JsBigInt.Zero) && scale < 0) scale = 0;
        var result = JsRuntime.NewObject();
        JsRuntime.Set(result, "$type", "System.Decimal");
        JsRuntime.Set(result, "v", val);
        JsRuntime.SetInt32(result, "s", scale);
        JsRuntime.Set(result, "toString", JsRuntime.BindReceiver(new Func<object?, string>(DecimalToString), result));
        return result;
    }

    [ESName("__sjs_decFromParts")]
    public static object? DecimalFromParts(object? lo, object? mid, object? hi, bool isNeg, int scale)
    {
        var loValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(lo));
        var midValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(mid));
        var hiValue = JsRuntime.ToUInt32(JsRuntime.ToNumber(hi));
        var mag = (JsBigInt.From(hiValue) << 64) | (JsBigInt.From(midValue) << 32) | JsBigInt.From(loValue);
        return CreateDecimal(isNeg ? -mag : mag, scale & 255);
    }

    [ESName("__sjs_decFromInt")]
    public static object? DecimalFromInteger(object? x)
    {
        return CreateDecimal(JsRuntime.ToBigInt(x), 0);
    }

    [ESName("__sjs_decAdd")]
    public static object? AddDecimal(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        var s = sa >= sb ? sa : sb;
        var scaledA = av * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sa));
        var scaledB = bv * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sb));
        return CreateDecimal(scaledA + scaledB, s);
    }

    [ESName("__sjs_decSub")]
    public static object? SubtractDecimal(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        var s = sa >= sb ? sa : sb;
        var scaledA = av * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sa));
        var scaledB = bv * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sb));
        return CreateDecimal(scaledA - scaledB, s);
    }

    [ESName("__sjs_decMul")]
    public static object? MultiplyDecimal(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        return CreateDecimal(av * bv, sa + sb);
    }

    [ESName("__sjs_decDiv")]
    public static object? DivideDecimal(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        if (JsBigInt.Equal(bv, JsBigInt.Zero))
            ThrowException("System.DivideByZeroException", "Attempted to divide by zero.", null);
        if (JsBigInt.Equal(av, JsBigInt.Zero)) return CreateDecimal(JsBigInt.Zero, 0);
        var neg = (av < JsBigInt.Zero) != (bv < JsBigInt.Zero);
        var absA = av < JsBigInt.Zero ? -av : av;
        var absB = bv < JsBigInt.Zero ? -bv : bv;
        var s = 28;
        var shift = s + sb - sa;
        JsBigInt q;
        JsBigInt r;
        if (shift >= 0)
        {
            var num = absA * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(shift));
            q = num / absB;
            r = num % absB;
        }
        else
        {
            var den = absB * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(-shift));
            q = absA / den;
            r = absA % den;
        }
        var r2 = r * JsBigInt.From(2);
        if (r2 > absB || (JsBigInt.Equal(r2, absB) && JsBigInt.Equal(q & JsBigInt.One, JsBigInt.One)))
            q = q + JsBigInt.One;
        while (s > 0 && q > JsBigInt.DecimalMax)
        {
            q = RoundDecimalDigits(neg ? -q : q, 1);
            if (q < JsBigInt.Zero) q = -q;
            s -= 1;
        }
        if (q > JsBigInt.DecimalMax)
            ThrowException("System.OverflowException", "Value was either too large or too small for a Decimal.", null);
        while (s > 0 && JsBigInt.Equal(q % JsBigInt.From(10), JsBigInt.Zero))
        {
            q = q / JsBigInt.From(10);
            s -= 1;
        }
        return CreateDecimal(neg ? -q : q, s);
    }

    [ESName("__sjs_decNeg")]
    public static object? NegateDecimal(object? a)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        return CreateDecimal(-av, sa);
    }

    [ESName("__sjs_decCmp")]
    public static int CompareDecimal(object? a, object? b)
    {
        var av = JsRuntime.GetBigInt(a, "v");
        var bv = JsRuntime.GetBigInt(b, "v");
        var sa = JsRuntime.GetInt32(a, "s");
        var sb = JsRuntime.GetInt32(b, "s");
        var s = sa >= sb ? sa : sb;
        var scaledA = av * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sa));
        var scaledB = bv * JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s - sb));
        return scaledA < scaledB ? -1 : (scaledA > scaledB ? 1 : 0);
    }

    [ESName("__sjs_decEq")]
    public static bool DecimalEquals(object? a, object? b)
    {
        return CompareDecimal(a, b) == 0;
    }

    [ESName("__sjs_decNe")]
    public static bool DecimalNotEquals(object? a, object? b)
    {
        return CompareDecimal(a, b) != 0;
    }

    [ESName("__sjs_decLt")]
    public static bool DecimalLessThan(object? a, object? b)
    {
        return CompareDecimal(a, b) < 0;
    }

    [ESName("__sjs_decGt")]
    public static bool DecimalGreaterThan(object? a, object? b)
    {
        return CompareDecimal(a, b) > 0;
    }

    [ESName("__sjs_decLe")]
    public static bool DecimalLessThanOrEqual(object? a, object? b)
    {
        return CompareDecimal(a, b) <= 0;
    }

    [ESName("__sjs_decGe")]
    public static bool DecimalGreaterThanOrEqual(object? a, object? b)
    {
        return CompareDecimal(a, b) >= 0;
    }

    [ESName("__sjs_decFromU32")]
    public static object? DecimalFromUInt32(object? x)
    {
        var value = JsRuntime.ToUInt32(JsRuntime.ToNumber(x));
        return CreateDecimal(JsBigInt.From(value), 0);
    }

    [ESName("__sjs_decFromU64")]
    public static object? DecimalFromUInt64(JsBigInt x)
    {
        return CreateDecimal(JsBigInt.AsUintN(64, x), 0);
    }

    [ESName("__sjs_decToI32")]
    public static int DecimalToInt32(object? d)
    {
        var v = JsRuntime.GetBigInt(d, "v");
        var s = JsRuntime.GetInt32(d, "s");
        var t = v / JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s));
        if (t < JsBigInt.From(-2147483648) || t > JsBigInt.From(2147483647))
            ThrowException("System.OverflowException", "Value was either too large or too small for an Int32.", null);
        return JsRuntime.ToInt32(JsBigInt.ToNumber(t));
    }

    [ESName("__sjs_decToI64")]
    public static JsBigInt DecimalToInt64(object? d)
    {
        var v = JsRuntime.GetBigInt(d, "v");
        var s = JsRuntime.GetInt32(d, "s");
        var t = v / JsBigInt.Pow(JsBigInt.From(10), JsBigInt.From(s));
        if (t < JsBigInt.Int64Min || t > JsBigInt.Int64Max)
            ThrowException("System.OverflowException", "Value was either too large or too small for an Int64.", null);
        return JsBigInt.AsIntN(64, t);
    }

    [ESName("__sjs_decToF64")]
    public static double DecimalToDouble(object? d)
    {
        return JsRuntime.ToNumber(DecimalToString(d));
    }
}
