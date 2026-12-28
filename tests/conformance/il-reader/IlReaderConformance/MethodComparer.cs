using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;
using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Il;

namespace IlReaderConformance;

internal enum Verdict
{
    Equal,
    Unverified,
    Different,
}

/// <summary>
/// Structural comparison of one method: offsets, mnemonics, raw operands, maxstack, locals token and the exception region table.
/// Operands ildasm prints in a form this cannot read exactly (an unnamed argument) count as unverified, never as equal.
/// </summary>
internal static class MethodComparer
{
    private static readonly Regex Label = new(@"^IL_([0-9A-Fa-f]{4})$", RegexOptions.Compiled);

    public static void Compare(string label, IlMethodBody ours, IldasmMethod theirs, List<string> problems, Dictionary<string, int> unverified)
    {
        if (ours.MaxStack != theirs.MaxStack) problems.Add($"{label}: .maxstack ours={ours.MaxStack} ildasm={theirs.MaxStack}");
        int locals = ours.LocalSignature.IsNil ? 0 : MetadataTokens.GetToken(ours.LocalSignature);
        if (locals != theirs.LocalsToken) problems.Add($"{label}: .locals token ours={locals:X8} ildasm={theirs.LocalsToken:X8}");
        if (ours.Instructions.Length != theirs.Instructions.Count) problems.Add($"{label}: instruction count ours={ours.Instructions.Length} ildasm={theirs.Instructions.Count}");

        var count = Math.Min(ours.Instructions.Length, theirs.Instructions.Count);
        for (var i = 0; i < count; i++)
        {
            var oursInstruction = ours.Instructions[i];
            var theirsInstruction = theirs.Instructions[i];
            if (oursInstruction.Offset != theirsInstruction.Offset || oursInstruction.Mnemonic != theirsInstruction.Mnemonic)
            {
                problems.Add($"{label}: #{i} ours IL_{oursInstruction.Offset:X4} {oursInstruction.Mnemonic} vs ildasm IL_{theirsInstruction.Offset:X4} {theirsInstruction.Mnemonic}");
                continue;
            }

            switch (CompareOperand(oursInstruction, theirsInstruction, theirs, out var detail))
            {
                case Verdict.Equal:
                    break;
                case Verdict.Unverified:
                    var key = oursInstruction.Mnemonic + ": " + detail;
                    unverified[key] = unverified.GetValueOrDefault(key) + 1;
                    break;
                default:
                    problems.Add($"{label}: IL_{oursInstruction.Offset:X4} {oursInstruction.Mnemonic}: {detail}");
                    break;
            }
        }

        CompareRegions(label, ours, theirs, problems);
    }

    private static Verdict CompareOperand(IlInstruction ours, IldasmInstruction theirs, IldasmMethod method, out string detail)
    {
        detail = string.Empty;
        var text = theirs.OperandText.Trim();
        switch (ours.OperandType)
        {
            case OperandType.None:
                return Verdict.Equal;

            case OperandType.ShortI:
            case OperandType.I:
            case OperandType.I8:
                if (!TryParseInteger(text, out var integer)) return Unverified(out detail, $"unparsed integer '{text}'");
                return integer == ours.Integer ? Verdict.Equal : Different(out detail, $"operand ours={ours.Integer} ildasm={text}");

            case OperandType.ShortR:
                if (!TryParseFloat(text, sizeof(float), out var single)) return Unverified(out detail, $"unparsed float '{text}'");
                return SameFloat((float)single, ours.Single, 1e-6f) ? Verdict.Equal : Different(out detail, $"operand ours={ours.Single.ToString("R", CultureInfo.InvariantCulture)} ildasm={text}");

            case OperandType.R:
                if (!TryParseFloat(text, sizeof(double), out var dual)) return Unverified(out detail, $"unparsed float '{text}'");
                return SameFloat(dual, ours.Double, 1e-15) ? Verdict.Equal : Different(out detail, $"operand ours={ours.Double.ToString("R", CultureInfo.InvariantCulture)} ildasm={text}");

            case OperandType.ShortVariable or OperandType.Variable:
            {
                var local = IldasmParser.IndexOfLocal(text);
                if (local >= 0) return local == ours.Integer ? Verdict.Equal : Different(out detail, $"operand ours={ours.Integer} ildasm={text}");
                var mnemonic = ours.Mnemonic;
                if (!mnemonic.StartsWith("ldarg", StringComparison.Ordinal) && !mnemonic.StartsWith("ldarga", StringComparison.Ordinal) && !mnemonic.StartsWith("starg", StringComparison.Ordinal))
                    return Unverified(out detail, $"unparsed variable '{text}'");
                var index = method.ParameterIndex(text);
                if (index < 0) return Unverified(out detail, $"argument without a name in metadata: '{text}'");
                return index == ours.Integer ? Verdict.Equal : Different(out detail, $"argument ours={ours.Integer} ildasm={text} -> {index}");
            }

            case OperandType.ShortBrTarget or OperandType.BrTarget:
                return Label.IsMatch(text) && Convert.ToInt32(text[3..], 16) == ours.Integer
                    ? Verdict.Equal
                    : Different(out detail, $"target ours=IL_{ours.Integer:X4} ildasm={text}");

            case OperandType.Switch:
                return theirs.SwitchTargets is { } targets && targets.SequenceEqual(ours.Targets)
                    ? Verdict.Equal
                    : Different(out detail, $"switch targets differ");

            case var _ when ours.HasToken:
            {
                var token = IldasmParser.LastToken(text);
                if (token == 0) return Unverified(out detail, $"no token comment: '{text}'");
                return token == ours.Token ? Verdict.Equal : Different(out detail, $"token ours={ours.Token:X8} ildasm={token:X8}");
            }

            default:
                return Unverified(out detail, "unknown operand kind");
        }
    }

