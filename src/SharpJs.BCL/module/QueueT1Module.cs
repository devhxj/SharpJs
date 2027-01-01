using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>Queue&lt;T&gt; 按先进先出顺序读取，闭合类型和枚举版本由集合模块维护。</summary>
[Jazor(Op.Allowed, "System.Collections.Generic.Queue<T>", Carrier = ValueCarrier.Iterable)]
[SharpJs.Web.Chunk("bcl/QueueT1Module.js")]
internal static class QueueT1Module
{
    [Jazor(Op.Import, "instance T[] System.Collections.Generic.Queue<T>::ToArray()",
        Context = ImportContext.Sequence, DifferentialCase = "ListMutations.Queue")]
    public static object ToArray(object? queue, string type, object factory)
        => ArrayModule.SequenceToArray(CollectionModule.BufferItems(queue), type, factory);

    [Jazor(Op.Import, "instance void System.Collections.Generic.Queue<T>::Clear()", DifferentialCase = "ListMutations.Queue")]
    public static void Clear(object? queue)
    {
        JsRuntime.Truncate(CollectionModule.BufferItems(queue));
        CollectionModule.InvalidateCursors(queue);
    }

    /// <summary>instance void System.Collections.Generic.Queue&lt;T&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Queue<T>::.ctor()",
        Context = ImportContext.Sequence, DifferentialCase = "Collections.QueueOps")]
    public static object _77120d3e1b3400da(string types, object? box)
        => CollectionModule.CreateBuffer(false, types, box);

    [Jazor(Op.Import, "instance void System.Collections.Generic.Queue<T>::.ctor(System.Collections.Generic.IEnumerable<T>)",
        Context = ImportContext.Sequence, DifferentialCase = "CollectionFactories.Snapshot")]
    public static object FromCollection(object? collection, string types, object? box)
    {
        if (collection is null) throw new ArgumentNullException("collection");
        var queue = CollectionModule.CreateBuffer(false, types, box);
        var items = CollectionModule.BufferItems(queue);
        var cursor = CollectionModule.GetIterator(collection);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return queue;
                items.Push(RuntimeModule.ValueArgument(JsRuntime.Get(step, "value")));
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    /// <summary>instance int32 System.Collections.Generic.Queue&lt;T&gt;::get_Count()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.Queue<T>::get_Count()",
        DifferentialCase = "Collections.QueueOps")]
    public static int _ead3f981b01c4bce(object? queue)
    {
        return CollectionModule.BufferItems(queue).Length;
    }

    /// <summary>instance void System.Collections.Generic.Queue&lt;T&gt;::Enqueue(T)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Queue<T>::Enqueue(T)",
        DifferentialCase = "Collections.QueueOps")]
    public static void _27100c72e70ef450(object? queue, object? item)
    {
        CollectionModule.AppendBuffer(queue, item);
    }

    /// <summary>instance T System.Collections.Generic.Queue&lt;T&gt;::Dequeue()</summary>
    [Jazor(Op.Import,
        "instance T System.Collections.Generic.Queue<T>::Dequeue()",
        DifferentialCase = "Collections.QueueOps")]
    public static object? _fdeb0a99b27a5568(object? queue)
    {
        var items = CollectionModule.BufferItems(queue);
        if (items.Length == 0) throw new InvalidOperationException(FrameworkResources.InvalidOperation_EmptyQueue);
        var item = items.Shift();
        CollectionModule.InvalidateCursors(queue);
        return item;
    }

    /// <summary>instance T System.Collections.Generic.Queue&lt;T&gt;::Peek()</summary>
    [Jazor(Op.Import,
        "instance T System.Collections.Generic.Queue<T>::Peek()",
        DifferentialCase = "Collections.QueueOps")]
    public static object? _2f160ffbcf84425a(object? queue)
    {
        var items = CollectionModule.BufferItems(queue);
        if (items.Length == 0) throw new InvalidOperationException(FrameworkResources.InvalidOperation_EmptyQueue);
        return RuntimeModule.Clone(items[0]);
    }
}
