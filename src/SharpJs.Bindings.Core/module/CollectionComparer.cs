using SharpJs.Runtime;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>把运行时字符串比较器的规范化函数附加到 JS Set，供写入、查询和删除共用。</summary>
/// <remarks>未提供函数时直接使用原键。HashSet 存储规范化的键，字典另存原键供枚举使用。</remarks>
internal static class CollectionComparer
{
    [ESInline($"((__arg2 && __arg2.{JsRuntime.KeyNormalizer}) ? (__arg1.{JsRuntime.KeyNormalizer} = __arg2.{JsRuntime.KeyNormalizer}) : null)")]
    internal static extern void AttachNorm(this object collection, object? comparer);

    [ESInline($"((__arg1).{JsRuntime.KeyNormalizer} ? (__arg1).{JsRuntime.KeyNormalizer}(__arg2) : __arg2)")]
    internal static extern object? NormalizeKey(this object collection, object? key);
}
