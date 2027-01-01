using System.Globalization;
using System.Text;
using SharpJs.Web;

[Chunk("boxed-conversions.js")]
public static class BoxedConversions
{
    private enum Bits : uint { High = 0x80000000, Zero = 0 }
    private sealed class Rank : IComparable
    {
        int IComparable.CompareTo(object? value) => 42;
        public override string ToString() => "rank";
    }

    public static int Compare(int mode)
    {
        (object left, object? right) pair = mode switch
        {
            0 => ((byte)8, (byte)32),
            1 => (uint.MaxValue, 4u),
            2 => (Bits.High, Bits.Zero),
            3 => (new Rank(), "unused"),
            4 => (2.00m, 2m),
            5 => (new DateTime(2025, 1, 1), new DateTime(2025, 6, 1)),
            6 => (new Rune('a'), 1),
            7 => (TimeSpan.Zero, -1),
            8 => ("apple", "Banana"),
            9 => (double.NaN, -3d),
            10 => (3L, null),
            _ => (Bits.High, 1u)
        };
        if (pair.left is not IComparable comparable) return 99;
        try { return comparable.CompareTo(pair.right); }
        catch (ArgumentException) { return 77; }
    }

    public static string Text()
    {
        var culture = CultureInfo.InvariantCulture;
        object?[] values = [null, true, 3, -12L, "text", 'A', Bits.High, 1.20m, new DateTime(2025, 6, 12), new Rank()];
        string result = "";
        foreach (object? value in values) result += Convert.ToString(value, culture) + "/";
        return result;
    }

    public static string Number(int mode)
    {
        object? source = mode switch
        {
            0 => int.MinValue,
            1 => uint.MaxValue,
            2 => ulong.MaxValue,
            3 => Bits.High,
            4 => 1.234567891234567d,
            5 => 2.34567891f,
            6 => 1.200m,
            7 => "-3,551.020",
            8 => "bad",
            9 => 'a',
            10 => double.PositiveInfinity,
            11 => 0.00000000000000000000004,
            12 => true,
            13 => new Rank(),
            15 => -0.1,
            16 => -1e-29,
            17 => 1e27,
            18 => 1e29,
            19 => 5.01e-29,
            _ => null
        };
        try { return Convert.ToDecimal(source, CultureInfo.InvariantCulture).ToString(); }
        catch (InvalidCastException) { return "cast"; }
        catch (FormatException) { return "format"; }
        catch (OverflowException) { return "overflow"; }
    }
}
