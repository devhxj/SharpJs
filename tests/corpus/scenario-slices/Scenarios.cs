using SharpJs.Web;

[ESModule("scenario-slices.js")]
public static class SliceCases
{
    public static string Text(string value, int start, int count)
        => new string(value.AsSpan(start, count));

    public static int ArrayWindow(int size, int start, int count)
    {
        var data = new int[size];
        for (var i = 0; i < size; i++) data[i] = 7 + 3 * i;
        var window = new ReadOnlySpan<int>(data, start, count);
        var total = 0;
        for (var i = 0; i < window.Length; i++) total += window[i];
        return total;
    }

    public static int Offset(int value, bool fromEnd, int size)
        => new Index(value, fromEnd).GetOffset(size);

    public static int SharedSlice(int start, int length)
    {
        int[] data = [2, 3, 5];
        var slice = data.AsSpan(start, length);
        if (!slice.IsEmpty) slice[0] = 17;
        return data[1] + slice.Length;
    }

    public static int RangeCopy(int size, int start, int back)
    {
        var array = new int[size];
        for (var i = 0; i < size; i++) array[i] = i + 1;
        var copy = array[start..^back];
        if (copy.Length == 0) return 0;
        var before = copy[0];
        copy[0] = -1;
        return array[start] * 10000 + before * 100 + copy.Length;
    }
}