    private static void CompareRegions(string label, IlMethodBody ours, IldasmMethod theirs, List<string> problems)
    {
        var offsets = ours.Instructions.ToDictionary(instruction => instruction.Offset, instruction => instruction.NextOffset);
        int EndOf(int last) => offsets.TryGetValue(last, out var next) ? next : -1;

        var expected = theirs.Regions
            .Select(region => (
                Kind: region.Kind,
                TryStart: region.Try.Offsets.DefaultIfEmpty(-1).Min(),
                TryEnd: EndOf(region.Try.Offsets.DefaultIfEmpty(-1).Max()),
                HandlerStart: region.Handler.Offsets.DefaultIfEmpty(-1).Min(),
                HandlerEnd: EndOf(region.Handler.Offsets.DefaultIfEmpty(-1).Max()),
                FilterStart: region.Filter is null ? -1 : region.Filter.Offsets.DefaultIfEmpty(-1).Min(),
                region.CatchTypeToken))
            .OrderBy(region => region.TryStart).ThenBy(region => region.HandlerStart)
            .ToList();
        var actual = ours.ExceptionRegions
            .Select(region => (
                Kind: region.Kind.ToString().ToLowerInvariant(),
                region.TryOffset,
                TryEnd: region.TryOffset + region.TryLength,
                region.HandlerOffset,
                HandlerEnd: region.HandlerOffset + region.HandlerLength,
                region.FilterOffset,
                CatchTypeToken: region.CatchType.IsNil ? 0 : MetadataTokens.GetToken(region.CatchType)))
            .OrderBy(region => region.TryOffset).ThenBy(region => region.HandlerOffset)
            .ToList();

        if (expected.Count != actual.Count)
        {
            problems.Add($"{label}: exception region count ours={actual.Count} ildasm={expected.Count}");
            return;
        }
        for (var i = 0; i < expected.Count; i++)
        {
            if (expected[i] == actual[i]) continue;
            var region = actual[i];
            var other = expected[i];
            problems.Add($"{label}: exception region #{i} ours={region.Kind} try[{region.TryOffset:X4}..{region.TryEnd:X4}) handler[{region.HandlerOffset:X4}..{region.HandlerEnd:X4}) filter={region.FilterOffset:X4} catch={region.CatchTypeToken:X8} | ildasm={other.Kind} try[{other.TryStart:X4}..{other.TryEnd:X4}) handler[{other.HandlerStart:X4}..{other.HandlerEnd:X4}) filter={other.FilterStart:X4} catch={other.CatchTypeToken:X8}");
        }
    }

    private static bool TryParseInteger(string text, out long value)
    {
        text = text.TrimEnd('.');
        if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value)) return true;
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && ulong.TryParse(text[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var raw))
        {
            value = text.Length <= 10 ? unchecked((long)unchecked((int)raw)) : unchecked((long)raw);
            return true;
        }
        return false;
    }

    private static bool TryParseFloat(string text, int width, out double value)
    {
        value = 0;
        // ildasm emits NaN and infinity as little-endian byte sequences on
        // Unix. Require exactly the operand width of the instruction.
        if (text is ['(', .., ')'])
        {
            var parts = text[1..^1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != width) return false;
            Span<byte> bytes = stackalloc byte[width];
            for (var i = 0; i < width; i++)
                if (parts[i].Length != 2 || !byte.TryParse(parts[i], NumberStyles.HexNumber,
                    CultureInfo.InvariantCulture, out bytes[i])) return false;
            value = width == sizeof(float) ? System.Buffers.Binary.BinaryPrimitives.ReadSingleLittleEndian(bytes)
                : System.Buffers.Binary.BinaryPrimitives.ReadDoubleLittleEndian(bytes);
            return true;
        }
        if (text.Contains('#'))
        {
            var negative = text.StartsWith('-');
            if (text.Contains("#INF", StringComparison.Ordinal)) value = negative ? double.NegativeInfinity : double.PositiveInfinity;
            else value = double.NaN;
            return true;
        }
        if (text.EndsWith('.') && text.Count(c => c == '.') == 1) text = text[..^1];
        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    private static bool SameFloat(double left, double right, double relativeTolerance)
    {
        if (double.IsNaN(left) || double.IsNaN(right)) return double.IsNaN(left) && double.IsNaN(right);
        if (double.IsInfinity(left) || double.IsInfinity(right)) return left.Equals(right);
        if (left.Equals(right)) return true;
        var scale = Math.Max(Math.Abs(left), Math.Abs(right));
        return scale != 0 && Math.Abs(left - right) <= scale * relativeTolerance;
    }

    private static Verdict Different(out string detail, string message)
    {
        detail = message;
        return Verdict.Different;
    }

    private static Verdict Unverified(out string detail, string message)
    {
        detail = message;
        return Verdict.Unverified;
    }
}
