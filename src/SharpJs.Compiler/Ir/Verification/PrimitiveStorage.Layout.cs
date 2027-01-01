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

    internal bool IsFloat32 => LoadCoercion == "f32";
    internal bool IsInt64 => LoadCoercion == "i64";
    internal bool IsUInt32 => ViewElement == "Uint32";
    internal bool IsUInt64 => ViewElement == "BigUint64";
    /// <summary>只有填满整个栈槽的无符号视图才会将负的 i4 / i8 位模式读作正数。</summary>
    internal bool NeedsSignedRead => IsUInt32 || IsUInt64;
    internal bool TruncatesInt32 => ViewElement != null && Width <= sizeof(int) && !IsFloat32;
    /// <summary>窄整数和字符相减不会超出 Int32。布尔存储虽占一个字节，但不参与整数差值运算。</summary>
    internal bool IsNarrowInteger => TruncatesInt32 && Width < sizeof(int);
    internal int BitWidth => Width * 8;

    /// <summary>读取已知视图时，只有视图与 CIL 要求的表示不同才再次收窄。</summary>
    internal string ReadCoercion(string requested) =>
        requested == LoadCoercion && !NeedsSignedRead ? "" : requested;

    /// <summary>原生整数向量存 number，只有取原始字节时才按整数位解释。</summary>
    internal bool RequiresByteConversion => LoadCoercion == "native";

    internal static PrimitiveStorage FromCode(PrimitiveTypeCode code) => code switch
    {
        PrimitiveTypeCode.Boolean => new(1, "u1", null),
        PrimitiveTypeCode.SByte => new(1, "i1", "Int8"),
        PrimitiveTypeCode.Byte => new(1, "u1", "Uint8"),
        PrimitiveTypeCode.Int16 => new(2, "i2", "Int16"),
        PrimitiveTypeCode.UInt16 or PrimitiveTypeCode.Char => new(2, "u2", "Uint16"),
        PrimitiveTypeCode.Int32 => new(4, "i4", "Int32"),
        PrimitiveTypeCode.UInt32 => new(4, "i4", "Uint32"),
        PrimitiveTypeCode.Int64 => new(8, "i64", "BigInt64"),
        PrimitiveTypeCode.UInt64 => new(8, "i64", "BigUint64"),
        PrimitiveTypeCode.IntPtr or PrimitiveTypeCode.UIntPtr => new(8, "native", "Float64"),
        PrimitiveTypeCode.Single => new(4, "f32", "Float32"),
        PrimitiveTypeCode.Double => new(8, "f64", "Float64"),
        _ => new(0, "ref", null)
    };
}
