using SharpJs.Web;

[Chunk("array-ordering.js")]
public static class ArrayOrdering
{
    private readonly struct Reverse : IComparer<int>
    {
        int IComparer<int>.Compare(int a, int b) => b.CompareTo(a);
        public int Compare(int a, int b) => throw new FormatException();
    }

    private sealed class ByRemainder(int divisor) : IComparer<int>
    {
        public int Compare(int a, int b) => (a % divisor).CompareTo(b % divisor);
    }

    private struct Row(int key) : IComparable<Row>
    {
        public int Key = key;
        int IComparable<Row>.CompareTo(Row other)
        {
            int result = Key.CompareTo(other.Key);
            Key = -1;
            return result;
        }
        public readonly int CompareTo(Row other) => throw new ArgumentException();
    }

    public static int Flip(int mode)
    {
        int[] numbers = [1, 2, 3, 4, 5, 6];
        switch (mode)
        {
            case 0: Array.Reverse(numbers, 1, 4); break;
            case 1: numbers.AsSpan(1, 3).Reverse(); break;
            case 2: Array.Reverse(numbers); break;
            case 3: Array.Reverse(numbers, 6, 0); break;
            case 4: Array.Reverse(numbers, 2, 5); break;
            case 5: Array.Reverse(numbers, -1, 0); break;
            case 6: Array.Reverse(numbers, 1, -1); break;
            case 7: Array.Reverse<int>(null!, 0, 0); break;
            case 8:
                Row[] rows = [new(1), new(2), new(3)];
                ref Row start = ref rows[0];
                rows.AsSpan().Reverse();
                start.Key += 2;
                return rows[0].Key * 100 + rows[1].Key * 10 + rows[2].Key;
            case 9:
                object[] references = [new object(), new object()];
                var expected = references[0];
                Array.Reverse(references, 0, 2);
                return ReferenceEquals(references[1], expected) ? 1 : 0;
            case 10: default(Span<int>).Reverse(); break;
            default:
                char[] letters = ['a', 'b', 'c', 'd'];
                letters.AsSpan(1, 2).Reverse();
                return letters[1] * 100 + letters[2];
        }
        int value = 0;
        foreach (int number in numbers) value = value * 10 + number;
        return value;
    }

    public static int Append(int mode)
    {
        List<int> list = [9];
        int[] numbers = [1, 2, 3, 4, 5, 6];
        var cursor = list.GetEnumerator();
        switch (mode)
        {
            case 0:
                list.AddRange(numbers.AsSpan(1, 3));
                return list.Count * 1000 + list[1] * 100 + list[2] * 10 + list[3];
            case 1:
                list.AddRange(ReadOnlySpan<int>.Empty);
                return cursor.MoveNext() ? cursor.Current : -1;
            case 2:
                list.AddRange(numbers.AsSpan());
                return cursor.MoveNext() ? cursor.Current : -1;
            case 3:
                List<char> chars = [];
                chars.AddRange("ab\0d".AsSpan(1));
                return chars[0] + chars[1] + chars[2];
            case 4:
                List<Row> rows = [];
                Row[] data = [new(25), new(36)];
                rows.AddRange(data.AsSpan());
                data[1].Key = 21;
                return rows[1].Key;
            case 5:
                CollectionExtensions.AddRange<int>(null!, default);
                return -1;
            default:
                list.AddRange(numbers.AsSpan());
                return list.Capacity;
        }
    }

