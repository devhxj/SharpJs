using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>由集合构造或查询创建时确定的键比较规则，存放在弱表中，不占用业务属性名。</summary>
internal sealed class KeyComparison : IShapeObject
{
    public object? Comparer { get; init; }
    public object? Normalize { get; init; }
    public bool Collated { get; init; }
    public string? Element { get; init; }
    public string? EqualitySlot { get; init; }
    public string? HashSlot { get; init; }
    public bool NonNegativeHash { get; init; }
}

/// <summary>为字典与集合共用键索引、比较器策略和存储顺序。</summary>
[SharpJs.Web.Chunk("bcl/KeyCollectionModule.js")]
internal static partial class KeyCollectionModule
{
    private static KeyComparison? _defaults;

    private static KeyComparison Policy(object? storage) =>
        MetadataModule.Read(storage).KeyComparison ?? (_defaults ??= new KeyComparison());

    /// <summary>字符串的备用键视图保留源集合。逆变传入的 EqualityComparer&lt;object&gt; 能比较字符串，
    /// 但没有 ReadOnlySpan&lt;char&gt; 的相等协议，不能只按实际键值判断。</summary>
    internal static object CharacterLookup(object? collection)
    {
        var storage = RuntimeModule.EnsureNotNull(collection);
        var comparer = Policy(storage).Comparer;
        var layout = MetadataModule.Read(comparer);
        if (comparer != null && !layout.BuiltinStringComparer && layout.DefaultComparisonType != RuntimeModule.StringTypeName)
            throw new InvalidOperationException("The comparer does not support this alternate key.");
        return storage!;
    }

    /// <summary>显式比较器保留原实例。未提供实例时与 EqualityComparer&lt;T&gt;.Default 共享闭合工厂。</summary>
    internal static object KeyComparer(object? storage, string types, string element) =>
        Policy(RuntimeModule.EnsureNotNull(storage)).Comparer ?? ComparerT1Module.DefaultComparer(types, element);

    /// <summary>字典、集合和查询共用的比较器策略。用户方法须保留原接收者和实际闭合的接口槽。</summary>
    /// <remarks>用户比较器可能是装箱的可变结构体。不能拆箱或复制它，也不能把比较器挂在键对象上。
    /// 默认比较器可能通过逆变传入，实际载荷取自工厂。序号比较器保留原键，仅对索引做大小写转换。</remarks>
    internal static void AttachKeyComparer(object? storage, object? comparer, string? equals, string? hash,
        bool nonNegativeHash = false)
    {
        if (JsRuntime.IsNullish(comparer) && !nonNegativeHash) return;
        var layout = MetadataModule.Read(comparer);
        var custom = JsRuntime.IsNotNullish(comparer) && !layout.BuiltinStringComparer && layout.DefaultComparisonType == null;
        MetadataModule.Define(storage).KeyComparison = new KeyComparison
        {
            Comparer = comparer, Normalize = layout.KeyNormalizer, Element = layout.DefaultComparisonType,
            Collated = StringComparerModule.UsesCollation(comparer),
            // 只读 Count 或 Comparer 的程序不需要调用槽，编译器会裁剪这些方法。
            EqualitySlot = custom ? equals : null, HashSlot = custom ? hash : null,
            NonNegativeHash = nonNegativeHash
        };
    }

    /// <summary>字典和集合使用相同的槽位和游标。只有字典需要在每个有效键旁保存一个值。</summary>
    /// <remarks>JS Set 会合并正负零，删除后插入始终排在末尾。按键表的实际位置枚举，
    /// 既能复用空位，也允许用户比较器区分共用一个 JS 表示的值。</remarks>
    internal static unsafe object CreateKeyCollection(bool dictionary, string types, object? box)
    {
        var storage = JsRuntime.NewObject();
        CollectionModule.RegisterSequence(storage, dictionary ? CollectionModule.DictionaryKind : CollectionModule.SetKind, types, box);
        ResetKeyStorage(storage, dictionary);
        JsRuntime.SetIterator(storage, JsRuntime.BindReceiver(JsRuntime.Function(&OpenKeyCursor), storage));
        return storage;
    }

