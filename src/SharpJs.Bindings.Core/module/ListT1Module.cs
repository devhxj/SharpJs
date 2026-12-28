using SharpJs.Bindings;
using SharpJs.Runtime;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.List&lt;T&gt; bindings built over <see cref="SharpJs.Web.Array{T}"/>.</summary>
/// <remarks>
/// JS Array 迭代器允许枚举期间写入。每次成功修改后递增版本，运行时在 MoveNext 时与快照比较。
/// 具体语义由 <see cref="RuntimeModule"/> 的载体方法维护，接口模块对同一个载体走同一份实现。
/// </remarks>
[Jazor(Op.Alias, "System.Collections.Generic.List<T>", "Array")]
[SharpJs.Web.ESModule("clr/ListT1Module.js")]
internal static class ListT1Module
{
    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::.ctor()",
        PassSequenceType = true,
        Note = "Backed by JS Array; supports iteration for LINQ.",
        DifferentialCase = "Collections.ListOps")]
    public static SharpJs.Web.Array<object?> _616627a34e1df4f9(string type, string elements)
    {
        var list = new SharpJs.Web.Array<object?>();
        RuntimeModule.RegisterListCarrier(list, type, elements);
        return list;
    }

    /// <summary>instance int32 System.Collections.Generic.List&lt;T&gt;::get_Count()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.List<T>::get_Count()",
        Note = "Returns JS Array length as int32.",
        DifferentialCase = "Collections.ListOps")]
    public static int _23143b6dfd5c38e8(object? list)
        => RuntimeModule.CarrierCount(list);

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::Add(T)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::Add(T)",
        Note = "Appends element to backing JS Array.",
        DifferentialCase = "Collections.ListOps")]
    public static void _606e5863549a8096(object? list, object? item)
        => RuntimeModule.CarrierAdd(list, item);

    /// <summary>instance T System.Collections.Generic.List&lt;T&gt;::get_Item(int32)</summary>
    [Jazor(Op.Import,
        "instance T System.Collections.Generic.List<T>::get_Item(int32)",
        Note = "Bounds-checked read throwing ArgumentOutOfRangeException.",
        DifferentialCase = "Collections.ListOutOfRange")]
    public static object? _84a846e34afb9420(object? list, int index)
        => RuntimeModule.CarrierGetItem(list, index);

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::set_Item(int32, T)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::set_Item(int32, T)",
        Note = "Bounds-checked write throwing ArgumentOutOfRangeException.",
        DifferentialCase = "Collections.ListOps")]
    public static void _c455dc43765e2cf8(object? list, int index, object? value)
        => RuntimeModule.CarrierSetItem(list, index, value);

    /// <summary>instance bool System.Collections.Generic.List&lt;T&gt;::Contains(T)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.List<T>::Contains(T)", PassEqualityType = "T",
        Note = "Uses the declared element type for default equality.",
        DifferentialCase = "Collections.ListExtras")]
    public static bool _66d3e786de915126(object? list, object? item, string tag)
        => RuntimeModule.CarrierContains(list, item, tag);

    /// <summary>按当前列表顺序查找。未命中时返回闭合元素类型的默认值。</summary>
    /// <remarks>谓词接收结构体副本。它可能改写列表，命中后需重新读取该位置，不能直接返回回调参数。</remarks>
    [Jazor(Op.Import, "instance T System.Collections.Generic.List<T>::Find(System.Predicate<T>)",
        PassResultDefault = true, DifferentialCase = "Collections.FindValue")]
    public static object? Find(object? list, object? predicate, object? fallback, int copy)
    {
        if (JsRuntime.IsNullish(list)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(predicate)) throw new ArgumentNullException("match");
        for (int i = 0; i < JsRuntime.Length(list); ++i)
        {
            var value = JsRuntime.GetIndex(list, i);
            if (JsRuntime.Truthy(JsRuntime.Invoke1(predicate, copy == 0 ? value : RuntimeModule.Clone(value))))
                return JsRuntime.GetIndex(list, i);
        }
        return fallback;
    }

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::RemoveAt(int32)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::RemoveAt(int32)",
        Note = "Bounds-checked removal throwing ArgumentOutOfRangeException.",
        DifferentialCase = "Collections.ListExtras")]
    public static void _8272a440ce87d6f7(object? list, int index)
        => RuntimeModule.CarrierRemoveAt(list, index);

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::Clear()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::Clear()",
        Note = "Clears backing JS Array in place.",
        DifferentialCase = "Collections.ListExtras")]
    public static void _7ca2bfe49c351ec5(object? list)
        => RuntimeModule.CarrierClear(list);

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::Sort()",
        DifferentialCase = "language:collections/ListSort.cs")]
    public static void Sort(object? list)
        => RuntimeModule.SortCollection(list, null);
}
