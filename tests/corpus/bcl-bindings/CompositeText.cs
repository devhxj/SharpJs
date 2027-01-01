using System.Globalization;
using SharpJs.Web;

[Chunk("composite-text.js")]
public static class CompositeText
{
    private sealed class CustomText : FormattableString
    {
        public override int ArgumentCount => 0;
        public override string Format => "custom";
        public override object?[] GetArguments() => [];
        public override object? GetArgument(int index) => throw new IndexOutOfRangeException();
        public override string ToString(IFormatProvider? formatProvider) =>
            formatProvider == CultureInfo.InvariantCulture ? "invariant" : "other";
    }

    private static string Print(FormattableString text) => FormattableString.Invariant(text);

    public static string Delayed(int mode)
    {
        if (mode == 0) return Print(new CustomText());
        if (mode == 1) return Print(null!);
        if (mode == 2) return Print($"{{{16:X2}}} {2,4:D3}");
        if (mode == 6) return string.Format(CultureInfo.InvariantCulture, "{0}", (object?[])null!);
        if (mode == 7) return string.Format(CultureInfo.InvariantCulture, (string)null!, (object?[])null!);
        object?[] args = ["before"];
        FormattableString text = System.Runtime.CompilerServices.FormattableStringFactory.Create("{0}", args);
        string first = Print(text);
        args[0] = "after";
        if (mode == 3) return first + "/" + Print(text) + "/" + text.Format;
        if (mode == 4) return text.ArgumentCount + "/" + text.GetArgument(0) + "/" + ReferenceEquals(args, text.GetArguments());
        return (string)text.GetArgument(1)!;
    }

    public static bool Culture()
    {
        object invariant = CultureInfo.InvariantCulture;
        object current = CultureInfo.CurrentUICulture;
        return invariant is IFormatProvider && current is IFormatProvider && current is CultureInfo &&
            ReferenceEquals(invariant, CultureInfo.InvariantCulture) && CultureInfo.InvariantCulture.Name == "";
    }

    private sealed class Counter : IFormattable
    {
        private int _count;
        public string ToString(string? format, IFormatProvider? provider) =>
            format + "/" + (++_count) + "/" + (provider == CultureInfo.InvariantCulture ? "yes" : "no");
        public override string ToString() => "ordinary";
    }

    private enum Direction { East, West }

    private struct Number(int value)
    {
        private int _value = value;
        public override string ToString() => "#" + ++_value;
        public readonly int Read() => _value;
    }

    private sealed class Marker(Action touch)
    {
        public override string ToString()
        {
            touch();
            return "M";
        }
    }

    public static string Join(int mode)
    {
        object?[] objects = [null, new Counter(), 'X', Direction.West, true, null];
        var numbers = new[] { new Number(3), new Number(7) };
        int visits = 0;
        IEnumerable<Marker> Items()
        {
            try
            {
                yield return new Marker(() => visits++);
                if (visits != 1) throw new InvalidOperationException();
                yield return new Marker(() => throw new FormatException());
            }
            finally { visits += 10; }
        }
        switch (mode)
        {
            case 0: return string.Join("/", objects);
            case 1:
                objects[1] = new Marker(() => objects[2] = "replaced");
                return string.Join(null, (ReadOnlySpan<object?>)objects.AsSpan(1, 3));
            case 2: return string.Join("|", numbers) + "/" + numbers[0].Read();
            case 3: return string.Join(",", new List<Direction?> { Direction.West, null, Direction.East });
            case 4: return string.Join("_", new[] { 'A', '\0', '中' });
            case 5: return string.Join(null, new[] { 0.5f, 2.25f, -5f });
            case 6: return string.Join("/", (object?[])null!);
            case 7: return string.Join<int>("/", null!);
            case 8: return string.Join("/", new[] { true, false });
            case 9: return string.Join("/", new List<uint> { 1, uint.MaxValue });
            default:
                try { return string.Join("/", Items()); }
                catch (FormatException) { return "closed-" + visits; }
        }
    }

    public static string Format(int mode, string format)
    {
        var culture = CultureInfo.InvariantCulture;
        object?[] values = [0, 2.625, 45, "😃", null, -1];
        return mode switch
        {
            0 => string.Format(culture, format, 42),
            1 => string.Format(culture, format, "word", 3.5),
            2 => string.Format(culture, format, (byte)13, (byte)255, (byte)0),
            3 => string.Format(culture, format, (ReadOnlySpan<object?>)values.AsSpan(1, 4)),
            4 => string.Format(format, "text"),
            5 => string.Format(format, 2, 3),
            _ => string.Format(culture, format, new Counter())
        };
    }
}
