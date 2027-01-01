using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class CollectionModule
{
    /// <summary>为自举方法擦除的序列形参保留 IEnumerable&lt;T&gt; 的显式实现和重复枚举语义。</summary>
    /// <remarks>数组、生成器和原生集合仍交给各自的迭代协议。只包装有对应接口槽的对象，不在原对象
    /// 上写 Symbol.iterator，同一个实例可以同时以两种元素类型参与查询。</remarks>
    [Jazor(Op.Import, RuntimeOp.ManagedSequence)]
    internal static unsafe object? ManagedSequence(object? source, string open, string? move, string? current, string? dispose, int copy)
    {
        if (MetadataModule.Method(source, open) is not { } factory) return source;
        var view = JsRuntime.NewObject();
        JsRuntime.Set(view, "$source", source);
        JsRuntime.Set(view, "$open", factory);
        JsRuntime.Set(view, "$move", move);
        JsRuntime.Set(view, "$current", current);
        JsRuntime.Set(view, "$dispose", dispose);
        JsRuntime.SetBoolean(view, "$copy", copy != 0);
        JsRuntime.SetIterator(view, JsRuntime.BindReceiver(JsRuntime.Function(&OpenSequence), view));
        return view;
    }

    private static unsafe object OpenSequence(object? view)
    {
        var enumerator = JsRuntime.Apply0(JsRuntime.Get(view, "$open"), JsRuntime.Get(view, "$source"));
        if (enumerator == null) throw new NullReferenceException();
        var cursor = JsRuntime.NewObject();
        JsRuntime.Set(cursor, "$view", view);
        JsRuntime.Set(cursor, "$enumerator", enumerator);
        JsRuntime.Set(cursor, "next", JsRuntime.BindReceiver(JsRuntime.Function(&NextSequence), cursor));
        JsRuntime.Set(cursor, "return", JsRuntime.BindReceiver(JsRuntime.Function(&CloseSequence), cursor));
        return cursor;
    }

    private static object? NextSequence(object? cursor)
    {
        var enumerator = JsRuntime.Get(cursor, "$enumerator");
        if (enumerator == null) return EnumerableModule.CursorResult(true, JsRuntime.Undefined());
        var view = JsRuntime.Get(cursor, "$view");
        try
        {
            // 接口实现也可返回数组、List 或 yield 的游标。每个成员独立选择托管槽或已登记的载体。
            string? move = JsRuntime.GetText(view, "$move");
            if (move != null && MetadataModule.Method(enumerator, move) is { } advance
                ? JsRuntime.Truthy(JsRuntime.Apply0(advance, enumerator)) : MoveNextCollectionEnumerator(enumerator))
            {
                string? current = JsRuntime.GetText(view, "$current");
                var item = current != null && MetadataModule.Method(enumerator, current) is { } read
                    ? JsRuntime.Apply0(read, enumerator) : GetCollectionEnumeratorCurrent(enumerator);
                return EnumerableModule.CursorResult(false, JsRuntime.GetBoolean(view, "$copy") ? RuntimeModule.Clone(item) : item);
            }
        }
        catch
        {
            CloseSequence(cursor);
            throw;
        }
        return CloseSequence(cursor);
    }

    private static object? CloseSequence(object? cursor)
    {
        var enumerator = JsRuntime.Get(cursor, "$enumerator");
        if (enumerator != null)
        {
            // 先断开再执行用户代码。正常耗尽、提前退出和 finally 再次关闭均只能释放一次。
            JsRuntime.Set(cursor, "$enumerator", null);
            string? dispose = JsRuntime.GetText(JsRuntime.Get(cursor, "$view"), "$dispose");
            if (dispose != null && MetadataModule.Method(enumerator, dispose) is { } release)
                JsRuntime.Apply0(release, enumerator);
            else DisposeCollectionEnumerator(enumerator);
        }
        return EnumerableModule.CursorResult(true, JsRuntime.Undefined());
    }
}
