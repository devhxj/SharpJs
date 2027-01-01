using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>将元数据类型或运行时标签解析为共享的基元布局。WebIDL 生成器直接按基元编码查询。</summary>
internal readonly partial record struct PrimitiveStorage
{
    // DataView 与 TypedArray 的元素名共用同一份布局。按地址读取时直接恢复栈上的
    // 有符号位模式。指针向量使用 number，原始字节仍使用整数的二进制布局。
    internal string MemoryFormat => LoadCoercion switch
    {
        "i4" => "Int32",
        "i64" => "BigInt64",
        "native" => BinaryLayout.NativeFormat,
        _ => ViewElement ?? (IsPrimitive ? "Uint8" : throw new InvalidOperationException("No primitive memory layout."))
    };

    internal static PrimitiveStorage FromTag(string tag) => FromCode(PrimitiveSignature.TagCode(tag));

    /// <summary>按类型身份选择原语存储；用户程序集里的同名类型不能被当作框架原语。</summary>
    internal static PrimitiveStorage FromType(TypeInfo type) =>
        FromCode(TypeShapeInfo.PrimitiveCode(type));

    internal static bool IsBoolean(TypeInfo type) => TypeShapeInfo.IsPrimitive(type, PrimitiveTypeCode.Boolean);
}
