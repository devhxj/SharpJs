using SharpJs.Runtime;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.List&lt;T&gt; bindings built over <see cref="SharpJs.Web.Array{T}"/>.</summary>
/// <remarks>JS Array 迭代器允许枚举期间写入。每次成功修改后递增版本，运行时在 MoveNext 时与快照比较。</remarks>
[ESBindingType("System.Collections.Generic.List")]
internal static class ListT1Module
{
    [ESInline($"(__arg1.{JsRuntime.ListVersion} = ((__arg1.{JsRuntime.ListVersion} | 0) + 1) | 0)")]
    private static extern void Changed(SharpJs.Web.Array<object?> list);

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::.ctor()</summary>
    [ESBinding(
        "instance void System.Collections.Generic.List<T>::.ctor()",
        FidelityNote = "Backed by JS Array; supports iteration for LINQ.",
        DifferentialCase = "Collections.ListOps")]
    public static SharpJs.Web.Array<object?> _616627a34e1df4f9()
        => new();

    /// <summary>instance int32 System.Collections.Generic.List&lt;T&gt;::get_Count()</summary>
    [ESBinding(
        "instance int32 System.Collections.Generic.List<T>::get_Count()",
        FidelityNote = "Returns JS Array length as int32.",
        DifferentialCase = "Collections.ListOps")]
    public static int _23143b6dfd5c38e8(SharpJs.Web.Array<object?> list)
    {
        if (list is null) throw new NullReferenceException();
        return list.Length;
    }

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::Add(T)</summary>
    [ESBinding(
        "instance void System.Collections.Generic.List<T>::Add(T)",
        FidelityNote = "Appends element to backing JS Array.",
        DifferentialCase = "Collections.ListOps")]
    public static void _606e5863549a8096(SharpJs.Web.Array<object?> list, object? item)
    {
        if (list is null) throw new NullReferenceException();
        list.Push(item);
        Changed(list);
    }

    /// <summary>instance T System.Collections.Generic.List&lt;T&gt;::get_Item(int32)</summary>
    [ESBinding(
        "instance T System.Collections.Generic.List<T>::get_Item(int32)",
        FidelityNote = "Bounds-checked read throwing ArgumentOutOfRangeException.",
        DifferentialCase = "Collections.ListOutOfRange")]
    public static object? _84a846e34afb9420(SharpJs.Web.Array<object?> list, int index)
    {
        if (list is null) throw new NullReferenceException();
        if (index < 0 || index >= list.Length) throw new ArgumentOutOfRangeException("index");
        return list[index];
    }

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::set_Item(int32, T)</summary>
    [ESBinding(
        "instance void System.Collections.Generic.List<T>::set_Item(int32, T)",
        FidelityNote = "Bounds-checked write throwing ArgumentOutOfRangeException.",
        DifferentialCase = "Collections.ListOps")]
    public static void _c455dc43765e2cf8(SharpJs.Web.Array<object?> list, int index, object? value)
    {
        if (list is null) throw new NullReferenceException();
        if (index < 0 || index >= list.Length) throw new ArgumentOutOfRangeException("index");
        list[index] = value;
        Changed(list);
    }

    /// <summary>instance bool System.Collections.Generic.List&lt;T&gt;::Contains(T)</summary>
    [ESBinding(
        "instance bool System.Collections.Generic.List<T>::Contains(T)",
        FidelityNote = "Uses SameValueZero equality via JS Array.includes.",
        DifferentialCase = "Collections.ListExtras")]
    public static bool _66d3e786de915126(SharpJs.Web.Array<object?> list, object? item)
    {
        if (list is null) throw new NullReferenceException();
        return list.Includes(item);
    }

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::RemoveAt(int32)</summary>
    [ESBinding(
        "instance void System.Collections.Generic.List<T>::RemoveAt(int32)",
        FidelityNote = "Bounds-checked removal throwing ArgumentOutOfRangeException.",
        DifferentialCase = "Collections.ListExtras")]
    public static void _8272a440ce87d6f7(SharpJs.Web.Array<object?> list, int index)
    {
        if (list is null) throw new NullReferenceException();
        if (index < 0 || index >= list.Length) throw new ArgumentOutOfRangeException("index");
        list.Splice(index, 1);
        Changed(list);
    }

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::Clear()</summary>
    [ESBinding(
        "instance void System.Collections.Generic.List<T>::Clear()",
        FidelityNote = "Clears backing JS Array in place.",
        DifferentialCase = "Collections.ListExtras")]
    public static void _7ca2bfe49c351ec5(SharpJs.Web.Array<object?> list)
    {
        if (list is null) throw new NullReferenceException();
        list.Clear();
        Changed(list);
    }
}
