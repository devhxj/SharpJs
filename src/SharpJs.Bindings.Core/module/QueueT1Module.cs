using SharpJs.Bindings;
using SharpJs.Runtime;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.Queue&lt;T&gt; bindings built over <see cref="SharpJs.Web.Array{T}"/>.</summary>
[Jazor(Op.Alias, "System.Collections.Generic.Queue<T>", "Array")]
[SharpJs.Web.ESModule("clr/QueueT1Module.js")]
internal static class QueueT1Module
{
    /// <summary>instance void System.Collections.Generic.Queue&lt;T&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Queue<T>::.ctor()",
        Note = "FIFO queue backed by JS Array.",
        DifferentialCase = "Collections.QueueOps")]
    public static SharpJs.Web.Array<object?> _77120d3e1b3400da()
        => new();

    /// <summary>instance int32 System.Collections.Generic.Queue&lt;T&gt;::get_Count()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.Queue<T>::get_Count()",
        Note = "Returns JS Array length as int32.",
        DifferentialCase = "Collections.QueueOps")]
    public static int _ead3f981b01c4bce(SharpJs.Web.Array<object?> queue)
    {
        if (queue is null) throw new NullReferenceException();
        return queue.Length;
    }

    /// <summary>instance void System.Collections.Generic.Queue&lt;T&gt;::Enqueue(T)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Queue<T>::Enqueue(T)",
        Note = "Appends element to back of backing JS Array.",
        DifferentialCase = "Collections.QueueOps")]
    public static void _27100c72e70ef450(SharpJs.Web.Array<object?> queue, object? item)
    {
        if (queue is null) throw new NullReferenceException();
        queue.Push(item);
    }

    /// <summary>instance T System.Collections.Generic.Queue&lt;T&gt;::Dequeue()</summary>
    [Jazor(Op.Import,
        "instance T System.Collections.Generic.Queue<T>::Dequeue()",
        Note = "Removes front element or throws InvalidOperationException when empty.",
        DifferentialCase = "Collections.QueueOps")]
    public static object? _fdeb0a99b27a5568(SharpJs.Web.Array<object?> queue)
    {
        if (queue is null) throw new NullReferenceException();
        if (queue.Length == 0) throw new InvalidOperationException(FrameworkResources.InvalidOperation_EmptyQueue);
        return queue.Shift();
    }

    /// <summary>instance T System.Collections.Generic.Queue&lt;T&gt;::Peek()</summary>
    [Jazor(Op.Import,
        "instance T System.Collections.Generic.Queue<T>::Peek()",
        Note = "Returns front element or throws InvalidOperationException when empty.",
        DifferentialCase = "Collections.QueueOps")]
    public static object? _2f160ffbcf84425a(SharpJs.Web.Array<object?> queue)
    {
        if (queue is null) throw new NullReferenceException();
        if (queue.Length == 0) throw new InvalidOperationException(FrameworkResources.InvalidOperation_EmptyQueue);
        return queue[0];
    }
}
