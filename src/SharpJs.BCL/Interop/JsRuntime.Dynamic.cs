using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    // 宿主的动态方法只读取自身数据属性。访问器不能在方法查找期间执行。
    [Snippet("Object.getOwnPropertyDescriptor(__arg1, __arg2)?.value")]
    internal static extern object? OwnData(object? target, string name);

    [Snippet("Object.getPrototypeOf(__arg1)")]
    internal static extern object? Prototype(object? target);

    [Snippet("Object.hasOwn(__arg1, __arg2)")]
    internal static extern bool HasOwnProperty(object? value, string name);

    [Snippet("Reflect.apply(__arg1, __arg2, __arg3)")]
    internal static extern object? ApplyMember(object? method, object? target, object? args);

    [Snippet("__arg1 instanceof Function")]
    internal static extern bool Callable(object? value);

    [Snippet("Math.imul(__arg1, __arg2)")]
    internal static extern object? MultiplyInt32(object? a, object? b);

    [Snippet("Math.trunc(__arg1 / __arg2)")]
    internal static extern object? DivideInt32(object? a, object? b);

    [Snippet("Math.trunc(__arg1)")]
    internal static extern object Truncated(object? value);

    [Snippet("__arg1 & __arg2")]
    internal static extern object? BitAnd(object? a, object? b);

    [Snippet("__arg1 | __arg2")]
    internal static extern object? BitOr(object? a, object? b);

    [Snippet("__arg1 ^ __arg2")]
    internal static extern object? BitXor(object? a, object? b);

    [Snippet("__arg1 << __arg2")]
    internal static extern object? ShiftLeft(object? a, object? b);

    [Snippet("__arg1 >> __arg2")]
    internal static extern object? ShiftRight(object? a, object? b);

    [Snippet("__arg1 * __arg2")]
    internal static extern object? Product(object? a, object? b);

    [Snippet("__arg1 / __arg2")]
    internal static extern object? Quotient(object? a, object? b);

    [Snippet("__arg1 % __arg2")]
    internal static extern object? Remainder(object? a, object? b);

    [Snippet("__arg1[__arg2]")]
    internal static extern object? IndexRead(object? target, object? key);

    [Snippet("__arg1[__arg2] = __arg3")]
    internal static extern void IndexWrite(object? target, object? key, object? value);

    [Snippet("Number(__arg1)")]
    internal static extern object? NumericValue(object? value);
}
