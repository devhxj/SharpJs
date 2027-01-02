using System.Text;
using SharpJs.Web;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.InteropServices;

[Chunk("text-codecs.js")]
public static class TextCodecs
{
    public static string Page(int codePage)
    {
        var codec = Encoding.GetEncoding(codePage);
        return codec.CodePage + "/" + codec.GetPreamble().Length;
    }

    public static string Named(string name)
    {
        var codec = Encoding.GetEncoding(name);
        return codec.CodePage + "/" + ReferenceEquals(codec, Encoding.GetEncoding(codec.CodePage));
    }

    public static string Windows(int capacity)
    {
        var bytes = new byte[12];
        var codec = Encoding.UTF8;
        int n = codec.GetBytes("x中😃!".AsSpan(1, 3), bytes.AsSpan(2, capacity));
        return codec.GetString(bytes.AsSpan(2, n)) + "/" + codec.GetMaxByteCount(3) + "/" + Encoding.ASCII.GetMaxByteCount(3);
    }
    public static unsafe string Pointer()
    {
        var encoding = Encoding.UTF8;
        var bytes = encoding.GetBytes("中AB");
        char* target = stackalloc char[4];
        fixed (byte* source = bytes)
        {
            int n = encoding.GetChars(source, bytes.Length, target, 4);
            return encoding.GetString(source, bytes.Length) + new string(new ReadOnlySpan<char>(target, n));
        }
    }
    public static string Characters(int start)
    {
        char[] chars = ['x', '\ud83d', '\ude03', 'y'];
        return new string(chars) + new string(chars, start, 2);
    }
    public static string UTF8()
    {
        var encoding = Encoding.UTF8;
        var text = "\ufeffA中😃";
        return encoding == Encoding.UTF8 ? encoding.GetByteCount(text) + "/" + encoding.GetString(encoding.GetBytes(text)) : "identity";
    }
    public static string Ascii()
    {
        var encoding = Encoding.ASCII;
        return encoding.GetString(encoding.GetBytes("A中😃")) + encoding.GetString(new byte[] { 0x80, 0xff, 0x42 });
    }
    public static int Custom(bool strict, bool encode)
    {
        Encoding encoding = new UTF8Encoding(!strict, strict);
        if (encode) return encoding.GetPreamble().Length + encoding.GetBytes("a\ud800").Length;
        return encoding.GetPreamble().Length + encoding.GetString(new byte[] { 0xc3, 0x20 }).Length;
    }
    public static string Slice(int count) => Encoding.UTF8.GetString(new byte[] { 48, 49, 50, 51 }, 1, count);
}

[Chunk("lazy-values.js")]
public static class LazyValues
{
    public static int Read(int mode)
    {
        int count = 0;
        Lazy<int[]?>? lazy = null;
        lazy = new Lazy<int[]?>(() =>
        {
            count++;
            if (mode == 1) throw new ArgumentException();
            if (mode == 2) return lazy!.Value;
            if (mode == 3) return null;
            return [5];
        });
        if (lazy.IsValueCreated || count != 0) return -1;
        try
        {
            var first = lazy.Value;
            return first == lazy.Value && lazy.IsValueCreated ? count * 10 + (first == null ? 0 : first[0]) : -2;
        }
        catch (Exception original)
        {
            try { return lazy.Value == null ? -3 : -4; }
            catch (Exception second)
            {
                if (lazy.IsValueCreated || second != original) return -5;
                return count * 10 + (second is ArgumentException ? 1 : second is InvalidOperationException ? 2 : -6);
            }
        }
    }
}

