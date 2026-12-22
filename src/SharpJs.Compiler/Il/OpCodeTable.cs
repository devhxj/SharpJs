using System.Reflection;
using System.Reflection.Emit;

namespace SharpJs.Compiler.Il;

/// <summary>An ECMA-335 opcode: its encoded value, canonical mnemonic, operand type and encoded size.</summary>
public sealed record IlOpCode(int Value, string Mnemonic, OperandType OperandType, int Size);

/// <summary>
/// The opcode tables, built from the runtime's own <see cref="OpCodes"/> so mnemonics and operand types cannot drift
/// from the CLR. Two-byte opcodes are addressed by their second byte.
/// </summary>
public static class OpCodeTable
{
    private static readonly IlOpCode?[] OneByte = new IlOpCode?[256];
    private static readonly IlOpCode?[] TwoByte = new IlOpCode?[256];

    static OpCodeTable()
    {
        foreach (var field in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (field.FieldType != typeof(OpCode)) continue;
            var name = field.Name;
            // brnull / brzero / brinst are aliases of brfalse / brtrue; keep the spelling disassemblers print.
            if (name.StartsWith("Brnull", StringComparison.Ordinal) || name.StartsWith("Brzero", StringComparison.Ordinal) || name.StartsWith("Brinst", StringComparison.Ordinal)) continue;
            var op = (OpCode)field.GetValue(null)!;
            var code = new IlOpCode(op.Value, op.Name ?? name, op.OperandType, (op.Value & 0xFF00) == 0xFE00 ? 2 : 1);
            if (code.Size == 2) TwoByte[op.Value & 0xFF] = code;
            else OneByte[op.Value & 0xFF] = code;
        }
    }

    public static int Count => OneByte.Count(code => code is not null) + TwoByte.Count(code => code is not null);

    public static IlOpCode? One(byte first) => OneByte[first];

    public static IlOpCode? Two(byte second) => TwoByte[second];
}
