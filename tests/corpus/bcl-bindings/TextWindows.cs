using SharpJs.Web;
using System.Buffers;
using System.Globalization;
using System.Text;
using System.Runtime.CompilerServices;

[Chunk("text-windows.js")]
public static class TextWindows
{
    public static int Graphemes(int mode)
    {
        string input = mode switch
        {
            0 => "",
            1 => "A\u030aB",
            2 => "😀笑",
            3 => "👩🏽‍💻!",
            4 => "🇨🇳🇺🇸",
            5 => "a\r\nb",
            6 => "a\ud800x",
            7 => "\u0301\u0302z",
            8 => "각각",
            9 => "\0\0a",
            _ => null!
        };
        var indices = StringInfo.ParseCombiningCharacters(input);
        var info = new StringInfo(input);
        int result = info.LengthInTextElements;
        foreach (int index in indices) result = result * 10 + index;
        return result;
    }

    public static int CharCase(int value) => (char.ToUpperInvariant((char)value) << 16) | char.ToLowerInvariant((char)value);

    public static int SliceComparison(string? a, int startA, string? b, int startB, int length, int mode) => mode == -1
        ? string.CompareOrdinal(a, startA, b, startB, length)
        : string.Compare(a, startA, b, startB, length, (StringComparison)mode);

    public static int Pinnable(string? text)
    {
        ref readonly char first = ref text!.GetPinnableReference();
        return Unsafe.IsNullRef(ref Unsafe.AsRef(in first)) ? -1 : first;
    }

    public static string Lower(int mode)
    {
        char[] data = "_AİΩX____".ToCharArray();
        ReadOnlySpan<char> input = data.AsSpan(1, mode == 4 ? 0 : 4);
        var output = mode switch
        {
            1 => data.AsSpan(1, 4),
            2 => data.AsSpan(0, 3),
            3 => data.AsSpan(5, 3),
            _ => data.AsSpan(5)
        };
        return input.ToLowerInvariant(output) + "/" + new string(data);
    }

    public static int Compare(int mode)
    {
        ReadOnlySpan<char> input = "_A😃b_".ToCharArray().AsSpan(1, 4);
        var comparison = (StringComparison)mode;
        return (input.Equals("a😃B", comparison) ? 10000 : 0) +
            (input.StartsWith("A", comparison) ? 1000 : 0) + (input.EndsWith("B", comparison) ? 100 : 0) +
            input.IndexOf("😃", comparison) * 10 + input[3].CompareTo('Z');
    }

    public static int Search(int mode)
    {
        char[] items = ['!', '\ude03', 'X', 'X', '!'];
        var values = SearchValues.Create(items.AsSpan(1, mode == 1 ? 0 : 3));
        items[1] = 'a';
        ReadOnlySpan<char> span = mode == 2 ? default : mode == 3 ?
            "aXXXa".ToCharArray().AsSpan(1, 3) : "Xa😃X!".AsSpan(1, 4);
        if (mode == 4) return span.IndexOfAny((SearchValues<char>)null!);
        return (values.Contains('\ude03') ? 100000 : 0) + (span.ContainsAny(values) ? 10000 : 0) +
            (span.ContainsAnyExcept(values) ? 1000 : 0) + 100 * span.IndexOfAny(values) +
            10 * span.IndexOfAnyExcept(values) + span.LastIndexOfAny(values);
    }

    public static int Alias(int value)
    {
        var visible = new ReadOnlySpan<int>(in value);
        Span<int> writable = new(ref value);
        value++;
        int initial = visible[0];
        writable[0] += 4;
        ref int origin = ref System.Runtime.InteropServices.MemoryMarshal.GetReference(writable);
        if (!Unsafe.AreSame(ref origin, ref value)) return -1;
        return initial * 100 + visible[0] * 10 + value;
    }

    public static bool AddressIdentity(int value)
    {
        int copy = value;
        Span<int> view = new(ref copy);
        return Unsafe.AreSame(ref view[0], ref copy) && Unsafe.ByteOffset(ref copy, ref view[0]) == 0 &&
            !Unsafe.AreSame(ref copy, ref value) && IndependentFrame(ref value, value, 3);
    }

