using SharpJs.Web;

[Chunk("array-storage.js")]
public static class ArrayStorage
{
    private enum Pair : ushort { Field = 0x3456 }
    private struct Cell { public int Value; }
    private sealed class Entry { public int Value; }

    public static int Field(int mode)
    {
        Cell[] cells = [new Cell { Value = 12 }, new Cell { Value = 31 }];
        if (mode == 1)
        {
            ref var live = ref cells[0];
            live.Value = 4;
        }
        int result = 0;
        foreach (var cell in cells)
            result += cell.Value;
        var copy = cells[mode == 2 ? 2 : 0];
        copy.Value++;
        return result * 100 + cells[0].Value;
    }

    public static int Bounds(int mode)
    {
        Array array = mode switch
        {
            0 => new int[2, 3],
            1 => new long[0, 4],
            2 => new byte[0],
            _ => new byte[5]
        };
        int dimension = mode < 4 ? 0 : mode - 5;
        if (mode == 6) return array.GetUpperBound(dimension);
        return array.Length * 1000 + array.Rank * 100 + 10 * array.GetLowerBound(dimension) +
            array.GetUpperBound(dimension) + (array.Rank > 1 ? array.GetUpperBound(1) : 0);
    }

    public static int Copy(int mode)
    {
        int[] values = [1, 3, 7];
        int[] destination = new int[5];
        switch (mode)
        {
            case 0:
                values.CopyTo(destination, 2);
                return destination[2] * 100 + destination[3] * 10 + destination[4];
            case 1:
                Cell[] cells = [new Cell { Value = 9 }];
                var other = (Cell[])cells.Clone();
                other[0].Value++;
                return cells[0].Value * 100 + other[0].Value;
            case 2:
                int[,] source = new int[2, 3];
                source[1, 2] = 7;
                var clone = (int[,])source.Clone();
                clone[1, 2]++;
                return source[1, 2] * 100 + clone[1, 2] + clone.GetLength(0);
            case 3:
                Entry[] entries = [new Entry { Value = 4 }];
                var copy = (Entry[])entries.Clone();
                copy[0].Value++;
                copy[0] = new Entry { Value = 3 };
                return entries[0].Value * 10 + copy[0].Value;
            case 4: values.CopyTo(new int[1, 3], 0); break;
            case 5: new int[1, 3].CopyTo(destination, 0); break;
            case 6: values.CopyTo(null!, 0); break;
            case 7: values.CopyTo(destination, 3); break;
            case 8: values.CopyTo(destination, -1); break;
        }
        return -1;
    }

    public static string Bytes(int mode)
    {
        byte[] bytes = [1, 2, 3, 4, 5, 6];
        switch (mode)
        {
            case 0: Buffer.BlockCopy(bytes, 0, bytes, 2, 4); break;
            case 1: Buffer.BlockCopy(bytes, 1, bytes, 0, 4); break;
            case 2: Buffer.BlockCopy(new[] { '中', 'B' }, 1, bytes, 2, 3); break;
            case 3:
                long[] wide = [0x123456789A, -2];
                Buffer.BlockCopy(bytes, 1, wide, 3, 3);
                Buffer.BlockCopy(wide, 2, bytes, 0, 6);
                return wide[0] + "/" + string.Join(",", bytes);
            case 4:
                var flags = new[] { true, false, true, true };
                Buffer.BlockCopy(flags, 0, flags, 1, 3);
                Buffer.BlockCopy(flags, 0, bytes, 1, 4);
                break;
            case 5: Buffer.BlockCopy(new[] { Pair.Field }, 0, bytes, 2, 2); break;
            case 6: Buffer.BlockCopy(new[] { -0f }, 0, bytes, 1, 4); break;
            case 7:
                var matrix = new short[2, 3];
                Buffer.BlockCopy(bytes, 0, matrix, 5, 6);
                return matrix[0, 2] + "/" + matrix[1, 0] + "/" + matrix[1, 2];
            case 8: Buffer.BlockCopy(bytes, 6, bytes, 6, 0); break;
            case 9: Buffer.BlockCopy(bytes, 6, bytes, 5, 1); break;
            case 10: Buffer.BlockCopy(bytes, 0, bytes, int.MaxValue, 1); break;
            case 11: Buffer.BlockCopy(new object[1], -1, bytes, 0, 0); break;
            case 12: Buffer.BlockCopy(bytes, 0, new bool?[1], 0, 0); break;
            case 13: Buffer.BlockCopy(new Cell[2], 0, bytes, 0, 0); break;
            case 14: Buffer.BlockCopy(null!, 0, bytes, 0, 0); break;
            case 15: Buffer.BlockCopy(new string[1], -1, null!, 0, 0); break;
            case 16: Buffer.BlockCopy(bytes, -1, bytes, -1, -1); break;
            case 17: Buffer.BlockCopy(bytes, 0, bytes, -1, -1); break;
            case 18: Buffer.BlockCopy(bytes, 0, bytes, 0, -1); break;
            case 19:
                byte[] tests = [0, 1, 2];
                bool[] bits = new bool[3];
                Buffer.BlockCopy(tests, 0, bits, 0, 3);
                return bits[0] || !bits[1] || !bits[2] ? "wrong" : "ok";
        }
        return string.Join(",", bytes);
    }
}
