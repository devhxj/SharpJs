using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.DelegateCreate)]
    public static object CreateDelegate(object? target, object fn, string key, string typeTag, Array<string>? conversions = null)
    {
        var entry = JsRuntime.NewObject();
        JsRuntime.Set(entry, "target", target);
        JsRuntime.Set(entry, "fn", fn);
        JsRuntime.Set(entry, "key", key);
        JsRuntime.Set(entry, "$conversions", conversions);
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
        var conversions = JsRuntime.Get(list[0], "$conversions");
        if (JsRuntime.IsNotNullish(conversions))
            for (int i = 0; i < JsRuntime.Length(conversions); i++)
                types.Push(JsRuntime.GetStringAt(conversions, i)!);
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

    private static bool SameInvocation(object? a, object? b) =>
        JsRuntime.StrictEquals(JsRuntime.Get(a, "target"), JsRuntime.Get(b, "target")) &&
        JsRuntime.StrictEquals(JsRuntime.Get(a, "key"), JsRuntime.Get(b, "key"));

    [RuntimeIntrinsic(RuntimeOp.DelegateEqual)]
    [Jazor(Op.Compile, "bool System.Delegate::op_Equality(System.Delegate, System.Delegate)",
        nameof(RuntimeOp.DelegateEqual), DifferentialCase = "language:audit/dispatch/DelegateEqual.cs")]
    public static bool DelegateEqual(object? left, object? right)
    {
        if (JsRuntime.StrictEquals(left, right)) return true;
        if (JsRuntime.IsNullish(left) || JsRuntime.IsNullish(right) ||
            !JsRuntime.StrictEquals(JsRuntime.Get(left, "$type"), JsRuntime.Get(right, "$type"))) return false;
        var a = JsRuntime.GetArray(left, "$invList");
        var b = JsRuntime.GetArray(right, "$invList");
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
            if (!SameInvocation(a[i], b[i])) return false;
        return true;
    }

    [RuntimeIntrinsic(RuntimeOp.DelegateNotEqual)]
    [Jazor(Op.Compile, "bool System.Delegate::op_Inequality(System.Delegate, System.Delegate)",
        nameof(RuntimeOp.DelegateNotEqual), DifferentialCase = "language:audit/dispatch/DelegateEqual.cs")]
    public static bool DelegateNotEqual(object? left, object? right) => !DelegateEqual(left, right);

    private static void CheckDelegateTypes(object? left, object? right)
    {
        if (!JsRuntime.StrictEquals(JsRuntime.Get(left, "$type"), JsRuntime.Get(right, "$type")))
            throw new ArgumentException("Delegates must be of the same type.");
    }

    [RuntimeIntrinsic(RuntimeOp.DelegateCombine)]
    [Jazor(Op.Compile, "System.Delegate System.Delegate::Combine(System.Delegate, System.Delegate)", nameof(RuntimeOp.DelegateCombine),
        DifferentialCase = "Delegates.MulticastCombineAndRemove")]
    public static object? CombineDelegates(object? left, object? right)
    {
        if (JsRuntime.IsNullish(left)) return JsRuntime.IsNullish(right) ? null : right;
        if (JsRuntime.IsNullish(right)) return left;
        CheckDelegateTypes(left, right);
        var list = JsRuntime.ArrayConcat(JsRuntime.GetArray(left, "$invList"), JsRuntime.GetArray(right, "$invList"));
        return BuildDelegate(list, JsRuntime.GetText(left, "$type"));
    }

    [RuntimeIntrinsic(RuntimeOp.DelegateRemove)]
    [Jazor(Op.Compile, "System.Delegate System.Delegate::Remove(System.Delegate, System.Delegate)", nameof(RuntimeOp.DelegateRemove),
        DifferentialCase = "Delegates.MulticastCombineAndRemove")]
    public static object? RemoveDelegate(object? source, object? value)
    {
        if (JsRuntime.IsNullish(source)) return null;
        if (JsRuntime.IsNullish(value)) return source;
        CheckDelegateTypes(source, value);
        var entries = JsRuntime.GetArray(source, "$invList");
        var remove = JsRuntime.GetArray(value, "$invList");
        if (remove.Length == 0) return source;
        // Delegate.Remove removes the last matching contiguous invocation list.
        for (var i = entries.Length - remove.Length; i >= 0; i--)
        {
            var j = 0;
            for (; j < remove.Length; j++)
            {
                if (!SameInvocation(entries[i + j], remove[j])) break;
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
