using System.Runtime.InteropServices;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>句柄的目标和可选的固定区间属于槽位。复制 GCHandle 只复制槽号。</summary>
internal sealed class HandleSlot : IShapeObject
{
    public object? Value { get; set; }
    public WeakReferenceStorage? Weak { get; set; }
    public bool Pinned { get; set; }
    public MemoryRegion? Region { get; set; }
}

/// <summary>替换 CoreLib 中访问 CLR 句柄表的操作。GCHandle 自身的检查、转换和释放仍按托管 IL 执行。</summary>
/// <remarks>槽号只在当前 JS agent 中有效。偶数为槽号，低位由 CoreLib 标记固定句柄。
/// JS 没有终结器复活阶段，两种弱句柄都通过 WeakRef 获取目标。</remarks>
[Chunk("bcl/GCHandleModule.js")]
internal static class GCHandleModule
{
    private const string Case = "PinnedHandles.Lifetime";
    private static Map<int, HandleSlot>? _slots;
    private static int _last;

    [Jazor(Op.Import, "bool System.Runtime.InteropServices.Marshal::IsPinnable(object)", DifferentialCase = Case)]
    public static bool IsPinnable(object? value) => value == null || RuntimeModule.IsString(value) ||
        JsRuntime.IsTypedArray(value) || ArrayModule.IsBooleanArray(value);

    [Jazor(Op.Import, "native int System.Runtime.InteropServices.GCHandle::InternalAlloc(object, System.Runtime.InteropServices.GCHandleType)", DifferentialCase = Case)]
    public static int Allocate(object? value, GCHandleType type)
    {
        var slots = _slots ??= new Map<int, HandleSlot>();
        var entry = new HandleSlot { Pinned = type == GCHandleType.Pinned };
        if (type is GCHandleType.Weak or GCHandleType.WeakTrackResurrection) entry.Weak = new WeakReferenceStorage();
        // 不复用上一个刚释放的句柄，避免无意间将过期副本解释成新目标。
        do { _last = _last == int.MaxValue - 1 ? 2 : _last + 2; } while (slots.Has(_last));
        Assign(entry, value);
        slots.Set(_last, entry);
        return _last;
    }

    private static HandleSlot Slot(int id) => _slots?.Get(id) ??
        throw new InvalidOperationException(FrameworkResources.InvalidOperation_HandleIsNotInitialized);

    [Jazor(Op.Import, "void System.Runtime.InteropServices.GCHandle::InternalFree(native int)", DifferentialCase = Case)]
    public static void Free(int id)
    {
        var entry = Slot(id);
        _slots!.Delete(id);
        if (entry.Region != null) MemoryModule.Release(entry.Region);
    }

    [Jazor(Op.Import, "object System.Runtime.InteropServices.GCHandle::InternalGet(native int)", DifferentialCase = Case)]
    public static object? Get(int id)
    {
        var entry = Slot(id);
        return entry.Weak == null ? entry.Value : WeakReferenceModule.Target(entry.Weak);
    }

    [Jazor(Op.Import, "void System.Runtime.InteropServices.GCHandle::InternalSet(native int, object)", DifferentialCase = Case)]
    public static void Set(int id, object? value) => Assign(Slot(id), value);

    private static void Assign(HandleSlot entry, object? value)
    {
        if (entry.Weak != null)
        {
            WeakReferenceModule.SetTarget(entry.Weak, value);
            return;
        }
        // 先持有新目标再释放旧目标。同一缓冲区的不同窗口不能因重新赋值而改变基址。
        var previous = entry.Region;
        entry.Region = entry.Pinned && value != null ? MemoryModule.Retain(value) : null;
        entry.Value = value;
        if (previous != null) MemoryModule.Release(previous);
    }

    [Jazor(Op.Import, "instance native int System.Runtime.InteropServices.GCHandle::AddrOfPinnedObject()", DifferentialCase = Case)]
    public static int Address(in GCHandle handle)
    {
        int id = (int)GCHandle.ToIntPtr(handle);
        if (id == 0) throw new InvalidOperationException(FrameworkResources.InvalidOperation_HandleIsNotInitialized);
        if ((id & 1) == 0) throw new InvalidOperationException(FrameworkResources.InvalidOperation_HandleIsNotPinned);
        var entry = Slot(id & -2);
        if (entry.Region == null) return 0;
        return entry.Region.Start + (JsRuntime.IsBufferView(entry.Value) ? JsRuntime.ByteOffset(entry.Value) : 0);
    }
}
