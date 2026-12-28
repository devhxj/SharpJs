using SharpJs.Web;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    // Map 是原生索引。条目位置和 CLR 可观察的枚举顺序由载体分别保存。
    [ESInline("__arg1.$buckets")]
    internal static extern Map<object?, int>? KeyBuckets(object? storage);
}

public static partial class RuntimeModule
{
    /// <summary>基元可直接使用 SameValueZero，引用和函数需要考虑装箱值、用户重写与委托调用列表。</summary>
    private static bool NeedsKeyHash(object? value) =>
        JsRuntime.IsNotNullish(value) && (JsRuntime.Equal(JsRuntime.TypeOf(value), "object") || IsFunction(value));

    /// <summary>字典、集合和分组保存原键。索引按规范化键选桶，在冲突链上调用声明类型的比较器。</summary>
    /// <remarks>Map 保存链首，$next 同时用作删除后的空闲链。空槽只由链标记，允许集合用 null 作为有效键。</remarks>
    private static void ResetKeyIndex(object? storage)
    {
        JsRuntime.Set(storage, "$buckets", new Map<object?, int>());
        JsRuntime.Set(storage, "$keys", JsRuntime.NewArray());
        JsRuntime.Set(storage, "$norms", JsRuntime.NewArray());
        JsRuntime.Set(storage, "$next", JsRuntime.NewArray());
        JsRuntime.SetInt32(storage, "$free", -1);
    }

    /// <summary>查询返回已有下标或 -1。允许插入时，新下标按位取反返回，避免二次执行用户散列和相等方法。</summary>
    /// <remarks>所有可能抛错的比较均发生在修改存储之前。移除时摘链，调用方仍能用下标读到原键。</remarks>
    private static int KeySlot(object? storage, object? key, string tag, bool insert, bool remove)
    {
        var buckets = JsRuntime.KeyBuckets(storage);
        if (buckets == null)
        {
            if (!insert) return -1;
            ResetKeyIndex(storage);
            buckets = JsRuntime.KeyBuckets(storage)!;
        }
        var normalizer = JsRuntime.Get(storage, JsRuntime.KeyNormalizer);
        var normalized = JsRuntime.IsNotNullish(normalizer) ? JsRuntime.Invoke1(normalizer, key) : key;
        // 基元直接利用 Map 的 SameValueZero。自定义值的 GetHashCode 接收副本，真实箱保留身份。
        var hash = normalized;
        if (NeedsKeyHash(normalized))
        {
            var value = JsRuntime.IsNotNullish(JsRuntime.Get(normalized, "$clone")) && !IsBox(normalized)
                ? Clone(normalized) : normalized;
            hash = JsRuntime.ToI32Object(ValueHash(value, tag));
        }
        var head = buckets.Has(hash) ? buckets.Get(hash) : -1;
        var norms = JsRuntime.Get(storage, "$norms");
        var next = JsRuntime.Get(storage, "$next");
        var previous = -1;
        for (int i = head; i >= 0; i = JsRuntime.IntegerValue(JsRuntime.GetIndex(next, i)))
        {
            if (ValueEquals(JsRuntime.GetIndex(norms, i), normalized, tag))
            {
                if (remove)
                {
                    int tail = JsRuntime.IntegerValue(JsRuntime.GetIndex(next, i));
                    if (previous >= 0) JsRuntime.SetIndexInt32(next, previous, tail);
                    else if (tail < 0) buckets.Delete(hash);
                    else buckets.Set(hash, tail);
                    JsRuntime.SetIndex(norms, i, null);
                    JsRuntime.SetIndexInt32(next, i, JsRuntime.GetInt32(storage, "$free"));
                    JsRuntime.SetInt32(storage, "$free", i);
                }
                return i;
            }
            previous = i;
        }
        if (!insert) return -1;
        var index = JsRuntime.GetInt32(storage, "$free");
        if (index < 0) index = JsRuntime.Length(norms);
        else JsRuntime.SetInt32(storage, "$free", JsRuntime.IntegerValue(JsRuntime.GetIndex(next, index)));
        JsRuntime.SetIndex(JsRuntime.Get(storage, "$keys"), index, key);
        JsRuntime.SetIndex(norms, index, normalized);
        JsRuntime.SetIndexInt32(next, index, head);
        buckets.Set(hash, index);
        return ~index;
    }
}
