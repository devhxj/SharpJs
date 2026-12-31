using System.Reflection.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>目标平台的托管元素宽度、数组载入规则和可用的 ES TypedArray 构造器。</summary>
/// <remarks>
/// JS 运行时分配数组和 TypeScript 声明必须选中同一种存储。bool 占一个字节，
/// 但读写需要布尔归一化，因此不能直接暴露为 Uint8Array。引用和用户结构没有原语布局。
/// </remarks>
internal readonly partial record struct PrimitiveStorage(int Width, string LoadCoercion, string? ViewElement)
{
    internal bool IsPrimitive => Width != 0;
    internal string? TypedArray => ViewElement == null ? null : ViewElement + "Array";

    // DataView 与 TypedArray 的元素名共用同一份布局。按地址读取时直接恢复栈上的
    // 有符号位模式。64 位整数向量使用 number，原始字节仍使用整数的二进制布局。
    internal string MemoryFormat => LoadCoercion switch
    {
        "i4" => "Int32",
        "i64" => "BigInt64",
        _ => ViewElement ?? (IsPrimitive ? "Uint8" : throw new InvalidOperationException("No primitive memory layout."))
    };
    internal bool IsFloat32 => LoadCoercion == "f32";
    internal bool IsUInt32 => ViewElement == "Uint32";
    internal bool TruncatesInt32 => ViewElement != null && Width <= sizeof(int) && !IsFloat32;
    internal int BitWidth => Width * 8;

    /// <summary>读取已知视图时，只有视图与 CIL 要求的表示不同才再次收窄。</summary>
    internal string ReadCoercion(string requested) =>
        requested == LoadCoercion && !IsUInt32 ? "" : requested;

    /// <summary>宽整数向量存 number，只有取原始字节时才按整数位解释。</summary>
    internal bool RequiresByteConversion => ViewElement != null && ViewElement != MemoryFormat && Width == 8;

    internal static PrimitiveStorage FromCode(PrimitiveTypeCode code) => code switch
    {
        PrimitiveTypeCode.Boolean => new(1, "u1", null),
        PrimitiveTypeCode.SByte => new(1, "i1", "Int8"),
        PrimitiveTypeCode.Byte => new(1, "u1", "Uint8"),
        PrimitiveTypeCode.Int16 => new(2, "i2", "Int16"),
        PrimitiveTypeCode.UInt16 or PrimitiveTypeCode.Char => new(2, "u2", "Uint16"),
        PrimitiveTypeCode.Int32 => new(4, "i4", "Int32"),
        PrimitiveTypeCode.UInt32 => new(4, "i4", "Uint32"),
        PrimitiveTypeCode.Int64 or PrimitiveTypeCode.IntPtr or PrimitiveTypeCode.UInt64 or PrimitiveTypeCode.UIntPtr =>
            new(8, "i64", "Float64"),
        PrimitiveTypeCode.Single => new(4, "f32", "Float32"),
        PrimitiveTypeCode.Double => new(8, "f64", "Float64"),
        _ => new(0, "ref", null)
    };
}