[Chunk("dictionary-views.js")]
public static class DictionaryViews
{
    public static int Interface()
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { ["a"] = 4, ["b"] = 8 };
        IReadOnlyDictionary<string, int> dictionary = map;
        var keys = (ICollection<string>)dictionary.Keys;
        var values = (ICollection<int>)dictionary.Values;
        if (keys != map.Keys || values != map.Values || !keys.Contains("A") || !values.Contains(8)) return -1;
        if (!keys.IsReadOnly || !values.IsReadOnly) return -2;
        var copy = new int[3];
        values.CopyTo(copy, 1);
        try { keys.Clear(); }
        catch (NotSupportedException) { return copy[1] * 100 + copy[2] * 10 + values.Count; }
        return -3;
    }

    public static int Inspect()
    {
        var map = new Dictionary<int, int> { [1] = 5, [2] = 6 };
        var keys = map.Keys;
        var values = map.Values;
        if (keys != map.Keys || values != map.Values) return -1;
        map.Remove(1);
        map.Add(3, 7);
        map[2] = 8;
        int n = keys.Count + 10 * values.Count;
        foreach (var key in keys) n = n * 10 + key;
        foreach (var value in values) n = n * 10 + value;
        return n;
    }

    public static int Modify()
    {
        var map = new Dictionary<int, int> { [1] = 1 };
        var e = map.Keys.GetEnumerator();
        map.Add(2, 2);
        return e.MoveNext() ? 1 : 0;
    }
}

[Chunk("shallow-copies.js")]
public static class ShallowCopies
{
    private struct Cell { public int Value; }
    private abstract class Source
    {
        public Cell Base;
        public Source Duplicate() => (Source)MemberwiseClone();
    }
    private sealed class Row : Source
    {
        public Cell Nested;
        public int[] Values = [10];
        public object Box = new Cell { Value = 3 };
        public static int Created;
        public Row() => Created++;
    }
    public static int Copy()
    {
        Row.Created = 0;
        var row = new Row { Base = new Cell { Value = 1 }, Nested = new Cell { Value = 2 } };
        var other = (Row)row.Duplicate();
        if (ReferenceEquals(other, row) || other.Box != row.Box || other.Values != row.Values) return -1;
        other.Base.Value++;
        other.Nested.Value++;
        other.Values[0]++;
        return Row.Created * 10000 + row.Base.Value * 1000 + row.Nested.Value * 100 + row.Values[0];
    }
}

[Chunk("exception-values.js")]
public static class ExceptionValues
{
    public static string Disposed(string? name)
    {
        try { throw new ObjectDisposedException(name); }
        catch (InvalidOperationException error)
        {
            return ((ObjectDisposedException)error).ObjectName + "/" + error.Message.Replace(Environment.NewLine, "\n");
        }
    }

    public static string Unmatched(string? input)
    {
        object? value = input;
        try { throw new SwitchExpressionException(value); }
        catch (SwitchExpressionException error)
        {
            if (!ReferenceEquals(value, error.UnmatchedValue)) return "wrong identity";
            return ((Exception)error).Message.Replace(Environment.NewLine, "\n");
        }
    }
}

[Chunk("list-mutations.js")]
public static class ListMutations
{
    public static int Capacity(int initial, int request, int target)
    {
        var list = new List<int>(initial) { 1 };
        IList<int> other = list;
        other.Insert(0, 0);
        var cursor = list.GetEnumerator();
        int start = list.Capacity;
        int grown = list.EnsureCapacity(request);
        list.Capacity = target;
        list.TrimExcess();
        if (!cursor.MoveNext() || cursor.Current != 0) return -1;
        return start * 10000 + grown * 100 + list.Capacity;
    }
    public static int Search(int item)
    {
        var list = new List<int> { -1, 2, 2, 2, 5 };
        int calls = 0;
        bool found = list.Exists(x => { calls++; return x == item; });
        return list.BinarySearch(item) * 10000 + list.IndexOf(item) * 1000 + list.LastIndexOf(item) * 100 +
            calls * 10 + (found ? 1 : 0);
    }
    public static string Ranges(int index, int count)
    {
        var list = new List<string> { "b", "C", "a" };
        list.Sort(StringComparer.OrdinalIgnoreCase);
        list.InsertRange(1, list);
        var part = list.GetRange(1, 4);
        part.Reverse();
        var result = part.ConvertAll(x => x + "!");
        var output = new string[6];
        result.CopyTo(index, output, 1, count);
        return list[1] + "/" + string.Join(",", output) + "/" + part.Capacity;
    }
    public static int Stack(int capacity)
    {
        var stack = new Stack<int>(capacity);
        stack.Push(9);
        int value = stack.TryPop(out var first) ? first : -1;
        return stack.TryPop(out first) ? -2 : value + first * 100;
    }
    public static int Queue()
    {
        var queue = new Queue<int>();
        queue.Enqueue(5);
        queue.Enqueue(2);
        var copy = queue.ToArray();
        queue.Clear();
        return 100 * queue.Count + 10 * copy[0] + copy[1];
    }

