using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    /// <summary>按方法指针和委托 Invoke 的原始签名捕获目标。实例方法的首参是接收者。</summary>
    /// <remarks>
    /// 静态扩展方法可绑定 null。JS 剩余参数又会改变函数的 length，因此只有两端的 CIL 参数数目
    /// 能区分绑定与直接转发。每次构造都要有独立的函数对象，避免共享指针上的委托类型和调用列表相互覆盖。
    /// </remarks>
    [RuntimeIntrinsic(RuntimeOp.DelegateCreate)]
    public static object CreateDelegate(object? target, object fn, string key, string typeTag,
        int methodArity, int invokeArity, Array<string>? conversions = null)
    {
        int captured = methodArity - invokeArity;
        if (captured is not (0 or 1)) throw new ArgumentException();
        var invoker = captured == 0 ? JsRuntime.BindFunction(fn) : JsRuntime.BindReceiver(fn, target);
        JsRuntime.Set(invoker, "target", target);
        JsRuntime.Set(invoker, "key", key);
        JsRuntime.Set(invoker, "$conversions", conversions);
        var list = new Array<object?>();
        list.Push(invoker);
        return DecorateDelegate(invoker, list, typeTag);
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
        // 每项在构造时已独立绑定，混合多播时不能再统一插入一个目标参数。
        for (var i = 0; i < list.Length; i++)
            result = JsRuntime.ApplyMember(list[i], null, args);
        return result;
    }

    private static object? BuildDelegate(Array<object?> list, string typeTag)
    {
        if (list.Length == 0) return null;
        // Delegate.Remove 只剩一项时返回原委托。重新 bind 即使调用等价，也会改变引用相等性。
        if (list.Length == 1) return list[0];
        var invoker = JsRuntime.BindReceiver(new Func<Array<object?>, object?>(InvokeMulticast), list);
        return DecorateDelegate(invoker, list, typeTag);
    }

    private static bool SameInvocation(object? a, object? b) =>
        JsRuntime.StrictEquals(JsRuntime.Get(a, "target"), JsRuntime.Get(b, "target")) &&
        JsRuntime.StrictEquals(JsRuntime.Get(a, "key"), JsRuntime.Get(b, "key"));

    [RuntimeIntrinsic(RuntimeOp.DelegateEqual)]
    [Jazor(Op.Compile, "bool System.Delegate::op_Equality(System.Delegate, System.Delegate)",
        nameof(RuntimeOp.DelegateEqual), RawStack = true, DifferentialCase = "language:audit/dispatch/DelegateEqual.cs")]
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
        nameof(RuntimeOp.DelegateNotEqual), RawStack = true, DifferentialCase = "language:audit/dispatch/DelegateEqual.cs")]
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
