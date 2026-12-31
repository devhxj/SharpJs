using SharpJs.Web;
using System.Text;
using System.Runtime.CompilerServices;

[Chunk("text-windows.js")]
public static class TextWindows
{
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

    public static string Builder(int count, int index)
    {
        var buffer = new StringBuilder("a").Append('x', count).Append("😃yz");
        return buffer[index].ToString() + "/" + buffer.ToString(1, count + 2);
    }

    public static string Encode(int offset)
    {
        var data = new byte[6];
        var count = Encoding.UTF8.GetBytes("X中!", 1, 2, data, offset);
        return count + "/" + data[0] + "/" + Encoding.UTF8.GetString(data, offset, count);
    }
}
