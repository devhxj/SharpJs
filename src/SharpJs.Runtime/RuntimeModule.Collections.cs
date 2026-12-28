using SharpJs.Bindings;
using SharpJs.Web;
using Text = SharpJs.Web.String;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    private static object? Invoke2(object? fn, object? self, object? left, object? right)
    {
        var args = new SharpJs.Web.Array<object?>();
        args.Push(left);
        args.Push(right);
        return JsRuntime.ApplyMember(fn, self, args);
    }

    private static bool IsFunction(object? value) => JsRuntime.StrictEquals(JsRuntime.TypeOf(value), "function");

    private static object? OpenCollectionCursor(object? inner)
    {
        var cursor = JsRuntime.NewObject();
        JsRuntime.Set(cursor, "inner", inner);
        JsRuntime.Set(cursor, "next", JsRuntime.BindReceiver(new Func<object?, object?>(AdvanceCollectionCursor), cursor));
        JsRuntime.Set(cursor, "return", JsRuntime.BindReceiver(new Func<object?, object?>(CloseCursor), cursor));
        return cursor;
    }

    private static object? AdvanceCollectionCursor(object? cursor)
    {
        var inner = JsRuntime.Get(cursor, "inner");
        if (JsRuntime.IsNullish(inner)) return CursorResult(true, JsRuntime.Undefined());
        var step = JsRuntime.Next(inner);
        if (JsRuntime.GetBoolean(step, "done"))
        {
            // 正常耗尽只解除关联。提前结束才通过 return() 关闭底层迭代器。
            JsRuntime.Set(cursor, "inner", null);
            return CursorResult(true, JsRuntime.Undefined());
        }
        return CursorResult(false, JsRuntime.Get(step, "value"));
    }

    private static object? GetIterator(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new NullReferenceException();
        if (JsRuntime.HasSymbolIterator(source)) return JsRuntime.Iterator(source);
        if (JsRuntime.HasNext(source)) return source;
        return JsRuntime.Iterator(source);
    }

    /// <summary>把 JS 迭代器包装为带 Current 和版本快照的 CLR 枚举器。</summary>
    /// <remarks>首次写入前列表可能没有版本字段。保留 undefined，确保首次修改也能使快照失效。</remarks>
    [RuntimeIntrinsic(RuntimeOp.CollectionGetEnumerator)]
    [Jazor(Op.Compile, "instance System.Collections.Generic.List`1/Enumerator<T> System.Collections.Generic.List<T>::GetEnumerator()",
        nameof(RuntimeOp.CollectionGetEnumerator), DifferentialCase = "language:collections/ListForeach.cs")]
    [Jazor(Op.Compile, "instance System.Collections.Generic.Dictionary`2/Enumerator<K, V> System.Collections.Generic.Dictionary<K, V>::GetEnumerator()",
        nameof(RuntimeOp.CollectionGetEnumerator), DifferentialCase = "language:collections/DictionaryForeach.cs")]
    [Jazor(Op.Compile, "instance System.Collections.ObjectModel.ReadOnlyCollection<T>/Enumerator<T> System.Collections.ObjectModel.ReadOnlyCollection<T>::GetEnumerator()",
        nameof(RuntimeOp.CollectionGetEnumerator), DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    [Jazor(Op.Compile, "instance System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>::GetEnumerator()",
        nameof(RuntimeOp.CollectionGetEnumerator), DifferentialCase = "language:arrays/ArrayAsIEnumerable.cs")]
    // 非泛型枚举的值类型装箱由 GetCollectionEnumeratorCurrentObject 在读取时完成。
    [Jazor(Op.Compile, "instance System.Collections.IEnumerator System.Collections.IEnumerable::GetEnumerator()",
        nameof(RuntimeOp.CollectionGetEnumerator), DifferentialCase = "Interfaces.EnumerableNonGenericFirst")]
    public static object? GetCollectionEnumerator(object? source)
    {
        var enumerator = JsRuntime.NewObject();
        JsRuntime.Set(enumerator, "$cursor", GetIterator(source));
        // 非泛型 foreach 先用 isinst 判断是否需要释放。数组的非泛型枚举器没有 IDisposable，
        // 列表及包装的 JS 迭代器则必须在提前离开时把清理传给 return()。
        var types = new Array<string>();
        types.Push("System.Collections.IEnumerator");
        if (!IsArrayCarrier(source)) types.Push("System.IDisposable");
        JsRuntime.Set(enumerator, "$types", types);
        JsRuntime.Set(enumerator, "$source", source);
        JsRuntime.Set(enumerator, JsRuntime.ListVersion, JsRuntime.Get(source, JsRuntime.ListVersion));
        JsRuntime.Set(enumerator, "$current", JsRuntime.Undefined());
        return enumerator;
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionMoveNext)]
    public static bool MoveNextCollectionEnumerator(object? enumerator)
    {
        var e = Deref(enumerator);
        if (JsRuntime.IsNullish(e)) throw new NullReferenceException();
        if (!JsRuntime.StrictEquals(JsRuntime.Get(e, JsRuntime.ListVersion),
                JsRuntime.Get(JsRuntime.Get(e, "$source"), JsRuntime.ListVersion)))
            throw new InvalidOperationException("Collection was modified during enumeration.");
        var cursor = JsRuntime.Get(e, "$cursor");
        if (JsRuntime.IsNullish(cursor)) return false;
        var step = JsRuntime.Next(cursor);
        if (JsRuntime.GetBoolean(step, "done"))
        {
            JsRuntime.Set(e, "$cursor", null);
            JsRuntime.Set(e, "$current", JsRuntime.Undefined());
            return false;
        }
        JsRuntime.Set(e, "$current", JsRuntime.Get(step, "value"));
        return true;
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionCurrent)]
    public static object? GetCollectionEnumeratorCurrent(object? enumerator)
    {
        var e = Deref(enumerator);
        if (JsRuntime.IsNullish(e)) throw new NullReferenceException();
        return JsRuntime.Get(e, "$current");
    }

    /// <summary>非泛型 IEnumerator.Current 把值类型元素装箱成带 <c>$type</c> 的引用，引用类型与未知元素标签原样返回。</summary>
    /// <remarks>
    /// <see cref="RegisterListCarrier"/> 写入 <c>$listTypes</c>，CreateArray 写入 <c>$type</c>（引用数组另有
    /// <c>$elemType</c>）。只读包装先解到 <c>$items</c>。Set 载体没有元素标签，仍然返回原始值。
    /// </remarks>
    [RuntimeIntrinsic(RuntimeOp.CollectionCurrentObject)]
    public static object? GetCollectionEnumeratorCurrentObject(object? enumerator)
    {
        var e = Deref(enumerator);
        if (JsRuntime.IsNullish(e)) throw new NullReferenceException();
        var value = JsRuntime.Get(e, "$current");
        if (!IsRawElement(value)) return value;
        var tag = ElementTagOf(JsRuntime.Get(e, "$source"));
        return JsRuntime.IsNullish(tag) ? value : Box(tag!, value, true);
    }

    // JS 原始值才需要装箱；string 是引用类型，对象元素已经带着自己的类型。
    private static bool IsRawElement(object? value)
    {
        var type = JsRuntime.TypeOf(value);
        return Text.Equal(type, "number") || Text.Equal(type, "bigint") || Text.Equal(type, "boolean");
    }

    private static string? ElementTagOf(object? source)
    {
        if (IsCollectionView(source)) source = UnwrapCollectionView(source);
        if (JsRuntime.IsNullish(source)) return null;
        var listTypes = JsRuntime.Get(source, "$listTypes");
        if (JsRuntime.IsNotNullish(listTypes)) return JsRuntime.GetText(listTypes, "0");
        var elemType = JsRuntime.GetText(source, "$elemType");
        if (JsRuntime.IsNotNullish(elemType)) return elemType;
        var type = JsRuntime.GetText(source, "$type");
        if (JsRuntime.IsNotNullish(type) && Text.EndsWith(type, "[]"))
            return Text.Slice(type, 0, Text.Length(type) - 2);
        return null;
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionDispose)]
    public static void DisposeCollectionEnumerator(object? enumerator)
    {
        var e = Deref(enumerator);
        if (JsRuntime.IsNullish(e)) return;
        var cursor = JsRuntime.Get(e, "$cursor");
        JsRuntime.Set(e, "$cursor", null);
        if (JsRuntime.IsNotNullish(cursor)) JsRuntime.CloseIterator(cursor);
    }

    private static int DefaultCompare(object? left, object? right)
    {
        if (JsRuntime.IsNullish(left)) return JsRuntime.IsNullish(right) ? 0 : -1;
        if (JsRuntime.IsNullish(right)) return 1;
        if (JsRuntime.StrictEquals(left, right)) return 0;
        var lt = JsRuntime.TypeOf(left);
        var rt = JsRuntime.TypeOf(right);
        if (!JsRuntime.StrictEquals(lt, rt)) throw new NotSupportedException("Collection values are not comparable.");
        if (JsRuntime.StrictEquals(lt, "number"))
        {
            if (!JsRuntime.IsSelfEqual(left)) return JsRuntime.IsSelfEqual(right) ? -1 : 0;
            if (!JsRuntime.IsSelfEqual(right)) return 1;
        }
        if (JsRuntime.StrictEquals(lt, "number") || JsRuntime.StrictEquals(lt, "bigint") ||
            JsRuntime.StrictEquals(lt, "string") || JsRuntime.StrictEquals(lt, "boolean"))
        {
            if (JsRuntime.PrimitiveLess(left, right)) return -1;
            if (JsRuntime.PrimitiveLess(right, left)) return 1;
            return 0;
        }
        throw new NotSupportedException("Collection values require an explicit comparer.");
    }

    private static int Compare(object? comparer, object? left, object? right)
    {
        if (JsRuntime.IsNullish(comparer)) return DefaultCompare(left, right);
        if (IsFunction(comparer)) return JsRuntime.ToInt32(JsRuntime.ToNumber(Invoke2(comparer, null, left, right)));
        var compareMethod = JsRuntime.Get(comparer, "Compare");
        if (JsRuntime.IsNotNullish(compareMethod))
            return JsRuntime.ToInt32(JsRuntime.ToNumber(Invoke2(compareMethod, comparer, left, right)));
        var norm = JsRuntime.Get(comparer, JsRuntime.KeyNormalizer);
        if (JsRuntime.IsNotNullish(norm))
            return DefaultCompare(JsRuntime.Invoke1(norm, left), JsRuntime.Invoke1(norm, right));
        throw new NotSupportedException("Unsupported comparer for collection sort.");
    }

    public static void SortCollection(object? collection, object? comparer)
    {
        var c = Deref(collection);
        if (JsRuntime.IsNullish(c)) throw new NullReferenceException();
        var count = JsRuntime.Length(c);
        for (var i = 1; i < count; i++)
        {
            var value = JsRuntime.GetIndex(c, i);
            var j = i - 1;
            while (j >= 0 && Compare(comparer, JsRuntime.GetIndex(c, j), value) > 0)
            {
                JsRuntime.SetIndex(c, j + 1, JsRuntime.GetIndex(c, j));
                j--;
            }
            JsRuntime.SetIndex(c, j + 1, value);
        }
        // List.Sort 成功后即使元素顺序未变也会使枚举器失效。Array.Sort 不维护列表版本。
        MarkChanged(c);
    }

    /// <summary>创建保留原键和插入槽位的字典，比较时使用规范化后的键。</summary>
    /// <remarks>
    /// 三个并行数组按槽位对齐。空键标记空闲槽，此时 $norms 存储下一个空闲下标，
    /// $free 为链头，-1 表示链尾。$count 只统计有效槽，枚举按槽位顺序跳过空键。
    /// </remarks>
    public static object? CreateDictionary(object? comparer)
    {
        var map = JsRuntime.NewObject();
        JsRuntime.Set(map, "$kind", "Dictionary");
        JsRuntime.Set(map, JsRuntime.KeyNormalizer,
            JsRuntime.IsNotNullish(comparer) ? JsRuntime.Get(comparer, JsRuntime.KeyNormalizer) : null);
        ResetDictionaryStorage(map);
        JsRuntime.SetInt32(map, "$version", 0);
        JsRuntime.SetIterator(map, JsRuntime.BindReceiver(new Func<object?, object?>(OpenDictionaryCursor), map));
        return map;
    }

    private static object? OpenDictionaryCursor(object? map)
    {
        var cursor = JsRuntime.NewObject();
        JsRuntime.Set(cursor, "map", map);
        JsRuntime.SetInt32(cursor, "version", JsRuntime.GetInt32(map, "$version"));
        JsRuntime.SetInt32(cursor, "index", 0);
        JsRuntime.Set(cursor, "next", JsRuntime.BindReceiver(new Func<object?, object?>(AdvanceDictionaryCursor), cursor));
        return cursor;
    }

    // Adding a key invalidates a live enumerator. Updating, clearing and removing
    // leave it valid and must be visible on the next MoveNext.
    private static object? AdvanceDictionaryCursor(object? cursor)
    {
        var map = JsRuntime.Get(cursor, "map");
        if (JsRuntime.GetInt32(cursor, "version") != JsRuntime.GetInt32(map, "$version"))
            throw new InvalidOperationException("Collection was modified.");
        var keys = JsRuntime.Get(map, "$keys");
        for (int i = JsRuntime.GetInt32(cursor, "index"); i < JsRuntime.Length(keys); i++)
        {
            var key = JsRuntime.GetIndex(keys, i);
            if (JsRuntime.IsNullish(key)) continue;
            JsRuntime.SetInt32(cursor, "index", i + 1);
            return CursorResult(false, CreateKeyValuePair(key, JsRuntime.GetIndex(JsRuntime.Get(map, "$values"), i)));
        }
        return CursorResult(true, JsRuntime.Undefined());
    }

    private static object? NormalizeDictionaryKey(object? map, object? key)
    {
        var norm = JsRuntime.Get(map, JsRuntime.KeyNormalizer);
        return JsRuntime.IsNotNullish(norm) ? JsRuntime.Invoke1(norm, key) : key;
    }

    private static int FindKey(object? map, object? key)
    {
        // 所有按键操作都先检查接收者，再检查键，最后才允许调用比较器。
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("key");
        var norms = JsRuntime.Get(map, "$norms");
        var normalized = NormalizeDictionaryKey(map, key);
        var keys = JsRuntime.Get(map, "$keys");
        for (var i = 0; i < JsRuntime.Length(keys); i++)
            if (JsRuntime.IsNotNullish(JsRuntime.GetIndex(keys, i)) && ValueEquals(JsRuntime.GetIndex(norms, i), normalized, "")) return i;
        return -1;
    }

    public static int GetDictionaryCount(object? map)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        return JsRuntime.GetInt32(map, "$count");
    }

    public static void DictionarySetValue(object? map, object? key, object? value)
    {
        var index = FindKey(map, key);
        var values = JsRuntime.Get(map, "$values");
        if (index >= 0)
        {
            JsRuntime.SetIndex(values, index, value);
            return;
        }
        InsertDictionaryEntry(map, key, value);
    }

    public static void DictionaryAddValue(object? map, object? key, object? value)
    {
        if (FindKey(map, key) >= 0)
            throw new ArgumentException("An item with the same key has already been added.", "key");
        InsertDictionaryEntry(map, key, value);
    }

    private static void InsertDictionaryEntry(object? map, object? key, object? value)
    {
        var keys = JsRuntime.Get(map, "$keys");
        var values = JsRuntime.Get(map, "$values");
        var norms = JsRuntime.Get(map, "$norms");
        var index = JsRuntime.GetInt32(map, "$free");
        if (index < 0) index = JsRuntime.Length(keys);
        else JsRuntime.SetInt32(map, "$free", JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.GetIndex(norms, index))));
        JsRuntime.SetIndex(keys, index, key);
        JsRuntime.SetIndex(values, index, value);
        JsRuntime.SetIndex(norms, index, NormalizeDictionaryKey(map, key));
        JsRuntime.SetInt32(map, "$count", JsRuntime.GetInt32(map, "$count") + 1);
        JsRuntime.SetInt32(map, "$version", JsRuntime.GetInt32(map, "$version") + 1);
    }

    public static object? DictionaryGetValue(object? map, object? key)
    {
        var index = FindKey(map, key);
        if (index < 0) throw new KeyNotFoundException("The given key was not present in the dictionary.");
        return JsRuntime.GetIndex(JsRuntime.Get(map, "$values"), index);
    }

    public static bool DictionaryContainsKey(object? map, object? key) => FindKey(map, key) >= 0;

    public static bool DictionaryRemoveValue(object? map, object? key)
    {
        var index = FindKey(map, key);
        if (index < 0) return false;
        var keys = JsRuntime.Get(map, "$keys");
        var values = JsRuntime.Get(map, "$values");
        var norms = JsRuntime.Get(map, "$norms");
        var count = JsRuntime.GetInt32(map, "$count");
        // Null keys are illegal. Reuse their vacant slots in LIFO order.
        JsRuntime.SetIndex(keys, index, null);
        JsRuntime.SetIndex(values, index, null);
        JsRuntime.SetIndexInt32(norms, index, JsRuntime.GetInt32(map, "$free"));
        JsRuntime.SetInt32(map, "$free", index);
        JsRuntime.SetInt32(map, "$count", count - 1);
        return true;
    }

    public static void DictionaryClear(object? map)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        ResetDictionaryStorage(map);
    }

    // Clear 保留比较器和版本。存活的枚举器会在下次移动时从同一 map 重新读取槽位。
    private static void ResetDictionaryStorage(object? map)
    {
        JsRuntime.Set(map, "$keys", JsRuntime.NewArray());
        JsRuntime.Set(map, "$values", JsRuntime.NewArray());
        JsRuntime.Set(map, "$norms", JsRuntime.NewArray());
        JsRuntime.SetInt32(map, "$count", 0);
        JsRuntime.SetInt32(map, "$free", -1);
    }

    public static object? CreateKeyValuePair(object? key, object? value)
    {
        var pair = JsRuntime.NewObject();
        JsRuntime.Set(pair, "$key", key);
        JsRuntime.Set(pair, "$value", value);
        return pair;
    }

    public static object? GetKeyValuePairKey(object? pair)
    {
        var p = Deref(pair);
        if (JsRuntime.IsNullish(p)) throw new NullReferenceException();
        return JsRuntime.Get(p, "$key");
    }

    public static object? GetKeyValuePairValue(object? pair)
    {
        var p = Deref(pair);
        if (JsRuntime.IsNullish(p)) throw new NullReferenceException();
        return JsRuntime.Get(p, "$value");
    }

    public static bool ContainsSpanValue(object? span, object? item)
    {
        var s = Deref(span);
        var length = GetSpanLength(s);
        var source = JsRuntime.Get(s, "$arr");
        var start = JsRuntime.GetInt32(s, "$start");
        var text = JsRuntime.GetBoolean(s, "$str");
        for (var i = 0; i < length; i++)
        {
            var value = text ? JsRuntime.CharCodeAt(source, start + i) : JsRuntime.GetIndex(source, start + i);
            if (ValueEquals(value, item, "")) return true;
        }
        return false;
    }

    public static bool ContainsEnumerableValue(object? source, object? item)
    {
        RequireSequence(source);
        var cursor = GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return false;
                if (ValueEquals(JsRuntime.Get(step, "value"), item, "")) return true;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    public static bool AnyEnumerable(object? source, object? predicate)
    {
        RequireSequence(source);
        // 无谓词重载省略末尾参数，JS 收到 undefined。显式传入 null 必须在开始枚举前抛错。
        if (JsRuntime.StrictEquals(predicate, null)) throw new ArgumentNullException("predicate");
        var cursor = GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return false;
                if (JsRuntime.IsNullish(predicate)) return true;
                if (JsRuntime.Truthy(JsRuntime.Invoke1(predicate, JsRuntime.Get(step, "value")))) return true;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    // 查询对象只保存配置。工厂、逐项推进和缓冲阶段共享这些操作名，游标独占枚举状态。
    private const string QuerySelectMany = "many";
    private const string QueryTake = "take";
    private const string QueryDistinct = "distinct";
    private const string QueryReverse = "reverse";
    private const string QueryOrderBy = "orderby";
    private const string QueryGroupBy = "groupby";

    private static object? CreateCollectionQuery(object? source, object? selector, object? elementSelector, object? comparer, string kind, int count, bool descending)
    {
        RequireSequence(source);
        var query = JsRuntime.NewObject();
        JsRuntime.Set(query, "$source", source);
        JsRuntime.Set(query, "$selector", selector);
        JsRuntime.Set(query, "$elementSelector", elementSelector);
        JsRuntime.Set(query, "$comparer", comparer);
        JsRuntime.Set(query, "$kind", kind);
        JsRuntime.SetBoolean(query, "$descending", descending);
        JsRuntime.SetInt32(query, "$count", count);
        JsRuntime.SetIterator(query, JsRuntime.BindReceiver(new Func<object?, object?>(OpenQueryCursor), query));
        return query;
    }

    public static object? CreateDistinctQuery(object? source)
        => CreateCollectionQuery(source, null, null, null, QueryDistinct, 0, false);

    public static object? CreateTakeQuery(object? source, int count)
        => CreateCollectionQuery(source, null, null, null, QueryTake, count, false);

    public static object? CreateReverseQuery(object? source)
        => CreateCollectionQuery(source, null, null, null, QueryReverse, 0, false);

    public static object? CreateOrderByQuery(object? source, object? selector, object? comparer, bool descending)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(selector)) throw new ArgumentNullException("keySelector");
        return CreateCollectionQuery(source, selector, null, comparer, QueryOrderBy, 0, descending);
    }

    public static object? CreateGroupByQuery(object? source, object? keySelector, object? elementSelector, object? comparer)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(keySelector)) throw new ArgumentNullException("keySelector");
        // 与 Any 相同，仅省略实参时用恒等投影。
        if (JsRuntime.StrictEquals(elementSelector, null)) throw new ArgumentNullException("elementSelector");
        return CreateCollectionQuery(source, keySelector, elementSelector, comparer, QueryGroupBy, 0, false);
    }

    private static object? OpenQueryCursor(object? query)
    {
        var cursor = JsRuntime.NewObject();
        JsRuntime.Set(cursor, "query", query);
        JsRuntime.Set(cursor, "inner", GetIterator(JsRuntime.Get(query, "$source")));
        JsRuntime.Set(cursor, "seen", JsRuntime.NewArray());
        JsRuntime.SetInt32(cursor, "$remaining", JsRuntime.GetInt32(query, "$count"));
        JsRuntime.SetInt32(cursor, "$index", 0);
        JsRuntime.Set(cursor, "next", JsRuntime.BindReceiver(new Func<object?, object?>(AdvanceQueryCursor), cursor));
        JsRuntime.Set(cursor, "return", JsRuntime.BindReceiver(new Func<object?, object?>(CloseQueryCursor), cursor));
        return cursor;
    }

    private static object? CloseQueryCursor(object? cursor)
    {
        // SelectMany 先释放子迭代器。两者都先摘除，避免 return() 重入或抛错时重复释放。
        var inner = JsRuntime.Get(cursor, "inner");
        JsRuntime.Set(cursor, "inner", null);
        var child = JsRuntime.Get(cursor, "$child");
        JsRuntime.Set(cursor, "$child", null);
        try { if (JsRuntime.IsNotNullish(child)) JsRuntime.CloseIterator(child); }
        finally { if (JsRuntime.IsNotNullish(inner)) JsRuntime.CloseIterator(inner); }
        return CursorResult(true, JsRuntime.Undefined());
    }

    private static object? AdvanceQueryCursor(object? cursor)
    {
        var query = JsRuntime.Get(cursor, "query");
        var kind = JsRuntime.GetText(query, "$kind");
        if (JsRuntime.StrictEquals(kind, QuerySelectMany)) return NextMany(cursor, query);
        if (JsRuntime.StrictEquals(kind, QueryTake))
        {
            var remaining = JsRuntime.GetInt32(cursor, "$remaining");
            if (remaining <= 0) return CloseQueryCursor(cursor);
            var inner = JsRuntime.Get(cursor, "inner");
            if (JsRuntime.IsNullish(inner)) return CursorResult(true, JsRuntime.Undefined());
            var step = JsRuntime.Next(inner);
            if (JsRuntime.GetBoolean(step, "done")) return CloseQueryCursor(cursor);
            JsRuntime.SetInt32(cursor, "$remaining", remaining - 1);
            return CursorResult(false, JsRuntime.Get(step, "value"));
        }
        if (JsRuntime.StrictEquals(kind, QueryDistinct))
        {
            var inner = JsRuntime.Get(cursor, "inner");
            var seen = JsRuntime.Get(cursor, "seen");
            while (JsRuntime.IsNotNullish(inner))
            {
                var step = JsRuntime.Next(inner);
                if (JsRuntime.GetBoolean(step, "done")) return CloseQueryCursor(cursor);
                var value = JsRuntime.Get(step, "value");
                if (!ContainsEnumerableValue(seen, value))
                {
                    JsRuntime.SetIndex(seen, JsRuntime.Length(seen), value);
                    return CursorResult(false, value);
                }
            }
            return CursorResult(true, JsRuntime.Undefined());
        }
        var materialized = MaterializeQuery(cursor);
        var values = JsRuntime.Get(materialized, "values");
        var index = JsRuntime.GetInt32(cursor, "$index");
        if (index >= JsRuntime.Length(values)) return CursorResult(true, JsRuntime.Undefined());
        JsRuntime.SetInt32(cursor, "$index", index + 1);
        if (JsRuntime.StrictEquals(kind, QueryReverse))
            return CursorResult(false, JsRuntime.GetIndex(values, JsRuntime.Length(values) - 1 - index));
        return CursorResult(false, JsRuntime.GetIndex(values, index));
    }

    private static object? MaterializeQuery(object? cursor)
    {
        var existing = JsRuntime.Get(cursor, "$materialized");
        if (JsRuntime.IsNotNullish(existing)) return existing;
        var query = JsRuntime.Get(cursor, "query");
        var kind = JsRuntime.GetText(query, "$kind");
        var inner = JsRuntime.Get(cursor, "inner");
        // 把所有权移到本次枚举。即使选择器或 return() 抛错，外层 finally 也不能再次释放它。
        JsRuntime.Set(cursor, "inner", null);
        object? values;
        try
        {
            values = JsRuntime.StrictEquals(kind, QueryGroupBy) ? ReadGroups(query, inner) : ReadValues(inner);
        }
        finally
        {
            if (JsRuntime.IsNotNullish(inner)) JsRuntime.CloseIterator(inner);
        }
        // OrderBy 先读完并释放数据源，再分别计算每一层排序键。
        if (JsRuntime.StrictEquals(kind, QueryOrderBy)) values = OrderedValues(query, values);
        var result = JsRuntime.NewObject();
        JsRuntime.Set(result, "values", values);
        JsRuntime.Set(cursor, "$materialized", result);
        return result;
    }

    private static object? ReadValues(object? inner)
    {
        var values = JsRuntime.NewArray();
        while (JsRuntime.IsNotNullish(inner))
        {
            var step = JsRuntime.Next(inner);
            if (JsRuntime.GetBoolean(step, "done")) break;
            JsRuntime.SetIndex(values, JsRuntime.Length(values), JsRuntime.Get(step, "value"));
        }
        return values;
    }

    // GroupBy 逐项取键、定位组、投影元素。若先缓冲全部输入，选择器中的异常将无法阻止后续 MoveNext。
    private static object? ReadGroups(object? query, object? inner)
    {
        var keySelector = JsRuntime.Get(query, "$selector");
        var elementSelector = JsRuntime.Get(query, "$elementSelector");
        var comparer = JsRuntime.Get(query, "$comparer");
        var keys = JsRuntime.NewArray();
        var groups = JsRuntime.NewArray();
        while (JsRuntime.IsNotNullish(inner))
        {
            var step = JsRuntime.Next(inner);
            if (JsRuntime.GetBoolean(step, "done")) break;
            var value = JsRuntime.Get(step, "value");
            var key = JsRuntime.Invoke1(keySelector, value);
            var at = -1;
            for (var k = 0; k < JsRuntime.Length(keys); k++)
            {
                var same = JsRuntime.IsNullish(comparer)
                    ? ValueEquals(JsRuntime.GetIndex(keys, k), key, "")
                    : Compare(comparer, JsRuntime.GetIndex(keys, k), key) == 0;
                if (same) { at = k; break; }
            }
            if (at < 0)
            {
                at = JsRuntime.Length(keys);
                JsRuntime.SetIndex(keys, at, key);
                var group = JsRuntime.NewObject();
                JsRuntime.Set(group, "$key", key);
                var items = JsRuntime.NewArray();
                JsRuntime.Set(group, "$items", items);
                JsRuntime.SetIterator(group, JsRuntime.BindReceiver(new Func<object?, object?>(OpenGroupCursor), group));
                JsRuntime.SetIndex(groups, at, group);
            }
            var element = JsRuntime.IsNotNullish(elementSelector) ? JsRuntime.Invoke1(elementSelector, value) : value;
            var itemsInGroup = JsRuntime.Get(JsRuntime.GetIndex(groups, at), "$items");
            JsRuntime.SetIndex(itemsInGroup, JsRuntime.Length(itemsInGroup), element);
        }
        return groups;
    }

    private static object? OpenGroupCursor(object? group)
    {
        return OpenCollectionCursor(JsRuntime.Iterator(JsRuntime.Get(group, "$items")));
    }

    public static object? GetGroupingKey(object? group)
    {
        if (JsRuntime.IsNullish(group)) throw new NullReferenceException();
        return JsRuntime.Get(group, "$key");
    }
}
