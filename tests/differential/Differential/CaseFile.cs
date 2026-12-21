using System.Text.RegularExpressions;

namespace Differential;

/// <summary>One observation of a case: a static field read, or a call to an exported static method with literal arguments.</summary>
public sealed record Step(string Module, string Member, IReadOnlyList<string> Arguments, bool IsField)
{
    public string Display => IsField ? $"{Module}.{Member}" : $"{Module}.{Member}({string.Join(", ", Arguments)})";
}

/// <summary>
/// The per-case manifest (<c>case.txt</c>): the two legs share it so neither picks its own inputs.
/// Lines: <c>assembly: X.dll</c> (optional, default &lt;directory&gt;.dll), <c>module: Name</c> (switches the target),
/// <c>field Name</c>, <c>call Name(args)</c>. Lines starting with <c>#</c> are comments.
/// </summary>
public sealed class CaseFile
{
    private static readonly Regex AssemblyLine = new(@"^assembly:\s*(\S+)", RegexOptions.Compiled);
    private static readonly Regex ModuleLine = new(@"^module:\s*(\S+)", RegexOptions.Compiled);
    private static readonly Regex FieldLine = new(@"^field\s+([A-Za-z_][A-Za-z0-9_]*)\s*$", RegexOptions.Compiled);
    private static readonly Regex CallLine = new(@"^call\s+([A-Za-z_][A-Za-z0-9_]*)(?:\s*\((.*)\))?\s*$", RegexOptions.Compiled);

    private CaseFile(string directory) => Directory = directory;

    public string Directory { get; }

    public string Name => Path.GetFileName(Directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));

    public string? Assembly { get; private set; }

    public List<Step> Steps { get; } = [];

    public static CaseFile Load(string directory)
    {
        var file = new CaseFile(Path.GetFullPath(directory));
        var module = string.Empty;
        foreach (var raw in File.ReadAllLines(Path.Combine(directory, "case.txt")))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            if (AssemblyLine.Match(line) is { Success: true } assembly)
            {
                file.Assembly = assembly.Groups[1].Value;
                continue;
            }
            if (ModuleLine.Match(line) is { Success: true } target)
            {
                module = target.Groups[1].Value;
                continue;
            }
            if (FieldLine.Match(line) is { Success: true } field)
            {
                file.Steps.Add(new Step(module, field.Groups[1].Value, [], IsField: true));
                continue;
            }
            if (CallLine.Match(line) is { Success: true } call)
            {
                file.Steps.Add(new Step(module, call.Groups[1].Value, SplitArguments(call.Groups[2].Value), IsField: false));
                continue;
            }
            throw new FormatException($"{file.Name}/case.txt: unreadable line '{line}'.");
        }
        if (file.Steps.Count == 0) throw new FormatException($"{file.Name}/case.txt has no call or field steps.");
        return file;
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
        var last = text[start..].Trim();
        if (last.Length > 0) arguments.Add(last);
        return arguments;
    }
}
