using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.DelegateCreate)]
    public static object CreateDelegate(object? target, object fn, string key, string typeTag)
    {
        var entry = JsRuntime.NewObject();
        JsRuntime.Set(entry, "target", target);
        JsRuntime.Set(entry, "fn", fn);
        JsRuntime.Set(entry, "key", key);
        var list = new Array<object?>();
        list.Push(entry);
        return DecorateDelegate(JsRuntime.BindReceiver(fn, target), list, typeTag);
    }

    private static object DecorateDelegate(object invoker, Array<object?> list, string typeTag)
    {
        var types = new Array<string>();
        types.Push(typeTag);
        types.Push("System.MulticastDelegate");
        types.Push("System.Delegate");
        types.Push("System.Object");
        JsRuntime.Set(invoker, "$invList", list);
        JsRuntime.Set(invoker, "$type", typeTag);
        JsRuntime.Set(invoker, "$types", types);
        return invoker;
    }

    private static object? InvokeMulticast(Array<object?> list)
    {
        var args = JsRuntime.ArgumentsAfterFirst();
        var result = JsRuntime.Undefined();
        for (var i = 0; i < list.Length; i++)
        {
            var entry = list[i];
            result = JsRuntime.InvokeSpread(JsRuntime.Get(entry, "fn"), JsRuntime.Get(entry, "target"), args);
        }
        return result;
    }

    private static object? BuildDelegate(Array<object?> list, string typeTag)
    {
        if (list.Length == 0) return null;
        var invoker = list.Length == 1
            ? JsRuntime.BindReceiver(JsRuntime.Get(list[0], "fn")!, JsRuntime.Get(list[0], "target"))
            : JsRuntime.BindReceiver(new Func<Array<object?>, object?>(InvokeMulticast), list);
        return DecorateDelegate(invoker, list, typeTag);
    }

    [RuntimeIntrinsic(RuntimeOp.DelegateCombine)]
    public static object? CombineDelegates(object? left, object? right)
    {
        if (JsRuntime.IsNullish(left)) return JsRuntime.IsNullish(right) ? null : right;
        if (JsRuntime.IsNullish(right)) return left;
        var list = JsRuntime.ArrayConcat(JsRuntime.GetArray(left, "$invList"), JsRuntime.GetArray(right, "$invList"));
        return BuildDelegate(list, JsRuntime.GetText(left, "$type"));
    }

    [RuntimeIntrinsic(RuntimeOp.DelegateRemove)]
    public static object? RemoveDelegate(object? source, object? value)
    {
        if (JsRuntime.IsNullish(source)) return null;
        if (JsRuntime.IsNullish(value)) return source;
        var entries = JsRuntime.GetArray(source, "$invList");
        var remove = JsRuntime.GetArray(value, "$invList");
        if (remove.Length == 0) return source;
        // Delegate.Remove removes the last matching contiguous invocation list.
        for (var i = entries.Length - remove.Length; i >= 0; i--)
        {
            var j = 0;
            for (; j < remove.Length; j++)
            {
                var actual = entries[i + j];
                var expected = remove[j];
                if (!JsRuntime.StrictEquals(JsRuntime.Get(actual, "target"), JsRuntime.Get(expected, "target")) ||
                    !JsRuntime.StrictEquals(JsRuntime.Get(actual, "key"), JsRuntime.Get(expected, "key"))) break;
            }
            if (j == remove.Length)
            {
                var result = JsRuntime.ArrayConcat(entries.Slice(0, i), entries.Slice(i + j, entries.Length));
                return BuildDelegate(result, JsRuntime.GetText(source, "$type"));
            }
        }
        return source;
    }
}
