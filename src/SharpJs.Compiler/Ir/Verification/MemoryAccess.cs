using System.Reflection.Emit;
using System.Reflection.Metadata;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>按 ECMA-335 操作码分类 ldind/stind/ldelem/stelem 的标量元素。</summary>
/// <remarks>
/// 短形式指令把元素类型编码在操作码中。使用运行时 OpCodes 的值建立映射，
/// 不从助记符片段猜测类型；stind.i1/stelem.i1 只有在目标类型已证明为 bool 时才归一化。
/// </remarks>
internal static class MemoryAccess
{
    private static readonly Dictionary<int, PrimitiveTypeCode> ElementCodes = CreateElementCodes();

    internal static TypeInfo ElementType(IlOpCode opCode, TypeInfo? destination = null)
    {
        var code = ElementCodes.TryGetValue(opCode.Value, out var found)
            ? found
            : throw new ArgumentOutOfRangeException(nameof(opCode), opCode.Mnemonic, "Not a scalar memory access opcode.");
        if (code == PrimitiveTypeCode.SByte && destination is not null &&
            PrimitiveStorage.IsBoolean(StorageElement(destination)))
            code = PrimitiveTypeCode.Boolean;
        return PrimitiveSignature.Decode(code);
    }

    private static TypeInfo StorageElement(TypeInfo type) =>
        TypeShapeInfo.IsByReference(type, out var element) || TypeShapeInfo.IsSZArray(type, out element)
            ? element : type;

    private static Dictionary<int, PrimitiveTypeCode> CreateElementCodes()
    {
        var codes = new Dictionary<int, PrimitiveTypeCode>();
        void Add(PrimitiveTypeCode code, params OpCode[] opCodes)
        {
            foreach (var opCode in opCodes) codes[opCode.Value] = code;
        }

        Add(PrimitiveTypeCode.SByte,
            OpCodes.Ldind_I1, OpCodes.Stind_I1, OpCodes.Ldelem_I1, OpCodes.Stelem_I1);
        Add(PrimitiveTypeCode.Byte,
            OpCodes.Ldind_U1, OpCodes.Ldelem_U1);
        Add(PrimitiveTypeCode.Int16,
            OpCodes.Ldind_I2, OpCodes.Stind_I2, OpCodes.Ldelem_I2, OpCodes.Stelem_I2);
        Add(PrimitiveTypeCode.UInt16,
            OpCodes.Ldind_U2, OpCodes.Ldelem_U2);
        Add(PrimitiveTypeCode.Int32,
            OpCodes.Ldind_I4, OpCodes.Stind_I4, OpCodes.Ldelem_I4, OpCodes.Stelem_I4);
        Add(PrimitiveTypeCode.UInt32,
            OpCodes.Ldind_U4, OpCodes.Ldelem_U4);
        Add(PrimitiveTypeCode.Int64,
            OpCodes.Ldind_I8, OpCodes.Stind_I8, OpCodes.Ldelem_I8, OpCodes.Stelem_I8);
        Add(PrimitiveTypeCode.IntPtr,
            OpCodes.Ldind_I, OpCodes.Stind_I, OpCodes.Ldelem_I, OpCodes.Stelem_I);
        Add(PrimitiveTypeCode.Single,
            OpCodes.Ldind_R4, OpCodes.Stind_R4, OpCodes.Ldelem_R4, OpCodes.Stelem_R4);
        Add(PrimitiveTypeCode.Double,
            OpCodes.Ldind_R8, OpCodes.Stind_R8, OpCodes.Ldelem_R8, OpCodes.Stelem_R8);
        Add(PrimitiveTypeCode.Object,
            OpCodes.Ldind_Ref, OpCodes.Stind_Ref, OpCodes.Ldelem_Ref, OpCodes.Stelem_Ref);
        return codes;
    }
}
