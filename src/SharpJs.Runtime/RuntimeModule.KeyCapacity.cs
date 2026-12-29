using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>哈希集合的可观察容量。JS Map 自行分配存储，托管容量只影响公开属性、复制和游标版本。</summary>
/// <remarks>按需从初始容量和历史最大槽数重建增长过程。只做 Add 和查找的程序不会引入容量表。</remarks>
public static partial class RuntimeModule
{
    private static Array<string>? _hashCapacities;
    private const string CapacityCase = "language:collections/KeyCapacity.cs";

    private static int HashCapacity(int minimum)
    {
        var table = _hashCapacities ??= JsRuntime.SplitTags(FrameworkResources.HashCapacities);
        for (int i = 0; i < JsRuntime.Length(table); i++)
        {
            int capacity = JsRuntime.IntegerValue(table[i]);
            if (capacity >= minimum) return capacity;
        }
        // 超出 CoreLib 预计算表后按 HashHelpers.GetPrime 选取奇素数。
        // 101 是双重散列的步长常量，不能整除候选值减一。
        for (int value = minimum | 1; value < int.MaxValue; value += 2)
        {
            if ((value - 1) % 101 == 0) continue;
            int divisor = 3;
            while ((double)divisor * divisor <= value && value % divisor != 0) divisor += 2;
            if ((double)divisor * divisor > value) return value;
        }
        return minimum;
    }

    private static int GrowCapacity(int previous)
    {
        // HashHelpers.ExpandPrime 在最大一维数组长度处饱和。
        const int max = 0x7FFFFFC3;
        return previous > max / 2 && previous < max ? max : HashCapacity(previous * 2);
    }

    private static void SetKeyCapacity(object? storage, int capacity)
    {
        JsRuntime.SetInt32(storage, "$capacity", capacity);
        JsRuntime.SetInt32(storage, "$used", 0);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.HashSet<T>::get_Capacity()", DifferentialCase = CapacityCase)]
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.Dictionary<K, V>::get_Capacity()", DifferentialCase = CapacityCase)]
    public static int KeyCapacity(object? storage)
    {
        if (JsRuntime.IsNullish(storage)) throw new NullReferenceException();
        int capacity = JsRuntime.IntegerValue(JsRuntime.Get(storage, "$capacity"));
        int used = JsRuntime.IntegerValue(JsRuntime.Get(storage, "$used"));
        int slots = JsRuntime.Length(JsRuntime.Get(storage, "$keys"));
        if (slots > used) used = slots;
        while (capacity < used) capacity = GrowCapacity(capacity);
        SetKeyCapacity(storage, capacity);
        return capacity;
    }

    /// <summary>显式非零容量会立即分配桶。因此首次查找即使没有元素也会执行用户散列。</summary>
    public static object ReserveKeys(object storage, int capacity)
    {
        if (capacity < 0) throw new ArgumentOutOfRangeException("capacity");
        if (capacity > 0)
        {
            SetKeyCapacity(storage, HashCapacity(capacity));
            ResetKeyIndex(storage);
        }
        return storage;
    }

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.HashSet<T>::EnsureCapacity(int32)", DifferentialCase = CapacityCase)]
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.Dictionary<K, V>::EnsureCapacity(int32)", DifferentialCase = CapacityCase)]
    public static int EnsureKeyCapacity(object? storage, int capacity)
    {
        int current = KeyCapacity(storage);
        if (capacity < 0) throw new ArgumentOutOfRangeException("capacity");
        if (current >= capacity) return current;
        var result = HashCapacity(capacity);
        if (current == 0) ResetKeyIndex(storage);
        SetKeyCapacity(storage, result);
        // Dictionary 的扩容使已有枚举器失效。HashSet 的 EnsureCapacity 保留版本。
        if (IsDictionaryCarrier(storage)) InvalidateKeyCursors(storage);
        return result;
    }

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::TrimExcess()", DifferentialCase = CapacityCase)]
    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::TrimExcess()", DifferentialCase = CapacityCase)]
    public static void TrimKeys(object? storage) => TrimKeyCapacity(storage, CarrierCount(storage));

    /// <summary>只在容量确实缩小时压实有效槽，保持枚举顺序，按存储的散列重建冲突链。</summary>
    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::TrimExcess(int32)", DifferentialCase = CapacityCase)]
    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::TrimExcess(int32)", DifferentialCase = CapacityCase)]
    public static void TrimKeyCapacity(object? storage, int capacity)
    {
        if (JsRuntime.IsNullish(storage)) throw new NullReferenceException();
        int count = JsRuntime.GetInt32(storage, "$count");
        if (capacity < count) throw new ArgumentOutOfRangeException("capacity");
        int target = HashCapacity(capacity);
        if (target >= KeyCapacity(storage)) return;
        SetKeyCapacity(storage, target);
        InvalidateKeyCursors(storage);
        var keys = JsRuntime.Get(storage, "$keys");
        if (count == JsRuntime.Length(keys)) return;

        // 索引中 Map 的键即原散列。先沿旧链还原每个槽对应的桶，避免回调和额外常驻数组。
        var next = JsRuntime.Get(storage, "$next");
        var hashes = JsRuntime.NewArray();
        var buckets = JsRuntime.KeyBuckets(storage)!;
        var cursor = JsRuntime.Iterator(buckets);
        while (true)
        {
            var step = JsRuntime.Next(cursor);
            if (JsRuntime.GetBoolean(step, "done")) break;
            var pair = JsRuntime.Get(step, "value");
            var hash = JsRuntime.GetIndex(pair, 0);
            for (int i = JsRuntime.IntegerValue(JsRuntime.GetIndex(pair, 1)); i >= 0; i = JsRuntime.IntegerValue(JsRuntime.GetIndex(next, i)))
                JsRuntime.SetIndex(hashes, i, hash);
        }
        var values = JsRuntime.Get(storage, "$values");
        var norms = JsRuntime.Get(storage, "$norms");
        ResetKeyIndex(storage);
        if (JsRuntime.IsNotNullish(values)) JsRuntime.Set(storage, "$values", JsRuntime.NewArray());
        var index = JsRuntime.KeyBuckets(storage)!;
        int dest = 0;
        for (int i = 0; i < JsRuntime.Length(keys); i++)
        {
            if (JsRuntime.IntegerValue(JsRuntime.GetIndex(next, i)) < -1) continue;
            var hash = JsRuntime.GetIndex(hashes, i);
            JsRuntime.SetIndexInt32(JsRuntime.Get(storage, "$next"), dest, index.Has(hash) ? index.Get(hash) : -1);
            index.Set(hash, dest);
            JsRuntime.SetIndex(JsRuntime.Get(storage, "$keys"), dest, JsRuntime.GetIndex(keys, i));
            if (JsRuntime.IsNotNullish(norms)) JsRuntime.SetIndex(JsRuntime.Get(storage, "$norms"), dest, JsRuntime.GetIndex(norms, i));
            if (JsRuntime.IsNotNullish(values)) JsRuntime.SetIndex(JsRuntime.Get(storage, "$values"), dest, JsRuntime.GetIndex(values, i));
            dest++;
        }
    }

    private static void InvalidateKeyCursors(object? storage) =>
        JsRuntime.SetInt32(storage, "$version", JsRuntime.GetInt32(storage, "$version") + 1);
}