    public static int Edit(int index, int count)
    {
        var list = new List<int> { 1, 2, 3, 2 };
        list.Insert(1, 5);
        if (!list.Remove(2) || list.Remove(9)) return -1;
        list.RemoveRange(index, count);
        int result = 0;
        foreach (int item in list) result = result * 10 + item;
        return result;
    }
    public static int Predicate()
    {
        var list = new List<int> { 1, 2, 3, 4, 5 };
        int count = list.RemoveAll(i => (i & 1) == 0);
        return count * 1000 + list[0] * 100 + list[1] * 10 + list[2];
    }
    public static int Order(bool fail)
    {
        var list = new List<int> { 1, 3, 2 };
        list.Sort((x, y) => fail ? throw new ArgumentException() : y.CompareTo(x));
        return list[0] * 100 + list[1] * 10 + list[2];
    }
    public static string Join(string? separator) => string.Join(separator, new List<string?> { null, "b", null, "d" });
}

[Chunk("binary-examples.js")]
public static class BinaryExamples
{
    private struct Pair
    {
        public short X;
        public ushort Y;
    }

    private struct Packet
    {
        public byte Kind;
        public Pair Position;
        public int Flags;
    }

    public static int ReadWrite()
    {
        var data = new byte[14];
        data[0] = 5;
        data[13] = 6;
        var value = new Packet { Kind = 7, Position = new Pair { X = -3, Y = 400 }, Flags = 0x20406080 };
        Unsafe.WriteUnaligned(ref data[1], value);
        var result = MemoryMarshal.Read<Packet>(data.AsSpan(1));
        return data[0] + data[13] + data[3] + data[6] + data[9] + result.Kind + result.Position.X + result.Position.Y + result.Flags;
    }

    public static unsafe int PointerReadWrite()
    {
        byte* data = stackalloc byte[6];
        data[0] = 9;
        data[5] = 7;
        if (!Unsafe.IsNullRef(ref Unsafe.AsRef<int>(null))) return -1;
        Unsafe.WriteUnaligned(data + 1, new Pair { X = -2, Y = 0x1020 });
        ref var alias = ref Unsafe.AsRef<Pair>(data + 1);
        alias.Y++;
        var copy = Unsafe.ReadUnaligned<Pair>(data + 1);
        data[1]--;
        return data[0] + data[5] + copy.Y + copy.X * 10 + alias.X * 100;
    }

    public static int Marshal(int length)
    {
        var data = new byte[16];
        var value = new Pair { X = 0x3040, Y = 0x5060 };
        MemoryMarshal.Write(data.AsSpan(3, length), in value);
        data[4] = 0x20;
        var result = Unsafe.ReadUnaligned<Pair>(ref data[3]);
        return result.X + result.Y + data[3] + data[5];
    }

    public static int Alias()
    {
        var pair = new Pair { X = 1, Y = 2 };
        ref int word = ref Unsafe.As<Pair, int>(ref pair);
        pair.X = 3;
        word += 65536;
        return pair.X + 100 * pair.Y;
    }

