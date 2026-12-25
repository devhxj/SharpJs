using System.Buffers.Binary;
using System.Collections.Immutable;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace SharpJs.Compiler.Il;

/// <summary>解码后的操作数类别。短格式和长格式的分支统一使用绝对偏移。</summary>
public enum OperandKind
{
    None,
    Int8,
    Int32,
    Int64,
    Float32,
    Float64,
    Var,
    BranchTarget,
    Switch,
    Token,
}

/// <summary>A decoded operand. One field is meaningful per <see cref="OperandKind"/>: branch targets are absolute IL offsets, tokens are raw 32-bit values.</summary>
public sealed record IlOperand(OperandKind Kind, long Integer = 0, double Float = 0, ImmutableArray<int> Targets = default, int Token = 0)
{
    public static readonly IlOperand None = new(OperandKind.None);
}

/// <summary>一条完整指令，Offset 指向操作码，NextOffset 是相对跳转的基准。</summary>
public sealed record IlInstruction(int Offset, IlOpCode OpCode, IlOperand Operand, int NextOffset)
{
    /// <summary>Size in bytes of the instruction, including its operand.</summary>
    public int Size => NextOffset - Offset;
}

/// <summary>One row of the method's exception region table (ECMA-335 II.25.4.6). Filter and catch type are -1 / 0 when absent.</summary>
public sealed record IlExceptionRegion(ExceptionRegionKind Kind, int TryOffset, int TryLength, int HandlerOffset, int HandlerLength, int FilterOffset, int CatchTypeToken);

/// <summary>保存 CIL 方法头、原始指令和异常区域。栈合并和目标合法性由验证阶段检查。</summary>
public sealed class IlMethodBody
{
    public required int MaxStack { get; init; }

    /// <summary>0x11 StandaloneSignature token of the locals, or 0 when the method has no locals.</summary>
    public required int LocalSignatureToken { get; init; }

    public required bool LocalVariablesInitialized { get; init; }

    public required int Size { get; init; }

    public required ImmutableArray<IlInstruction> Instructions { get; init; }

    public required ImmutableArray<IlExceptionRegion> ExceptionRegions { get; init; }
}

/// <summary>遇到无法解码的操作码或操作数时中止读取，禁止继续使用部分指令流。</summary>
public sealed class IlFormatException(string message) : Exception(message);

/// <summary>
/// Decodes CIL method bodies (ECMA-335 III.2). System.Reflection.Metadata exposes the raw bytes and the exception
/// table but does not decode instructions, so this is the compiler's own reader (GOAL §5.2).
/// </summary>
public static class IlReader
{
    /// <summary>将方法体解码为与 PEReader 生命周期无关的指令和异常表快照。</summary>
    public static IlMethodBody Read(MethodBodyBlock body)
    {
        var il = body.GetILContent();
        var instructions = new List<IlInstruction>(il.Length / 2 + 1);
        var position = 0;
        while (position < il.Length)
        {
            var offset = position;
            var opCode = DecodeOpCode(il, ref position, offset);
            var operand = ReadOperand(il, ref position, opCode, offset);
            instructions.Add(new IlInstruction(offset, opCode, operand, position));
        }

        var regions = ImmutableArray.CreateBuilder<IlExceptionRegion>(body.ExceptionRegions.Length);
        foreach (var region in body.ExceptionRegions)
        {
            regions.Add(new IlExceptionRegion(
                region.Kind,
                region.TryOffset,
                region.TryLength,
                region.HandlerOffset,
                region.HandlerLength,
                region.FilterOffset,
                region.CatchType.IsNil ? 0 : MetadataTokens.GetToken(region.CatchType)));
        }

        return new IlMethodBody
        {
            MaxStack = body.MaxStack,
            LocalSignatureToken = body.LocalSignature.IsNil ? 0 : MetadataTokens.GetToken(body.LocalSignature),
            LocalVariablesInitialized = body.LocalVariablesInitialized,
            Size = body.Size,
            Instructions = [.. instructions],
            ExceptionRegions = regions.MoveToImmutable(),
        };
    }

