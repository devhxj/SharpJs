using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>由集合模块弱表持有的私有状态。包装器和游标只在自身可达时保留源对象。</summary>
internal sealed class CollectionState : IShapeObject
{
    public string? Kind { get; set; }
    /// <summary>冻结后保存构造时的闭合键类型，普通可变集合为 null。备用键查找沿用原索引的类型。</summary>
    public string? FrozenKeyType { get; set; }
    public bool Concurrent { get; set; }
    public int Version { get; set; }
    public int Capacity { get; set; }
    public object? Source { get; set; }
    public Array<object?>? Buffer { get; set; }
    public int Position { get; set; }
}

internal static partial class CollectionModule
{
    private const string StackKind = "stack", QueueKind = "queue";

    internal static bool IsBuffer(object? value) => State(value)?.Buffer != null;

    /// <summary>并发容器允许在枚举期间写入。字典实时读取键槽，袋在打开游标时复制当前元素。</summary>
    internal static object Concurrent(object instance)
    {
        State(instance)!.Concurrent = true;
        return instance;
    }

    /// <summary>栈和队列没有数组的类型或索引协议。只给实例安装原生迭代入口，内部数组按插入顺序存储。</summary>
    internal static unsafe object CreateBuffer(bool stack, string types, object? box)
    {
        var instance = JsRuntime.NewObject();
        RegisterSequence(instance, stack ? StackKind : QueueKind, types, box);
        State(instance)!.Buffer = new Array<object?>();
        JsRuntime.SetIterator(instance, JsRuntime.BindReceiver(JsRuntime.Function(&OpenBufferCursor), instance));
        return instance;
    }

    internal static Array<object?> BufferItems(object? instance)
    {
        if (JsRuntime.IsNullish(instance)) throw new NullReferenceException();
        return State(instance)!.Buffer!;
    }

    internal static void AppendBuffer(object? instance, object? item)
    {
        BufferItems(instance).Push(item);
        InvalidateCursors(instance);
    }

    private static unsafe object OpenBufferCursor(object? instance)
    {
        var cursor = JsRuntime.NewObject();
        CaptureVersion(cursor, instance);
        var state = State(cursor)!;
        state.Source = instance;
        if (State(instance)!.Concurrent)
        {
            // 单个执行环境中的袋从本地队尾取元素。枚举顺序和 TryTake 一致，
            // 但释放或替换源元素不能改变已经取得的枚举快照。
            var items = BufferItems(instance);
            state.Buffer = items.Slice(0, items.Length);
        }
        JsRuntime.Set(cursor, "next", JsRuntime.BindReceiver(JsRuntime.Function(&AdvanceBufferCursor), cursor));
        return cursor;
    }

    // 每次 next 先检查版本，再按逻辑下标读取。不能在创建枚举器时反转源数组或保存快照，
    // 否则两个并行枚举器会互相干扰，枚举中的 Push / Dequeue 也不会抛异常。
    private static object? AdvanceBufferCursor(object? cursor)
    {
        var state = State(cursor)!;
        var instance = state.Source;
        CheckVersion(cursor, instance);
        var source = State(instance)!;
        var items = state.Buffer ?? source.Buffer!;
        var index = state.Position;
        if (index >= items.Length) return EnumerableModule.CursorResult(true, JsRuntime.Undefined());
        state.Position = index + 1;
        if (JsRuntime.Equal(source.Kind, StackKind)) index = items.Length - index - 1;
        return EnumerableModule.CursorResult(false, RuntimeModule.Clone(items[index]));
    }
}