    public static int NestedAlias()
    {
        var data = new byte[14];
        ref Packet packet = ref Unsafe.As<byte, Packet>(ref data[1]);
        packet.Kind = 4;
        ref short field = ref packet.Position.X;
        packet.Position = new Pair { X = 6, Y = 11 };
        data[3]++;
        field++;
        var copy = packet;
        copy.Position.X++;
        return data[1] + 10 * data[3] + 100 * copy.Position.X + 1000 * data[5];
    }

    public static int ScalarAlias()
    {
        var pair = new Pair { X = 3, Y = 4 };
        ref byte first = ref Unsafe.As<Pair, byte>(ref pair);
        var original = Unsafe.ReadUnaligned<Pair>(ref first);
        Unsafe.WriteUnaligned(ref first, 0x60005);
        ref var second = ref Unsafe.As<byte, Pair>(ref first);
        second.X++;
        return original.Y * 1000 + pair.Y * 100 + pair.X * 10 + original.X;
    }

    public static int Offsets()
    {
        var items = new Pair[5];
        ReadOnlySpan<Pair> readOnly = items.AsSpan(2);
        ref var start = ref MemoryMarshal.GetReference(items.AsSpan(1));
        ref var second = ref MemoryMarshal.GetReference(readOnly);
        ref var end = ref MemoryMarshal.GetReference(items.AsSpan(5));
        if (!Unsafe.IsNullRef(ref MemoryMarshal.GetReference(default(Span<Pair>))) || Unsafe.IsNullRef(ref end)) return -1;
        if (!Unsafe.IsAddressLessThan(ref start, ref second) || !Unsafe.IsAddressGreaterThan(ref end, ref start)) return -2;
        if (!Unsafe.AreSame(ref Unsafe.Add(ref start, 1), ref second) ||
            Unsafe.AreSame(ref start, ref (new Pair[1])[0])) return -3;
        Unsafe.AddByteOffset(ref second, (nint)(-4)).X = 5;
        Unsafe.AddByteOffset(ref start, (nuint)4).Y = 6;
        Unsafe.Add(ref end, (nint)(-1)).X = 7;
        Unsafe.Add(ref second, (nuint)1).Y = 8;
        return (int)Unsafe.ByteOffset(ref end, ref start) + items[1].X + 10 * second.Y + 100 * items[4].X + 1000 * items[3].Y;
    }

    public static int AsBytes()
    {
        Pair[] pairs = [new() { X = 1 }, new() { X = 2 }, new() { X = 3 }];
        ReadOnlySpan<Pair> range = pairs.AsSpan(1, 2);
        var read = MemoryMarshal.AsBytes(range);
        var bytes = MemoryMarshal.AsBytes(pairs.AsSpan(1, 2));
        bytes[1] = 2;
        pairs[2].X = 4;
        var copy = read.ToArray();
        bytes[..5].CopyTo(MemoryMarshal.AsBytes(pairs.AsSpan(1))[2..]);
        return pairs[1].X + pairs[1].Y + 10 * read[6] + 100 * copy[4] + 1000 * pairs[0].X;
    }

    public static string ProjectedBytes()
    {
        Pair[] data = [new() { X = 21 }, new() { X = -2, Y = 0x4321 }, new() { X = 0x1234, Y = 9 }];
        ReadOnlySpan<Pair> source = data.AsSpan(1);
        var bytes = MemoryMarshal.AsBytes(source).Slice(1, 6);
        byte[] copy = [1, 2, 3, 4, 5, 6, 7, 8];
        bool shortCopy = bytes.TryCopyTo(copy.AsSpan(1, 5));
        int before = copy[1];
        data[1].Y = 0x101;
        bytes.CopyTo(copy.AsSpan(1));
        ushort[] words = [0xffff, 0xffff, 0xffff, 0xffff];
        var target = MemoryMarshal.AsBytes(words.AsSpan());
        bool success = bytes.TryCopyTo(target[1..]);
        return $"{shortCopy}/{before}/{success}/{copy[0]},{copy[1]},{copy[2]},{copy[3]},{copy[4]},{copy[5]},{copy[6]},{copy[7]}/" +
            $"{words[0]}/{words[1]}/{words[2]}/{words[3]}";
    }

