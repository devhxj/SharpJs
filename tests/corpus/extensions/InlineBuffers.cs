using System.Runtime.CompilerServices;
using SharpJs.Web;

[InlineArray(3)]
internal struct Triple<T>
{
    private T _element0;
}

[InlineArray(5)]
internal struct TaggedBuffer<TTag, TElement>
{
    private TElement _element0;
}

[InlineArray(4)]
internal struct FourNumbers
{
    private int _element0;
}

[InlineArray(2)]
internal struct PointBuffer
{
    private Point _element0;
}

internal struct Point
{
    public int X;
}

[ESModule("buffers.js")]
public static class InlineBuffers
{
    public static int FirstAndLast()
    {
        FourNumbers values = default;
        values[0] = 20;
        values[3] = 22;
        return values[0] + values[1] + values[^1];
    }

    public static int Window(int index)
    {
        Triple<int> values = default;
        Span<int> span = values;
        values[index] = 7;
        return span.Length * 10 + span[0] + span[1] + span[2];
    }

    public static bool Defaults()
    {
        Triple<string?> words = default;
        Triple<long> numbers = default;
        return words[1] is null && numbers[0] == 0L && numbers[2] == 0L;
    }

    public static int IndependentCopy()
    {
        Triple<int> original = default;
        original[0] = 4;
        original[2] = 2;
        var copy = original;
        copy[0] = 9;
        return original[0] * 10 + copy[2];
    }

    public static int StructElementsAreIndependent()
    {
        PointBuffer original = default;
        original[0].X = 4;
        original[1].X = 2;
        var copy = original;
        copy[0].X = 9;
        return original[0].X * 10 + copy[1].X;
    }

    private static int Read(in FourNumbers values) => values[0] + values[2];

    public static int ReadOnlyReferences()
    {
        FourNumbers values = default;
        values[0] = 40;
        values[2] = 2;
        return Read(in values);
    }

    public static bool GenericDefaults()
    {
        TaggedBuffer<string, long> numbers = default;
        TaggedBuffer<long, string?> words = default;
        return numbers[^1] == 0L && words[0] is null;
    }

    public static int CollectionExpressions(int start, string word)
    {
        Span<int> values = [start, start + 1, start + 2];
        ReadOnlySpan<string> words = [word, "end"];
        values[1] += words[0].Length;
        return values[0] * 100 + values[1] * 10 + values[2];
    }

    public static int RepeatedCopy()
    {
        PointBuffer source = default;
        source[0].X = 4;
        var first = source;
        first[0].X = 2;
        var second = first;
        second[0].X = 9;
        return source[0].X * 100 + first[0].X * 10 + second[0].X;
    }

    public static int NestedCopy()
    {
        Triple<PointBuffer> rows = default;
        rows[0][1].X = 4;
        var copy = rows;
        copy[0][1].X = 2;
        return rows[0][1].X * 100 + copy[0][1].X * 10 + rows[1][1].X;
    }
}
