using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    // 这些属性同时出现在绑定的内联表达式和运行时的属性访问中。保留 JS 标识符形式，
    // 以便绑定在编译期展开成原有的点访问，运行时也能用相同的键读取。
    internal const string KeyNormalizer = "$norm";

    [Snippet("typeof __arg1?.next === \"function\"")]
    public static extern bool HasNext(object? source);

    [Snippet("(__arg1 === __arg1)")]
    public static extern bool IsSelfEqual(object? value);

    // 载体识别与可变序列操作。接口模块只拿到 object 接收者，宿主类型没有运行时标签，
    // 不能用 castclass 还原成强类型数组，只能经由这些边界操作访问。
    [Snippet("(__arg1).size")]
    public static extern int SetSize(object? set);

    [Snippet("Array.from(__arg1, __arg2)")]
    internal static extern object ProjectArray(object values, object project);

    [Snippet("Array.from(__arg1)")]
    public static extern object SnapshotIterable(object? items);

    [Snippet("new WeakSet()")]
    public static extern object NewWeakSet();

    // 内部索引使用真实托管身份。普通宿主调用会把 object 投影成 JS 基元，
    // 例如捕获了装箱整数的委托必须以箱本身作为 WeakMap 的键。
    [Snippet("(__arg1).has(__arg2)")]
    public static extern bool HasKey(object? collection, object? key);

    [Snippet("(__arg1).get(__arg2)")]
    public static extern T? GetIdentity<T>(WeakMap<object, T> map, object? key);

    [Snippet("(__arg1).set(__arg2, __arg3)")]
    public static extern void SetIdentity<T>(WeakMap<object, T> map, object key, T value);

    // 自举内部的强引用索引也必须保留托管值本身，尤其是含装箱元素的 object[]。
    [Snippet("(__arg1).set(__arg2, __arg3)")]
    public static extern void SetIdentity<TKey, TValue>(Map<TKey, TValue> map, TKey key, TValue value);

    // Map 的复制构造器只复制索引。ExecutionContext 的两个快照共享未重新赋值的引用。
    [Snippet("new Map(__arg1)")]
    internal static extern Map<object, object?> CopyIndex(Map<object, object?>? entries);

    [Snippet("(__arg1).push(__arg2)")]
    public static extern void Push(object? array, object? value);

    [Snippet("(__arg1).splice((__arg2) | 0, (__arg3) | 0)")]
    public static extern void SpliceRemove(object? array, int index, int count);

    [Snippet("(__arg1).splice((__arg2) | 0, 0, __arg3)")]
    public static extern void SpliceInsert(object? array, int index, object? value);

    [Snippet("((__arg1).length = 0)")]
    public static extern void Truncate(object? array);

    [Snippet("(__arg1).add(__arg2)")]
    public static extern object SetAdd(object? set, object? value);

    [Snippet("(__arg1).delete(__arg2)")]
    public static extern bool SetDelete(object? set, object? value);

}