    public static string Sort(int mode)
    {
        int[] keys = [7, 4, 1, 3, 2, 9];
        string[] values = ["g", "d", "a", "c", "b", "i"];
        switch (mode)
        {
            case 0: Array.Sort(keys, (left, right) => right.CompareTo(left)); break;
            case 1: Array.Sort(keys, 1, 4, new Reverse()); break;
            case 2: Array.Sort(keys, values, 1, 4); break;
            case 3: Array.Sort(keys, values, 1, 4, new ByRemainder(5)); break;
            case 4: Array.Sort<int, string>(keys, null); break;
            case 5: Array.Sort(keys, values, 0, 7); break;
            case 6: Array.Sort(keys, new string[2]); break;
            case 7: Array.Sort(keys, -1, 1, null); break;
            case 8: Array.Sort(keys, 1, -1, null); break;
            case 9: Array.Sort(keys, (Comparison<int>)null!); break;
            case 10: Array.Sort(keys, (a, b) => throw new FormatException()); break;
            case 11:
                var rows = new Row[] { new(9), new(3), new(6) };
                ref Row first = ref rows[0];
                Array.Sort(rows);
                return first.Key + "/" + rows[1].Key + "/" + rows[2].Key;
            case 12:
                var list = new List<int> { 1, 2, 3 };
                list.Sort(new Reverse());
                return string.Join(",", list);
            case 13:
                uint[] unsigned = [uint.MaxValue, 1, 0, 2147483648U];
                Array.Sort(unsigned);
                return string.Join(",", unsigned);
            case 14:
                double[] floats = [2.5, 3, double.NaN, -1, double.NaN];
                Array.Sort(floats);
                return string.Join(",", floats);
            case 15:
                Array.Sort(values, StringComparer.Ordinal);
                break;
            case 16: Array.Sort((int[])null!, (Comparison<int>)null!); break;
            case 17:
                Array.Sort(keys, new Reverse());
                break;
            case 18:
                double[] scores = [2, double.NaN, 2, 4, double.NaN, -2];
                Array.Sort(scores, values);
                return string.Join(",", scores) + "/" + string.Join("", values);
            case 19:
                var copied = new Row[] { new(9), new(3), new(6) };
                Array.Sort(copied, (a, b) =>
                {
                    int order = a.Key.CompareTo(b.Key);
                    a.Key = b.Key = -1;
                    return order;
                });
                return copied[0].Key + "/" + copied[1].Key + "/" + copied[2].Key;
        }
        return string.Join(",", keys) + "/" + string.Join("", values);
    }

    public static string Span(int mode)
    {
        int[] keys = [9, 3, 2, 5, 1, 7];
        string[] values = ["C", "B", "E", "A", "!", "?"];
        var middle = keys.AsSpan(1, 4);
        switch (mode)
        {
            case 0: middle.Sort(); break;
            case 1: middle.Sort(new Reverse()); break;
            case 2: middle.Sort((a, b) => b.CompareTo(a)); break;
            case 3: middle.Sort(values.AsSpan(0, 4)); break;
            case 4: middle.Sort(values.AsSpan(0, 4), new Reverse()); break;
            case 5: middle.Sort(values.AsSpan()); break;
            case 6: Span<int>.Empty.Sort((Comparison<int>)null!); break;
            case 7: Span<int>.Empty.Sort(); break;
            case 8:
                Span<int> local = stackalloc int[] { 7, 3, 8, 1 };
                local.Sort();
                return string.Join(",", local.ToArray());
        }
        return string.Join(",", keys) + "/" + string.Join("", values);
    }

    public static int Search(int mode)
    {
        int[] keys = [1, 2, 4, 4, 6, 8];
        return mode switch
        {
            0 => Array.BinarySearch(keys, 4),
            1 => Array.BinarySearch(keys, 1, 4, 5, null),
            2 => Array.BinarySearch(new[] { 9, 7, 5, 3 }, 1, 3, 3, new Reverse()),
            3 => Array.IndexOf(new string?[] { null, "A", null }, null, 1, 2),
            4 => Array.IndexOf(keys, 4, 3, 3),
            5 => Array.IndexOf(keys, 2, 3, 4),
            6 => Array.IndexOf(keys, 2, 6, 0),
            _ => Array.IndexOf(keys, 2, -1, 1)
        };
    }

    public static int Partition(int count)
    {
        var keys = new int[count];
        var items = new int[count];
        for (int i = 0; i < count; i++)
        {
            keys[i] = (i * 13 + 1) % 17;
            items[i] = i;
        }
        Array.Sort(keys, items, 0, count, new ByRemainder(19));
        int hash = 1;
        for (int i = 0; i < count; i++) hash = unchecked(hash * 31 + keys[i] * 7 + items[i]);
        return hash;
    }
}
