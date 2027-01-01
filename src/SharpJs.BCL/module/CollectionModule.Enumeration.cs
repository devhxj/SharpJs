using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class CollectionModule
{
    /// <summary>单选择器 SelectMany 允许子游标释放失败后再次释放外层游标。</summary>
    internal static bool CanResumeDispose(object? source) => JsRuntime.Equal(CarrierKind(source), EnumerableModule.NestedQuery);

    internal static bool IsFunction(object? value) => JsRuntime.StrictEquals(JsRuntime.TypeOf(value), "function");

    /// <summary>擦除泛型后的读取采用 ldelem 的栈表示，保留原始无符号数组和底层存储。</summary>
    /// <remarks>Uint32Array 和 BigUint64Array 的高位在 i4 和 i8 槽分别表示符号。
    /// 即使高位为 1，来自迭代器、索引读取和常量的键也应落在同一桶。较窄的无符号类型仍须零扩展。</remarks>
    internal static object? ManagedElements(object? source)
    {
        if (!JsRuntime.IsTypedArray(source)) return source;
        var width = ArrayModule.UnsignedStackWidth(source);
        if (width == 0) return source;
        return JsRuntime.View(width == 32 ? JsRuntime.Int32View() : JsRuntime.BigInt64View(),
            source, 0, JsRuntime.Length(source));
    }

    /// <summary>从托管序列取得迭代器。保留宿主提供的迭代协议和自带 next 的游标。</summary>
    internal static object? GetIterator(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new NullReferenceException();
        if (RuntimeModule.IsString(source)) return OpenCharacterCursor(source);
        source = ManagedElements(source);
        // Symbol.iterator 可以是有副作用的 getter。只取一次方法，调用时保留原接收者。
        var factory = JsRuntime.IteratorFactory(source);
        if (!IsFunction(factory) && JsRuntime.HasNext(source)) return source;
        var cursor = JsRuntime.Apply0(factory, source);
        return IteratorState(source) is { } state && JsRuntime.Get(state, "$adapt") is { } adapt
            ? JsRuntime.Invoke1(adapt, cursor) : cursor;
    }

    /// <summary>按 UTF-16 码元枚举托管字符串，保留代理对中的两个 char。</summary>
    /// <remarks>JS 字符串的 Symbol.iterator 每步返回一个码点组成的字符串。托管回调要求数值型
    /// char，不能直接传递该字符串，也不能预先展开整个输入，短路查询可能只读第一项。</remarks>
    private static unsafe object OpenCharacterCursor(object? source)
    {
        var cursor = JsRuntime.NewObject();
        JsRuntime.Set(cursor, "$source", source);
        JsRuntime.SetInt32(cursor, "$index", 0);
        JsRuntime.Set(cursor, "next", JsRuntime.BindReceiver(JsRuntime.Function(&NextCharacter), cursor));
        return cursor;
    }

    private static object? NextCharacter(object? cursor)
    {
        var source = JsRuntime.Get(cursor, "$source");
        int index = JsRuntime.GetInt32(cursor, "$index");
        if (index >= JsRuntime.Length(source)) return EnumerableModule.CursorResult(true, JsRuntime.Undefined());
        JsRuntime.SetInt32(cursor, "$index", index + 1);
        return EnumerableModule.CursorResult(false, JsRuntime.RawNumber(JsRuntime.CharCodeAt(source, index)));
    }

    /// <summary>直接取得的值类型枚举器在集合为空时仍捕获版本号。</summary>
    [Jazor(Op.Import, RuntimeOp.BufferGetEnumerator, "instance System.Collections.Generic.Stack`1/Enumerator<T> System.Collections.Generic.Stack<T>::GetEnumerator()", DifferentialCase = "language:collections/BufferOrder.cs")]
    [Jazor(Op.Import, RuntimeOp.BufferGetEnumerator, "instance System.Collections.Generic.Queue`1/Enumerator<T> System.Collections.Generic.Queue<T>::GetEnumerator()", DifferentialCase = "language:collections/BufferOrder.cs")]
    public static object? GetBufferEnumerator(object? source) => OpenCollectionEnumerator(source);

    /// <summary>空栈和队列通过 IEnumerable 取得的空游标不再观察后续写入。</summary>
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.List`1/Enumerator<T> System.Collections.Generic.List<T>::GetEnumerator()", DifferentialCase = "language:collections/ListForeach.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.Dictionary`2/Enumerator<K, V> System.Collections.Generic.Dictionary<K, V>::GetEnumerator()", DifferentialCase = "language:collections/DictionaryForeach.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.Dictionary`2/KeyCollection/Enumerator<K, V> System.Collections.Generic.Dictionary`2/KeyCollection<K, V>::GetEnumerator()", DifferentialCase = "DictionaryViews.Inspect")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.Dictionary`2/ValueCollection/Enumerator<K, V> System.Collections.Generic.Dictionary`2/ValueCollection<K, V>::GetEnumerator()", DifferentialCase = "DictionaryViews.Inspect")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.HashSet`1/Enumerator<T> System.Collections.Generic.HashSet<T>::GetEnumerator()", DifferentialCase = "language:collections/CustomComparers.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.IEnumerator<T> System.Collections.ObjectModel.ReadOnlyCollection<T>::GetEnumerator()", DifferentialCase = "language:collections/BufferOrder.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>::GetEnumerator()", DifferentialCase = "language:arrays/ArrayAsIEnumerable.cs")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.IEnumerator<T> System.Collections.Concurrent.ConcurrentBag<T>::GetEnumerator()",
        TargetAssembly = "System.Collections.Concurrent", DifferentialCase = "ConcurrentKeys.Bag")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<K, V>> System.Collections.Concurrent.ConcurrentDictionary<K, V>::GetEnumerator()",
        DifferentialCase = "ConcurrentKeys.Map")]
    // 非泛型枚举的值类型装箱由 GetCollectionEnumeratorCurrentObject 在读取时完成。
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.IEnumerator System.Text.RegularExpressions.MatchCollection::GetEnumerator()",
        DifferentialCase = "PatternMatching.Scan")]
    [Jazor(Op.Import, RuntimeOp.CollectionGetEnumerator, "instance System.Collections.IEnumerator System.Collections.IEnumerable::GetEnumerator()", DifferentialCase = "Interfaces.EnumerableNonGenericFirst")]
    public static object? GetCollectionEnumerator(object? source)
        => OpenCollectionEnumerator(IsBuffer(source) && BufferItems(source).Length == 0 ? new Array<object?>() : source);

    /// <summary>把 JS 迭代器包装为带 Current 和版本快照的 CLR 枚举器。</summary>
    /// <remarks>只读视图共享底层集合的版本，但仍按视图的闭合元素类型装箱。数组没有版本。</remarks>
    private static object? OpenCollectionEnumerator(object? source)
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
        MetadataModule.Define(enumerator).Types = types;
        var storage = UnwrapView(source);
        JsRuntime.Set(enumerator, "$source", storage);
        if (IsKeyProjection(source)) JsRuntime.Set(enumerator, "$projection", source);
        // 宿主迭代器只承诺标准协议。闭合元素类型和版本从私有登记表读取。
        if (RuntimeModule.IsString(source))
            MetadataModule.Define(enumerator).ElementBox = "System.Char";
        else if (CarrierKind(source) != null)
        {
            MetadataModule.Define(enumerator).ElementBox = MetadataModule.Read(source).ElementBox;
            if (CarrierKind(storage) != null)
                CaptureVersion(enumerator, storage);
        }
        else if (IsSequenceCarrier(source))
            MetadataModule.Define(enumerator).ElementBox = MetadataModule.Read(source).ElementBox;
        JsRuntime.Set(enumerator, "$current", JsRuntime.Undefined());
        JsRuntime.SetBoolean(enumerator, "$valid", false);
        return enumerator;
    }

    /// <summary>保留原生 generator 的 next、return 和迭代身份，单独登记托管接口可观察的状态。</summary>
    /// <remarks>JS 的 done 结果没有末元素。Roslyn 生成的 Current 在首次推进前为 default，
    /// 正常结束和释放后仍为上一次 yield 的值。普通集合的非泛型 Current 则需要有效性检查。</remarks>
    [Jazor(Op.Import, RuntimeOp.IteratorCursor)]
    public static unsafe object IteratorCursor(object value, bool reusable, string? interfaces, object? box,
        object? initial, object? restore = null)
    {
        var layout = JsRuntime.NewObject();
        if (JsRuntime.IsNotNullish(restore))
            JsRuntime.Set(layout, "$adapt", JsRuntime.BindReceiver(JsRuntime.Function(&ManagedCursor), restore));
        MetadataModule.Define(layout).ElementBox = box;
        JsRuntime.Set(layout, "$initial", initial);
        if (interfaces != null) MetadataModule.Define(layout).Types = JsRuntime.SplitTags(interfaces);
        var result = RegisterCursor(value, layout, reusable);
        if (!reusable && JsRuntime.IsNotNullish(restore))
            JsRuntime.Set(IteratorState(value), "$cursor", ManagedCursor(restore, value));
        return result;
    }

    /// <summary>只对编译器生成的游标解码。JS 与托管观察者始终推进同一个 generator。</summary>
    /// <remarks>转发 return 以运行 finally。不能使用 Array.from 或预读下一项，序列可能无限或有副作用。</remarks>
    private static unsafe object ManagedCursor(object? restore, object? cursor)
    {
        var view = JsRuntime.NewObject();
        JsRuntime.Set(view, "$restore", restore);
        JsRuntime.Set(view, "$cursor", cursor);
        JsRuntime.Set(view, "next", JsRuntime.BindReceiver(JsRuntime.Function(&NextManaged), view));
        JsRuntime.Set(view, "return", JsRuntime.BindReceiver(JsRuntime.Function(&ReturnManaged), cursor));
        return view;
    }

    private static object NextManaged(object? view)
    {
        var step = JsRuntime.Next(JsRuntime.Get(view, "$cursor"));
        if (!JsRuntime.GetBoolean(step, "done"))
            JsRuntime.Set(step, "value", JsRuntime.Invoke1(JsRuntime.Get(view, "$restore"), JsRuntime.Get(step, "value")));
        return step;
    }

    private static object? ReturnManaged(object? cursor) => JsRuntime.InvokeMethod0(cursor, "return");

    private static WeakMap<object, object>? _iterators;

    private static object? IteratorState(object? value) =>
        _iterators == null ? null : JsRuntime.GetIdentity(_iterators, value);

    private static unsafe object RegisterCursor(object value, object layout, bool available)
    {
        var state = JsRuntime.NewObject();
        JsRuntime.Set(state, "$source", layout);
        MetadataModule.Define(state).ElementBox = MetadataModule.Read(layout).ElementBox;
        var adapt = JsRuntime.Get(layout, "$adapt");
        JsRuntime.Set(state, "$adapt", adapt);
        JsRuntime.Set(state, "$cursor", available ? null : value);
        JsRuntime.SetBoolean(state, "$available", available);
        // 只有托管生成器需要复用序列身份。普通集合调用 GetEnumerator 不应引入生成器的注册和工厂。
        JsRuntime.Set(state, "$open", JsRuntime.Function(&OpenIteratorCursor));
        JsRuntime.Set(state, "$current", JsRuntime.Get(layout, "$initial"));
        JsRuntime.SetBoolean(state, "$valid", true);
        if (MetadataModule.Read(layout).Types is { } types) MetadataModule.Define(value).Types = types;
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

    /// <summary>默认值类型枚举器可以读取泛型 Current 和释放，推进时才会访问缺失的集合。</summary>
    [Jazor(Op.Import, RuntimeOp.CollectionDefault)]
    public static object DefaultEnumerator(object? current)
    {
        var cursor = JsRuntime.NewObject();
        JsRuntime.Set(cursor, "$current", current);
        JsRuntime.SetBoolean(cursor, "$uninitialized", true);
        return cursor;
    }

    private static object CursorState(object? enumerator)
    {
        // 经 IEnumerator 接口传递的值类型游标保存在箱内，推进同一个箱必须修改同一份状态。
        var value = RuntimeModule.Payload(RuntimeModule.Deref(enumerator));
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        return IteratorState(value) ?? value!;
    }

    private static object? CheckedSource(object cursor)
    {
        if (JsRuntime.GetBoolean(cursor, "$uninitialized")) throw new NullReferenceException();
        var source = JsRuntime.Get(cursor, "$source");
        CheckVersion(cursor, source);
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
        if (!RuntimeModule.IsString(source) && !IsSequenceCarrier(source) && !IsDictionaryCarrier(source)
            && !IsSetCarrier(source) && State(source)?.Buffer == null)
            throw new NotSupportedException();
        JsRuntime.Set(e, "$cursor", GetIterator(JsRuntime.Get(e, "$projection") ?? source));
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
        // CharEnumerator 的泛型 Current 和非泛型 Current 共用有效性检查。
        if (!JsRuntime.GetBoolean(e, "$valid") && RuntimeModule.IsString(JsRuntime.Get(e, "$source")))
            throw new InvalidOperationException(FrameworkResources.InvalidOperation_EnumOpCantHappen);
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
        var box = MetadataModule.Read(source).ElementBox;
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
            if (CanResumeDispose(JsRuntime.Get(e, "$source")) &&
                JsRuntime.IsNotNullish(JsRuntime.Get(cursor, "inner"))) JsRuntime.Set(e, "$cursor", cursor);
        }
    }
}
