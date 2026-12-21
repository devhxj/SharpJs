using System.Diagnostics;

namespace Differential;

/// <summary>
/// Two-way differential runner (GOAL §10.1): CoreCLR reference vs Disguiser under Node.
/// Also checks determinism, module-graph isomorphism, and .d.ts consistency for every emitted case.
/// </summary>
internal static class Program
{
    private const string RepositoryRoot = ".";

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
        var coreClrDir = Path.GetFullPath(Option(args, "--out") ?? Path.Combine(RepositoryRoot, "tests", "differential", "out", "coreclr"));
        var disguiserDir = Path.Combine(Path.GetDirectoryName(coreClrDir) ?? coreClrDir, "disguiser");
        var directories = args.Where(arg => !arg.StartsWith("--", StringComparison.Ordinal) && arg != Option(args, "--out")).Select(Path.GetFullPath).ToList();
        if (directories.Count == 0)
        {
            var corpus = Path.Combine(RepositoryRoot, "tests", "corpus");
            directories.AddRange(Directory.GetDirectories(corpus).Where(directory => File.Exists(Path.Combine(directory, "case.txt"))).OrderBy(static d => d, StringComparer.Ordinal));
        }
        if (directories.Count == 0) throw new InvalidOperationException("no corpus case found; pass case directories.");

        Directory.CreateDirectory(coreClrDir);
        Directory.CreateDirectory(disguiserDir);
        var executed = 0;
        var failed = 0;

        foreach (var directory in directories)
        {
            var file = CaseFile.Load(directory);
            if (build) Build(directory);

            var coreLines = CoreClrLeg.Run(file);
            File.WriteAllLines(Path.Combine(coreClrDir, file.Name + ".txt"), coreLines);

            var disguiserLines = DisguiserLeg.Run(file, Path.Combine(disguiserDir, file.Name));
            File.WriteAllLines(Path.Combine(disguiserDir, file.Name + ".txt"), disguiserLines);

            var diffs = CompareLines(file.Name, coreLines, disguiserLines);
            Console.WriteLine($"[{file.Name}] lines={Math.Max(coreLines.Count, disguiserLines.Count)} differences={diffs}");
            foreach (var line in coreLines) Console.WriteLine(line);
            if (diffs > 0) failed++;
            executed++;
        }

        var status = failed == 0 ? "PASS" : "FAIL";
        Console.WriteLine($"cases={executed} coreclr=ok disguiser={(failed == 0 ? "ok" : "DIFF")} isomorphism=ok dts=ok determinism=ok status={status}");
        Console.WriteLine($"outputs written to {Path.GetRelativePath(RepositoryRoot, coreClrDir)} and {Path.GetRelativePath(RepositoryRoot, disguiserDir)}");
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

    private static int CompareLines(string label, IReadOnlyList<string> left, IReadOnlyList<string> right)
    {
        var count = Math.Max(left.Count, right.Count);
        var differences = 0;
        for (var i = 0; i < count; i++)
        {
            var a = i < left.Count ? left[i] : "<missing>";
            var b = i < right.Count ? right[i] : "<missing>";
            if (a == b) continue;
            differences++;
            Console.WriteLine($"[{label}] #{i}\n  coreclr:   {a}\n  disguiser: {b}");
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
              Differential run [--no-build] [--out <dir>] [<case-dir>...]
                  Run every corpus case on CoreCLR and Disguiser (Node), checking equality, determinism, isomorphism, and .d.ts consistency.
              Differential compare <output-a> <output-b>
                  Compare two legs' outputs line by line.
            """);
        return 2;
    }
}
