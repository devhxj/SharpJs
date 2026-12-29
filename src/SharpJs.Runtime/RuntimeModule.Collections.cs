using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    private static bool IsFunction(object? value) => JsRuntime.StrictEquals(JsRuntime.TypeOf(value), "function");

    /// <summary>擦除泛型后的读取采用 ldelem 的栈表示，保留原始无符号数组和底层存储。</summary>
    /// <remarks>Uint32Array 和 BigUint64Array 的 JS 迭代值为正，CIL 的 i4、i8 却会将同一位模式读成负值。
    /// 即使高位为 1，来自迭代器、索引读取和常量的键也应落在同一桶。较窄的无符号类型仍须零扩展。</remarks>
    private static object? ManagedElements(object? source)
    {
        if (!JsRuntime.IsTypedArray(source)) return source;
        var constructor = JsRuntime.Get(source, "constructor");
        if (JsRuntime.StrictEquals(constructor, JsRuntime.Uint32View()))
            return JsRuntime.View(JsRuntime.Int32View(), source, 0, JsRuntime.Length(source));
        if (JsRuntime.StrictEquals(constructor, JsRuntime.BigUint64View()))
            return JsRuntime.View(JsRuntime.BigInt64View(), source, 0, JsRuntime.Length(source));
        return source;
    }

    /// <summary>从托管序列取得迭代器。保留宿主提供的迭代协议和自带 next 的游标。</summary>
    public static object? GetIterator(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new NullReferenceException();
        source = ManagedElements(source);
        if (JsRuntime.HasSymbolIterator(source)) return JsRuntime.Iterator(source);
        if (JsRuntime.HasNext(source)) return source;
        return JsRuntime.Iterator(source);
    }

    /// <summary>把 JS 迭代器包装为带 Current 和版本快照的 CLR 枚举器。</summary>
    /// <remarks>首次写入前列表可能没有版本字段。保留 undefined，确保首次修改也能使快照失效。</remarks>
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.List`1/Enumerator<T> System.Collections.Generic.List<T>::GetEnumerator()", DifferentialCase = "language:collections/ListForeach.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.Dictionary`2/Enumerator<K, V> System.Collections.Generic.Dictionary<K, V>::GetEnumerator()", DifferentialCase = "language:collections/DictionaryForeach.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.HashSet`1/Enumerator<T> System.Collections.Generic.HashSet<T>::GetEnumerator()", DifferentialCase = "language:collections/CustomComparers.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.ObjectModel.ReadOnlyCollection<T>/Enumerator<T> System.Collections.ObjectModel.ReadOnlyCollection<T>::GetEnumerator()", DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>::GetEnumerator()", DifferentialCase = "language:arrays/ArrayAsIEnumerable.cs")]
    // 非泛型枚举的值类型装箱由 GetCollectionEnumeratorCurrentObject 在读取时完成。
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.IEnumerator System.Collections.IEnumerable::GetEnumerator()", DifferentialCase = "Interfaces.EnumerableNonGenericFirst")]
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
        JsRuntime.SetBoolean(enumerator, "$valid", false);
        return enumerator;
    }

    [Jazor(Op.Import, RuntimeOp.CollectionMoveNext)]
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
            JsRuntime.SetBoolean(e, "$valid", false);
            return false;
        }
        JsRuntime.Set(e, "$current", JsRuntime.Get(step, "value"));
        JsRuntime.SetBoolean(e, "$valid", true);
        return true;
    }

    [Jazor(Op.Import, RuntimeOp.CollectionCurrent)]
    public static object? GetCollectionEnumeratorCurrent(object? enumerator)
    {
        var e = Deref(enumerator);
        if (JsRuntime.IsNullish(e)) throw new NullReferenceException();
        return JsRuntime.Get(e, "$current");
    }

    /// <summary>非泛型 Current 每次读取值类型时产生新箱。引用元素即使是已有的箱，也保留原身份。</summary>
    /// <remarks>有效的 null 元素和枚举尚未开始或已经结束是不同状态。不能用当前值充当状态标志。</remarks>
    [Jazor(Op.Import, RuntimeOp.CollectionCurrentObject)]
    public static object? GetCollectionEnumeratorCurrentObject(object? enumerator)
    {
        var e = Deref(enumerator);
        if (JsRuntime.IsNullish(e)) throw new NullReferenceException();
        if (!JsRuntime.GetBoolean(e, "$valid")) throw new InvalidOperationException("Enumeration has not started or has already finished.");
        var value = JsRuntime.Get(e, "$current");
        return BoxElement(JsRuntime.Get(e, "$source"), value);
    }

    // 非泛型枚举和 Array.Copy 到引用数组必须使用相同的闭合元素布局。
    private static object? BoxElement(object? source, object? value)
    {
        var box = JsRuntime.Get(source, "$elementBox");
        if (JsRuntime.IsNullish(box) || JsRuntime.IsNullish(value)) return value;
        return IsString(box) ? Box(JsRuntime.ObjectText(box), value, true) : BoxEnum(value, box!);
    }

    [Jazor(Op.Import, RuntimeOp.CollectionDispose)]
    public static void DisposeCollectionEnumerator(object? enumerator)
    {
        var e = Deref(enumerator);
        // using 自己判断是否有资源。显式 callvirt 仍须对空接收者抛错，已释放的游标则可重复释放。
        if (JsRuntime.IsNullish(e)) throw new NullReferenceException();
        var cursor = JsRuntime.Get(e, "$cursor");
        if (JsRuntime.IsNullish(cursor)) return;
        // 先摘除再交给用户代码。外部 return 即使重入或抛错，也不允许第二次调用。
        JsRuntime.Set(e, "$cursor", null);
        try { JsRuntime.CloseIterator(cursor); }
        finally
        {
            // SelectMany 子游标抛错时，外层资源仍归此游标所有。只检查自举创建的组合查询，
            // 避免在宿主迭代器上执行同名 getter。
            if (JsRuntime.Equal(CarrierKind(JsRuntime.Get(e, "$source")), NestedQuery) &&
                JsRuntime.IsNotNullish(JsRuntime.Get(cursor, "inner"))) JsRuntime.Set(e, "$cursor", cursor);
        }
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
        if (IsFunction(comparer)) return JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.Invoke2(comparer, left, right)));
        var compareMethod = JsRuntime.Get(comparer, "Compare");
        if (JsRuntime.IsNotNullish(compareMethod))
            return JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.Apply2(compareMethod, comparer, left, right)));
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

    private static int FindDictionaryKey(object? map, object? key, string tag)
        => DictionarySlot(map, key, tag, false, false);

    private static int DictionarySlot(object? map, object? key, string tag, bool insert, bool remove)
    {
        // 所有按键操作都先检查接收者，再检查键，最后才允许调用比较器。
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("key");
        return KeySlot(map, key, tag, insert, remove);
    }

    public static int GetDictionaryCount(object? map)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        return JsRuntime.GetInt32(map, "$count");
    }

    public static void DictionarySetValue(object? map, object? key, object? value, string tag)
        => StoreDictionaryEntry(map, key, value, tag, false);

    public static void DictionaryAddValue(object? map, object? key, object? value, string tag)
        => StoreDictionaryEntry(map, key, value, tag, true);

    private static void StoreDictionaryEntry(object? map, object? key, object? value, string tag, bool addOnly)
    {
        var index = DictionarySlot(map, key, tag, true, false);
        if (index < 0) index = ~index;
        else if (addOnly) throw new ArgumentException("An item with the same key has already been added.");
        JsRuntime.SetIndex(JsRuntime.Get(map, "$values"), index, value);
    }

    private static object? DictionaryValueAt(object? map, int index) => JsRuntime.GetIndex(JsRuntime.Get(map, "$values"), index);

    /// <summary>按闭合类型提供的默认值写回未命中的输出槽。命中 null 仍返回 true。</summary>
    /// <remarks>查找可以执行用户代码或抛错。先完成唯一一次查找，再写入槽，值复制由槽的类型决定。</remarks>
    public static bool DictionaryTryGetValue(object? map, object? key, out object? value, object? missing, string tag)
    {
        var index = FindDictionaryKey(map, key, tag);
        value = index >= 0 ? DictionaryValueAt(map, index) : missing;
        return index >= 0;
    }

    public static object? DictionaryGetValue(object? map, object? key, string tag)
    {
        var index = FindDictionaryKey(map, key, tag);
        if (index < 0) throw new KeyNotFoundException("The given key was not present in the dictionary.");
        return DictionaryValueAt(map, index);
    }

    public static bool DictionaryContainsKey(object? map, object? key, string tag) => FindDictionaryKey(map, key, tag) >= 0;

    public static bool DictionaryRemoveValue(object? map, object? key, string tag)
    {
        var index = DictionarySlot(map, key, tag, false, true);
        if (index < 0) return false;
        JsRuntime.SetIndex(JsRuntime.Get(map, "$values"), index, null);
        return true;
    }

    public static void DictionaryClear(object? map)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        ResetKeyStorage(map, true);
    }

    private static Array<string> DictionaryTypes(object? map)
    {
        var types = JsRuntime.GetStrings(map, "$entryTypes");
        if (JsRuntime.IsNotNullish(types)) return types!;
        var fields = PairTypes(JsRuntime.GetText(map, "$elementBox"));
        JsRuntime.Set(map, "$entryTypes", fields);
        return fields;
    }

    // ICollection<KeyValuePair<K,V>>.Remove 先验证当前值，再按键重新查找。
    // 两次之间可能执行用户代码、抛错甚至修改字典，不能沿用首次查到的槽。
    private static bool MatchDictionaryPair(object? map, object? pair, bool remove)
    {
        var types = DictionaryTypes(map);
        var key = GetKeyValuePairKey(pair);
        int index = FindDictionaryKey(map, key, types[0]);
        if (index < 0 || !ValueEquals(DictionaryValueAt(map, index), GetKeyValuePairValue(pair), types[1])) return false;
        if (remove) DictionaryRemoveValue(map, key, types[0]);
        return true;
    }

    public static object? CreateKeyValuePair(object? key, object? value)
    {
        var pair = JsRuntime.NewObject();
        JsRuntime.SetIdentity(_carriers ??= new WeakMap<object, string>(), pair, PairKind);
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

    public static bool ContainsSpanValue(object? span, object? item, string tag, object? comparer, string? equals)
    {
        var s = Deref(span);
        var length = GetSpanLength(s);
        var source = ManagedElements(JsRuntime.Get(s, "$arr"));
        var start = JsRuntime.GetInt32(s, "$start");
        var text = JsRuntime.GetBoolean(s, "$str");
        for (var i = 0; i < length; i++)
        {
            var value = text ? JsRuntime.CharCodeAt(source, start + i) : JsRuntime.GetIndex(source, start + i);
            if (MatchesElement(value, item, tag, comparer, equals)) return true;
        }
        return false;
    }
}
