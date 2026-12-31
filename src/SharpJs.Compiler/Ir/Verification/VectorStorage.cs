using System.Reflection.Metadata;
using System.Runtime.Intrinsics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>将核心库向量叶子中的原始位容器拆为相邻的 32 位字。声明、值复制和二进制窗口共用这些字段。</summary>
/// <remarks>原始位容器可以包含多个互不相关的浮点数或整数，不能将其整体转换为 JS number。
/// 只投影 CoreLib 的向量叶子，不改变一般 ulong 字段、元素读写或外层向量的嵌套布局。</remarks>
internal static class VectorStorage
{
    internal static bool IsWordPair(LoadedAssembly image, TypeDefinitionHandle declaring, TypeInfo field)
    {
        if (!TypeShapeInfo.IsPrimitive(field, PrimitiveTypeCode.UInt64) || !FrameworkAssembly.IsCoreDefinition(image))
            return false;
        var name = image.TypeName(declaring);
        return name == typeof(Vector64<>).FullName || name == typeof(System.Numerics.Vector<>).FullName;
    }

    internal static (string Low, string High) Words(string name) => (name + "$low", name + "$high");
}
