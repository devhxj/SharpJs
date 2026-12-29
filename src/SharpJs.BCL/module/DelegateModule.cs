using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>维护委托目标、调用列表及多播调用的顺序和身份。</summary>
[SharpJs.Web.ESModule("bcl/DelegateModule.js")]
internal static class DelegateModule
{
    // JS 函数也可以带同名属性。只有在此登记的托管委托可以按调用列表比较。
    // 弱键允许单播列表引用自身，委托离开作用域后仍可回收。
    private static WeakMap<object, Array<object?>>? _invocations;

    /// <summary>按方法指针和委托 Invoke 的原始签名捕获目标。实例方法的首参是接收者。</summary>
    /// <remarks>
    /// 静态扩展方法可绑定 null。JS 剩余参数又会改变函数的 length，因此只有两端的 CIL 参数数目
    /// 能区分绑定与直接转发。每次构造都要有独立的函数对象，避免共享指针上的委托类型和调用列表相互覆盖。
    /// </remarks>
    [Jazor(Op.Import, RuntimeOp.DelegateCreate)]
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
        JsRuntime.SetIdentity(_invocations ??= new WeakMap<object, Array<object?>>(), invoker, list);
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

    private static unsafe object? BuildDelegate(Array<object?> list, string typeTag)
    {
        if (list.Length == 0) return null;
        // Delegate.Remove 只剩一项时返回原委托。重新 bind 即使调用等价，也会改变引用相等性。
        if (list.Length == 1) return list[0];
        var invoker = JsRuntime.BindReceiver(JsRuntime.Function<Array<object?>>(&InvokeMulticast), list);
        return DecorateDelegate(invoker, list, typeTag);
    }

    private static bool SameInvocation(object? a, object? b) =>
        JsRuntime.StrictEquals(JsRuntime.Get(a, "target"), JsRuntime.Get(b, "target")) &&
        JsRuntime.StrictEquals(JsRuntime.Get(a, "key"), JsRuntime.Get(b, "key"));

    [Jazor(Op.Import, "bool System.Delegate::op_Equality(System.Delegate, System.Delegate)", DifferentialCase = "language:audit/dispatch/DelegateEqual.cs")]
    public static bool DelegateEqual(object? left, object? right)
    {
        if (JsRuntime.StrictEquals(left, right)) return true;
        var lists = _invocations;
        if (lists == null) return false;
        var a = JsRuntime.GetIdentity(lists, left);
        var b = JsRuntime.GetIdentity(lists, right);
        if (a == null || b == null ||
            !JsRuntime.StrictEquals(JsRuntime.Get(left, "$type"), JsRuntime.Get(right, "$type"))) return false;
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
            if (!SameInvocation(a[i], b[i])) return false;
        return true;
    }

    /// <summary>同一对象的同一方法可创建不同 JS 函数。按调用列表散列，忽略目标对象的用户重写。</summary>
    internal static int FunctionHash(object function)
    {
        var lists = _invocations;
        var list = lists == null ? null : JsRuntime.GetIdentity(lists, function);
        if (list == null) return RuntimeModule.IdentityHash(function);
        int hash = HashCodeModule.TextHash(JsRuntime.GetText(function, "$type"));
        for (var i = 0; i < list.Length; i++)
        {
            var entry = list[i];
            var target = JsRuntime.Get(entry, "target");
            hash = hash * 31 + HashCodeModule.TextHash(JsRuntime.GetText(entry, "key"));
            // 绑定首参也可能是 null 或字符串。只有对象和函数采用 WeakMap 身份散列。
            if (KeyCollectionModule.NeedsKeyHash(target)) hash = hash * 31 + RuntimeModule.IdentityHash(target!);
        }
        return hash;
    }

    [Jazor(Op.Import, "bool System.Delegate::op_Inequality(System.Delegate, System.Delegate)", DifferentialCase = "language:audit/dispatch/DelegateEqual.cs")]
    public static bool DelegateNotEqual(object? left, object? right) => !DelegateEqual(left, right);

    private static void CheckDelegateTypes(object? left, object? right)
    {
        if (!JsRuntime.StrictEquals(JsRuntime.Get(left, "$type"), JsRuntime.Get(right, "$type")))
            throw new ArgumentException("Delegates must be of the same type.");
    }

    [Jazor(Op.Import, "System.Delegate System.Delegate::Combine(System.Delegate, System.Delegate)",
        DifferentialCase = "Delegates.MulticastCombineAndRemove")]
    public static object? CombineDelegates(object? left, object? right)
    {
        if (JsRuntime.IsNullish(left)) return JsRuntime.IsNullish(right) ? null : right;
        if (JsRuntime.IsNullish(right)) return left;
        CheckDelegateTypes(left, right);
        var list = JsRuntime.ArrayConcat(JsRuntime.GetIdentity(_invocations!, left)!, JsRuntime.GetIdentity(_invocations!, right)!);
        return BuildDelegate(list, JsRuntime.GetText(left, "$type"));
    }

    [Jazor(Op.Import, "System.Delegate System.Delegate::Remove(System.Delegate, System.Delegate)",
        DifferentialCase = "Delegates.MulticastCombineAndRemove")]
    public static object? RemoveDelegate(object? source, object? value)
    {
        if (JsRuntime.IsNullish(source)) return null;
        if (JsRuntime.IsNullish(value)) return source;
        CheckDelegateTypes(source, value);
        var entries = JsRuntime.GetIdentity(_invocations!, source)!;
        var remove = JsRuntime.GetIdentity(_invocations!, value)!;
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
