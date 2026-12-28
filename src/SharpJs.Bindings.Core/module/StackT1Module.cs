using SharpJs.Bindings;
using SharpJs.Runtime;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.Stack&lt;T&gt; bindings built over <see cref="SharpJs.Web.Array{T}"/>.</summary>
[Jazor(Op.Alias, "System.Collections.Generic.Stack<T>", "Array")]
[SharpJs.Web.ESModule("clr/StackT1Module.js")]
internal static class StackT1Module
{
    /// <summary>instance void System.Collections.Generic.Stack&lt;T&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Stack<T>::.ctor()",
        Note = "LIFO stack backed by JS Array.",
        DifferentialCase = "Collections.StackOps")]
    public static SharpJs.Web.Array<object?> _3efa2ba708510b6c()
        => new();

    /// <summary>instance int32 System.Collections.Generic.Stack&lt;T&gt;::get_Count()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.Stack<T>::get_Count()",
        Note = "Returns JS Array length as int32.",
        DifferentialCase = "Collections.StackOps")]
    public static int _da56694d742e5328(SharpJs.Web.Array<object?> stack)
    {
        if (stack is null) throw new NullReferenceException();
        return stack.Length;
    }

    /// <summary>instance void System.Collections.Generic.Stack&lt;T&gt;::Push(T)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Stack<T>::Push(T)",
        Note = "Pushes element onto backing JS Array.",
        DifferentialCase = "Collections.StackOps")]
    public static void _31fb240944c67ed1(SharpJs.Web.Array<object?> stack, object? item)
    {
        if (stack is null) throw new NullReferenceException();
        stack.Push(item);
    }

    /// <summary>instance T System.Collections.Generic.Stack&lt;T&gt;::Pop()</summary>
    [Jazor(Op.Import,
        "instance T System.Collections.Generic.Stack<T>::Pop()",
        Note = "Pops top element or throws InvalidOperationException when empty.",
        DifferentialCase = "Collections.StackOps")]
    public static object? _7b7962a5cc23ab69(SharpJs.Web.Array<object?> stack)
    {
        if (stack is null) throw new NullReferenceException();
        if (stack.Length == 0) throw new InvalidOperationException(FrameworkResources.InvalidOperation_EmptyStack);
        return stack.Pop();
    }

    /// <summary>instance T System.Collections.Generic.Stack&lt;T&gt;::Peek()</summary>
    [Jazor(Op.Import,
        "instance T System.Collections.Generic.Stack<T>::Peek()",
        Note = "Returns top element or throws InvalidOperationException when empty.",
        DifferentialCase = "Collections.StackOps")]
    public static object? _8f786b4ad5cfa855(SharpJs.Web.Array<object?> stack)
    {
        if (stack is null) throw new NullReferenceException();
        var len = stack.Length;
        if (len == 0) throw new InvalidOperationException(FrameworkResources.InvalidOperation_EmptyStack);
        return stack[len - 1];
    }
}