    /// <summary>Keys 与 Values 是各自唯一的只读视图。枚举每次查询当前槽位，避免缓存可过期的数组。</summary>
    internal static unsafe object? Project(object? storage, bool keys, string types, object? box)
    {
        if (storage is null) throw new NullReferenceException();
        string key = keys ? "$keyView" : "$valueView";
        if (JsRuntime.Get(storage, key) is { } current) return current;
        var view = JsRuntime.NewObject();
        CollectionModule.RegisterKeyProjection(view, storage, keys, types, box);
        JsRuntime.Set(view, "$field", keys ? "$keys" : "$values");
        JsRuntime.SetIterator(view, JsRuntime.BindReceiver(JsRuntime.Function(&OpenKeyCursor), view));
        JsRuntime.Set(storage, key, view);
        return view;
    }

    private static unsafe object? OpenKeyCursor(object? storage)
    {
        var cursor = JsRuntime.NewObject();
        if (CollectionModule.IsKeyProjection(storage))
        {
            JsRuntime.Set(cursor, "field", JsRuntime.Get(storage, "$field"));
            storage = CollectionModule.ViewSource(storage);
        }
        JsRuntime.Set(cursor, "storage", storage);
        CollectionModule.CaptureVersion(cursor, storage);
        JsRuntime.SetInt32(cursor, "index", 0);
        JsRuntime.Set(cursor, "next", JsRuntime.BindReceiver(JsRuntime.Function(&AdvanceKeyCursor), cursor));
        return cursor;
    }

    // 只有插入新键使活动枚举器失效。每次移动重新读取槽位，反映覆盖、删除和清空。
    private static object? AdvanceKeyCursor(object? cursor)
    {
        var storage = JsRuntime.Get(cursor, "storage");
        CollectionModule.CheckVersion(cursor, storage);
        int index = NextKeyIndex(storage, JsRuntime.GetInt32(cursor, "index"));
        if (index < 0) return EnumerableModule.CursorResult(true, JsRuntime.Undefined());
        JsRuntime.SetInt32(cursor, "index", index + 1);
        var field = JsRuntime.Get(cursor, "field");
        return EnumerableModule.CursorResult(false, JsRuntime.IsNullish(field) ? KeyEntryAt(storage, index)
            : JsRuntime.GetIndex(JsRuntime.Get(storage, JsRuntime.ObjectText(field)), index));
    }

    // 枚举和 CopyTo 按相同顺序跳过空闲槽。直接读取槽位，不能再次调用用户的散列或相等方法。
    internal static int NextKeyIndex(object? storage, int start)
    {
        var keys = JsRuntime.Get(storage, "$keys");
        var next = JsRuntime.Get(storage, "$next");
        for (int i = start; i < JsRuntime.Length(keys); i++)
            if (JsRuntime.IntegerValue(JsRuntime.GetIndex(next, i)) >= -1) return i;
        return -1;
    }

    /// <summary>以可枚举的有效键构造 JSON 属性，不泄漏桶、游标或删除槽。
    /// 无原型对象让 "__proto__" 和普通字符串键具有同一行为。</summary>
    internal static object JsonProperties(object storage)
    {
        var result = JsRuntime.NewPropertyMap();
        var keys = JsRuntime.Get(storage, "$keys");
        var values = JsRuntime.Get(storage, "$values");
        for (int i = NextKeyIndex(storage, 0); i >= 0; i = NextKeyIndex(storage, i + 1))
        {
            var key = RuntimeModule.HostScalar(JsRuntime.GetIndex(keys, i));
            JsRuntime.Set(result, JsRuntime.ObjectText(key), JsRuntime.GetIndex(values, i));
        }
        return result;
    }

    private static object? KeyEntryAt(object? storage, int index)
    {
        var key = JsRuntime.GetIndex(JsRuntime.Get(storage, "$keys"), index);
        var values = JsRuntime.Get(storage, "$values");
        return JsRuntime.IsNullish(values) ? key : KeyValuePairT2Module.Create(key, JsRuntime.GetIndex(values, index));
    }

