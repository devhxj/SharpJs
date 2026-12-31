using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>WeakMap 没有 Clear。表的别名共享这一个可替换的存储位置，清空时直接丢弃旧图。</summary>
internal sealed class WeakTableStorage : IShapeObject
{
    public WeakMap<object, object?> Entries { get; set; } = null!;
}

/// <summary>用原生 WeakMap 按对象身份关联键和值，值对键的反向引用不会使键成为强根。</summary>
/// <remarks>键和载荷必须保留托管身份，不能经宿主参数转换拆掉装箱。字符串等 JS 基元
/// 没有独立的对象身份，不能作为弱键，也不能用强引用表代替。</remarks>
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.ConditionalWeakTable<TKey, TValue>")]
[Chunk("bcl/ConditionalWeakTableT2Module.js")]
internal static class ConditionalWeakTableT2Module
{
    private const string Case = "language:audit/storage/WeakKeys.cs";
    private const string FactoryCase = "language:audit/storage/WeakFactories.cs";

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConditionalWeakTable<TKey, TValue>::.ctor()",
        Context = ImportContext.Sequence, DifferentialCase = Case)]
    public static WeakTableStorage Create(string types, object? box)
    {
        var table = new WeakTableStorage { Entries = new WeakMap<object, object?>() };
        MetadataModule.TagResult(table, types);
        return table;
    }

    private static WeakMap<object, object?> Storage(WeakTableStorage table, object? key)
    {
        if (table == null) throw new NullReferenceException();
        if (key == null) throw new ArgumentNullException("key");
        if (!MetadataModule.HasIdentity(key))
            throw new NotSupportedException("Weak keys require object identity.");
        return table.Entries;
    }

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConditionalWeakTable<TKey, TValue>::Add(TKey, TValue)",
        DifferentialCase = Case)]
    public static void Add(WeakTableStorage table, object key, object? value)
    {
        var entries = Storage(table, key);
        if (JsRuntime.HasKey(entries, key)) throw new ArgumentException("An item with the same key has already been added.");
        JsRuntime.SetIdentity(entries, key, value);
    }

    /// <summary>允许存入 null。命中与否必须单独判断，异常发生时不能提前覆盖输出参数。</summary>
    [Jazor(Op.Import, "instance bool System.Runtime.CompilerServices.ConditionalWeakTable<TKey, TValue>::TryGetValue(TKey, TValue&)",
        DifferentialCase = Case)]
    public static bool TryGetValue(WeakTableStorage table, object key, out object? value)
    {
        var entries = Storage(table, key);
        bool found = JsRuntime.HasKey(entries, key);
        value = found ? JsRuntime.GetIdentity(entries, key) : null;
        return found;
    }

    [Jazor(Op.Import, "instance bool System.Runtime.CompilerServices.ConditionalWeakTable<TKey, TValue>::Remove(TKey)",
        DifferentialCase = Case)]
    public static bool Remove(WeakTableStorage table, object key) =>
        JsRuntime.SetDelete(Storage(table, key), key);

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.ConditionalWeakTable<TKey, TValue>::Clear()",
        DifferentialCase = Case)]
    public static void Clear(WeakTableStorage table)
    {
        if (table == null) throw new NullReferenceException();
        table.Entries = new WeakMap<object, object?>();
    }

    [Jazor(Op.Import, "instance TValue System.Runtime.CompilerServices.ConditionalWeakTable<TKey, TValue>::GetValue(TKey, System.Runtime.CompilerServices.ConditionalWeakTable`2/CreateValueCallback<TKey, TValue>)",
        DifferentialCase = FactoryCase)]
    public static object? GetValue(WeakTableStorage table, object key, object? createValueCallback)
    {
        if (table == null) throw new NullReferenceException();
        if (createValueCallback == null) throw new ArgumentNullException("createValueCallback");
        if (TryGetValue(table, key, out var value)) return value;
        return Publish(table, key, JsRuntime.Invoke1(createValueCallback, key));
    }

    [Jazor(Op.Import, "instance TValue System.Runtime.CompilerServices.ConditionalWeakTable<TKey, TValue>::GetOrCreateValue(TKey)",
        DifferentialCase = FactoryCase)]
    public static object? GetOrCreateValue(WeakTableStorage table, object key, ResultFactory? factory)
    {
        if (TryGetValue(table, key, out var value)) return value;
        return Publish(table, key, ActivatorModule.CreateInstance(factory));
    }

    // 工厂或构造器可以重入同一张表，清空存储或抢先添加该键。重新读取当前存储，
    // 包括已写入的 null。回调抛出异常时不会发布半成品。
    private static object? Publish(WeakTableStorage table, object key, object? value)
    {
        var entries = table.Entries;
        if (JsRuntime.HasKey(entries, key)) return JsRuntime.GetIdentity(entries, key);
        JsRuntime.SetIdentity(entries, key, value);
        return value;
    }
}
