#!/usr/bin/env dotnet

using System.Diagnostics;

var options = ReleaseNotesOptions.Parse(args);
var previousTag = string.IsNullOrWhiteSpace(options.PreviousTag)
    ? await ResolvePreviousTagAsync(options.Tag)
    : options.PreviousTag;
var curatedNotes = TryReadCuratedReleaseNotes(options.Tag);
if (!string.IsNullOrWhiteSpace(curatedNotes))
{
    Console.WriteLine(AppendCompareLink(curatedNotes, options.Repository, previousTag, options.Tag));
    return;
}

var range = string.IsNullOrWhiteSpace(previousTag)
    ? options.Tag
    : previousTag + ".." + options.Tag;

var subjects = await RunGitCaptureAsync("log", "--reverse", "--format=%s", range);
var commits = subjects
    .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
    .Select(static s => s.Trim())
    .Where(static s => !string.IsNullOrWhiteSpace(s))
    .ToArray();

var lines = new List<string>
{
    "## Summary",
    string.Empty,
    string.IsNullOrWhiteSpace(previousTag)
        ? $"- {commits.Length} commits included in this release."
        : $"- {commits.Length} commits since `{previousTag}`.",
    string.Empty
};

foreach (var commit in commits)
{
    lines.Add("- " + commit);
}

var output = string.Join(Environment.NewLine, lines);
Console.WriteLine(AppendCompareLink(output, options.Repository, previousTag, options.Tag));

static string? TryReadCuratedReleaseNotes(string tag)
{
    var version = tag.StartsWith('v') || tag.StartsWith('V')
        ? tag[1..]
        : tag;
    var changelogPath = Path.Combine(Directory.GetCurrentDirectory(), "CHANGELOG.md");
    if (!File.Exists(changelogPath))
    {
        return null;
    }

    var lines = File.ReadAllLines(changelogPath);
    var heading = "### SharpJs " + version;
    var start = Array.FindIndex(
        lines,
        line => string.Equals(line.Trim(), heading, StringComparison.OrdinalIgnoreCase));
    if (start < 0)
    {
        return null;
    }

    var selected = new List<string> { "## SharpJs " + version };
    for (var index = start + 1; index < lines.Length; index++)
    {
        var line = lines[index];
        if (line.StartsWith("## ", StringComparison.Ordinal) ||
            line.StartsWith("### SharpJs ", StringComparison.Ordinal))
        {
            break;
        }

        selected.Add(line);
    }

    while (selected.Count > 1 && string.IsNullOrWhiteSpace(selected[1]))
    {
        selected.RemoveAt(1);
    }

    selected.Insert(1, string.Empty);

    while (selected.Count > 2 && string.IsNullOrWhiteSpace(selected[^1]))
    {
        selected.RemoveAt(selected.Count - 1);
    }

    return selected.Count <= 2
        ? null
        : string.Join(Environment.NewLine, selected);
}

static string AppendCompareLink(string notes, string? repository, string? previousTag, string tag)
{
    if (string.IsNullOrWhiteSpace(repository) || string.IsNullOrWhiteSpace(previousTag))
    {
        return notes;
    }

    return notes.TrimEnd()
        + Environment.NewLine
        + Environment.NewLine
        + "## Full Changelog"
        + Environment.NewLine
        + Environment.NewLine
        + $"https://github.com/{repository}/compare/{previousTag}...{tag}";
}

static async Task<string?> ResolvePreviousTagAsync(string tag)
{
    var targetRef = await GitRefExistsAsync(tag) ? tag : "HEAD";
    var output = await RunGitCaptureAsync("tag", "--merged", targetRef, "--sort=-creatordate", "--list", "v*");
    var tags = output
        .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
        .Select(static value => value.Trim())
        .Where(static value => !string.IsNullOrWhiteSpace(value))
        .ToArray();

    return tags.FirstOrDefault(candidate => !string.Equals(candidate, tag, StringComparison.Ordinal));
}

static async Task<bool> GitRefExistsAsync(string refName)
{
    var startInfo = new ProcessStartInfo("git")
    {
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        CreateNoWindow = true
    };
    startInfo.ArgumentList.Add("rev-parse");
    startInfo.ArgumentList.Add("--verify");
    startInfo.ArgumentList.Add("--quiet");
    startInfo.ArgumentList.Add(refName);

    using var process = Process.Start(startInfo);
    if (process is null) return false;
    await process.WaitForExitAsync();
    return process.ExitCode == 0;
}

static async Task<string> RunGitCaptureAsync(params string[] arguments)
{
    var startInfo = new ProcessStartInfo("git")
    {
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        CreateNoWindow = true
    };

    foreach (var argument in arguments)
    {
        startInfo.ArgumentList.Add(argument);
    }

    using var process = Process.Start(startInfo)
        ?? throw new InvalidOperationException("Failed to start git.");

    var stdoutTask = process.StandardOutput.ReadToEndAsync();
    var stderrTask = process.StandardError.ReadToEndAsync();
    await process.WaitForExitAsync();

    var stdout = await stdoutTask;
    var stderr = await stderrTask;
    if (process.ExitCode != 0)
    {
        throw new InvalidOperationException($"git {string.Join(" ", arguments)} failed: {stderr}");
    }

    return stdout;
}

internal sealed class ReleaseNotesOptions
{
    public string Tag { get; init; } = string.Empty;
    public string? PreviousTag { get; init; }
    public string? Repository { get; init; }

    public static ReleaseNotesOptions Parse(string[] arguments)
    {
        string? tag = null;
        string? previousTag = null;
        string? repository = null;

        for (var index = 0; index < arguments.Length; index++)
        {
            switch (arguments[index])
            {
                case "--tag":
                    tag = ReadValue(arguments, ref index, "--tag");
                    break;
                case "--previous-tag":
                    previousTag = ReadValue(arguments, ref index, "--previous-tag");
                    break;
                case "--repository":
                    repository = ReadValue(arguments, ref index, "--repository");
                    break;
                default:
                    throw new ArgumentException($"Unknown argument: {arguments[index]}");
            }
        }

        if (string.IsNullOrWhiteSpace(tag))
        {
            throw new ArgumentException("--tag is required.");
        }

        return new ReleaseNotesOptions
        {
            Tag = tag,
            PreviousTag = previousTag,
            Repository = repository
        };
    }

    private static string ReadValue(string[] arguments, ref int index, string optionName)
    {
        if (index + 1 >= arguments.Length || string.IsNullOrWhiteSpace(arguments[index + 1]))
        {
            throw new ArgumentException($"Missing value for {optionName}.");
        }

        index++;
        return arguments[index];
    }
}
