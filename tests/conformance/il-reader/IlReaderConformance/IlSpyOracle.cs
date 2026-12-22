using System.Globalization;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using ICSharpCode.Decompiler.Disassembler;
using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Il;

namespace IlReaderConformance;

/// <summary>One instruction as ILSpy's disassembler decodes it; the fields mirror <see cref="IlOperand"/>.</summary>
internal sealed record SpyInstruction(int Offset, int NextOffset, string Mnemonic, OperandKind Kind, long Integer = 0, double Float = 0, int[]? Targets = null, int Token = 0, string? Text = null);

/// <summary>One method body: the instruction list plus the try/handler/filter spans ILSpy's structure detection finds.</summary>
internal sealed record SpyBody(List<SpyInstruction> Instructions, HashSet<string> Spans);

/// <summary>
/// The second oracle of GOAL §10.2, which names ILSpy. ICSharpCode.Decompiler no longer has a text disassembler API:
/// its <c>ILReader.ReadIL</c> produces typed IL that is not one-to-one with opcodes. What it still exposes is the
/// disassembler's own primitives — the opcode decoder, the opcode→operand-type table, the branch/switch decoders —
/// and this leg re-decodes every body with them, so the compiler's reader is checked against an independent
/// opcode table and an independent operand classification, not against parsed text.
/// </summary>
internal static class IlSpyOracle
{
    /// <summary>Decodes every method body of the file; the key is the method token, as in the ildasm listing.</summary>
    public static Dictionary<int, SpyBody> Decode(string path)
    {
        using var file = new PEFile(path);
        var metadata = file.Metadata;
        var bodies = new Dictionary<int, SpyBody>();
        foreach (var handle in metadata.MethodDefinitions)
        {
            var definition = metadata.GetMethodDefinition(handle);
            if (definition.RelativeVirtualAddress == 0) continue;
            var body = file.GetMethodBody(definition.RelativeVirtualAddress);
            var il = body.GetILContent();
            List<SpyInstruction> instructions;
            unsafe
            {
                // BlobReader's only public constructor on .NET 11 takes a pointer, so the IL bytes stay pinned for the decode.
                fixed (byte* start = il.AsSpan())
                {
                    instructions = Decode(new BlobReader(start, il.Length), metadata);
                }
            }

            var spans = new HashSet<string>(StringComparer.Ordinal);
            Collect(new ILStructure(file, handle, new MetadataGenericContext(handle, file), body), spans);
            bodies.Add(MetadataTokens.GetToken(handle), new SpyBody(instructions, spans));
        }
        return bodies;
    }

    private static List<SpyInstruction> Decode(BlobReader reader, MetadataReader metadata)
    {
        var instructions = new List<SpyInstruction>(reader.Length / 2 + 1);
        while (reader.Offset < reader.Length)
        {
            var offset = reader.Offset;
            var opCode = ILParser.DecodeOpCode(ref reader);
            long integer = 0;
            double real = 0;
            int[]? targets = null;
            int token = 0;
            string? text = null;
            OperandKind kind;
            switch (opCode.GetOperandType())
            {
                case OperandType.None:
                    kind = OperandKind.None;
                    break;
                case OperandType.ShortI:
                    // DecodeIndex is ILSpy's argument/local index decoder and rejects ldc.i4.s; the disassembler reads these itself.
                    kind = OperandKind.Int8;
                    integer = reader.ReadSByte();
                    break;
                case OperandType.I:
                    kind = OperandKind.Int32;
                    integer = reader.ReadInt32();
                    break;
                case OperandType.I8:
                    kind = OperandKind.Int64;
                    integer = reader.ReadInt64();
                    break;
                case OperandType.ShortR:
                    kind = OperandKind.Float32;
                    real = reader.ReadSingle();
                    break;
                case OperandType.R:
                    kind = OperandKind.Float64;
                    real = reader.ReadDouble();
                    break;
                case OperandType.ShortVariable or OperandType.Variable:
                    kind = OperandKind.Var;
                    integer = ILParser.DecodeIndex(ref reader, opCode);
                    break;
                case OperandType.ShortBrTarget or OperandType.BrTarget:
                    kind = OperandKind.BranchTarget;
                    integer = ILParser.DecodeBranchTarget(ref reader, opCode);
                    break;
                case OperandType.Switch:
                    kind = OperandKind.Switch;
                    targets = ILParser.DecodeSwitchTargets(ref reader);
                    break;
                case OperandType.String:
                    kind = OperandKind.Token;
                    text = ILParser.DecodeUserString(ref reader, metadata);
                    break;
                case OperandType.Field or OperandType.Method or OperandType.Type or OperandType.Sig or OperandType.Tok:
                    kind = OperandKind.Token;
                    token = reader.ReadInt32();
                    break;
                default:
                    throw new BadImageFormatException($"ilspy: unhandled operand type {opCode.GetOperandType()} for {opCode}.");
            }
            instructions.Add(new SpyInstruction(offset, reader.Offset, Mnemonic(opCode), kind, integer, real, targets, token, text));
        }
        return instructions;
    }

