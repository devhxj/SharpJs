using System.Diagnostics;

namespace Differential;

/// <summary>
/// Two-way differential runner (GOAL §10.1): CoreCLR reference vs Disguiser under Node.
/// Only the CoreCLR leg exists today; the Disguiser leg is reported as missing and the run never counts as a pass.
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
        var outputDirectory = Path.GetFullPath(Option(args, "--out") ?? Path.Combine(RepositoryRoot, "tests", "differential", "out", "coreclr"));
        var directories = args.Where(arg => !arg.StartsWith("--", StringComparison.Ordinal) && arg != Option(args, "--out")).Select(Path.GetFullPath).ToList();
        if (directories.Count == 0)
        {
            var corpus = Path.Combine(RepositoryRoot, "tests", "corpus");
            directories.AddRange(Directory.GetDirectories(corpus).Where(directory => File.Exists(Path.Combine(directory, "case.txt"))));
        }
        if (directories.Count == 0) throw new InvalidOperationException("no corpus case found; pass case directories.");

        Directory.CreateDirectory(outputDirectory);
        var executed = 0;
        foreach (var directory in directories)
        {
            var file = CaseFile.Load(directory);
            if (build) Build(directory);
            var lines = CoreClrLeg.Run(file);
            File.WriteAllLines(Path.Combine(outputDirectory, file.Name + ".txt"), lines);
            Console.WriteLine($"[{file.Name}]");
            foreach (var line in lines) Console.WriteLine(line);
            executed++;
        }

        Console.WriteLine($"cases={executed} coreclr=ok disguiser=MISSING status=INCOMPLETE");
        Console.WriteLine($"coreclr outputs written to {Path.GetRelativePath(RepositoryRoot, outputDirectory)}");
        return 2;
    }

    private static int Compare(string[] args)
    {
        if (args.Length != 2) return Usage();
        var left = File.ReadAllLines(args[0]);
        var right = File.ReadAllLines(args[1]);
        var count = Math.Max(left.Length, right.Length);
        var differences = 0;
        for (var i = 0; i < count; i++)
        {
            var a = i < left.Length ? left[i] : "<missing>";
            var b = i < right.Length ? right[i] : "<missing>";
            if (a == b) continue;
            differences++;
            Console.WriteLine($"#{i}\n  {Path.GetFileName(args[0])}: {a}\n  {Path.GetFileName(args[1])}: {b}");
        }
        Console.WriteLine($"lines={count} differences={differences}");
        return differences == 0 ? 0 : 1;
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
                  Run every corpus case on the CoreCLR reference leg.
              Differential compare <output-a> <output-b>
                  Compare two legs' outputs line by line.
            """);
        return 2;
    }
}
