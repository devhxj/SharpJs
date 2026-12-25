using System.Globalization;
using System.Text.RegularExpressions;

namespace IlReaderConformance;

internal sealed class IldasmInstruction(int offset, string mnemonic, string operandText, int[]? switchTargets)
{
    public int Offset { get; } = offset;
    public string Mnemonic { get; } = mnemonic;
    public string OperandText { get; } = operandText;
    public int[]? SwitchTargets { get; } = switchTargets;
}

internal sealed class IldasmBlock
{
    public List<int> Offsets { get; } = [];
}

internal sealed class IldasmRegion(string kind, IldasmBlock tryBlock, IldasmBlock handlerBlock, IldasmBlock? filterBlock, int catchTypeToken)
{
    public string Kind { get; } = kind;
    public IldasmBlock Try { get; } = tryBlock;
    public IldasmBlock Handler { get; } = handlerBlock;
    public IldasmBlock? Filter { get; } = filterBlock;
    public int CatchTypeToken { get; } = catchTypeToken;
}

internal sealed class IldasmMethod
{
    public int Token { get; init; }
    public bool HasThis { get; set; }
    public int MaxStack { get; set; }
    public int LocalsToken { get; set; }
    public List<string?> ParameterNames { get; } = [];
    public List<IldasmInstruction> Instructions { get; } = [];
    public List<IldasmRegion> Regions { get; } = [];

    /// <summary>Index of a named argument as ldarg/starg use it: named parameters start after <c>this</c>.</summary>
    public int ParameterIndex(string name)
    {
        var plain = name.Trim('\"').Trim('\x27');
        var position = ParameterNames.FindIndex(parameter => parameter == plain);
        return position < 0 ? -1 : position + (HasThis ? 1 : 0);
    }
}

/// <summary>
/// Parses <c>ildasm /tokens</c> text. ildasm prints a structured listing: instructions inside <c>.try</c>, filter and
/// handler blocks appear once, nested in place. Instructions are read in textual order and then sorted by offset;
/// the block structure yields the exception region table.
/// </summary>
internal static class IldasmParser
{
    private static readonly Regex HeaderStart = new(@"^\.method\s+/\*([0-9A-Fa-f]{8})\*/", RegexOptions.Compiled);
    private static readonly Regex Instruction = new(@"^IL_([0-9A-Fa-f]{4}):\s+(\S+)\s*(.*)$", RegexOptions.Compiled);
    private static readonly Regex Label = new(@"IL_([0-9A-Fa-f]{4})", RegexOptions.Compiled);
    private static readonly Regex TokenComment = new(@"/\*\s*([0-9A-Fa-f]{8})(?:\s*\|\s*[0-9A-Fa-f]{8})?\s*\*/", RegexOptions.Compiled);
    private static readonly Regex MaxStack = new(@"^\.maxstack\s+(\d+)", RegexOptions.Compiled);
    private static readonly Regex LocalIndex = new(@"^V_(\d+)$", RegexOptions.Compiled);
    private static readonly Regex Identifier = new(@"^'?([A-Za-z_<>\$@][A-Za-z0-9_<>\$@.]*)'?$", RegexOptions.Compiled);

    private enum Phase { None, Header, PreBody, Body }

    public static Dictionary<int, IldasmMethod> Parse(string text)
    {
        var methods = new Dictionary<int, IldasmMethod>();
        IldasmMethod? current = null;
        var phase = Phase.None;
        var header = new List<string>();
        var blocks = new Stack<IldasmBlock>();
        IldasmBlock? lastTry = null;
        // A clause is bound to its try block when its keyword appears, so a try nested inside a
        // later handler cannot steal the pairing.
        var clauses = new Stack<(string Kind, IldasmBlock Try, IldasmBlock? Filter, int CatchToken)>();

        var lines = text.Split('\n').Select(line => line.TrimEnd('\r').Trim()).ToArray();
        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index];

            if (line.StartsWith(".method ", StringComparison.Ordinal) && HeaderStart.Match(line) is { Success: true } start)
            {
                current = new IldasmMethod { Token = Convert.ToInt32(start.Groups[1].Value, 16) };
                methods[current.Token] = current;
                phase = Phase.Header;
                header = [line];
                continue;
            }
            if (current is null) continue;

