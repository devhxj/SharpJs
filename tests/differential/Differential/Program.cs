using System.Diagnostics;
using SharpJs.Tooling;

namespace Differential;

/// <summary>
/// Two-way differential runner (GOAL §10.1): CoreCLR reference vs SharpJs under Node.
/// Also checks determinism, module-graph isomorphism, and .d.ts consistency for every emitted case.
/// </summary>
internal static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length == 0 || args[0] is not ("run" or "compare")) return Usage();
        try
        {
            return args[0] == "run" ? Run(args[1..]) : Compare(args[1..]);
        }
        catch (Exception exception) when (exception is IOException or FormatException or MissingMemberException or MissingMethodException or InvalidOperationException)
        {
            Console.Error.WriteLine("error: " + exception.Message);
            return 1;
        }
    }

    private static int Run(string[] args)
    {
        var build = !args.Contains("--no-build", StringComparer.Ordinal);
        var sourceMap = args.Contains("--source-map", StringComparer.Ordinal);
        if (args.Any(arg => arg.StartsWith("--", StringComparison.Ordinal) &&
            arg is not ("--no-build" or "--source-map" or "--out"))) return Usage();
        var coreClrDir = Path.GetFullPath(Option(args, "--out") ?? ToolingContract.DifferentialPaths.CoreClr);
        var sharpjsDir = Path.Combine(Path.GetDirectoryName(coreClrDir) ?? coreClrDir, "sharpjs");
        var explicitDirectories = args.Where(arg => !arg.StartsWith("--", StringComparison.Ordinal) && arg != Option(args, "--out")).ToArray();
        var directories = explicitDirectories.Select(Path.GetFullPath).ToList();
        if (directories.Count == 0)
            directories.AddRange(ToolingContract.Corpus.DiscoverCases());
        if (directories.Count == 0) throw new InvalidOperationException("no corpus case found; pass case directories.");

        var manifests = directories.Select(CaseFile.Load).ToArray();
        var scenarios = manifests.SelectMany(static file => file.Steps)
            .Where(static step => step.ScenarioId is not null)
            .ToArray();
        if (explicitDirectories.Length == 0 && scenarios.Length != manifests.Sum(static file => file.Steps.Count))
            throw new InvalidOperationException("every corpus observation must have a scenario ID and behavior intent.");
        var duplicateIds = scenarios.GroupBy(static step => step.ScenarioId, StringComparer.Ordinal)
            .Where(static group => group.Count() > 1)
            .Select(static group => group.Key)
            .ToArray();
        if (duplicateIds.Length > 0)
            throw new InvalidOperationException("duplicate scenario ids: " + string.Join(", ", duplicateIds));
        if (explicitDirectories.Length == 0 && scenarios.Length < ToolingContract.Gates.MinimumScenarios)
            throw new InvalidOperationException($"scenario corpus has {scenarios.Length} intent-tagged observations, expected at least {ToolingContract.Gates.MinimumScenarios}.");
        if (scenarios.Any(static step => string.IsNullOrWhiteSpace(step.ScenarioIntent)))
            throw new InvalidOperationException("every @scenario annotation must include a non-empty behavior intent.");

        Directory.CreateDirectory(coreClrDir);
        Directory.CreateDirectory(sharpjsDir);
        var executed = 0;
        var failed = 0;

        foreach (var (directory, file) in directories.Zip(manifests))
        {
            if (build) Build(directory);

            var (coreLines, bindings) = CoreClrLeg.Run(file);
            File.WriteAllLines(Path.Combine(coreClrDir, file.Name + ".txt"), coreLines);

            var sharpjsLines = SharpJsLeg.Run(file, bindings, Path.Combine(sharpjsDir, file.Name), sourceMap);
            File.WriteAllLines(Path.Combine(sharpjsDir, file.Name + ".txt"), sharpjsLines);

            if (coreLines.Count != file.Steps.Count || sharpjsLines.Count != file.Steps.Count)
                throw new InvalidOperationException($"{file.Name}: expected {file.Steps.Count} observations, got CoreCLR={coreLines.Count}, SharpJs={sharpjsLines.Count}.");
            var diffs = CompareLines(file.Name, coreLines, sharpjsLines, file.Steps);
            Console.WriteLine($"[{file.Name}] lines={coreLines.Count} differences={diffs} number={file.Steps.Count(step => step.Number != null)}");
            foreach (var line in coreLines) Console.WriteLine(line);
            if (diffs > 0) failed++;
            executed++;
        }

        var status = failed == 0 ? "PASS" : "FAIL";
        Console.WriteLine($"cases={executed} scenarios={scenarios.Length} number={scenarios.Count(step => step.Number != null)} coreclr=ok sharpjs={(failed == 0 ? "ok" : "DIFF")} isomorphism=ok dts=ok determinism=ok status={status}");
        Console.WriteLine($"outputs written to {Path.GetRelativePath(ToolingContract.RepositoryRoot, coreClrDir)} and {Path.GetRelativePath(ToolingContract.RepositoryRoot, sharpjsDir)}");
        return failed == 0 ? 0 : 1;
    }

    private static int Compare(string[] args)
    {
        if (args.Length != 2) return Usage();
        var left = File.ReadAllLines(args[0]);
        var right = File.ReadAllLines(args[1]);
        var differences = CompareLines(Path.GetFileName(args[0]) + " vs " + Path.GetFileName(args[1]), left, right);
        Console.WriteLine($"lines={Math.Max(left.Length, right.Length)} differences={differences}");
        return differences == 0 ? 0 : 1;
    }

    private static int CompareLines(string label, IReadOnlyList<string> left, IReadOnlyList<string> right,
        IReadOnlyList<Step>? steps = null)
    {
        var count = Math.Max(left.Count, right.Count);
        var differences = 0;
        for (var i = 0; i < count; i++)
        {
            var a = i < left.Count ? left[i] : "<missing>";
            var b = i < right.Count ? right[i] : "<missing>";
            if (steps == null ? a == b : steps[i].Matches(i, a, b))
            {
                if (steps?[i].Number is { } observation)
                    Console.WriteLine($"[{label}] number {steps[i].ScenarioId} JS {b} ({observation.Reason})");
                continue;
            }
            differences++;
            Console.WriteLine($"[{label}] #{i}\n  coreclr:   {a}\n  sharpjs: {b}");
        }
        return differences;
    }

    private static void Build(string directory)
    {
        var project = Directory.GetFiles(directory, "*.csproj").SingleOrDefault() ?? throw new InvalidOperationException($"{directory}: expected exactly one .csproj.");
        var start = new ProcessStartInfo("dotnet", $"build \"{project}\" -c Release --nologo --verbosity quiet")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0) throw new InvalidOperationException($"build failed for {Path.GetFileName(project)}:\n{output}");
    }

    private static string? Option(string[] args, string name)
    {
        var index = Array.FindIndex(args, arg => arg == name);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }

    private static int Usage()
    {
        Console.Error.WriteLine("""
            usage:
              Differential run [--no-build] [--source-map] [--out <dir>] [<case-dir>...]
                  Run every corpus case on CoreCLR and SharpJs (Node), checking equality, determinism, isomorphism, and .d.ts consistency.
              Differential compare <output-a> <output-b>
                  Compare two legs' outputs line by line.
            """);
        return 2;
    }
}
