using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>值元组的字段存储、托管地址和逐项复制。</summary>
[SharpJs.Web.ESModule("bcl/ValueTupleModule.js")]
internal static class ValueTupleModule
{
    /// <summary>接管新建的字段数组和编译器按闭合类型生成的 <see cref="TupleLayout"/>。</summary>
    /// <remarks>同一个结构体按 T 或 Nullable&lt;T&gt; 存储时需独立复制，按 object 存储时保留原箱。
    /// 复制掩码来自闭合字段类型，不能根据 JS 对象外形推断。</remarks>
    [Jazor(Op.Import, RuntimeOp.TupleCreate)]
    public static unsafe object TupleCreate(string tag, int layout, object? items)
    {
        var tuple = JsRuntime.NewObject();
        JsRuntime.Set(tuple, "$type", tag);
        JsRuntime.SetInt32(tuple, "$layout", layout);
        JsRuntime.Set(tuple, "$items", items);
        JsRuntime.Set(tuple, "$clone", JsRuntime.BindReceiver(JsRuntime.Function(&CopyTuple), tuple));
        return tuple;
    }

    private static object CopyTuple(object? tuple, object? storage)
    {
        var items = JsRuntime.Get(tuple, "$items");
        int mask = JsRuntime.GetInt32(tuple, "$layout");
        var copy = storage ?? TupleCreate(JsRuntime.GetText(tuple, "$type"), mask, JsRuntime.NewArray());
        var destination = JsRuntime.Get(copy, "$items");
        for (int i = 0; i < JsRuntime.Length(items); i++)
        {
            var item = JsRuntime.GetIndex(items, i);
            if ((mask & (1 << i)) != 0) item = RuntimeModule.Clone(item, JsRuntime.GetIndex(destination, i));
            JsRuntime.SetIndex(destination, i, item);
        }
        return copy;
    }

    /// <summary>分量比较、散列和格式化都按闭合类型操作。Nullable 位由编译器核实，类型标记只负责提供载荷名称。</summary>
    internal static Array<string> TupleElementTypes(object? tuple)
    {
        var types = RuntimeModule.ClosedArguments(JsRuntime.GetText(tuple, "$type"));
        int optional = JsRuntime.GetInt32(tuple, "$layout") >> TupleLayout.NullableOffset;
        for (int i = 0; i < JsRuntime.Length(types); i++)
        {
            var tag = types[i];
            if ((optional & (1 << i)) != 0) tag = RuntimeModule.ClosedArguments(tag)[0];
            types[i] = ArrayModule.CanonicalElement(tag);
        }
        return types;
    }

    /// <summary>Item?.成员调用对可空值使用局部副本。普通值字段的重写则接收原存储。</summary>
    internal static object? TupleReceiver(object? tuple, int index)
    {
        var field = JsRuntime.GetIndex(JsRuntime.Get(tuple, "$items"), index);
        int layout = JsRuntime.GetInt32(tuple, "$layout");
        int snapshots = layout & (layout >> TupleLayout.NullableOffset);
        return (snapshots & (1 << index)) != 0 ? RuntimeModule.Clone(field) : field;
    }

    // WebIDL 的键值迭代器直接返回 JS 数组。读取、赋值与取址必须引用同一份元素存储。
    private static object? TupleItems(object? receiver)
    {
        var value = RuntimeModule.Deref(receiver);
        return JsRuntime.IsArray(value) ? value : JsRuntime.Get(value, "$items");
    }

    [Jazor(Op.Import, RuntimeOp.TupleGet)]
    public static object? TupleGet(object? receiver, int index) =>
        JsRuntime.GetIndex(TupleItems(receiver), index - 1);

    [Jazor(Op.Import, RuntimeOp.TupleAddress)]
    public static object? TupleAddress(object? receiver, int index, bool clone) =>
        ArrayModule.ElementRef(TupleItems(receiver), index - 1, clone, false);

    [Jazor(Op.Import, RuntimeOp.TupleSet)]
    public static void TupleSet(object? receiver, int index, object? value, bool clone) =>
        ArrayModule.StoreElement(TupleItems(receiver), index - 1, clone, value);

    internal static string TupleContents(object? item)
    {
        var items = JsRuntime.Get(item, "$items");
        var types = TupleElementTypes(item);
        var result = "";
        for (int i = 0; i < JsRuntime.Length(items); i++)
        {
            if (i != 0) result = JsRuntime.Concat2(result, ", ");
            var part = TupleReceiver(item, i);
            result = JsRuntime.Concat2(result, i == 7 && JsRuntime.IsTuple(part)
                ? TupleContents(part) : RuntimeModule.ValueToString(part, types[i]));
        }
        return result;
    }
}
