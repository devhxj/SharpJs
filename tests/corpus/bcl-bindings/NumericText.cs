using System.Globalization;
using SharpJs.Web;

[Chunk("numeric-text.js")]
public static class NumericText
{
    public static string NativeInteger(double value) =>
        double.ConvertToIntegerNative<int>(value) + "/" + float.ConvertToIntegerNative<int>((float)value);

    public static int Integer(string text) => int.Parse(text, CultureInfo.InvariantCulture);
    public static int StyledInteger(string text, int style) =>
        int.Parse(text, (NumberStyles)style, CultureInfo.InvariantCulture);
    public static long WideInteger(string text) => long.Parse(text, CultureInfo.InvariantCulture);

    public static bool RandomRange(int bound)
    {
        var local = new Random();
        for (int i = 0; i < 16; i++)
        {
            int a = local.Next(bound);
            int b = Random.Shared.Next(bound);
            if (bound == 0 ? a != 0 || b != 0 : a < 0 || a >= bound || b < 0 || b >= bound) return false;
        }
        return true;
    }

    public static int SeededRandom(int seed)
    {
        var random = new Random(seed);
        return random.Next(999) * 1000 + random.Next(999);
    }

    public static string Defaults(uint u, float f, double d)
    {
        var culture = CultureInfo.InvariantCulture;
        return u.ToString(culture) + "/" + f.ToString(culture) + "/" + d.ToString(culture);
    }

    public static string Format(double value, string spec)
    {
        var culture = CultureInfo.InvariantCulture;
        return ((float)value).ToString(spec, culture) + "/" + value.ToString(spec, culture) +
            "/" + value.ToString(spec) + "/" + (-15).ToString("x4", culture);
    }

    public static string GroupInteger(int value) =>
        value.ToString("N0", CultureInfo.InvariantCulture) + "/" + value.ToString("n")
        + "/" + value.ToString("N4") + "/" + value.ToString("F2");

    public static string FormattedLabels(int index, double amount) =>
        $"[{index:00}] {amount:C0}" + "/" + index.ToString("0000", CultureInfo.InvariantCulture)
        + "/" + index.ToString("c", CultureInfo.InvariantCulture);

    public static string Buffer(int size)
    {
        char[] data = ['a', 'b', 'c', 'd', 'e', 'f'];
        Span<char> output = data.AsSpan(1, size);
        bool first = 1234.TryFormat(output, out var written, "D", CultureInfo.InvariantCulture);
        string text = (first ? "ok" : "no") + written + new string(data);
        ((byte)255).TryFormat(output, out written, "X");
        text += written + new string(data);
        ((ushort)513).TryFormat(output, out written, default);
        return text + written + new string(data);
    }

    public static string Interpolate(double value)
    {
        var handler = new System.Runtime.CompilerServices.DefaultInterpolatedStringHandler(1, 1, CultureInfo.InvariantCulture, stackalloc char[8]);
        handler.AppendLiteral("=");
        handler.AppendFormatted(value, "0.##");
        return handler.ToStringAndClear();
    }

    public static bool Vector()
    {
        // CoreCLR 的向量宽度由处理器决定。验证每个通道的格式和分隔符。
        var a = new System.Numerics.Vector<int>(17);
        var b = new System.Numerics.Vector<float>(0.5f);
        string x = a.ToString("X4", CultureInfo.InvariantCulture);
        string y = b.ToString("F2", CultureInfo.InvariantCulture);
        string hex = "<0011", number = "<0.50";
        for (int i = 1; i < System.Numerics.Vector<int>.Count; i++)
        {
            hex += ", 0011";
            number += ", 0.50";
        }
        return x == hex + ">" && y == number + ">";
    }

    public static bool Native(int left, long right) => new IntPtr(left).Equals(new IntPtr(right));

    public static bool UnsignedNative(uint left, uint right) => ((nuint)left).Equals((nuint)right);

    public static int Quotient(int left, int right)
    {
        var (q, r) = int.DivRem(left, right);
        return q * 100 + r;
    }

    public static float MultiplyAdd(float x, float y, float z) => float.MultiplyAddEstimate(x, y, z);

    public static double Angle(float x)
    {
        int count = 0;
        float Next() { count++; return x; }
        var a = MathF.SinCos(Next());
        var b = float.SinCos(Next());
        return count == 2 && a.Sin == b.Sin && a.Cos == b.Cos ? 10 * a.Sin + b.Cos + MathF.Tan(x) : -1;
    }

    public static string Signed(string? text, int style)
    {
        var culture = CultureInfo.InvariantCulture;
        bool a = int.TryParse(text, (NumberStyles)style, culture, out int i);
        bool b = long.TryParse(text, (NumberStyles)style, culture, out long l);
        return (a ? "i" : "_") + i + (b ? "l" : "_") + l;
    }

    public static string Wide(string text, int style)
    {
        var culture = CultureInfo.InvariantCulture;
        bool a = long.TryParse(text, out long l);
        bool b = ulong.TryParse(text, out ulong u);
        bool c = ulong.TryParse(text, (NumberStyles)style, culture, out ulong x);
        return (a ? "l" : "_") + l + (b ? "u" : "_") + u + (c ? "x" : "_") + x;
    }

    public static string Unsigned(string text, int style)
    {
        bool valid = uint.TryParse(text.AsSpan(1), (NumberStyles)style, CultureInfo.InvariantCulture, out uint value);
        return (valid ? "u" : "_") + value.ToString();
    }

    public static double Float(string text, int style)
    {
        bool a = double.TryParse(text, (NumberStyles)style, null, out double wide);
        bool b = float.TryParse(text.AsSpan(), (NumberStyles)style, CultureInfo.InvariantCulture, out float narrow);
        return (a ? 1 : 0) + (b ? 2 : 0) + wide + narrow;
    }

    public static double Parse(string text) => double.Parse(text.AsSpan(1), NumberStyles.Float, CultureInfo.InvariantCulture);
}