    public static int Cast()
    {
        byte[] bytes = [9, 0, 1, 2, 3, 4, 5, 6, 7, 8];
        var pairs = MemoryMarshal.Cast<byte, Pair>(bytes.AsSpan(1));
        ReadOnlySpan<byte> read = bytes.AsSpan(1);
        var shorts = MemoryMarshal.Cast<byte, ushort>(read);
        pairs[0].Y = 10;
        var original = pairs.ToArray();
        bytes[3]++;
        var words = MemoryMarshal.Cast<Pair, int>(pairs);
        words[1] = 0x30002;
        return pairs.Length + 10 * shorts.Length + 100 * pairs[1].Y + 1000 * shorts[1] + 10000 * original[0].Y + bytes[9];
    }

    public static unsafe int PointerSpan(int count)
    {
        byte* bytes = stackalloc byte[10];
        bytes[0] = 4;
        bytes[9] = 5;
        var pairs = new Span<Pair>(bytes + 1, count);
        pairs.Fill(new Pair { X = -7, Y = 9 });
        var read = new ReadOnlySpan<Pair>(bytes + 1, count);
        if (count == 0) return read.Length;
        ref short field = ref pairs[1].X;
        bytes[5] = 2;
        bytes[6] = 0;
        field++;
        return bytes[0] + bytes[9] + 10 * bytes[5] + 100 * read[1].X + 1000 * read[0].Y;
    }

    public static unsafe int TupleSpan()
    {
        byte* buffer = stackalloc byte[16];
        var tuples = new Span<(float Value, bool Valid)>(buffer, 2);
        tuples[1] = (2f, true);
        tuples[1].Value *= 2;
        int first = buffer[11] + 100 * buffer[12];
        var reversed = new Span<(bool Valid, float Value)>(buffer, 2);
        if (!reversed[1].Valid || reversed[1].Value != 4f) return -1;
        var words = new Span<(short A, byte B, short C)>(buffer, 1);
        words[0] = (2, 4, 6);
        return first + buffer[0] + 10 * buffer[2] + 1000 * buffer[4];
    }
}

[Chunk("library-numbers.js")]
public static class LibraryNumbers
{
    public static unsafe int TupleWidths() =>
        sizeof((float, bool)) + 100 * sizeof((bool, long, int, bool)) + 10000 * sizeof((byte, byte, short));

    public static bool Publish()
    {
        object[]? value = null;
        var input = new object[2];
        Volatile.Write(ref value, input);
        object[]? snapshot = Volatile.Read(ref value);
        Volatile.Write(ref value, null);
        return snapshot == input && Volatile.Read(ref value) == null;
    }

    public static bool Signed(short left, short right) => left.Equals(right);
    public static bool Equal(int left, int right) => left.Equals(right);
    public static string Unsigned(uint left, uint right)
    {
        var invariant = System.Globalization.CultureInfo.InvariantCulture;
        return ((ushort)left).ToString(invariant) + "/" + ((ulong)right).ToString(invariant) + "/" + left.CompareTo(right).ToString();
    }
    public static int Compare(int x, int y) => x.CompareTo(y) * 10 + ((long)y).CompareTo((long)x);
    public static int CompareByte(byte x, byte y) => x.Equals(y) ? 1000 : x.CompareTo(y);
    public static string Format(long value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}

[Chunk("vector-capabilities.js")]
public static class VectorCapabilities
{
    public static int Conversion(int mode)
    {
        var values = Vector128.Create(1.5f, -2.75f, float.NaN, float.PositiveInfinity);
        if (mode < 4) return Vector128.ConvertToInt32(values).GetElement(mode);
        if (mode < 8) return Vector256.ConvertToInt32(Vector256.Create(Vector128.Create(-8f), values)).GetElement(mode);
        if (mode < 10)
        {
            var packed = Vector128.Create((byte)15).WithElement(7, (byte)21);
            var indices = Vector128.Create((byte)7).WithElement(2, (byte)16);
            return Vector128.Shuffle(packed, indices).GetElement(mode - 7);
        }
        float[] data = new float[System.Numerics.Vector<float>.Count];
        data[1] = mode == 10 ? -4.5f : float.NegativeInfinity;
        return System.Numerics.Vector.ConvertToInt32(new System.Numerics.Vector<float>(data))[1];
    }

