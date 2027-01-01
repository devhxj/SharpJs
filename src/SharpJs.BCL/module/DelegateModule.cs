using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>方法目标和调用列表独立于 JS 函数的业务属性。</summary>
internal sealed class DelegateBinding : IShapeObject
{
    public object? Target { get; set; }
    public bool Captured { get; set; }
    public object? Entry { get; set; }
    public string Key { get; set; } = null!;
    public Array<string>? Conversions { get; set; }
    public Array<object?> Invocations { get; set; } = null!;
}

/// <summary>维护委托目标、调用列表及多播调用的顺序和身份。</summary>
[SharpJs.Web.Chunk("bcl/DelegateModule.js")]
internal static class DelegateModule
{
    // JS 函数也可以带同名属性。只有在此登记的托管委托可以按调用列表比较。
    // 弱键允许单播列表引用自身，委托离开作用域后仍可回收。
    private static WeakMap<object, DelegateBinding>? _bindings;

    private static DelegateBinding? Binding(object? function) =>
        _bindings == null ? null : JsRuntime.GetIdentity(_bindings, function);

    /// <summary>Worker 通过方法身份取得本地实现。捕获的目标单独发布，不能序列化 JS 函数或根据 target 是否为 null 猜测绑定。</summary>
    internal static DelegateBinding? WorkerEntry(object? function) =>
        Binding(function) is { } binding && binding.Invocations.Length == 1 ? binding : null;

    /// <summary>每次返回新的托管向量。替换向量中的项不能改写多播委托持有的调用列表。</summary>
    [Jazor(Op.Import, "instance System.Delegate[] System.Delegate::GetInvocationList()", Context = ImportContext.Sequence,
        DifferentialCase = "language:delegates/InvocationList.cs")]
    public static object InvocationList(object? function, string type, object factory)
    {
        var entries = Binding(RuntimeModule.EnsureNotNull(function))!.Invocations;
        return ArrayModule.CopyVector(entries, 0, JsRuntime.Length(entries), type, factory, true);
    }

    /// <summary>供 Delegate.EnumerateInvocationList 的托管枚举器按顺序读取原委托，越界返回 null。</summary>
    /// <remarks>合并和移除会构建新列表。枚举时始终读取创建枚举器时的列表，保留重复项以及每个委托的引用身份。</remarks>
    [Jazor(Op.Import, "instance System.Delegate System.Delegate::TryGetAt(int32)",
        DifferentialCase = "Delegates.EnumerateInvocations")]
    public static object? InvocationAt(object? function, int index)
    {
        var entries = Binding(RuntimeModule.EnsureNotNull(function))!.Invocations;
        return (uint)index < (uint)entries.Length ? entries[index] : null;
    }

    /// <summary>按方法指针和委托 Invoke 的原始签名捕获目标。实例方法的首参是接收者。</summary>
    /// <remarks>
    /// 封闭实例委托的空接收者在构造时就抛出 ArgumentException，静态扩展方法可绑定 null。
    /// checkTarget 由已绑定的方法指针提供，只有已证明非空或无需接收者时才能省去检查。
    /// JS 剩余参数会改变函数的 length，因此只有两端的 CIL 参数数目
    /// 能区分绑定与直接转发。每次构造都要有独立的函数对象，避免共享指针上的委托类型和调用列表相互覆盖。
    /// </remarks>
    [Jazor(Op.Import, RuntimeOp.DelegateCreate)]
    public static object CreateDelegate(object? target, object fn, string key, string typeTag,
        int methodArity, int invokeArity, Array<string>? conversions = null, bool checkTarget = false)
    {
        int captured = methodArity - invokeArity;
        if (captured is not (0 or 1) || checkTarget && captured == 1 && JsRuntime.IsNullish(target))
            throw new ArgumentException();
        var invoker = captured == 0 ? JsRuntime.BindFunction(fn) : JsRuntime.BindReceiver(fn, target);
        return CreateSingle(target, fn, invoker, captured != 0, key, typeTag, conversions);
    }

    /// <summary>已知非空的固定实例槽直接绑定 this。每次 bind 都返回独立函数，委托相等性仍由目标和方法身份决定。</summary>
    [Jazor(Op.Import, RuntimeOp.DelegateBindInstance)]
    public static object BindDelegate(object target, object method, string key, string typeTag, Array<string>? conversions = null) =>
        CreateSingle(target, method, JsRuntime.BindInstance(method, target), true, key, typeTag, conversions);

    private static object CreateSingle(object? target, object fn, object invoker, bool captured, string key, string typeTag,
        Array<string>? conversions)
    {
        var list = new Array<object?>();
        JsRuntime.Push(list, invoker);
        return DecorateDelegate(invoker, new DelegateBinding
        {
            Target = target, Captured = captured, Entry = fn, Key = key,
            Conversions = conversions, Invocations = list
        }, typeTag);
    }

    private static object DecorateDelegate(object invoker, DelegateBinding binding, string typeTag)
    {
        var types = new Array<string>(typeTag, "System.MulticastDelegate", "System.Delegate", "System.Object");
        var conversions = binding.Conversions;
        if (JsRuntime.IsNotNullish(conversions))
            for (int i = 0; i < JsRuntime.Length(conversions); i++)
                types.Push(JsRuntime.GetStringAt(conversions, i)!);
        JsRuntime.SetIdentity(_bindings ??= new WeakMap<object, DelegateBinding>(), invoker, binding);
        var layout = MetadataModule.Define(invoker);
        layout.TypeName = typeTag;
        layout.Types = types;
        return invoker;
    }