    private static bool IndependentFrame(ref int caller, int value, int depth)
    {
        if (Unsafe.AreSame(ref caller, ref value)) return false;
        return depth == 0 || IndependentFrame(ref value, value, depth - 1);
    }

    public static bool LoopAddress(int value)
    {
        scoped Span<int> previous = default;
        for (int i = 0; i < 3; i++)
        {
            Span<int> current = new(ref value);
            if (i > 0 && !Unsafe.AreSame(ref previous[0], ref current[0])) return false;
            previous = current;
        }
        return true;
    }

    public static string Concat()
    {
        ReadOnlySpan<char> x = "x";
        var y = "y_".AsSpan(0, 1);
        IEnumerable<string?> parts = new List<string?> { "a", null, "b" };
        return string.Concat(parts) + "/" + string.Concat(x, y) + "/" + string.Concat(y, x, y) +
            "/" + string.Concat(x, x, y, y);
    }

    public static string Characters(bool empty)
    {
        string input = "a😃 b";
        char[] data = input.ToCharArray();
        data[0] = 'x';
        char[] keys = empty ? [] : ['\ude03', 'b'];
        return input + "/" + new string(data) + "/" + input.IndexOfAny(keys);
    }

    public static string Insert(int index, string? text) => "a😃".Insert(index, text!);

    public static string Copy(int count)
    {
        char[] data = ['_', '_', '_', '_', '_'];
        "ZLO".CopyTo(data.AsSpan(1));
        "abcde".CopyTo(2, data, 2, count);
        return new string(data);
    }

    public static string Normalize(int mode) =>
        (mode == -1 ? "a\ud800" : "é😃①").Normalize(mode == -1 ? NormalizationForm.FormC : (NormalizationForm)mode);

    public static string Trim(bool blank)
    {
        char[] keys = blank ? [] : [' ', 'X'];
        string input = " XabcXX ";
        return input.Trim(keys) + "/" + input.TrimEnd(keys) + "/" + input.TrimEnd().TrimEnd('X') + "/" + "q\u0085".TrimEnd();
    }

    public static bool Hash(string value) =>
        value.GetHashCode(StringComparison.Ordinal) == new string(value.ToCharArray()).GetHashCode(StringComparison.Ordinal) &&
        value.GetHashCode(StringComparison.OrdinalIgnoreCase) == value.ToUpperInvariant().GetHashCode(StringComparison.OrdinalIgnoreCase);

    public static bool SpanHash(int mode)
    {
        string text = mode switch { 0 => "", 1 => "aB\0d", 2 => "字😀", _ => "abc" };
        var slice = ("-" + text + "+").AsSpan(1, text.Length);
        return string.GetHashCode(slice) == text.GetHashCode(StringComparison.Ordinal) &&
            string.GetHashCode(slice, StringComparison.OrdinalIgnoreCase) == text.GetHashCode(StringComparison.OrdinalIgnoreCase) &&
            string.GetHashCode(text.ToCharArray().AsSpan()) == string.GetHashCode(slice);
    }

    public static string Builder(int count, int index)
    {
        var buffer = new StringBuilder("a").Append('x', count).Append("😃yz");
        return buffer[index].ToString() + "/" + buffer.ToString(1, count + 2);
    }

    public static string Capacity(int capacity)
    {
        var builder = capacity < 0 ? new StringBuilder("1234567890123456789012345") : new StringBuilder(capacity);
        int initial = builder.Capacity;
        char[] buffer = "_abc😃_".ToCharArray();
        builder.Append(buffer.AsSpan(1, 5)).Append(default(ReadOnlySpan<char>));
        buffer[1] = 'X';
        int afterSpan = builder.Capacity;
        builder.Append(uint.MaxValue).Append('z').Append(-1);
        var text = builder.ToString();
        int size = builder.Capacity;
        builder.Clear();
        return initial + "/" + afterSpan + "/" + text + "/" + size + "/" + builder.Capacity + "/" + builder.Length;
    }

    public static int LargeBuilder(int count)
    {
        var builder = new StringBuilder(10000).Append('x', count);
        return builder.Capacity;
    }

    public static string Encode(int offset)
    {
        var data = new byte[6];
        var count = Encoding.UTF8.GetBytes("X中!", 1, 2, data, offset);
        return count + "/" + data[0] + "/" + Encoding.UTF8.GetString(data, offset, count);
    }
}