    /// <remarks>
    /// The reader's file (<paramref name="metadata"/>) supplies the text behind a user-string token, because ILSpy's
    /// own file is closed again once <see cref="Decode"/> returns and its reader must not outlive it.
    /// </remarks>
    public static void Compare(string label, IlMethodBody ours, SpyBody theirs, MetadataReader metadata, List<string> problems)
    {
        var count = Math.Min(ours.Instructions.Length, theirs.Instructions.Count);
        for (var i = 0; i < count; i++)
        {
            var mine = ours.Instructions[i];
            var theirs_ = theirs.Instructions[i];
            if (mine.Offset == theirs_.Offset && mine.NextOffset == theirs_.NextOffset && mine.OpCode.Mnemonic == theirs_.Mnemonic
                && mine.Operand.Kind == theirs_.Kind && Same(mine.Operand, theirs_, metadata)) continue;
            problems.Add($"{label}: IL_{mine.Offset:X4} reader=[{Describe(mine)}] ilspy=[{Describe(theirs_)}]");
        }
        if (ours.Instructions.Length != theirs.Instructions.Count)
            problems.Add($"{label}: reader decodes {ours.Instructions.Length} instructions, ilspy {theirs.Instructions.Count}.");

        // One try with two catch clauses is one ILSpy node but two rows of the region table, so spans are compared as sets.
        var expected = ours.ExceptionRegions.SelectMany(RegionSpans).ToHashSet(StringComparer.Ordinal);
        expected.SymmetricExceptWith(theirs.Spans);
        foreach (var span in expected.OrderBy(span => span, StringComparer.Ordinal))
            problems.Add($"{label}: exception structure differs on '{span}' (reader has it: {ours.ExceptionRegions.SelectMany(RegionSpans).Contains(span)})");
    }

    private static IEnumerable<string> RegionSpans(IlExceptionRegion region)
    {
        yield return $"try IL_{region.TryOffset:X4}-IL_{region.TryOffset + region.TryLength:X4}";
        yield return $"handler IL_{region.HandlerOffset:X4}-IL_{region.HandlerOffset + region.HandlerLength:X4}";
        if (region.FilterOffset >= 0) yield return $"filter IL_{region.FilterOffset:X4}-IL_{region.HandlerOffset:X4}";
    }

    private static void Collect(ILStructure node, HashSet<string> spans)
    {
        if (node.Type is ILStructureType.Try or ILStructureType.Handler or ILStructureType.Filter)
            spans.Add($"{node.Type.ToString().ToLowerInvariant()} IL_{node.StartOffset:X4}-IL_{node.EndOffset:X4}");
        foreach (var child in node.Children) Collect(child, spans);
    }

    private static bool Same(IlOperand ours, SpyInstruction theirs, MetadataReader metadata)
    {
        switch (ours.Kind)
        {
            case OperandKind.None:
                return true;
            case OperandKind.Int8 or OperandKind.Int32 or OperandKind.Int64 or OperandKind.Var or OperandKind.BranchTarget:
                return ours.Integer == theirs.Integer;
            case OperandKind.Float32 or OperandKind.Float64:
                return BitConverter.DoubleToInt64Bits(ours.Float) == BitConverter.DoubleToInt64Bits(theirs.Float);
            case OperandKind.Switch:
                return ours.Targets.SequenceEqual(theirs.Targets ?? []);
            case OperandKind.Token:
                // ILSpy resolves the user string itself; the reader keeps the token, so compare the resolved text.
                return theirs.Text is null
                    ? ours.Token == theirs.Token
                    : (ours.Token >> 24) == 0x70 && metadata.GetUserString(MetadataTokens.UserStringHandle(ours.Token & 0xFFFFFF)) == theirs.Text;
            default:
                return false;
        }
    }

    private static string Describe(IlInstruction instruction)
        => $"{instruction.OpCode.Mnemonic}{instruction.Operand.Kind switch
        {
            OperandKind.None => string.Empty,
            OperandKind.Float32 or OperandKind.Float64 => " " + BitConverter.DoubleToInt64Bits(instruction.Operand.Float).ToString("X16", CultureInfo.InvariantCulture),
            OperandKind.Switch => " (" + string.Join(", ", instruction.Operand.Targets.Select(target => target.ToString("X4", CultureInfo.InvariantCulture))) + ")",
            OperandKind.Token => " 0x" + instruction.Operand.Token.ToString("X8", CultureInfo.InvariantCulture),
            _ => " " + instruction.Operand.Integer.ToString(CultureInfo.InvariantCulture),
        }}";

    private static string Describe(SpyInstruction instruction)
        => $"{instruction.Mnemonic}{instruction.Kind switch
        {
            OperandKind.None => string.Empty,
            OperandKind.Float32 or OperandKind.Float64 => " " + BitConverter.DoubleToInt64Bits(instruction.Float).ToString("X16", CultureInfo.InvariantCulture),
            OperandKind.Switch => " (" + string.Join(", ", (instruction.Targets ?? []).Select(target => target.ToString("X4", CultureInfo.InvariantCulture))) + ")",
            OperandKind.Token => instruction.Text is null ? " 0x" + instruction.Token.ToString("X8", CultureInfo.InvariantCulture) : " \"" + instruction.Text + "\"",
            _ => " " + instruction.Integer.ToString(CultureInfo.InvariantCulture),
        }}";

    /// <summary>The disassembler spelling of a runtime opcode: <c>Ldc_I4_S</c> → <c>ldc.i4.s</c>; prefixes keep their trailing dot.</summary>
    private static string Mnemonic(ILOpCode opCode)
    {
        var name = opCode.ToString().ToLowerInvariant().Replace('_', '.');
        return name is "unaligned" or "volatile" or "tail" or "no" or "constrained" or "readonly" ? name + "." : name;
    }
}
