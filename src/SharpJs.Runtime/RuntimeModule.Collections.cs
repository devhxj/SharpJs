using SharpJs.Web;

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
        JsRuntime.Set(cursor, "return", JsRuntime.BindReceiver(new Func<object?, object?>(CloseCollectionCursor), cursor));
        return cursor;
    }

    private static object? CollectionCursorResult(bool done, object? value)
    {
        var result = JsRuntime.NewObject();
        JsRuntime.SetBoolean(result, "done", done);
        JsRuntime.Set(result, "value", value);
        return result;
    }

    private static object? AdvanceCollectionCursor(object? cursor)
    {
        var inner = JsRuntime.Get(cursor, "inner");
        if (JsRuntime.IsNullish(inner)) return CollectionCursorResult(true, JsRuntime.Undefined());
        var step = JsRuntime.Next(inner);
        if (JsRuntime.GetBoolean(step, "done"))
        {
            JsRuntime.Set(cursor, "inner", null);
            return CollectionCursorResult(true, JsRuntime.Undefined());
        }
        return CollectionCursorResult(false, JsRuntime.Get(step, "value"));
    }

    private static object? CloseCollectionCursor(object? cursor)
    {
        var inner = JsRuntime.Get(cursor, "inner");
        JsRuntime.Set(cursor, "inner", null);
        if (JsRuntime.IsNotNullish(inner)) JsRuntime.CloseIterator(inner);
        return CollectionCursorResult(true, JsRuntime.Undefined());
    }

    private static object? GetIterator(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new NullReferenceException();
        if (JsRuntime.HasSymbolIterator(source)) return JsRuntime.Iterator(source);
        if (JsRuntime.HasNext(source)) return source;
        return JsRuntime.Iterator(source);
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionGetEnumerator)]
    public static object? GetCollectionEnumerator(object? source)
    {
        var enumerator = JsRuntime.NewObject();
        JsRuntime.Set(enumerator, "$cursor", GetIterator(source));
        JsRuntime.Set(enumerator, "$source", source);
        JsRuntime.Set(enumerator, "$listVersion", JsRuntime.Get(source, "$listVersion"));
        JsRuntime.Set(enumerator, "$current", JsRuntime.Undefined());
        return enumerator;
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionMoveNext)]
    public static bool MoveNextCollectionEnumerator(object? enumerator)
    {
        var e = Deref(enumerator);
        if (JsRuntime.IsNullish(e)) throw new NullReferenceException();
        if (!JsRuntime.StrictEquals(JsRuntime.Get(e, "$listVersion"), JsRuntime.Get(JsRuntime.Get(e, "$source"), "$listVersion")))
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
        var norm = JsRuntime.Get(comparer, "$norm");
        if (JsRuntime.IsNotNullish(norm))
            return DefaultCompare(JsRuntime.Invoke1(norm, left), JsRuntime.Invoke1(norm, right));
        throw new NotSupportedException("Unsupported comparer for collection sort.");
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionSort)]
    public static void SortCollection(object? collection, object? comparer)
    {
        var c = Deref(collection);
        if (JsRuntime.IsNullish(c)) throw new NullReferenceException();
        var count = JsRuntime.Length(c);
        if (JsRuntime.IsNullish(JsRuntime.Get(c, "$type")) || JsRuntime.IsNotNullish(JsRuntime.Get(c, "$listVersion")))
            JsRuntime.SetInt32(c, "$listVersion", JsRuntime.IntegerValue(JsRuntime.Get(c, "$listVersion")) + 1);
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
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionDictionaryCreate)]
    public static object? CreateDictionary(object? comparer)
    {
        var map = JsRuntime.NewObject();
        JsRuntime.Set(map, "$kind", "Dictionary");
        JsRuntime.Set(map, "$norm", JsRuntime.IsNotNullish(comparer) ? JsRuntime.Get(comparer, "$norm") : null);
        JsRuntime.Set(map, "$keys", JsRuntime.NewArray());
        JsRuntime.Set(map, "$values", JsRuntime.NewArray());
        JsRuntime.Set(map, "$norms", JsRuntime.NewArray());
        JsRuntime.SetInt32(map, "$count", 0);
        JsRuntime.SetInt32(map, "$free", -1);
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
            return CollectionCursorResult(false, CreateKeyValuePair(key, JsRuntime.GetIndex(JsRuntime.Get(map, "$values"), i)));
        }
        return CollectionCursorResult(true, JsRuntime.Undefined());
    }

    private static object? NormalizeDictionaryKey(object? map, object? key)
    {
        var norm = JsRuntime.Get(map, "$norm");
        return JsRuntime.IsNotNullish(norm) ? JsRuntime.Invoke1(norm, key) : key;
    }

    private static int FindKey(object? map, object? key)
    {
        var norms = JsRuntime.Get(map, "$norms");
        var normalized = NormalizeDictionaryKey(map, key);
        var keys = JsRuntime.Get(map, "$keys");
        for (var i = 0; i < JsRuntime.Length(keys); i++)
            if (JsRuntime.IsNotNullish(JsRuntime.GetIndex(keys, i)) && ValueEquals(JsRuntime.GetIndex(norms, i), normalized, "")) return i;
        return -1;
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionDictionaryCount)]
    public static int GetDictionaryCount(object? map)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        return JsRuntime.GetInt32(map, "$count");
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionDictionarySet)]
    public static void DictionarySetValue(object? map, object? key, object? value)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("key");
        var index = FindKey(map, key);
        var values = JsRuntime.Get(map, "$values");
        if (index >= 0)
        {
            JsRuntime.SetIndex(values, index, value);
            return;
        }
        InsertDictionaryEntry(map, key, value);
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionDictionaryAdd)]
    public static void DictionaryAddValue(object? map, object? key, object? value)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("key");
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

    [RuntimeIntrinsic(RuntimeOp.CollectionDictionaryGet)]
    public static object? DictionaryGetValue(object? map, object? key)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("key");
        var index = FindKey(map, key);
        if (index < 0) throw new KeyNotFoundException("The given key was not present in the dictionary.");
        return JsRuntime.GetIndex(JsRuntime.Get(map, "$values"), index);
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionDictionaryContainsKey)]
    public static bool DictionaryContainsKey(object? map, object? key)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("key");
        return FindKey(map, key) >= 0;
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionDictionaryRemove)]
    public static bool DictionaryRemoveValue(object? map, object? key)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("key");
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

    [RuntimeIntrinsic(RuntimeOp.CollectionDictionaryClear)]
    public static void DictionaryClear(object? map)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        JsRuntime.Set(map, "$keys", JsRuntime.NewArray());
        JsRuntime.Set(map, "$values", JsRuntime.NewArray());
        JsRuntime.Set(map, "$norms", JsRuntime.NewArray());
        JsRuntime.SetInt32(map, "$count", 0);
        JsRuntime.SetInt32(map, "$free", -1);
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionKeyValuePairCreate)]
    public static object? CreateKeyValuePair(object? key, object? value)
    {
        var pair = JsRuntime.NewObject();
        JsRuntime.Set(pair, "$key", key);
        JsRuntime.Set(pair, "$value", value);
        return pair;
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionKeyValuePairKey)]
    public static object? GetKeyValuePairKey(object? pair)
    {
        var p = Deref(pair);
        if (JsRuntime.IsNullish(p)) throw new NullReferenceException();
        return JsRuntime.Get(p, "$key");
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionKeyValuePairValue)]
    public static object? GetKeyValuePairValue(object? pair)
    {
        var p = Deref(pair);
        if (JsRuntime.IsNullish(p)) throw new NullReferenceException();
        return JsRuntime.Get(p, "$value");
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionContainsSpan)]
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

    [RuntimeIntrinsic(RuntimeOp.CollectionContainsEnumerable)]
    public static bool ContainsEnumerableValue(object? source, object? item)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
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

    [RuntimeIntrinsic(RuntimeOp.CollectionAny)]
    public static bool AnyEnumerable(object? source, object? predicate)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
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

    private static object? CreateCollectionQuery(object? source, object? selector, object? elementSelector, object? comparer, string kind, int count, bool descending)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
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

    [RuntimeIntrinsic(RuntimeOp.CollectionDistinct)]
    public static object? CreateDistinctQuery(object? source)
        => CreateCollectionQuery(source, null, null, null, "distinct", 0, false);

    [RuntimeIntrinsic(RuntimeOp.CollectionTake)]
    public static object? CreateTakeQuery(object? source, int count)
        => CreateCollectionQuery(source, null, null, null, "take", count, false);

    [RuntimeIntrinsic(RuntimeOp.CollectionReverse)]
    public static object? CreateReverseQuery(object? source)
        => CreateCollectionQuery(source, null, null, null, "reverse", 0, false);

    [RuntimeIntrinsic(RuntimeOp.CollectionOrderBy)]
    public static object? CreateOrderByQuery(object? source, object? selector, object? comparer, bool descending)
        => CreateCollectionQuery(source, selector, null, comparer, "orderby", 0, descending);

    [RuntimeIntrinsic(RuntimeOp.CollectionGroupBy)]
    public static object? CreateGroupByQuery(object? source, object? keySelector, object? elementSelector, object? comparer)
        => CreateCollectionQuery(source, keySelector, elementSelector, comparer, "groupby", 0, false);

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
        var inner = JsRuntime.Get(cursor, "inner");
        JsRuntime.Set(cursor, "inner", null);
        var child = JsRuntime.Get(cursor, "$child");
        JsRuntime.Set(cursor, "$child", null);
        try { if (JsRuntime.IsNotNullish(child)) JsRuntime.CloseIterator(child); }
        finally { if (JsRuntime.IsNotNullish(inner)) JsRuntime.CloseIterator(inner); }
        return CollectionCursorResult(true, JsRuntime.Undefined());
    }

    private static object? AdvanceQueryCursor(object? cursor)
    {
        var query = JsRuntime.Get(cursor, "query");
        var kind = JsRuntime.GetText(query, "$kind");
        if (JsRuntime.StrictEquals(kind, "many")) return NextMany(cursor, query);
        if (JsRuntime.StrictEquals(kind, "take"))
        {
            var remaining = JsRuntime.GetInt32(cursor, "$remaining");
            if (remaining <= 0) return CloseQueryCursor(cursor);
            var inner = JsRuntime.Get(cursor, "inner");
            if (JsRuntime.IsNullish(inner)) return CollectionCursorResult(true, JsRuntime.Undefined());
            var step = JsRuntime.Next(inner);
            if (JsRuntime.GetBoolean(step, "done")) return CloseQueryCursor(cursor);
            JsRuntime.SetInt32(cursor, "$remaining", remaining - 1);
            return CollectionCursorResult(false, JsRuntime.Get(step, "value"));
        }
        if (JsRuntime.StrictEquals(kind, "distinct"))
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
                    return CollectionCursorResult(false, value);
                }
            }
            return CollectionCursorResult(true, JsRuntime.Undefined());
        }
        var materialized = MaterializeQuery(cursor);
        var values = JsRuntime.Get(materialized, "values");
        var index = JsRuntime.GetInt32(cursor, "$index");
        if (index >= JsRuntime.Length(values)) return CollectionCursorResult(true, JsRuntime.Undefined());
        JsRuntime.SetInt32(cursor, "$index", index + 1);
        if (JsRuntime.StrictEquals(kind, "reverse"))
            return CollectionCursorResult(false, JsRuntime.GetIndex(values, JsRuntime.Length(values) - 1 - index));
        return CollectionCursorResult(false, JsRuntime.GetIndex(values, index));
    }

    private static object? MaterializeQuery(object? cursor)
    {
        var existing = JsRuntime.Get(cursor, "$materialized");
        if (JsRuntime.IsNotNullish(existing)) return existing;
        var query = JsRuntime.Get(cursor, "query");
        var kind = JsRuntime.GetText(query, "$kind");
        var inner = JsRuntime.Get(cursor, "inner");
        var values = JsRuntime.NewArray();
        while (JsRuntime.IsNotNullish(inner))
        {
            var step = JsRuntime.Next(inner);
            if (JsRuntime.GetBoolean(step, "done")) break;
            JsRuntime.SetIndex(values, JsRuntime.Length(values), JsRuntime.Get(step, "value"));
        }
        JsRuntime.CloseIterator(inner);
        JsRuntime.Set(cursor, "inner", null);
        var result = JsRuntime.NewObject();
        if (JsRuntime.StrictEquals(kind, "orderby"))
        {
            JsRuntime.Set(result, "values", OrderedValues(query, values));
        }
        else if (JsRuntime.StrictEquals(kind, "groupby"))
        {
            var keySelector = JsRuntime.Get(query, "$selector");
            var elementSelector = JsRuntime.Get(query, "$elementSelector");
            var comparer = JsRuntime.Get(query, "$comparer");
            var keys = JsRuntime.NewArray();
            var groups = JsRuntime.NewArray();
            for (var i = 0; i < JsRuntime.Length(values); i++)
            {
                var value = JsRuntime.GetIndex(values, i);
                var key = JsRuntime.IsNotNullish(keySelector) ? JsRuntime.Invoke1(keySelector, value) : value;
                var element = JsRuntime.IsNotNullish(elementSelector) ? JsRuntime.Invoke1(elementSelector, value) : value;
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
                var groupItems = JsRuntime.Get(JsRuntime.GetIndex(groups, at), "$items");
                JsRuntime.SetIndex(groupItems, JsRuntime.Length(groupItems), element);
            }
            JsRuntime.Set(result, "values", groups);
        }
        else
        {
            JsRuntime.Set(result, "values", values);
        }
        JsRuntime.Set(cursor, "$materialized", result);
        return result;
    }

    private static object? OpenGroupCursor(object? group)
    {
        return OpenCollectionCursor(JsRuntime.Iterator(JsRuntime.Get(group, "$items")));
    }

    [RuntimeIntrinsic(RuntimeOp.CollectionGroupingKey)]
    public static object? GetGroupingKey(object? group)
    {
        if (JsRuntime.IsNullish(group)) throw new NullReferenceException();
        return JsRuntime.Get(group, "$key");
    }
}