            switch (phase)
            {
                case Phase.Header:
                    header.Add(line);
                    if (!line.EndsWith("cil managed", StringComparison.Ordinal)) break;
                    var joined = string.Join(' ', header);
                    // The parameter list opens at the first parenthesis outside the generic parameter list <...>.
                    var openParen = ParameterListStart(joined);
                    // A static method can have an argument called 'instance'.
                    // Match the standalone calling convention in the header.
                    current.HasThis = Regex.IsMatch(openParen < 0 ? joined : joined[..openParen], @"(?<!\S)instance(?!\S)");
                    var closeParen = joined.LastIndexOf(')');
                    if (openParen >= 0 && closeParen > openParen)
                        current.ParameterNames.AddRange(SplitParameters(joined[(openParen + 1)..closeParen]).Select(ParameterName));
                    phase = Phase.PreBody;
                    break;

                case Phase.PreBody:
                    if (line == "{".Replace("\"", "\""))
                    {
                        phase = Phase.Body;
                    }
                    break;

                case Phase.Body:
                    if (line.StartsWith('}') && line.Contains("end of method"))
                    {
                        current = null;
                        phase = Phase.None;
                        break;
                    }
                    if (line.StartsWith("{", StringComparison.Ordinal))
                    {
                        blocks.Push(new IldasmBlock());
                        break;
                    }
                    if (line.StartsWith('}'))
                    {
                        if (blocks.Count == 0) break;
                        var closed = blocks.Pop();
                        if (line.Contains("end .try")) lastTry = closed;
                        else if (line.Contains("end filter") && clauses.Count > 0)
                        {
                            var filter = clauses.Pop();
                            clauses.Push((filter.Kind, filter.Try, closed, filter.CatchToken));
                        }
                        else if (line.Contains("end handler") && clauses.Count > 0)
                        {
                            var clause = clauses.Pop();
                            current.Regions.Add(new IldasmRegion(clause.Kind, clause.Try, closed, clause.Filter, clause.CatchToken));
                            // Sibling clauses (filter + catch, several catches) share this try block.
                            lastTry = clause.Try;
                        }
                        break;
                    }
                    if (lastTry is not null && (line == "filter" || line == "finally" || line == "fault" || line.StartsWith("catch", StringComparison.Ordinal)))
                    {
                        clauses.Push((line == "filter" || line == "finally" || line == "fault" ? line : "catch", lastTry, null, line.StartsWith("catch", StringComparison.Ordinal) ? LastToken(line) : 0));
                    }
                    else if (MaxStack.Match(line) is { Success: true } maxStack)
                        current.MaxStack = int.Parse(maxStack.Groups[1].Value, CultureInfo.InvariantCulture);
                    else if (line.StartsWith(".locals", StringComparison.Ordinal))
                        current.LocalsToken = FirstToken(line);
                    else if (Instruction.Match(line) is { Success: true } instruction)
                    {
                        var mnemonic = instruction.Groups[2].Value;
                        var rest = instruction.Groups[3].Value;
                        var offset = Offset(instruction);
                        // Instructions inside a nested block belong to every enclosing try or handler range.
                        foreach (var block in blocks) block.Offsets.Add(offset);
                        if (mnemonic != "switch")
                        {
                            // Long member signatures wrap: the first line ends inside the parameter list and the
                            // continuation carries the operand token.
                            if (WrappingMembers.Contains(mnemonic) && ParenDepth(rest) > 0)
                            {
                                while (ParenDepth(rest) > 0 && index + 1 < lines.Length) rest += " " + lines[++index];
                            }
                            // A long string literal continues on following lines joined by "+"; its token is on the last part.
                            if (mnemonic == "ldstr" && LastToken(rest) == 0)
                            {
                                while (LastToken(rest) == 0 && index + 1 < lines.Length) rest += " " + lines[++index];
                            }
                            current.Instructions.Add(new IldasmInstruction(offset, mnemonic, rest, null));
                            break;
                        }
                        // switch ( IL_0002, IL_000a, ... ) continues over several lines until the closing parenthesis.
                        var labels = new List<int>();
                        CollectLabels(rest, labels);
                        while (!rest.Contains(')') && index + 1 < lines.Length)
                        {
                            rest = lines[++index];
                            CollectLabels(rest, labels);
                        }
                        current.Instructions.Add(new IldasmInstruction(offset, mnemonic, string.Empty, [.. labels]));
                        break;
                    }
                    break;
            }
        }

        foreach (var method in methods.Values)
        {
            method.Instructions.Sort((left, right) => left.Offset.CompareTo(right.Offset));
        }

        // Methods ildasm lists without IL (abstract, extern, P/Invoke) are not bodies.
        foreach (var token in methods.Keys.ToList())
        {
            var method = methods[token];
            if (method.Instructions.Count == 0 && method.MaxStack == 0 && method.Regions.Count == 0) methods.Remove(token);
        }
        return methods;
    }

    /// <summary>The operand token: the last <c>/*XXXXXXXX*/</c> comment of an instruction line.</summary>
    public static int LastToken(string line)
    {
        var last = TokenComment.Matches(line).Cast<Match>().LastOrDefault();
        return last is null ? 0 : Convert.ToInt32(last.Groups[1].Value, 16);
    }

    private static int FirstToken(string line)
    {
        var first = TokenComment.Match(line);
        return first.Success ? Convert.ToInt32(first.Groups[1].Value, 16) : 0;
    }

    private static readonly HashSet<string> WrappingMembers = new(StringComparer.Ordinal)
    {
        "call", "callvirt", "newobj", "jmp", "ldftn", "ldvirtftn", "ldfld", "ldflda", "stfld", "ldsfld", "ldsflda", "stsfld", "calli", "ldtoken",
    };

    private static int ParenDepth(string text)
    {
        var depth = 0;
        foreach (var c in text)
        {
            if (c == '(') depth++;
            else if (c == ')') depth--;
        }
        return depth;
    }

    private static int Offset(Match instruction) => Convert.ToInt32(instruction.Groups[1].Value, 16);

    private static void CollectLabels(string text, List<int> labels)
    {
        foreach (Match label in Label.Matches(text)) labels.Add(Convert.ToInt32(label.Groups[1].Value, 16));
    }

    private static int ParameterListStart(string header)
    {
        var depth = 0;
        for (var i = 0; i < header.Length; i++)
        {
            switch (header[i])
            {
                case '<': depth++; break;
                case '>': depth--; break;
                case '(' when depth == 0: return i;
            }
        }
        return -1;
    }

    private static IEnumerable<string> SplitParameters(string text)
    {
        var depth = 0;
        var start = 0;
        for (var i = 0; i < text.Length; i++)
        {
            switch (text[i])
            {
                case '(' or '[' or '<': depth++; break;
                case ')' or ']' or '>': depth--; break;
                case ',' when depth == 0:
                    yield return text[start..i];
                    start = i + 1;
                    break;
            }
        }
        var last = text[start..].Trim();
        if (last.Length > 0) yield return last;
    }

    private static string? ParameterName(string parameter)
    {
        var text = parameter.Trim();
        foreach (var modifier in new[] { "[in] ", "[out] ", "[opt] " })
            if (text.StartsWith(modifier, StringComparison.Ordinal)) text = text[modifier.Length..];
        var equals = text.IndexOf(" = ", StringComparison.Ordinal);
        if (equals >= 0) text = text[..equals];
        var name = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
        // A parameter without a name in metadata ends with its type: `int32[]`, `int32&`, `class X`.
        if (name is null || name == "class" || name == "valuetype") return null;
        var first = name[0];
        if (!(first is '\'' or '_' or '<' or '$' or '@') && !char.IsLetterOrDigit(first)) return null;
        var match = Identifier.Match(name);
        return match.Success ? match.Groups[1].Value : null;
    }

    public static int IndexOfLocal(string operandText) => LocalIndex.Match(operandText) is { Success: true } match
        ? int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture)
        : -1;
}
