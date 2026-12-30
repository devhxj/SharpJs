using System.Globalization;
using System.Text;

namespace Differential;

/// <summary>One observation whose wide integers cannot preserve the CLR result in binary64.</summary>
public sealed record NumberExpectation(string CoreClr, string JavaScript, string Reason);

/// <summary>One observation of a case: a static field read, or a call to an exported static method with literal arguments.</summary>
public sealed record Step(string Module, string Member, IReadOnlyList<string> Arguments, bool IsField, string? ScenarioId = null, string? ScenarioIntent = null)
{
    public int? Take { get; init; }
    public bool ObserveOutput { get; init; }
    public NumberExpectation? Number { get; init; }
    public string Display => IsField ? $"{Module}.{Member}" :
        (Take is int count ? $"take {count} " : "") + $"{Module}.{Member}({string.Join(", ", Arguments)})";

    internal string Prefix(int sequence) => $"{sequence}\t{Display} => ";

    /// <summary>Validate both legs verbatim, including the original call and observation order.</summary>
    internal bool Matches(int sequence, string core, string js) => Number is { } expected
        ? core == Prefix(sequence) + expected.CoreClr && js == Prefix(sequence) + expected.JavaScript
        : core == js;
}

/// <summary>
/// The per-case manifest (<c>case.txt</c>): the two legs share it so neither picks its own inputs.
/// Lines: <c>assembly: X.dll</c> (optional, default &lt;directory&gt;.dll), <c>module: Name</c> (switches the target),
/// <c>field Name</c>, <c>call Name(args)</c>, <c>stdout Name(args)</c> to include console output,
/// <c>take N Name(args)</c> for bounded enumeration and disposal.
/// </summary>
public sealed class CaseFile
{
    private CaseFile(string directory) => Directory = directory;

    public string Directory { get; }

