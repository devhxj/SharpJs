using System.Numerics;
using System.Runtime.InteropServices;
using SharpJs.Web;

[Chunk("pointer-storage.js")]
public static unsafe class PointerStorage
{
    private struct Pair(int x, int y)
    {
        public int X = x;
        public int Y = y;
    }

    private static int Total(ReadOnlySpan<Pair> data) => data[0].X * 10 + data[^1].Y;

    public static int Scalar(int mode)
    {
        int value = 7;
        int* address = mode == 1 ? &mode : &value;
        *address += 5;
        if (mode == 2) value = 19;
        return *address * 100 + value * 10 + mode;
    }

    private sealed class Holder { public int Field = 0x10203040; }

    private static int Overwrite(ref int value)
    {
        fixed (int* pointer = &value)
        {
            ((byte*)pointer)[1] = 0x71;
            return value ^ *pointer;
        }
    }

    public static int Pin(int mode)
    {
        var holder = new Holder();
        if (mode == 0) return Overwrite(ref holder.Field) + holder.Field;
        int local = 0x20304050;
        if (mode == 1) return Overwrite(ref local) + local;
        fixed (int* first = &holder.Field)
        {
            if (mode == 2)
            {
                holder.Field = 0x12345678;
                ((byte*)first)[2] = 0x41;
                return holder.Field;
            }
            fixed (int* second = &holder.Field)
            {
                *second = 37;
                return first == second ? *first : -1;
            }
        }
    }

    private static int calls;
    private static int Next(int count) => count + calls++;

    public static int Buffer(int count)
    {
        calls = 0;
        Span<Pair> data = stackalloc Pair[Next(count)];
        if (!data.IsEmpty)
        {
            data[0] = new Pair(7, 3);
            data[^1].Y = 5;
        }
        return calls * 1000 + data.Length * 100 + (data.IsEmpty ? 0 : Total(data));
    }

    public static int Access(int mode)
    {
        Pair[] data = [new(1, 2), new(3, 4), new(5, 6)];
        if (mode == 0)
        {
            Span<Pair> area = stackalloc Pair[1];
            area[0] = data[1];
            data[1].X = 9;
            return Total(area);
        }
        if (mode == 1)
        {
            var scratch = stackalloc Pair[2];
            scratch[0] = data[0];
            scratch[1] = data[2];
            return Total(new ReadOnlySpan<Pair>(scratch, 2));
        }
        if (mode == 2)
        {
            Vector2[] points = [new(1, 2), new(3, 4)];
            fixed (Vector2* first = points.AsSpan(1))
            {
                var copy = *first;
                points[1].X = 5;
                return (int)(copy.X * 100 + (*first).X * 10 + copy.Y);
            }
        }
        if (mode == 3)
        {
            fixed (Pair* empty = Array.Empty<Pair>()) return empty == null ? 1 : 0;
        }
        if (mode == 4)
        {
            var area = stackalloc Pair[2];
            area[1] = data[1];
            area[1].Y += 8;
            return area[1].Y;
        }
        ref int field = ref data[1].Y;
        fixed (Pair* first = data)
        {
            switch (mode)
            {
                case 5:
                    var copy = first[1];
                    field = 7;
                    return first[1].Y * 10 + copy.Y;
                case 6:
                    first[1] = new Pair(8, 9);
                    return field * 100 + data[1].X * 10 + data[2].Y;
                case 7:
                    ((int*)first)[3] = 32;
                    return field + data[1].X;
                case 8:
                    fixed (Pair* next = &data[1]) return next == first + 1 ? next->X : -1;
                case 9:
                    var view = new Span<Pair>(first + 1, 2);
                    view[0].Y = 31;
                    return field;
                case 10:
                    first[1].X = 23;
                    return data[1].X * 10 + field;
                case 11:
                    int* address = &first[1].Y;
                    *address = 21;
                    return field;
                case 12:
                    var bytes = MemoryMarshal.AsBytes(data.AsSpan());
                    fixed (byte* body = bytes) return body == (byte*)first ? body[4] : -1;
                default:
                    first[1] = default;
                    return field + data[1].X;
            }
        }
    }
}
