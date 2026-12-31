using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>Stack&lt;T&gt; 按后进先出顺序读取，闭合类型和枚举版本由集合模块维护。</summary>
[Jazor(Op.Allowed, "System.Collections.Generic.Stack<T>", Carrier = ValueCarrier.Iterable)]
[SharpJs.Web.Chunk("bcl/StackT1Module.js")]
internal static class StackT1Module
{
    [Jazor(Op.Import, "instance void System.Collections.Generic.Stack<T>::.ctor(int32)",
        Context = ImportContext.Sequence, DifferentialCase = "ListMutations.Stack")]
    public static object WithCapacity(int capacity, string types, object? box)
    {
        if (capacity < 0) throw new ArgumentOutOfRangeException("capacity");
        return CollectionModule.CreateBuffer(true, types, box);
    }

    [Jazor(Op.Import, "instance bool System.Collections.Generic.Stack<T>::TryPop(T&)",
        OutDefault = "T", DifferentialCase = "ListMutations.Stack")]
    public static bool TryPop(object? stack, out object? item, object? missing)
    {
        var items = CollectionModule.BufferItems(stack);
        if (items.Length == 0) { item = missing; return false; }
        item = items.Pop();
        CollectionModule.InvalidateCursors(stack);
        return true;
    }

    /// <summary>instance void System.Collections.Generic.Stack&lt;T&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Stack<T>::.ctor()",
        Context = ImportContext.Sequence, DifferentialCase = "Collections.StackOps")]
    public static object _3efa2ba708510b6c(string types, object? box)
        => CollectionModule.CreateBuffer(true, types, box);

    /// <summary>instance int32 System.Collections.Generic.Stack&lt;T&gt;::get_Count()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.Stack<T>::get_Count()",
        DifferentialCase = "Collections.StackOps")]
    public static int _da56694d742e5328(object? stack)
    {
        return CollectionModule.BufferItems(stack).Length;
    }

    /// <summary>instance void System.Collections.Generic.Stack&lt;T&gt;::Push(T)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Stack<T>::Push(T)",
        DifferentialCase = "Collections.StackOps")]
    public static void _31fb240944c67ed1(object? stack, object? item)
    {
        CollectionModule.AppendBuffer(stack, item);
    }

    /// <summary>即使栈已空，Clear 也会使持有栈版本的枚举器失效。</summary>
    [Jazor(Op.Import, "instance void System.Collections.Generic.Stack<T>::Clear()",
        DifferentialCase = "LibraryBuffers.ResetStack")]
    public static void Clear(object? stack)
    {
        JsRuntime.Truncate(CollectionModule.BufferItems(stack));
        CollectionModule.InvalidateCursors(stack);
    }

    /// <summary>instance T System.Collections.Generic.Stack&lt;T&gt;::Pop()</summary>
    [Jazor(Op.Import,
        "instance T System.Collections.Generic.Stack<T>::Pop()",
        DifferentialCase = "Collections.StackOps")]
    public static object? _7b7962a5cc23ab69(object? stack)
    {
        var items = CollectionModule.BufferItems(stack);
        if (items.Length == 0) throw new InvalidOperationException(FrameworkResources.InvalidOperation_EmptyStack);
        var item = items.Pop();
        CollectionModule.InvalidateCursors(stack);
        return item;
    }

    /// <summary>instance T System.Collections.Generic.Stack&lt;T&gt;::Peek()</summary>
    [Jazor(Op.Import,
        "instance T System.Collections.Generic.Stack<T>::Peek()",
        DifferentialCase = "Collections.StackOps")]
    public static object? _8f786b4ad5cfa855(object? stack)
    {
        var items = CollectionModule.BufferItems(stack);
        var len = items.Length;
        if (len == 0) throw new InvalidOperationException(FrameworkResources.InvalidOperation_EmptyStack);
        return RuntimeModule.Clone(items[len - 1]);
    }
}
