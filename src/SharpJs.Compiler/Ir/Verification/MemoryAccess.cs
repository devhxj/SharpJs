using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>按 ECMA-335 操作码分类 ldind/stind/ldelem/stelem 的标量元素。</summary>
/// <remarks>
/// 短形式指令把元素类型编码在操作码中。stind.i1/stelem.i1 只有在目标类型已证明为 bool 时才归一化。
/// </remarks>
internal static class MemoryAccess
{
    internal static TypeInfo ElementType(ILOpCode opCode, TypeInfo? destination = null)
    {
        var code = opCode switch
        {
            ILOpCode.Ldind_i1 or ILOpCode.Stind_i1 or ILOpCode.Ldelem_i1 or ILOpCode.Stelem_i1 => PrimitiveTypeCode.SByte,
            ILOpCode.Ldind_u1 or ILOpCode.Ldelem_u1 => PrimitiveTypeCode.Byte,
            ILOpCode.Ldind_i2 or ILOpCode.Stind_i2 or ILOpCode.Ldelem_i2 or ILOpCode.Stelem_i2 => PrimitiveTypeCode.Int16,
            ILOpCode.Ldind_u2 or ILOpCode.Ldelem_u2 => PrimitiveTypeCode.UInt16,
            ILOpCode.Ldind_i4 or ILOpCode.Stind_i4 or ILOpCode.Ldelem_i4 or ILOpCode.Stelem_i4 => PrimitiveTypeCode.Int32,
            ILOpCode.Ldind_u4 or ILOpCode.Ldelem_u4 => PrimitiveTypeCode.UInt32,
            ILOpCode.Ldind_i8 or ILOpCode.Stind_i8 or ILOpCode.Ldelem_i8 or ILOpCode.Stelem_i8 => PrimitiveTypeCode.Int64,
            ILOpCode.Ldind_i or ILOpCode.Stind_i or ILOpCode.Ldelem_i or ILOpCode.Stelem_i => PrimitiveTypeCode.IntPtr,
            ILOpCode.Ldind_r4 or ILOpCode.Stind_r4 or ILOpCode.Ldelem_r4 or ILOpCode.Stelem_r4 => PrimitiveTypeCode.Single,
            ILOpCode.Ldind_r8 or ILOpCode.Stind_r8 or ILOpCode.Ldelem_r8 or ILOpCode.Stelem_r8 => PrimitiveTypeCode.Double,
            ILOpCode.Ldind_ref or ILOpCode.Stind_ref or ILOpCode.Ldelem_ref or ILOpCode.Stelem_ref => PrimitiveTypeCode.Object,
            _ => throw new ArgumentOutOfRangeException(nameof(opCode), opCode, "Not a scalar memory access opcode.")
        };
        if (code == PrimitiveTypeCode.SByte && destination is not null &&
            PrimitiveStorage.IsBoolean(StorageElement(destination)))
            code = PrimitiveTypeCode.Boolean;
        return PrimitiveSignature.Decode(code);
    }

    private static TypeInfo StorageElement(TypeInfo type) =>
        TypeShapeInfo.IsByReference(type, out var element) || TypeShapeInfo.IsSZArray(type, out element)
            ? element : type;
}
