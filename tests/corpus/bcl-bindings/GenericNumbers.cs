using System.Numerics;
using System.Globalization;
using SharpJs.Web;

[Chunk("generic-numbers.js")]
public static class GenericNumbers
{
    private sealed class ProviderProbe(object? format) : IFormatProvider
    {
        public int Calls;
        public object? GetFormat(Type? type)
        {
            if (type != typeof(NumberFormatInfo)) throw new ArgumentException();
            Calls++;
            return format;
        }
    }

    public static string Provider(int mode)
    {
        var invariant = NumberFormatInfo.InvariantInfo;
        var custom = new NumberFormatInfo { NumberGroupSeparator = "_" };
        var probe = new ProviderProbe(mode == 4 ? "other" : custom);
        if (mode == 11)
        {
            try { invariant.NumberGroupSeparator = "!!"; }
            catch (InvalidOperationException error) { return error.Message; }
            return "writable";
        }
        return mode switch
        {
            0 => ReferenceEquals(invariant, CultureInfo.InvariantCulture.NumberFormat) && invariant.IsReadOnly ? "ok" : "bad",
            1 => NumberFormatInfo.GetInstance(null).NumberGroupSeparator,
            2 => NumberFormatInfo.GetInstance(CultureInfo.InvariantCulture).NumberGroupSeparator,
            3 or 4 => NumberFormatInfo.GetInstance(probe).NumberGroupSeparator + probe.Calls,
            5 => ReferenceEquals(custom, NumberFormatInfo.GetInstance(custom)) ? "ok" : "bad",
            6 => new Vector2(1.5f, 2f).ToString("F1", CultureInfo.InvariantCulture),
            7 => new Vector3(2f, 3f, 4f).ToString(),
            8 => new Vector4(1, 2, 3, 4).ToString("F0", CultureInfo.InvariantCulture),
            9 => ReferenceEquals(invariant, CultureInfo.InvariantCulture.GetFormat(typeof(NumberFormatInfo))) ? "ok" : "bad",
            _ => ((IFormatProvider)CultureInfo.InvariantCulture).GetFormat(typeof(string)) == null ? "ok" : "bad"
        };
    }

    private static bool Negative<T>(T value) where T : INumberBase<T> => T.IsNegative(value);
    private static bool Constants<T>() where T : IFloatingPointIeee754<T> =>
        T.IsNaN(T.NaN) && T.IsNegative(T.NegativeZero) && !T.IsNegative(T.Zero);

    private static T Mix<T>(T x, T y, T fraction) where T : IFloatingPointIeee754<T> => T.Lerp(x, y, fraction);

    private static TTo Saturate<TTo, TFrom>(TFrom value)
        where TTo : INumberBase<TTo> where TFrom : INumberBase<TFrom> => TTo.CreateSaturating(value);

    public static int Saturation(int mode) => mode switch
    {
        0 => int.CreateSaturating((byte)255),
        1 => float.ConvertToInteger<int>(1.75f),
        2 => float.ConvertToInteger<int>(-2.75f),
        3 => float.ConvertToInteger<int>(float.NaN),
        4 => float.ConvertToInteger<int>(float.NegativeInfinity),
        5 => float.ConvertToInteger<int>(float.PositiveInfinity),
        6 => Saturate<int, uint>(uint.MaxValue),
        7 => Saturate<byte, int>(-1),
        8 => Saturate<short, double>(32768.5),
        9 => Saturate<int, long>(-2147485000),
        10 => Saturate<int, int>(-12),
        11 => Saturate<ushort, float>(65534.5f),
        _ => Saturate<sbyte, double>(-220)
    };

    private static double Read(ref int order, int index, double value)
    {
        order = 10 * order + index;
        return value;
    }

    private static T Observe<T>(Func<int, double, T> next) where T : IFloatingPointIeee754<T> =>
        T.Lerp(next(1, 4), next(2, 8), next(3, 0.25));

    public static int Order()
    {
        var order = 0;
        double result = Observe<double>((index, value) => Read(ref order, index, value));
        return result == 5 ? order : -1;
    }

    public static bool Equal(int mode)
    {
        ushort small = 65535;
        uint large = uint.MaxValue;
        return mode switch
        {
            0 => small.Equals((ushort)65535) && !small.Equals((ushort)0),
            1 => large.Equals(0xffffffffu) && !large.Equals(1u),
            2 => Negative(-5L) && !Negative(0) && !Negative(large),
            3 => Negative(-0d) && Negative(-0f) && !Negative(+0d),
            4 => Constants<float>(),
            5 => Constants<double>(),
            6 => Mix(2f, 10f, 0.25f) == 4f,
            7 => Mix(-8d, 4d, 1.5d) == 10d,
            _ => float.IsNaN(Mix(float.PositiveInfinity, 0f, 1f))
        };
    }
}
