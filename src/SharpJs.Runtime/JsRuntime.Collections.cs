using SharpJs.Web;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    // 这些属性同时出现在绑定的内联表达式和运行时的属性访问中。保留 JS 标识符形式，
    // 以便绑定在编译期展开成原有的点访问，运行时也能用相同的键读取。
    internal const string ListVersion = "$listVersion";
    internal const string KeyNormalizer = "$norm";

    [ESInline("(__arg1 !== null && __arg1 !== undefined && typeof __arg1[Symbol.iterator] === \"function\")")]
    public static extern bool HasSymbolIterator(object? source);

    [ESInline("(__arg1 !== null && __arg1 !== undefined && typeof __arg1.next === \"function\")")]
    public static extern bool HasNext(object? source);

    [ESInline("(__arg1 === __arg1)")]
    public static extern bool IsSelfEqual(object? value);

    // 载体识别与可变序列操作。接口模块只拿到 object 接收者，宿主类型没有运行时标签，
    // 不能用 castclass 还原成强类型数组，只能经由这些边界操作访问。
    [ESInline("ArrayBuffer.isView(__arg1)")]
    public static extern bool IsArrayView(object? value);

    [ESInline("(__arg1 instanceof Set)")]
    public static extern bool IsSet(object? value);

    [ESInline("(__arg1).size")]
    public static extern int SetSize(object? set);

    [ESInline("new WeakSet()")]
    public static extern object NewWeakSet();

    [ESInline("(__arg1).add(__arg2)")]
    public static extern void WeakSetAdd(object set, object? value);

    [ESInline("(__arg1).has(__arg2)")]
    public static extern bool WeakSetHas(object set, object? value);

    [ESInline("(__arg1).push(__arg2)")]
    public static extern void Push(object? array, object? value);

    [ESInline("(__arg1).splice((__arg2) | 0, (__arg3) | 0)")]
    public static extern void SpliceRemove(object? array, int index, int count);

    [ESInline("(__arg1).splice((__arg2) | 0, 0, __arg3)")]
    public static extern void SpliceInsert(object? array, int index, object? value);

    [ESInline("((__arg1).length = 0)")]
    public static extern void Truncate(object? array);

    [ESInline("(__arg1).indexOf(__arg2)")]
    public static extern int IndexOf(object? array, object? value);

    [ESInline("(__arg1).has(__arg2)")]
    public static extern bool SetHas(object? set, object? value);

    [ESInline("(__arg1).add(__arg2)")]
    public static extern object SetAdd(object? set, object? value);

    [ESInline("(__arg1).delete(__arg2)")]
    public static extern bool SetDelete(object? set, object? value);

    [ESInline("(__arg1).clear()")]
    public static extern void SetClear(object? set);

    // 泛型擦除后只能从引用槽的当前表示区分数字、BigInt 和布尔值。其他表示沿用 null。
    [ESInline("(typeof __arg1 === \"bigint\" ? 0n : (typeof __arg1 === \"number\" ? 0 : (typeof __arg1 === \"boolean\" ? false : null)))")]
    public static extern object? DefaultReferenceSlot(object? current);
}