    public static unsafe int Packed()
    {
        byte* data = stackalloc byte[34];
        data[0] = 9;
        data[33] = 11;
        for (int i = 0; i < 16; i++) data[i + 1] = (byte)(255 - i * 3);
        var original = Vector128.Load(data + 1);
        var changed = original.WithElement(1, (byte)35).AsUInt32().AsByte();
        changed.Store(data + 17);
        int checksum = data[0] * 100 + data[33] + original.GetElement(1);
        for (int i = 0; i < 16; i++)
        {
            if (data[i + 17] != (i == 1 ? 35 : data[i + 1])) return -i - 1;
            checksum += data[i + 17];
        }
        return checksum;
    }

    public static int Masks()
    {
        var a = Vector64.Create(0x1F010203U, 0xF0123456U);
        var b = Vector64.Create(0x82238077U, 0x81001033U);
        var c = (a ^ b) | (a & ~b);
        return (int)(c.GetElement(0) ^ c.GetElement(1));
    }

    public static int NumericsMasks()
    {
        var a = new System.Numerics.Vector<uint>(0xF1030201);
        var b = new System.Numerics.Vector<uint>(0xE9AFFFFC);
        var c = (a ^ b) | (a & ~b);
        return (int)(c[0] + c[3]);
    }

    public static string Text()
    {
        var a = Vector64.Create(0xFA123401U, 0x80000001U);
        var b = Vector128.Create(0f, 1.5f, -2f, 3f);
        var c = Vector256.Create(-123);
        var d = Vector512.Create(4321L);
        return a.ToString() + b.ToString() + c.ToString() + d.ToString();
    }

    public static float Lanes()
    {
        var left = Vector256.Create(1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f);
        var result = left * Vector256.Create(1.5f) + left;
        return result.GetElement(0) + result.GetElement(5) + result.GetElement(7);
    }

    public static int Width() => Vector512.IsHardwareAccelerated ? 512 : Vector256.IsHardwareAccelerated ? 256
        : Vector128.IsHardwareAccelerated ? 128 : Vector64.IsHardwareAccelerated ? 64 : 0;