    /// <summary>按指定的上限复制。HashSet 允许 count 超过已有元素数，但仍按请求的 count 验证目标容量。</summary>
    internal static void CopyKeyEntries(object? storage, object? array, int arrayIndex, int count, string? field = null)
    {
        if (JsRuntime.IsNullish(storage)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(array)) throw new ArgumentNullException("array");
        if (CollectionModule.IsDictionaryCarrier(storage))
        {
            if (arrayIndex < 0 || arrayIndex > JsRuntime.Length(array)) throw new ArgumentOutOfRangeException("index");
        }
        else if (arrayIndex < 0) throw new ArgumentOutOfRangeException("arrayIndex");
        if (count < 0) throw new ArgumentOutOfRangeException("count");
        if (count > JsRuntime.Length(array) - arrayIndex)
            throw new ArgumentException("Not enough space is available in the destination array.");
        bool copy = MetadataModule.Read(array).CopyElements;
        int index = -1;
        for (int i = 0; i < count; i++)
        {
            index = NextKeyIndex(storage, index + 1);
            if (index < 0) break;
            var item = field == null ? KeyEntryAt(storage, index) : JsRuntime.GetIndex(JsRuntime.Get(storage, field), index);
            ArrayModule.StoreElement(array, arrayIndex + i, copy, item);
        }
    }

    /// <summary>Values 使用值类型的默认比较，不能复用字典的键比较器。</summary>
    internal static bool ContainsValue(object? storage, object? item, string tag)
    {
        var values = JsRuntime.Get(storage, "$values");
        for (int i = NextKeyIndex(storage, 0); i >= 0; i = NextKeyIndex(storage, i + 1))
            if (RuntimeModule.ValueEquals(JsRuntime.GetIndex(values, i), item, tag)) return true;
        return false;
    }

