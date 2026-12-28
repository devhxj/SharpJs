using System.Globalization;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Il;

/// <summary>Text rendering of decoded method bodies for inspection (<c>sharpjs il</c>). Comparison against disassemblers never uses this text.</summary>
public static class IlFormatter
{
    public static string FormatBody(LoadedAssembly assembly, IlMethodBody body, TypeNameFormatter formatter)
    {
        var builder = new StringBuilder();
        builder.Append("  .maxstack ").Append(body.MaxStack).AppendLine();
        if (!body.LocalSignature.IsNil)
            builder.Append("  .locals ").Append(body.LocalVariablesInitialized ? "init " : string.Empty).Append('(').Append(TokenResolver.Describe(assembly, MetadataTokens.GetToken(body.LocalSignature), formatter)).AppendLine(")");
        foreach (var instruction in body.Instructions)
        {
            builder.Append("  IL_").Append(instruction.Offset.ToString("X4")).Append(":  ").Append(instruction.Mnemonic.PadRight(12));
            builder.AppendLine(FormatOperand(assembly, instruction, formatter));
        }
        foreach (var region in body.ExceptionRegions)
        {
            builder.Append("  ").Append(region.Kind.ToString().ToLowerInvariant())
                .Append(" IL_").Append(region.TryOffset.ToString("X4")).Append(" +").Append(region.TryLength.ToString(CultureInfo.InvariantCulture))
                .Append(" -> IL_").Append(region.HandlerOffset.ToString("X4")).Append(" +").Append(region.HandlerLength.ToString(CultureInfo.InvariantCulture));
            if (region.Kind == ExceptionRegionKind.Filter) builder.Append(" filter IL_").Append(region.FilterOffset.ToString("X4"));
            if (!region.CatchType.IsNil) builder.Append(' ').Append(TokenResolver.Describe(assembly, MetadataTokens.GetToken(region.CatchType), formatter));
            builder.AppendLine();
        }
        return builder.ToString();
    }

    private static string FormatOperand(LoadedAssembly assembly, IlInstruction instruction, TypeNameFormatter formatter)
    {
        switch (instruction.OperandType)
        {
            case OperandType.None: return string.Empty;
            case OperandType.ShortI: return instruction.Integer.ToString(CultureInfo.InvariantCulture);
            case OperandType.I: return "0x" + unchecked((uint)instruction.Integer).ToString("X8");
            case OperandType.I8: return "0x" + unchecked((ulong)instruction.Integer).ToString("X16");
            case OperandType.ShortR: return FormatFloat(instruction.Single);
            case OperandType.R: return FormatFloat(instruction.Double);
            case OperandType.ShortVariable or OperandType.Variable: return instruction.Integer.ToString(CultureInfo.InvariantCulture);
            case OperandType.ShortBrTarget or OperandType.BrTarget: return "IL_" + instruction.Integer.ToString("X4");
            case OperandType.Switch: return "(" + string.Join(", ", instruction.Targets.Select(target => "IL_" + target.ToString("X4"))) + ")";
            case var _ when instruction.HasToken:
                return TokenResolver.Describe(assembly, instruction.Token, formatter) + " /*" + instruction.Token.ToString("X8") + "*/";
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
