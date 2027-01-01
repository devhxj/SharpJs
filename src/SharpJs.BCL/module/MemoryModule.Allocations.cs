using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class MemoryModule
{
    private const string AllocationCase = "MemoryWindows.Native";

    /// <summary>非托管分配沿用 CIL 指针地址表，有独立于调用栈的所有权。零字节也返回可以释放的非零地址。</summary>
    [Jazor(Op.Import, "native int System.Runtime.InteropServices.Marshal::AllocHGlobal(native int)", DifferentialCase = AllocationCase)]
    [Jazor(Op.Import, "native int System.Runtime.InteropServices.Marshal::AllocHGlobal(int32)", DifferentialCase = AllocationCase)]
    [Jazor(Op.Import, "void* System.Runtime.InteropServices.NativeMemory::Alloc(native uint)", DifferentialCase = AllocationCase)]
    [Jazor(Op.Import, "void* System.Runtime.InteropServices.NativeMemory::AllocZeroed(native uint)", DifferentialCase = AllocationCase)]
    public static int Allocate(nint count)
    {
        if (count < 0 || count > int.MaxValue - 15) throw new OutOfMemoryException();
        var bytes = JsRuntime.AllocateBytes((int)count);
        var region = AllocateRegion(bytes, JsRuntime.BufferOf(bytes), false);
        region.Owned = true;
        region.Holders = 1;
        return region.Start;
    }

    [Jazor(Op.Import, "void* System.Runtime.InteropServices.NativeMemory::Alloc(native uint, native uint)", DifferentialCase = AllocationCase)]
    [Jazor(Op.Import, "void* System.Runtime.InteropServices.NativeMemory::AllocZeroed(native uint, native uint)", DifferentialCase = AllocationCase)]
    public static int AllocateElements(nint count, nint width)
    {
        // 先按地址表可表示的范围判断，避免乘法溢出被误解成一次更小的分配。
        if (count < 0 || width < 0 || width != 0 && count > (int.MaxValue - 15) / width)
            throw new OutOfMemoryException();
        return Allocate(count * width);
    }

    [Jazor(Op.Import, "void System.Runtime.InteropServices.Marshal::FreeHGlobal(native int)", DifferentialCase = AllocationCase)]
    [Jazor(Op.Import, "void System.Runtime.InteropServices.NativeMemory::Free(void*)", DifferentialCase = AllocationCase)]
    public static void Free(int pointer)
    {
        if (pointer == 0) return;
        var region = OwnedRegion(pointer);
        region.Owned = false;
        Release(region);
    }

    private static MemoryRegion OwnedRegion(int pointer)
    {
        var region = BufferAt(pointer, 0);
        if (region.Start != pointer || !region.Owned) throw new InvalidOperationException("Expected an owned memory allocation.");
        return region;
    }

    [Jazor(Op.Import, "native int System.Runtime.InteropServices.Marshal::ReAllocHGlobal(native int, native int)", DifferentialCase = AllocationCase)]
    [Jazor(Op.Import, "void* System.Runtime.InteropServices.NativeMemory::Realloc(void*, native uint)", DifferentialCase = AllocationCase)]
    public static int Reallocate(int pointer, nint size)
    {
        if (pointer == 0) return Allocate(size);
        // 分配失败时原地址仍归调用方所有。拷贝完成之前不释放原区间。
        var region = OwnedRegion(pointer);
        int next = Allocate(size);
        int length = JsRuntime.Length(region.Bytes);
        int keep = size < length ? (int)size : length;
        if (keep != 0) BlockCopy(JsRuntime.RawNumber(next), JsRuntime.RawNumber(pointer), JsRuntime.RawNumber(keep));
        Free(pointer);
        return next;
    }
}
