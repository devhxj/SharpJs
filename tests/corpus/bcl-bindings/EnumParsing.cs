using SharpJs.Web;

[Chunk("enum-parsing.js")]
public static class EnumParsing
{
    private enum Code : sbyte { Left = 1, First = 1, Right = 2, Étage = 4, High = -128 }
    private enum Other : byte { Left = 16, High = 128 }
    private enum Wide : long { Upper = 1L << 40, Low = 2 }

    public static bool Defined(int number) => Enum.IsDefined((Code)number);

    public static int Parse(string? text) => (int)Enum.Parse<Code>(text!);

    public static long ParseCase(string text, bool ignoreCase) => (long)Enum.Parse<Wide>(text, ignoreCase);

    public static int TryExact(string? text)
    {
        var value = Other.Left;
        return Enum.TryParse(text, out value) ? (int)value : (int)value - 1;
    }

    public static int Compare(int mode) => mode switch
    {
        0 => Code.High.CompareTo(Code.First),
        1 => Other.High.CompareTo(Other.Left),
        2 => Wide.Upper.CompareTo(Wide.Low),
        3 => Code.Left.CompareTo(Code.First),
        4 => Code.Left.CompareTo(null),
        _ => Code.High.CompareTo(Other.High)
    };

    public static string Text(string? text, bool ignoreCase)
    {
        var code = Code.Right;
        var ok = Enum.TryParse(text, ignoreCase, out code);
        return (ok ? "yes/" : "no/") + (int)code;
    }

    public static int Distinct(string text) =>
        (Enum.TryParse<Code>(text, false, out var a) ? (int)a : -1000) * 1000 +
        (Enum.TryParse<Other>(text, false, out var b) ? (int)b : -1000);

    public static long Mask(string text) => Enum.TryParse<Wide>(text, true, out var bits) ? (long)bits : -1L;

    public static int NonEnum(string? text)
    {
        int result = 42;
        Enum.TryParse(text, false, out result);
        return result;
    }
}
