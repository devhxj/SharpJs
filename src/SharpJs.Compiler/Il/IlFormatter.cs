using System.Globalization;
using System.Reflection.Metadata;
using System.Text;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Il;

/// <summary>Text rendering of decoded method bodies for inspection (<c>sharpjs il</c>). Comparison against disassemblers never uses this text.</summary>
public static class IlFormatter
{
    public static string FormatBody(LoadedAssembly assembly, IlMethodBody body, TypeNameFormatter formatter)
    {
        var builder = new StringBuilder();
        builder.Append("  .maxstack ").Append(body.MaxStack).AppendLine();
        if (body.LocalSignatureToken != 0)
            builder.Append("  .locals ").Append(body.LocalVariablesInitialized ? "init " : string.Empty).Append('(').Append(TokenResolver.Describe(assembly, body.LocalSignatureToken, formatter)).AppendLine(")");
        foreach (var instruction in body.Instructions)
        {
            builder.Append("  IL_").Append(instruction.Offset.ToString("X4")).Append(":  ").Append(instruction.OpCode.Mnemonic.PadRight(12));
            builder.AppendLine(FormatOperand(assembly, instruction, formatter));
        }
        foreach (var region in body.ExceptionRegions)
        {
            builder.Append("  ").Append(region.Kind.ToString().ToLowerInvariant())
                .Append(" IL_").Append(region.TryOffset.ToString("X4")).Append(" +").Append(region.TryLength.ToString(CultureInfo.InvariantCulture))
                .Append(" -> IL_").Append(region.HandlerOffset.ToString("X4")).Append(" +").Append(region.HandlerLength.ToString(CultureInfo.InvariantCulture));
            if (region.Kind == ExceptionRegionKind.Filter) builder.Append(" filter IL_").Append(region.FilterOffset.ToString("X4"));
            if (region.CatchTypeToken != 0) builder.Append(' ').Append(TokenResolver.Describe(assembly, region.CatchTypeToken, formatter));
            builder.AppendLine();
        }
        return builder.ToString();
    }

    private static string FormatOperand(LoadedAssembly assembly, IlInstruction instruction, TypeNameFormatter formatter)
    {
        var operand = instruction.Operand;
        switch (operand.Kind)
        {
            case OperandKind.None: return string.Empty;
            case OperandKind.Int8: return operand.Integer.ToString(CultureInfo.InvariantCulture);
            case OperandKind.Int32: return "0x" + unchecked((uint)operand.Integer).ToString("X8");
            case OperandKind.Int64: return "0x" + unchecked((ulong)operand.Integer).ToString("X16");
            case OperandKind.Float32: return FormatFloat(operand.Float);
            case OperandKind.Float64: return FormatFloat(operand.Float);
            case OperandKind.Var: return operand.Integer.ToString(CultureInfo.InvariantCulture);
            case OperandKind.BranchTarget: return "IL_" + operand.Integer.ToString("X4");
            case OperandKind.Switch: return "(" + string.Join(", ", operand.Targets.ToArray().Select(target => "IL_" + target.ToString("X4"))) + ")";
            case OperandKind.Token: return TokenResolver.Describe(assembly, operand.Token, formatter) + " /*" + operand.Token.ToString("X8") + "*/";
            default: return string.Empty;
        }
    }

    private static string FormatFloat(double value)
    {
        if (double.IsNaN(value)) return "NaN";
        if (double.IsPositiveInfinity(value)) return "Infinity";
        if (double.IsNegativeInfinity(value)) return "-Infinity";
        return value.ToString("R", CultureInfo.InvariantCulture);
    }
}
