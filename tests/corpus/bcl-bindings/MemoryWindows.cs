using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpJs.Web;

[Chunk("memory-windows.js")]
public static class MemoryWindows
{
    private struct Slot<T>(T value)
    {
        public T Value = value;
        public static string? Description;
    }

    private static int Contains<T>() where T : allows ref struct =>
        RuntimeHelpers.IsReferenceOrContainsReferences<T>() ? 1 : 0;

    public static int References(int mode) => mode switch
    {
        0 => Contains<int>(),
        1 => Contains<string>(),
        2 => Contains<byte[]>(),
        3 => Contains<Slot<Slot<int>>>(),
        4 => Contains<Slot<Slot<string>>>(),
        5 => Contains<(int, string)>(),
        6 => Contains<ConsoleColor>(),
        7 => Contains<Span<int>>(),
        8 => Contains<int?>(),
        9 => Contains<Memory<int>>(),
        _ => RuntimeHelpers.IsReferenceOrContainsReferences<Slot<int>>() ? -1 : 10
    };

    public static int Backward(int mode)
    {
        int[] array = [11, 22, 33, 44, 55];
        ref int middle = ref array[2];
        switch (mode)
        {
            case 0: return Unsafe.Subtract(ref middle, 1);
            case 1: return Unsafe.Subtract(ref middle, (nint)(-1));
            case 2: return Unsafe.Subtract(ref middle, (nuint)2);
            case 3: return Unsafe.SubtractByteOffset(ref middle, (nint)8);
            case 4: Unsafe.SubtractByteOffset(ref middle, (nuint)4) = 90; return array[1];
            case 5:
                string[] data = ["abc", "d"];
                Unsafe.Subtract(ref data[1], 1) = "ok";
                return data[0].Length;
            case 6:
                Slot<int>.Description = "ref";
                return Contains<Slot<int>>() * 10 + Slot<int>.Description.Length;
            default: return Unsafe.Subtract(ref Unsafe.Add(ref middle, 1), 1);
        }
    }

    private sealed class Manager : MemoryManager<byte>
    {
        internal byte[] Bytes = [10, 15, 20, 25, 30];
        public override Span<byte> GetSpan() => Bytes.AsSpan(1, Math.Min(Bytes.Length - 1, 3));
        public override MemoryHandle Pin(int elementIndex = 0) => throw new NotSupportedException();
        public override void Unpin() { }
        protected override void Dispose(bool disposing) { }
    }

    public static int Alias(int mode)
    {
        byte[] bytes = [1, 2, 3, 4, 5];
        switch (mode)
        {
            case 0:
                var slice = new ReadOnlyMemory<byte>(bytes, 1, 2).Span;
                bytes[1] = 42;
                return slice[0] * 10 + slice[1];
            case 1:
                var window = new Memory<byte>(bytes, 2, 2);
                window.Span[1] = 44;
                return bytes[3];
            case 2:
                ReadOnlyMemory<char> text = "a\ud83d\udc31z".AsMemory(1, 2);
                return text.Span[1] + text.Span.Length;
            case 3: return default(ReadOnlyMemory<int>).Span.Length;
            case 4: return ReadOnlyMemory<byte>.Empty.Span.Length;
            case 5:
                using (var manager = new Manager())
                {
                    ReadOnlyMemory<byte> memory = manager.Memory.Slice(1, 2);
                    var span = memory.Span;
                    manager.Bytes[2] = 20;
                    manager.Memory.Span[2] = 35;
                    return span[0] * 100 + span[1];
                }
            case 6:
                ref byte start = ref MemoryMarshal.GetArrayDataReference(bytes);
                var alias = MemoryMarshal.CreateSpan(ref Unsafe.Add(ref start, 1), 3);
                alias[2] = 42;
                return bytes[3];
            case 7:
                int local = 7;
                var localView = MemoryMarshal.CreateSpan(ref local, 1);
                localView[0] = 99;
                return local;
            case 8:
                var chars = "xyz".ToCharArray();
                var writable = Unsafe.BitCast<Span<char>, Span<char>>(chars.AsSpan());
                writable[1] = 'Q';
                return chars[1];
            case 9:
                var raw = Unsafe.BitCast<ReadOnlySpan<char>, ReadOnlySpan<char>>("ab\0d".AsSpan(1, 3));
                return raw[0] + raw[1] + raw[2];
            case 10: return Unsafe.IsNullRef(ref Unsafe.NullRef<int>()) ? 10 : -1;
            case 11:
                var zero = MemoryMarshal.CreateReadOnlySpan(ref bytes[1], 0);
                return Unsafe.AreSame(ref bytes[1], ref MemoryMarshal.GetReference(zero)) ? 11 : -1;
            case 12:
                var sub = "012345".AsMemory(2, 4).Slice(1, 2);
                return sub.Span[0] * 10 + sub.Span[1];
            case 13:
                var items = new[] { "A", "BC", "DEF" };
                return new ReadOnlyMemory<string>(items, 1, 1).Span[0].Length;
            case 14:
                using (var manager = new Manager())
                {
                    var view = manager.Memory.Slice(1);
                    manager.Bytes = [4];
                    return view.Span.Length;
                }
            default: return -1;
        }
    }

    public static unsafe int Native(int mode)
    {
        if (mode == 0)
        {
            NativeMemory.Free(null);
            Marshal.FreeHGlobal(0);
            return 1;
        }
        if (mode is 1 or 2 or 3)
        {
            nint address = mode == 1 ? Marshal.AllocHGlobal(3) : Marshal.AllocHGlobal((nint)3);
            try
            {
                var data = new Span<byte>((void*)address, 3);
                data[1] = 91;
                if (mode == 3) address = Marshal.ReAllocHGlobal(address, 10);
                return ((byte*)address)[1];
            }
            finally { Marshal.FreeHGlobal(address); }
        }
        byte* pointer = (byte*)(mode switch
        {
            4 => NativeMemory.Alloc(0),
            5 => NativeMemory.Alloc(12),
            6 => NativeMemory.Alloc(6, 2),
            7 => NativeMemory.AllocZeroed(3, 4),
            8 => NativeMemory.AllocZeroed(12),
            _ => NativeMemory.Realloc(null, 12)
        });
        try
        {
            if (mode == 4) return pointer == null ? -1 : 4;
            if (mode is 7 or 8) return pointer[11];
            pointer[0] = 9;
            pointer[2] = 88;
            if (mode == 6) pointer = (byte*)NativeMemory.Realloc(pointer, 3);
            if (mode == 9) pointer = (byte*)NativeMemory.Realloc(pointer, 33);
            return pointer[0] + pointer[2];
        }
        finally { NativeMemory.Free(pointer); }
    }
}
