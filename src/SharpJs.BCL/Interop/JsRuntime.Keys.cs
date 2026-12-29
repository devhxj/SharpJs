using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    // Map 是原生索引。条目位置和 CLR 可观察的枚举顺序由载体分别保存。
    [ESInline("__arg1.$buckets")]
    internal static extern Map<object?, int>? KeyBuckets(object? storage);

    [ESInline("new Map(__arg1)")]
    internal static extern Map<object?, int> CopyBuckets(Map<object?, int>? buckets);
}