    // CoreCLR 取决于运行机器，ES2022 是固定编译目标。两端均可验证指令集间的前置关系。
    public static bool Validate()
    {
        bool vector = System.Numerics.Vector.IsHardwareAccelerated;
        bool sse = Sse.IsSupported, sse2 = Sse2.IsSupported, sse41 = Sse41.IsSupported;
        bool avx = Avx.IsSupported, avx2 = Avx2.IsSupported, fma = Fma.IsSupported, wide = Avx512BW.IsSupported;
        return (!sse2 || sse) && (!Ssse3.IsSupported || sse2) && (!Avx512Vbmi.IsSupported || wide)
            && (!sse41 || sse2) && (!avx2 || avx) && (!fma || avx)
            && (!wide || avx2) && (!vector || Width() > 0);
    }
}

[Chunk("reference-storage.js")]
public static class ReferenceStorage
{
    private enum Code : byte { First = 1, Last = 255 }
    public static int EnumAlias(byte input)
    {
        ref Code code = ref Unsafe.As<byte, Code>(ref input);
        var current = code;
        code = Code.Last;
        return (int)current * 1000 + input;
    }
    public static int Reinterpret(int bits)
    {
        ref float alias = ref Unsafe.As<int, float>(ref bits);
        var original = (int)alias;
        bits = 0x40800000;
        alias += 1;
        return bits + original;
    }
    public static int ChangeByte(int value, byte low)
    {
        Unsafe.As<int, byte>(ref value) = low;
        return value;
    }
    public static int ArrayAlias()
    {
        byte[] bytes = [1, 2, 3, 4];
        ref var shortValue = ref Unsafe.As<byte, ushort>(ref bytes[1]);
        bytes[2] = 5;
        shortValue += 255;
        return bytes[1] + bytes[2] * 256;
    }
    public static int SkipInit()
    {
        int[] values = [7, 9];
        int i = 0;
        Unsafe.SkipInit(out values[i++]);
        return i * 10 + values[0];
    }
    public static int AsRef(int value)
    {
        Unsafe.AsRef(in value)++;
        return value;
    }
}

[Chunk("type-categories.js")]
public static class TypeCategories
{
    private enum Code { None }
    private struct Cell<T> { }
    private static int Classify<T>() => CategoryOf(typeof(T));
    private static int CategoryOf(Type type) => (type.IsValueType ? 1 : 0) + (type.IsPrimitive ? 2 : 0);
    private static int Boxed(object value) => CategoryOf(value.GetType());
    public static int Category()
        => Classify<int>() + 10 * Classify<string>() + 100 * Classify<int?>() + 1000 * Classify<Code>()
            + 10000 * Classify<Cell<string>>() + 100000 * Classify<Cell<string>[]>() + 1000000 * Classify<nint>();
    public static int Boxes()
        => Boxed(42) + 10 * Boxed("42") + 100 * Boxed(Code.None) + 1000 * Boxed(new Cell<int>());
    public static bool Handle()
    {
        object item = new Cell<int>();
        var type = item.GetType();
        return Type.GetTypeFromHandle(type.TypeHandle) == typeof(Cell<int>) && type != typeof(Cell<string>);
    }
}

[Chunk("single-math.js")]
public static class SingleMath
{
    public static double Floor(float value) => MathF.Floor(value);
    public static double Ceiling(float value) => MathF.Ceiling(value);
    public static double Truncate(float value) => MathF.Truncate(value);
    public static double Sqrt(float value) => MathF.Sqrt(value);
    public static double Exp(float value) => MathF.Exp(value);
    public static double Sin(float value) => MathF.Sin(value);
    public static double Cos(float value) => MathF.Cos(value);
    public static double Acos(float value) => MathF.Acos(value);
    public static double Atan2(float y, float x) => MathF.Atan2(y, x);
    public static double Pow(float x, float y) => MathF.Pow(x, y);
    public static double Limits() => MathF.Pow(1, float.NaN) + MathF.Pow(-1, float.NegativeInfinity);
}

[Chunk("library-buffers.js")]
public static class LibraryBuffers
{
    public static string AppendRange(string? input, int start, int count) =>
        new StringBuilder("a").Append(input, start, count).ToString();
    private struct Item
    {
        public int Value;
        public Item() { Value = 9; }
    }

    public static int ClearRange(int start, int count)
    {
        Item[] items = [new(), new(), new()];
        ref var second = ref items[1];
        Array.Clear(items, start, count);
        second.Value++;
        return items[0].Value * 1000 + items[1].Value * 10 + items[2].Value;
    }

    public static int ClearAll()
    {
        int[] numbers = [1, 2];
        bool[] flags = [true];
        string?[] words = ["a"];
        int?[] optional = [2];
        Array.Clear(numbers);
        Array.Clear(flags);
        Array.Clear(words);
        Array.Clear(optional);
        return numbers[0] + numbers[1] + (flags[0] ? 10 : 0) + (words[0] != null ? 20 : 0) + (optional[0] ?? 40);
    }

