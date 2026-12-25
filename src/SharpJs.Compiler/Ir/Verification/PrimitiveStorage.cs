using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>目标平台的托管元素宽度、数组载入规则和可用的 ES TypedArray 构造器。</summary>
/// <remarks>
/// JS 运行时分配数组和 TypeScript 声明必须选中同一种存储。bool 占一个字节，
/// 但读写需要布尔归一化，因此不能直接暴露为 Uint8Array。引用和用户结构没有原语布局。
/// </remarks>
internal readonly record struct PrimitiveStorage(int Width, string LoadCoercion, string? TypedArray)
{
    internal bool IsPrimitive => Width != 0;
    internal bool IsFloat32 => LoadCoercion == "f32";
    internal int BitWidth => Width * 8;

    internal static PrimitiveStorage FromTag(string tag) => FromCode(PrimitiveSignature.TagCode(tag));

    /// <summary>按类型身份选择原语存储；用户程序集里的同名类型不能被当作框架原语。</summary>
    internal static PrimitiveStorage FromType(TypeInfo type) =>
        FromCode(TypeShapeInfo.PrimitiveCode(type));

    internal static bool IsBoolean(TypeInfo type) => TypeShapeInfo.IsPrimitive(type, PrimitiveTypeCode.Boolean);

    internal static PrimitiveStorage FromCode(PrimitiveTypeCode code) => code switch
    {
        PrimitiveTypeCode.Boolean => new(1, "u1", null),
        PrimitiveTypeCode.SByte => new(1, "i1", "Int8Array"),
        PrimitiveTypeCode.Byte => new(1, "u1", "Uint8Array"),
        PrimitiveTypeCode.Int16 => new(2, "i2", "Int16Array"),
        PrimitiveTypeCode.UInt16 or PrimitiveTypeCode.Char => new(2, "u2", "Uint16Array"),
        PrimitiveTypeCode.Int32 => new(4, "i4", "Int32Array"),
        PrimitiveTypeCode.UInt32 => new(4, "i4", "Uint32Array"),
        PrimitiveTypeCode.Int64 or PrimitiveTypeCode.IntPtr => new(8, "i64", "BigInt64Array"),
        PrimitiveTypeCode.UInt64 or PrimitiveTypeCode.UIntPtr => new(8, "i64", "BigUint64Array"),
        PrimitiveTypeCode.Single => new(4, "f32", "Float32Array"),
        PrimitiveTypeCode.Double => new(8, "f64", "Float64Array"),
        _ => new(0, "ref", null)
    };
}
