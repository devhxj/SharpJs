using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class CollectionModule
{
    internal static bool IsFunction(object? value) => JsRuntime.StrictEquals(JsRuntime.TypeOf(value), "function");

    /// <summary>擦除泛型后的读取采用 ldelem 的栈表示，保留原始无符号数组和底层存储。</summary>
    /// <remarks>Uint32Array 和 BigUint64Array 的 JS 迭代值为正，CIL 的 i4、i8 却会将同一位模式读成负值。
    /// 即使高位为 1，来自迭代器、索引读取和常量的键也应落在同一桶。较窄的无符号类型仍须零扩展。</remarks>
    internal static object? ManagedElements(object? source)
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
    internal static object? GetIterator(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new NullReferenceException();
        source = ManagedElements(source);
        // Symbol.iterator 可以是有副作用的 getter。只取一次方法，调用时保留原接收者。
        var factory = JsRuntime.IteratorFactory(source);
        if (!IsFunction(factory) && JsRuntime.HasNext(source)) return source;
        return JsRuntime.Apply0(factory, source);
    }

    /// <summary>把 JS 迭代器包装为带 Current 和版本快照的 CLR 枚举器。</summary>
    /// <remarks>只读视图共享底层集合的版本，但仍按视图的闭合元素类型装箱。数组没有版本。</remarks>
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.List`1/Enumerator<T> System.Collections.Generic.List<T>::GetEnumerator()", DifferentialCase = "language:collections/ListForeach.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.Dictionary`2/Enumerator<K, V> System.Collections.Generic.Dictionary<K, V>::GetEnumerator()", DifferentialCase = "language:collections/DictionaryForeach.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.HashSet`1/Enumerator<T> System.Collections.Generic.HashSet<T>::GetEnumerator()", DifferentialCase = "language:collections/CustomComparers.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.ObjectModel.ReadOnlyCollection<T>/Enumerator<T> System.Collections.ObjectModel.ReadOnlyCollection<T>::GetEnumerator()", DifferentialCase = "Interfaces.ReadOnlyCollectionMembers")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>::GetEnumerator()", DifferentialCase = "language:arrays/ArrayAsIEnumerable.cs")]
    // 非泛型枚举的值类型装箱由 GetCollectionEnumeratorCurrentObject 在读取时完成。
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.IEnumerator System.Collections.IEnumerable::GetEnumerator()", DifferentialCase = "Interfaces.EnumerableNonGenericFirst")]
    public static object? GetCollectionEnumerator(object? source)
    {
        if (IteratorState(source) is { } state)
            return JsRuntime.InvokeMethod2(state, "$open", source, state);

        var enumerator = JsRuntime.NewObject();
        JsRuntime.Set(enumerator, "$cursor", GetIterator(source));
        // 非泛型 foreach 先用 isinst 判断是否需要释放。数组的非泛型枚举器没有 IDisposable，
        // 列表及包装的 JS 迭代器则必须在提前离开时把清理传给 return()。
        var types = new Array<string>();
        types.Push("System.Collections.IEnumerator");
        if (!IsArrayCarrier(source)) types.Push("System.IDisposable");
        JsRuntime.Set(enumerator, "$types", types);
        var storage = UnwrapView(source);
        JsRuntime.Set(enumerator, "$source", storage);
        // 宿主迭代器只承诺标准协议。类型和版本只从自举登记的载体取得，数组则只取自有数据属性。
        if (CarrierKind(source) != null)
        {
            JsRuntime.Set(enumerator, "$elementBox", JsRuntime.Get(source, "$elementBox"));
            if (CarrierKind(storage) != null)
                JsRuntime.Set(enumerator, JsRuntime.CollectionVersion, JsRuntime.Get(storage, JsRuntime.CollectionVersion));
        }
        else if (IsSequenceCarrier(source))
            JsRuntime.Set(enumerator, "$elementBox", JsRuntime.OwnData(source, "$elementBox"));
        JsRuntime.Set(enumerator, "$current", JsRuntime.Undefined());
        JsRuntime.SetBoolean(enumerator, "$valid", false);
        return enumerator;
    }

    /// <summary>保留原生 generator 的 next、return 和迭代身份，单独登记托管接口可观察的状态。</summary>
    /// <remarks>JS 的 done 结果没有末元素。Roslyn 生成的 Current 在首次推进前为 default，
    /// 正常结束和释放后仍为上一次 yield 的值。普通集合的非泛型 Current 则需要有效性检查。</remarks>
    [Jazor(Op.Import, RuntimeOp.IteratorCursor)]
    public static object IteratorCursor(object value, bool reusable, string? interfaces, object? box, object? initial)
    {
        var layout = JsRuntime.NewObject();
        JsRuntime.Set(layout, "$elementBox", box);
        JsRuntime.Set(layout, "$initial", initial);
        if (interfaces != null) JsRuntime.Set(layout, "$types", JsRuntime.SplitTags(interfaces));
        return RegisterCursor(value, layout, reusable);
    }

    private static WeakMap<object, object>? _iterators;

    private static object? IteratorState(object? value) =>
        _iterators == null ? null : JsRuntime.GetIdentity(_iterators, value);

    private static unsafe object RegisterCursor(object value, object layout, bool available)
    {
        var state = JsRuntime.NewObject();
        JsRuntime.Set(state, "$source", layout);
        JsRuntime.Set(state, "$elementBox", JsRuntime.Get(layout, "$elementBox"));
        JsRuntime.Set(state, "$cursor", available ? null : value);
        JsRuntime.SetBoolean(state, "$available", available);
        // 只有托管生成器需要复用序列身份。普通集合调用 GetEnumerator 不应引入生成器的注册和工厂。
        JsRuntime.Set(state, "$open", JsRuntime.Function(&OpenIteratorCursor));
        JsRuntime.Set(state, "$current", JsRuntime.Get(layout, "$initial"));
        JsRuntime.SetBoolean(state, "$valid", true);
        if (JsRuntime.Get(layout, "$types") is { } types) JsRuntime.Set(value, "$types", types);
        JsRuntime.SetIdentity(_iterators ??= new WeakMap<object, object>(), value, state);
        return value;
    }

    private static object? OpenIteratorCursor(object? source, object? state)
    {
        // Roslyn 的 IEnumerable 状态机在首次 GetEnumerator 时复用自身，此后每次都产生新游标。
        var cursor = GetIterator(source);
        if (!JsRuntime.GetBoolean(state, "$available"))
            return RegisterCursor(cursor!, JsRuntime.Get(state, "$source")!, false);
        JsRuntime.SetBoolean(state, "$available", false);
        JsRuntime.Set(state, "$cursor", cursor);
        return source;
    }

    private static object CursorState(object? enumerator)
    {
        var value = RuntimeModule.Deref(enumerator);
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        return IteratorState(value) ?? value!;
    }

    private static object? CheckedSource(object cursor)
    {
        var source = JsRuntime.Get(cursor, "$source");
        if (JsRuntime.IsNotNullish(JsRuntime.Get(cursor, JsRuntime.CollectionVersion))) CheckVersion(cursor, source);
        return source;
    }

    /// <summary>数组和集合可从相同版本重新开始，生成器和查询的 IEnumerator.Reset 抛出 NotSupportedException。</summary>
    /// <remarks>先核对版本和载体，再重建游标。失败不能推进旧游标，也不能调用宿主的迭代器工厂。</remarks>
    [Jazor(Op.Import, "instance void System.Collections.IEnumerator::Reset()",
        DifferentialCase = "language:collections/EnumeratorReset.cs")]
    public static void ResetCollectionEnumerator(object? enumerator)
    {
        var e = CursorState(enumerator);
        var source = CheckedSource(e);
        if (!IsSequenceCarrier(source) && !IsDictionaryCarrier(source) && !IsSetCarrier(source))
            throw new NotSupportedException();
        JsRuntime.Set(e, "$cursor", GetIterator(source));
        JsRuntime.Set(e, "$current", JsRuntime.Undefined());
        JsRuntime.SetBoolean(e, "$valid", false);
    }

    [Jazor(Op.Import, RuntimeOp.CollectionMoveNext)]
    public static bool MoveNextCollectionEnumerator(object? enumerator)
    {
        var e = CursorState(enumerator);
        CheckedSource(e);
        var cursor = JsRuntime.Get(e, "$cursor");
        if (JsRuntime.IsNullish(cursor)) return false;
        var step = JsRuntime.Next(cursor);
        if (JsRuntime.GetBoolean(step, "done"))
        {
            JsRuntime.Set(e, "$cursor", null);
            if (JsRuntime.IsNullish(JsRuntime.Get(e, "$available")))
            {
                JsRuntime.Set(e, "$current", JsRuntime.Undefined());
                JsRuntime.SetBoolean(e, "$valid", false);
            }
            return false;
        }
        JsRuntime.Set(e, "$current", JsRuntime.Get(step, "value"));
        JsRuntime.SetBoolean(e, "$valid", true);
        return true;
    }

    [Jazor(Op.Import, RuntimeOp.CollectionCurrent)]
    public static object? GetCollectionEnumeratorCurrent(object? enumerator)
    {
        var e = CursorState(enumerator);
        return JsRuntime.Get(e, "$current");
    }

    /// <summary>非泛型 Current 每次读取值类型时产生新箱。引用元素即使是已有的箱，也保留原身份。</summary>
    /// <remarks>有效的 null 元素和枚举尚未开始或已经结束是不同状态。不能用当前值充当状态标志。</remarks>
    [Jazor(Op.Import, RuntimeOp.CollectionCurrentObject)]
    public static object? GetCollectionEnumeratorCurrentObject(object? enumerator)
    {
        var e = CursorState(enumerator);
        if (!JsRuntime.GetBoolean(e, "$valid")) throw new InvalidOperationException(FrameworkResources.InvalidOperation_EnumOpCantHappen);
        var value = JsRuntime.Get(e, "$current");
        return BoxElement(e, value);
    }

    // 非泛型枚举和 Array.Copy 到引用数组必须使用相同的闭合元素布局。
    internal static object? BoxElement(object? source, object? value)
    {
        var box = JsRuntime.Get(source, "$elementBox");
        if (JsRuntime.IsNullish(box) || JsRuntime.IsNullish(value)) return value;
        return RuntimeModule.IsString(box) ? RuntimeModule.Box(JsRuntime.ObjectText(box), value, true) : EnumModule.BoxEnum(value, box!);
    }

    [Jazor(Op.Import, RuntimeOp.CollectionDispose)]
    public static void DisposeCollectionEnumerator(object? enumerator)
    {
        // using 自己判断是否有资源。显式 callvirt 仍须对空接收者抛错，已释放的游标则可重复释放。
        var e = CursorState(enumerator);
        var cursor = JsRuntime.Get(e, "$cursor");
        if (JsRuntime.IsNullish(cursor)) return;
        // 先摘除再交给用户代码。外部 return 即使重入或抛错，也不允许第二次调用。
        JsRuntime.Set(e, "$cursor", null);
        try { JsRuntime.CloseIterator(cursor); }
        finally
        {
            // SelectMany 子游标抛错时，外层资源仍归此游标所有。只检查自举创建的组合查询，
            // 避免在宿主迭代器上执行同名 getter。
            if (JsRuntime.Equal(CarrierKind(JsRuntime.Get(e, "$source")), EnumerableModule.NestedQuery) &&
                JsRuntime.IsNotNullish(JsRuntime.Get(cursor, "inner"))) JsRuntime.Set(e, "$cursor", cursor);
        }
    }
}