    public static string ClearWide()
    {
        long[] signed = [long.MinValue, -1, long.MaxValue];
        ulong[] unsigned = [ulong.MaxValue, 7];
        double[] numbers = [-1.25, 2.5];
        Array.Clear(signed, 1, 1);
        Array.Clear(signed, signed.Length, 0);
        Array.Clear(unsigned);
        Array.Clear(numbers, 0, 1);
        return $"{signed[0]}/{signed[1]}/{signed[2]}/{unsigned[0]}/{unsigned[1]}/{numbers[0]}/{numbers[1]}";
    }

    public static bool ClearEmpty()
    {
        var values = new Stack<int>();
        var iterator = values.GetEnumerator();
        values.Clear();
        try { return iterator.MoveNext(); }
        catch (InvalidOperationException) { return true; }
    }

    public static int ResetStack(bool fill)
    {
        var values = new Stack<int>();
        if (fill) values.Push(3);
        var iterator = ((IEnumerable<int>)values).GetEnumerator();
        values.Clear();
        try { return iterator.MoveNext() ? -1 : -2; }
        catch (InvalidOperationException)
        {
            values.Push(4);
            return values.Pop() + 10 * values.Count;
        }
    }

    public static string Builder(int capacity) => new StringBuilder(capacity).Append("text").ToString();

    public static string InvalidData(bool nested)
    {
        var cause = new Exception("reason");
        try { throw nested ? new InvalidDataException("header", cause) : new InvalidDataException("format"); }
        catch (InvalidDataException e) { return e.InnerException == cause ? e.Message + cause.Message : e.Message; }
    }
}

[Chunk("ordinal-text.js")]
public static class OrdinalText
{
    public static string Invariant(string a, string b)
    {
        var comparer = StringComparer.InvariantCultureIgnoreCase;
        var keys = new HashSet<string>(comparer) { a, b, "other" };
        bool equal = comparer.Equals(a, b);
        return equal + "/" + comparer.Compare(a, b) + "/" + keys.Count + "/" + keys.Contains(a) + "/" +
            (!equal || comparer.GetHashCode(a) == comparer.GetHashCode(b)) + "/" +
            ReferenceEquals(comparer, StringComparer.InvariantCultureIgnoreCase) + "/" +
            string.Equals(a, b, StringComparison.InvariantCultureIgnoreCase);
    }

    public static bool Equal(string s, string? other) => s.Equals(other);
    public static bool EqualsWithMode(string s, string? other, int mode) => s.Equals(other, (StringComparison)mode);
    public static bool StaticEquals(string? a, string? b, int mode) => string.Equals(a, b, (StringComparison)mode);
    public static int Edges(string text, string value, int mode)
        => (text.StartsWith(value, (StringComparison)mode) ? 1 : 0) + (text.EndsWith(value, (StringComparison)mode) ? 2 : 0);
    public static int Find(string text, string value, int mode) => text.IndexOf(value, (StringComparison)mode);
    public static int FindFrom(string text, string value, int start)
        => text.IndexOf(value, start, StringComparison.OrdinalIgnoreCase);
    public static int FindInRange(string text, string value, int start, int count)
        => text.IndexOf(value, start, count, StringComparison.Ordinal);
    public static int Character(string text, int code)
    {
        char ch = (char)code;
        return text.IndexOf(ch) + 10 * text.LastIndexOf(ch) + (text.Contains(ch) ? 100 : 0)
            + (text.StartsWith(ch) ? 200 : 0) + (text.EndsWith(ch) ? 400 : 0);
    }
    public static string Replace(string text) => text.Replace('x', '$');
    public static int CharacterFrom(string text, int start) => text.IndexOf('x', start);
    public static int CharacterRange(string text, int start, int count) => text.IndexOf('x', start, count);
}
