using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>将元数据类型或运行时标签解析为共享的基元布局。WebIDL 生成器直接按基元编码查询。</summary>
internal readonly partial record struct PrimitiveStorage
{
    internal static PrimitiveStorage FromTag(string tag) => FromCode(PrimitiveSignature.TagCode(tag));

    /// <summary>按类型身份选择原语存储；用户程序集里的同名类型不能被当作框架原语。</summary>
    internal static PrimitiveStorage FromType(TypeInfo type) =>
        FromCode(TypeShapeInfo.PrimitiveCode(type));

    internal static bool IsBoolean(TypeInfo type) => TypeShapeInfo.IsPrimitive(type, PrimitiveTypeCode.Boolean);
}