    private static IlOpCode DecodeOpCode(ImmutableArray<byte> il, ref int position, int offset)
    {
        var first = il[position++];
        var opCode = first == 0xFE
            ? position < il.Length ? OpCodeTable.Two(il[position++]) : null
            : OpCodeTable.One(first);
        return opCode ?? throw new IlFormatException($"Invalid opcode at IL_{offset:X4} in a {il.Length}-byte method body.");
    }

    private static IlOperand ReadOperand(ImmutableArray<byte> il, ref int position, IlOpCode opCode, int offset)
    {
        try
        {
            switch (opCode.OperandType)
            {
                case OperandType.InlineNone:
                    return IlOperand.None;
                case OperandType.ShortInlineI:
                    return new IlOperand(OperandKind.Int8, (sbyte)il[position++]);
                case OperandType.ShortInlineVar:
                    return new IlOperand(OperandKind.Var, il[position++]);
                case OperandType.InlineVar:
                    return new IlOperand(OperandKind.Var, ReadUInt16(il, ref position));
                case OperandType.ShortInlineBrTarget:
                {
                    var delta = (sbyte)il[position++];
                    return new IlOperand(OperandKind.BranchTarget, position + delta);
                }
                case OperandType.InlineBrTarget:
                {
                    var delta = ReadInt32(il, ref position);
                    return new IlOperand(OperandKind.BranchTarget, position + delta);
                }
                case OperandType.InlineSwitch:
                {
                    var count = ReadUInt32(il, ref position);
                    if (count > il.Length) throw new IlFormatException($"Switch at IL_{offset:X4} declares {count} targets in a {il.Length}-byte body.");
                    var targets = new int[count];
                    var after = position + 4 * (int)count;
                    for (var i = 0; i < targets.Length; i++) targets[i] = after + ReadInt32(il, ref position);
                    return new IlOperand(OperandKind.Switch, Targets: ImmutableArray.Create(targets));
                }
                case OperandType.InlineI8:
                    return new IlOperand(OperandKind.Int64, ReadInt64(il, ref position));
                case OperandType.InlineI:
                    return new IlOperand(OperandKind.Int32, ReadInt32(il, ref position));
                case OperandType.ShortInlineR:
                    return new IlOperand(OperandKind.Float32, Float: ReadSingle(il, ref position));
                case OperandType.InlineR:
                    return new IlOperand(OperandKind.Float64, Float: ReadDouble(il, ref position));
                case OperandType.InlineString:
                case OperandType.InlineField:
                case OperandType.InlineMethod:
                case OperandType.InlineType:
                case OperandType.InlineTok:
                case OperandType.InlineSig:
                    return new IlOperand(OperandKind.Token, Token: ReadInt32(il, ref position));
                default:
                    throw new IlFormatException($"Unsupported operand type {opCode.OperandType} for {opCode.Mnemonic} at IL_{offset:X4}.");
            }
        }
        catch (Exception exception) when (exception is IndexOutOfRangeException or ArgumentOutOfRangeException)
        {
            throw new IlFormatException($"Truncated operand for {opCode.Mnemonic} at IL_{offset:X4}.");
        }
    }

    private static ushort ReadUInt16(ImmutableArray<byte> il, ref int position)
    {
        var value = BinaryPrimitives.ReadUInt16LittleEndian(il.AsSpan(position, 2));
        position += 2;
        return value;
    }

    private static int ReadInt32(ImmutableArray<byte> il, ref int position)
    {
        var value = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(position, 4));
        position += 4;
        return value;
    }

    private static uint ReadUInt32(ImmutableArray<byte> il, ref int position) => unchecked((uint)ReadInt32(il, ref position));

    private static long ReadInt64(ImmutableArray<byte> il, ref int position)
    {
        var value = BinaryPrimitives.ReadInt64LittleEndian(il.AsSpan(position, 8));
        position += 8;
        return value;
    }

    private static float ReadSingle(ImmutableArray<byte> il, ref int position)
    {
        var value = BinaryPrimitives.ReadSingleLittleEndian(il.AsSpan(position, 4));
        position += 4;
        return value;
    }

    private static double ReadDouble(ImmutableArray<byte> il, ref int position)
    {
        var value = BinaryPrimitives.ReadDoubleLittleEndian(il.AsSpan(position, 8));
        position += 8;
        return value;
    }
}