    private static object? InvokeMulticast(Array<object?> list)
    {
        var args = JsRuntime.ArgumentsAfterFirst();
        var result = JsRuntime.Undefined();
        // 每项在构造时已独立绑定，混合多播时不能再统一插入一个目标参数。
        for (var i = 0; i < list.Length; i++)
        {
            // Invoke 的按值实参已在调用点复制一次。前面的处理器各取独立副本，
            // 最后一项可接管原副本。托管地址和已装箱的 object 始终保持别名关系。
            object? current = args;
            if (i + 1 < list.Length)
            {
                for (var j = 0; j < args.Length; j++)
                {
                    var value = JsRuntime.GetIndex(args, j);
                    var copy = RuntimeModule.ValueArgument(value);
                    if (JsRuntime.StrictEquals(copy, value)) continue;
                    if (JsRuntime.StrictEquals(current, args)) current = JsRuntime.ArraySlice(args, 0, args.Length);
                    JsRuntime.SetIndex(current, j, copy);
                }
            }
            result = JsRuntime.ApplyMember(list[i], null, current);
        }
        return result;
    }

    private static unsafe object? BuildDelegate(Array<object?> list, string typeTag)
    {
        if (list.Length == 0) return null;
        // Delegate.Remove 只剩一项时返回原委托。重新 bind 即使调用等价，也会改变引用相等性。
        if (list.Length == 1) return list[0];
        var invoker = JsRuntime.BindReceiver(JsRuntime.Function<Array<object?>>(&InvokeMulticast), list);
        return DecorateDelegate(invoker, new DelegateBinding
        {
            Invocations = list, Conversions = Binding(list[0])!.Conversions
        }, typeTag);
    }

    private static bool SameInvocation(object? a, object? b)
    {
        var left = Binding(a)!;
        var right = Binding(b)!;
        return JsRuntime.StrictEquals(left.Target, right.Target) && JsRuntime.Equal(left.Key, right.Key);
    }

    [Jazor(Op.Import, "bool System.Delegate::op_Equality(System.Delegate, System.Delegate)", DifferentialCase = "language:audit/dispatch/DelegateEqual.cs")]
    public static bool DelegateEqual(object? left, object? right)
    {
        if (JsRuntime.StrictEquals(left, right)) return true;
        var a = Binding(left)?.Invocations;
        var b = Binding(right)?.Invocations;
        if (a == null || b == null ||
            !JsRuntime.StrictEquals(MetadataModule.Read(left).TypeName, MetadataModule.Read(right).TypeName)) return false;
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
            if (!SameInvocation(a[i], b[i])) return false;
        return true;
    }

    /// <summary>同一对象的同一方法可创建不同 JS 函数。按调用列表散列，忽略目标对象的用户重写。</summary>
    internal static int FunctionHash(object function)
    {
        var list = Binding(function)?.Invocations;
        if (list == null) return RuntimeModule.IdentityHash(function);
        int hash = HashCodeModule.TextHash(MetadataModule.Read(function).TypeName);
        for (var i = 0; i < list.Length; i++)
        {
            var entry = Binding(list[i])!;
            var target = entry.Target;
            hash = hash * 31 + HashCodeModule.TextHash(entry.Key);
            // 绑定首参也可能是 null 或字符串。只有对象和函数采用 WeakMap 身份散列。
            if (MetadataModule.HasIdentity(target)) hash = hash * 31 + RuntimeModule.IdentityHash(target!);
        }
        return hash;
    }

    [Jazor(Op.Import, "bool System.Delegate::op_Inequality(System.Delegate, System.Delegate)", DifferentialCase = "language:audit/dispatch/DelegateEqual.cs")]
    public static bool DelegateNotEqual(object? left, object? right) => !DelegateEqual(left, right);

    private static void CheckDelegateTypes(object? left, object? right)
    {
        if (!JsRuntime.StrictEquals(MetadataModule.Read(left).TypeName, MetadataModule.Read(right).TypeName))
            throw new ArgumentException("Delegates must be of the same type.");
    }

    [Jazor(Op.Import, "System.Delegate System.Delegate::Combine(System.Delegate, System.Delegate)",
        DifferentialCase = "Delegates.MulticastCombineAndRemove")]
    public static object? CombineDelegates(object? left, object? right)
    {
        if (JsRuntime.IsNullish(left)) return JsRuntime.IsNullish(right) ? null : right;
        if (JsRuntime.IsNullish(right)) return left;
        CheckDelegateTypes(left, right);
        var list = JsRuntime.ArrayConcat(Binding(left)!.Invocations, Binding(right)!.Invocations);
        return BuildDelegate(list, MetadataModule.Read(left).TypeName);
    }

    [Jazor(Op.Import, "System.Delegate System.Delegate::Remove(System.Delegate, System.Delegate)",
        DifferentialCase = "Delegates.MulticastCombineAndRemove")]
    public static object? RemoveDelegate(object? source, object? value)
    {
        if (JsRuntime.IsNullish(source)) return null;
        if (JsRuntime.IsNullish(value)) return source;
        CheckDelegateTypes(source, value);
        var entries = Binding(source)!.Invocations;
        var remove = Binding(value)!.Invocations;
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
                return BuildDelegate(result, MetadataModule.Read(source).TypeName);
            }
        }
        return source;
    }
}
