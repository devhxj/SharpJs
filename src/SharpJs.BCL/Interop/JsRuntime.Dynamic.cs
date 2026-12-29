using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    [ESInline("Object.getOwnPropertyNames(__arg1)")]
    internal static extern Array<string> OwnNames(object? target);

    // CLR 数组与宿主数组共用 JS 载体。只读取编译器写入的数据属性，避免调用原型或实例上的访问器。
    [ESInline("Object.getOwnPropertyDescriptor(__arg1, __arg2)?.value")]
    internal static extern object? OwnData(object? target, string name);

    [ESInline("Object.getPrototypeOf(__arg1)")]
    internal static extern object? Prototype(object? target);

    [ESInline("__arg1.startsWith(__arg2)")]
    internal static extern bool StartsWithName(string name, string prefix);

    [ESInline("__arg2 in Object(__arg1)")]
    internal static extern bool HasProperty(object? value, string name);

    [ESInline("Reflect.apply(__arg1, __arg2, __arg3)")]
    internal static extern object? ApplyMember(object? method, object? target, object? args);

    [ESInline("__arg1 instanceof Function")]
    internal static extern bool Callable(object? value);

    [ESInline("Math.imul(__arg1, __arg2)")]
    internal static extern object? MultiplyInt32(object? a, object? b);

    [ESInline("Math.trunc(__arg1 / __arg2)")]
    internal static extern object? DivideInt32(object? a, object? b);

    [ESInline("Math.trunc(__arg1)")]
    internal static extern object Truncated(object? value);

    [ESInline("__arg1 & __arg2")]
    internal static extern object? BitAnd(object? a, object? b);

    [ESInline("__arg1 | __arg2")]
    internal static extern object? BitOr(object? a, object? b);

    [ESInline("__arg1 ^ __arg2")]
    internal static extern object? BitXor(object? a, object? b);

    [ESInline("__arg1 << __arg2")]
    internal static extern object? ShiftLeft(object? a, object? b);

    [ESInline("__arg1 >> __arg2")]
    internal static extern object? ShiftRight(object? a, object? b);

    [ESInline("__arg1 * __arg2")]
    internal static extern object? Product(object? a, object? b);

    [ESInline("__arg1 / __arg2")]
    internal static extern object? Quotient(object? a, object? b);

    [ESInline("__arg1 % __arg2")]
    internal static extern object? Remainder(object? a, object? b);

    [ESInline("__arg1[__arg2]")]
    internal static extern object? IndexRead(object? target, object? key);

    [ESInline("__arg1[__arg2] = __arg3")]
    internal static extern void IndexWrite(object? target, object? key, object? value);

    [ESInline("Number(__arg1)")]
    internal static extern object? NumericValue(object? value);
}