    public string Name => Path.GetFileName(Directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));

    public string? Assembly { get; private set; }

    public List<Step> Steps { get; } = [];

    public static CaseFile Load(string directory)
    {
        var file = new CaseFile(Path.GetFullPath(directory));
        var module = string.Empty;
        (string Id, string Intent)? pendingScenario = null;
        NumberExpectation? number = null;
        var lineNumber = 0;
        FormatException Error(string message) => new($"{file.Name}/case.txt:{lineNumber}: {message}");
        foreach (var raw in File.ReadLines(Path.Combine(directory, "case.txt")))
        {
            lineNumber++;
            var line = raw.Trim();
            if (line.Length == 0) continue;
            if (line[0] == '#')
            {
                var comment = line[1..].TrimStart();
                if (comment.StartsWith("@number", StringComparison.Ordinal))
                {
                    if (pendingScenario == null || number != null)
                        throw Error("expected one @number after its @scenario");
                    var values = comment["@number".Length..].Split('|', 3, StringSplitOptions.TrimEntries);
                    if (!comment.StartsWith("@number ", StringComparison.Ordinal) || values.Length != 3 ||
                        values.Any(string.IsNullOrWhiteSpace) || values[0] == values[1])
                        throw Error("expected @number <CoreCLR> | <JavaScript> | <reason> with distinct values");
                    number = new(values[0], values[1], values[2]);
                    continue;
                }
                if (!comment.StartsWith("@scenario", StringComparison.Ordinal)) continue;
                if (pendingScenario is { } previous) throw Error($"scenario '{previous.Id}' has no observation");
                var prefix = "@scenario".Length;
                if (comment.Length <= prefix || !char.IsWhiteSpace(comment[prefix])) throw Error("expected @scenario <id> | <intent>");
                var parts = comment[prefix..].Split('|', 2, StringSplitOptions.TrimEntries);
                if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Length == 0 ||
                    !parts[0].All(static c => char.IsAsciiLetterOrDigit(c) || c is '_' or '.' or '-'))
                    throw Error("expected @scenario <id> | <intent>");
                pendingScenario = (parts[0], parts[1]);
                continue;
            }
            if (line.StartsWith("assembly:", StringComparison.Ordinal) || line.StartsWith("module:", StringComparison.Ordinal))
            {
                if (pendingScenario is not null) throw Error("scenario must precede a call or field");
                var name = line[(line.IndexOf(':') + 1)..].Trim();
                if (name.Length == 0 || name.Any(char.IsWhiteSpace)) throw Error("expected a single name");
                if (line[0] == 'a') file.Assembly = name;
                else module = name;
                continue;
            }
            var separator = line.IndexOfAny([' ', '\t']);
            if (separator < 0 || line[..separator] is not ("field" or "call" or "stdout" or "take")) throw Error($"unreadable line '{line}'");
            if (module.Length == 0) throw Error("missing module");
            var isField = line[..separator] == "field";
            var target = line[separator..].TrimStart();
            int? take = null;
            if (line[..separator] == "take")
            {
                var space = target.IndexOfAny([' ', '\t']);
                if (space <= 0 || !int.TryParse(target.AsSpan(0, space), NumberStyles.None,
                    CultureInfo.InvariantCulture, out var count)) throw Error("expected take <count> Name(args)");
                take = count;
                target = target[space..].TrimStart();
            }
            var open = target.IndexOf('(');
            var member = open < 0 ? target : target[..open].TrimEnd();
            if (member.Length == 0 || char.IsAsciiDigit(member[0]) ||
                !member.All(static c => char.IsAsciiLetterOrDigit(c) || c == '_'))
                throw Error("invalid member name");
            if (open >= 0 && (isField || !target.EndsWith(')'))) throw Error("invalid argument list");
            var args = open < 0 ? [] : SplitArguments(target[(open + 1)..^1]);
            file.Steps.Add(new Step(module, member, args, isField, pendingScenario?.Id, pendingScenario?.Intent)
                { Take = take, ObserveOutput = line[..separator] == "stdout", Number = number });
            pendingScenario = null;
            number = null;
        }
        if (pendingScenario is not null) throw new FormatException($"{file.Name}/case.txt: scenario '{pendingScenario.Value.Id}' has no observation.");
        if (file.Steps.Count == 0) throw new FormatException($"{file.Name}/case.txt has no call or field steps.");
        return file;
    }

    internal static string UnescapeLiteral(string text)
    {
        var builder = new StringBuilder(text.Length);
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] != '\\' || i + 1 >= text.Length)
            {
                builder.Append(text[i]);
                continue;
            }
            var escaped = text[++i];
            if (escaped == 'u')
            {
                if (i + 4 >= text.Length || !ushort.TryParse(text.AsSpan(i + 1, 4), NumberStyles.HexNumber,
                    CultureInfo.InvariantCulture, out var unit)) throw new FormatException("Invalid UTF-16 escape.");
                builder.Append((char)unit);
                i += 4;
                continue;
            }
            builder.Append(escaped switch
            {
                'n' => '\n',
                'r' => '\r',
                't' => '\t',
                '\\' => '\\',
                '"' => '"',
                '\'' => '\'',
                '0' => '\0',
                'a' => '\a',
                'b' => '\b',
                'f' => '\f',
                'v' => '\v',
                _ => throw new FormatException($"Unknown escape \\{escaped}"),
            });
        }
        return builder.ToString();
    }

    private static IReadOnlyList<string> SplitArguments(string text)
    {
        var arguments = new List<string>();
        var start = 0;
        var quote = '\0';
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (quote != '\0')
            {
                if (c == '\\') i++;
                else if (c == quote) quote = '\0';
                continue;
            }
            if (c == '"' || c == '\'') quote = c;
            else if (c == ',')
            {
                arguments.Add(text[start..i].Trim());
                start = i + 1;
            }
        }
        if (quote != '\0') throw new FormatException("Unclosed string in argument list.");
        var last = text[start..].Trim();
        if (start > 0 && last.Length == 0 || arguments.Any(string.IsNullOrWhiteSpace))
            throw new FormatException("Missing argument.");
        if (last.Length > 0) arguments.Add(last);
        return arguments;
    }
}