    /// <summary>从源序列按值插入。比较器抛错时也要关闭源迭代器。</summary>
    internal static object PopulateSet(object set, object? source, string tag, string? defaults = null)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("collection");
        bool sameType = CollectionModule.IsSetCarrier(source) && JsRuntime.StrictEquals(MetadataModule.Read(source).TypeName, MetadataModule.Read(set).TypeName);
        if (sameType && SameKeyComparer(set, source, tag, defaults)) return CopySet(set, source, tag);
        // ICollection<T> 给出初始容量。无 Count 的迭代器不能为了预估大小而预先枚举。
        var items = CollectionModule.UnwrapView(source);
        if (CollectionModule.IsSequenceCarrier(items) || CollectionModule.IsSetCarrier(items) || CollectionModule.IsDictionaryCarrier(items))
            ReserveKeys(set, CollectionModule.CarrierCount(items));
        // 构造器未命中复制分支后进入 UnionWith。空目标会再询问一次目标比较器，
        // 前次判断可能改变状态，所以不能合并这两次有副作用的 Equals。
        if (sameType && SameKeyComparer(set, source, tag, defaults)) return CopySet(set, source, tag);
        var cursor = CollectionModule.GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) break;
                KeySlot(set, RuntimeModule.ValueArgument(JsRuntime.Get(step, "value")), tag, true, false);
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
        // CoreLib 以整数除法比较阈值 3。构造期间不会出现空闲槽，压缩只改变容量。
        int count = JsRuntime.GetInt32(set, "$count");
        if (count > 0 && KeyCapacity(set) >= 4.0 * count) SetKeyCapacity(set, HashCapacity(count));
        return set;
    }

    internal static bool SameKeyComparer(object set, object? source, string tag, string? defaults)
    {
        var target = Policy(set).Comparer;
        var original = Policy(source).Comparer;
        if (MetadataModule.Method(target, "$objectEquals") is { } equals)
        {
            // EqualityComparersAreEqual 调用目标实例的 Equals(object)，即使两者引用相同。
            // 默认实例只在回调确实能观察到它时创建。
            original ??= ComparerT1Module.DefaultComparer(defaults!, tag);
            return JsRuntime.Truthy(JsRuntime.Apply1(equals, target, original));
        }
        if (JsRuntime.StrictEquals(target, original)) return true;
        if (JsRuntime.IsNullish(target)) return MetadataModule.Read(original).DefaultComparisonType == tag;
        if (JsRuntime.IsNullish(original)) return MetadataModule.Read(target).DefaultComparisonType == tag;
        return RuntimeModule.FieldEquals(target, original, "");
    }

    private static object CopySet(object set, object? source, string tag)
    {
        int count = JsRuntime.GetInt32(source, "$count");
        if (count == 0) return set;
        int capacity = KeyCapacity(source);
        var keys = JsRuntime.Get(source, "$keys");
        if (GrowCapacity(count + 1) < capacity)
        {
            // 稀疏源按有效槽顺序重建，用户散列和冲突相等回调都可观察。
            ReserveKeys(set, count);
            for (int at = NextKeyIndex(source, 0); at >= 0; at = NextKeyIndex(source, at + 1))
                KeySlot(set, RuntimeModule.ValueArgument(JsRuntime.GetIndex(keys, at)), tag, true, false);
            return set;
        }
        // 密集源复制整个索引，保留空闲链，避免再次调用用户代码。每份容器独立修改自己的存储。
        SetKeyCapacity(set, capacity);
        JsRuntime.Set(set, "$buckets", JsRuntime.CopyBuckets(JsRuntime.KeyBuckets(source)));
        JsRuntime.Set(set, "$next", JsRuntime.SnapshotIterable(JsRuntime.Get(source, "$next")));
        JsRuntime.SetInt32(set, "$free", JsRuntime.GetInt32(source, "$free"));
        JsRuntime.SetInt32(set, "$count", count);
        var norms = JsRuntime.Get(source, "$norms");
        if (JsRuntime.IsNotNullish(norms)) JsRuntime.Set(set, "$norms", JsRuntime.SnapshotIterable(norms));
        var copy = JsRuntime.Get(set, "$keys");
        for (int i = 0; i < JsRuntime.Length(keys); i++)
            JsRuntime.SetIndex(copy, i, RuntimeModule.ValueArgument(JsRuntime.GetIndex(keys, i)));
        return set;
    }

    // 首次插入前的查询不执行用户 GetHashCode。Clear 之后仍保留桶、比较器和版本。
    internal static void ResetKeyStorage(object? storage, bool dictionary)
    {
        if (JsRuntime.KeyBuckets(storage) == null) JsRuntime.Set(storage, "$keys", JsRuntime.NewArray());
        else
        {
            // 惰性容量计算只需保留历次 Clear 前使用过的最大槽数。
            int used = JsRuntime.Length(JsRuntime.Get(storage, "$keys"));
            if (used > JsRuntime.IntegerValue(JsRuntime.Get(storage, "$used"))) JsRuntime.SetInt32(storage, "$used", used);
            ResetKeyIndex(storage);
        }
        if (dictionary) JsRuntime.Set(storage, "$values", JsRuntime.NewArray());
        JsRuntime.SetInt32(storage, "$count", 0);
    }

    /// <summary>字典、集合和分组保存原键。索引按规范化键选桶，在冲突链上调用声明类型的比较器。</summary>
    /// <remarks>Map 保存链首。有效槽的 next 为 -1 或后继下标，空闲链用 -3 - next 编码，
    /// 因此空闲槽总小于 -1，允许集合保存 null。只有规范化策略需要额外的键副本。</remarks>
    private static void ResetKeyIndex(object? storage)
    {
        JsRuntime.Set(storage, "$buckets", new Map<object?, int>());
        JsRuntime.Set(storage, "$keys", JsRuntime.NewArray());
        if (JsRuntime.IsNotNullish(Policy(storage).Normalize))
            JsRuntime.Set(storage, "$norms", JsRuntime.NewArray());
        JsRuntime.Set(storage, "$next", JsRuntime.NewArray());
        JsRuntime.SetInt32(storage, "$free", -1);
    }

    /// <summary>查询返回已有下标或 -1。允许插入时，新下标按位取反返回，避免二次执行用户散列和相等方法。</summary>
    /// <remarks>所有可能抛错的比较均发生在修改存储之前。移除后调用方仍可用下标清除字典的值。</remarks>
    internal static int KeySlot(object? storage, object? key, string tag, bool insert, bool remove)
    {
        var buckets = JsRuntime.KeyBuckets(storage);
        if (buckets == null)
        {
            if (!insert) return -1;
            ResetKeyIndex(storage);
            buckets = JsRuntime.KeyBuckets(storage)!;
        }
        var policy = Policy(storage);
        var normalizer = policy.Normalize;
        var normalized = JsRuntime.IsNotNullish(normalizer) ? JsRuntime.Invoke1(normalizer, key) : key;
        tag = policy.Element ?? tag;
        var hashSlot = policy.HashSlot;
        var custom = JsRuntime.IsNotNullish(hashSlot);
        // 默认基元使用 SameValueZero。显式比较器可以改变基元的相等关系，必须先取用户散列。
        // HashSet 的空键不调用 GetHashCode，仍允许 Equals 将它与其他零散列的键比较。
        var hash = normalized;
        if (policy.Collated) hash = JsRuntime.ToI32Object(0);
        else if (custom)
            hash = JsRuntime.IsNullish(key) ? JsRuntime.ToI32Object(0) :
                JsRuntime.InvokeMethod1(policy.Comparer, hashSlot!, RuntimeModule.ValueArgument(key));
        else if (MetadataModule.HasIdentity(normalized)) hash = JsRuntime.ToI32Object(HashCodeModule.ValueHash(RuntimeModule.ValueArgument(normalized), tag));
        // Lookup 将有符号散列映射到非负整数。HashSet 和 Dictionary 保留全部位。
        // 直接作为 Map 键的基元不经过此步骤，避免截断字符串和大整数。
        if (policy.NonNegativeHash && (custom || MetadataModule.HasIdentity(normalized)))
            hash = JsRuntime.ToI32Object(JsRuntime.IntegerValue(hash) & int.MaxValue);
        var head = buckets.Has(hash) ? buckets.Get(hash) : -1;
        var keys = JsRuntime.Get(storage, "$keys");
        var norms = JsRuntime.Get(storage, "$norms");
        var next = JsRuntime.Get(storage, "$next");
        var previous = -1;
        for (int i = head; i >= 0; i = JsRuntime.IntegerValue(JsRuntime.GetIndex(next, i)))
        {
            var previousKey = JsRuntime.GetIndex(norms ?? keys, i);
            if (policy.Collated ? StringComparerModule.StringEquals(policy.Comparer, previousKey, key) :
                custom ? JsRuntime.Truthy(JsRuntime.InvokeMethod2(policy.Comparer,
                policy.EqualitySlot!, RuntimeModule.ValueArgument(previousKey), RuntimeModule.ValueArgument(key))) :
                RuntimeModule.ValueEquals(previousKey, normalized, tag))
            {
                if (remove)
                {
                    int tail = JsRuntime.IntegerValue(JsRuntime.GetIndex(next, i));
                    if (previous >= 0) JsRuntime.SetIndexInt32(next, previous, tail);
                    else if (tail < 0) buckets.Delete(hash);
                    else buckets.Set(hash, tail);
                    JsRuntime.SetIndex(keys, i, null);
                    if (JsRuntime.IsNotNullish(norms)) JsRuntime.SetIndex(norms, i, null);
                    JsRuntime.SetIndexInt32(next, i, -3 - JsRuntime.GetInt32(storage, "$free"));
                    JsRuntime.SetInt32(storage, "$free", i);
                    JsRuntime.SetInt32(storage, "$count", JsRuntime.GetInt32(storage, "$count") - 1);
                }
                return i;
            }
            previous = i;
        }
        if (!insert) return -1;
        var index = JsRuntime.GetInt32(storage, "$free");
        if (index < 0) index = JsRuntime.Length(keys);
        else JsRuntime.SetInt32(storage, "$free", -3 - JsRuntime.IntegerValue(JsRuntime.GetIndex(next, index)));
        JsRuntime.SetIndex(keys, index, key);
        if (JsRuntime.IsNotNullish(norms)) JsRuntime.SetIndex(norms, index, normalized);
        JsRuntime.SetIndexInt32(next, index, head);
        buckets.Set(hash, index);
        // Distinct 和 GroupBy 只需要索引，未登记容器的计数和枚举版本。
        if (CollectionModule.IsDictionaryCarrier(storage) || CollectionModule.IsSetCarrier(storage))
        {
            JsRuntime.SetInt32(storage, "$count", JsRuntime.GetInt32(storage, "$count") + 1);
            CollectionModule.InvalidateCursors(storage);
        }
        return ~index;
    }
}
