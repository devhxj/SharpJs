using static System.Math;
using Coordinate = (int X, int Y);

namespace SyntaxCases;

public static class Expressions
{
    /* All fixed-width numeric keywords, native integers and Unicode identifiers. */
    public static decimal Numbers(sbyte a, short b, ushort c, uint d, long e, ulong f,
        float g, double h, decimal i, nint j, nuint k)
    {
        decimal 总计 = a + b + c + d + e + (decimal)f + (decimal)g + (decimal)h;
        return 总计 + i + j + k;
    }

    public static int Arithmetic(int x, int y)
    {
        int n = (x + y - 1) * 2 / y % 11;
        n = (~n ^ y) & (x | y);
        n += +x;
        n -= -y;
        n *= 2;
        n /= 2;
        n %= 100;
        n &= 7;
        n |= 2;
        n ^= 3;
        n <<= 2;
        n >>= 1;
        n >>>= 1;
        ++n;
        n--;
        --n;
        n++;
        return ((n << 2) >> 1) >>> 1;
    }

    public static bool Run()
    {
        int x = 2, y = 3;
        bool ordered = x != y && x <= y && y >= x && y > x && x < y;
        int[,] grid = new int[1, 2] { { 12, 30 } };
        int[][] jagged = new int[1][] { new[] { 4, 5 } };
        int[] terms = [grid[0, 0], grid[0, 1]];
        int[] slice = terms[0..^1];
        Coordinate p = (X: slice[0], Y: terms[^1]);
        int? number = default;
        number ??= p.X + p.Y;
        int zero = default(int);
        var a = new { Total = number ?? zero };
        var b = a with { Total = a.Total + 1 };
        Dictionary<int, int> map = new() { { 0, 12 }, { 1, 30 } };
        var more = new Dictionary<int, int> { [0] = 42 };
        object boxed = "42";
        string? text = boxed as string;
        var item = new Row(1);
        item?[0] = 42;
        return Numbers(-1, 1, 1, 2U, 3L, 4UL, 5f, 6d, 7m, 8, 6) == 42 && ordered && !(x == y || false) && boxed is string &&
            text?.Length == 2 && item?[0] == 42 && a.Total == 42 && b.Total == 43 &&
            (p.X, p.Y) == (12, 30) && jagged[0][1] == 5 && Abs(map.Values.Sum()) == more[0] &&
            checked(number!.Value + 1) == 43 && unchecked((byte)258) == 2 &&
            Arithmetic(x, y) == 4 && typeof(Dictionary<,>).IsGenericTypeDefinition &&
            nameof(Dictionary<,>) == "Dictionary";
    }
}
