using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using Acornima;
using SharpJs.Compiler;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;

namespace LargeAppCompare;

/// <summary>
/// M9 large-app comparator. It runs the same deterministic workload on CoreCLR and
/// through the SharpJs compiler plus in-process LibNode, checks byte-identical
/// recompilation, parses every emitted ES2022 module, and records timing/memory.
/// </summary>
internal static class Program
{
    private const string ModuleFile = "large-app.js";
    private const string EntryType = "LargeApp.App";
    private const string EntryMethod = "Run";

    public static int Main(string[] args)
    {
        if (args.Length == 0) return Usage();
        try
        {
            return args[0] switch
            {
                "run" => Run(args[1..]),
                "compare" => Compare(args[1..]),
                _ => Usage(),
            };
        }
        catch (Exception exception) when (exception is IOException or FormatException or
            MissingMemberException or MissingMethodException or InvalidOperationException or BadImageFormatException)
        {
            Console.Error.WriteLine("error: " + exception.Message);
            return 1;
        }
    }

    private static int Run(string[] args)
    {
        var build = !args.Contains("--no-build", StringComparer.Ordinal);
        var rounds = ParseRounds(Option(args, "--rounds"));
        var outDir = Path.GetFullPath(Option(args, "--out") ?? Path.Combine("tests", "conformance", "large-app", "out"));
        var projectDir = Path.GetFullPath(Option(args, "--project") ?? Path.Combine("tests", "conformance", "large-app", "LargeApp"));
        var project = Path.Combine(projectDir, "LargeApp.csproj");
        if (!File.Exists(project)) throw new FileNotFoundException($"LargeApp project not found: {project}");
        if (build) Build(project);

        var assemblyPath = Path.Combine(projectDir, "bin", "Release", "net11.0", "LargeApp.dll");
        if (!File.Exists(assemblyPath)) throw new FileNotFoundException($"Build the large-app project first: {assemblyPath}");

        var coreClr = RunCoreClr(assemblyPath);
        var expected = coreClr.Lines;
        var compileRounds = MeasureCompilation(assemblyPath, rounds, out var compilation);
        if (!compilation.Success)
            throw new InvalidOperationException("SharpJs compilation failed:\n" + string.Join("\n", compilation.Diagnostics));
        AssertDeterministic(compilation, assemblyPath, rounds);

        var modules = ParseAndCheckModules(compilation);
        var nodeResult = RunSharpJs(compilation, outDir);
        var actual = nodeResult.Stdout.TrimEnd('\r', '\n');
        var diff = expected == actual ? 0 : 1;
        File.WriteAllText(Path.Combine(outDir, "coreclr.txt"), expected + "\n");
        File.WriteAllText(Path.Combine(outDir, "sharpjs.txt"), actual + "\n");

        Console.WriteLine($"coreclr={Canonical.Quote(expected)}");
        Console.WriteLine($"sharpjs={Canonical.Quote(actual)}");
        Console.WriteLine($"modules={modules} files={compilation.Files.Length} methods={compilation.MethodTranslations.Length} " +
            $"jsBytes={Utf8Bytes(compilation)}");
        Console.WriteLine($"coreclrMs={coreClr.ElapsedMs.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"coreclrAlloc={coreClr.AllocatedBytes}");
        Console.WriteLine($"compileMedianMs={compileRounds.MedianMs.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"compileMinMs={compileRounds.MinMs.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"compileMaxMs={compileRounds.MaxMs.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"compileAllocMedian={compileRounds.MedianAllocated}");
        Console.WriteLine($"nodeMs={nodeResult.ElapsedMs.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"nodeAlloc={nodeResult.AllocatedBytes}");
        Console.WriteLine($"differences={diff} status={(diff == 0 ? "PASS" : "FAIL")}");
        return diff == 0 ? 0 : 1;
    }

    private static int Compare(string[] args)
    {
        if (args.Length != 2) return Usage();
        var left = File.ReadAllText(args[0]).TrimEnd('\r', '\n');
        var right = File.ReadAllText(args[1]).TrimEnd('\r', '\n');
        var differences = left == right ? 0 : 1;
        Console.WriteLine($"differences={differences} status={(differences == 0 ? "PASS" : "FAIL")}");
        return differences == 0 ? 0 : 1;
    }

    private static (string Lines, double ElapsedMs, long AllocatedBytes) RunCoreClr(string assemblyPath)
    {
        var context = new AssemblyLoadContext("LargeAppCoreClr", isCollectible: true);
        try
        {
            var resolver = new AssemblyDependencyResolver(assemblyPath);
            context.Resolving += (loading, name) =>
            {
                var resolved = resolver.ResolveAssemblyToPath(name);
                return resolved is null ? null : loading.LoadFromAssemblyPath(resolved);
            };
            var assembly = context.LoadFromAssemblyPath(assemblyPath);
            var type = assembly.GetType(EntryType) ?? throw new MissingMemberException($"CoreCLR type '{EntryType}' not found.");
            var method = type.GetMethod(EntryMethod, BindingFlags.Public | BindingFlags.Static)
                ?? throw new MissingMethodException($"CoreCLR method '{EntryMethod}' not found.");
            long before = GC.GetAllocatedBytesForCurrentThread();
            var stopwatch = Stopwatch.StartNew();
            var value = method.Invoke(null, null);
            stopwatch.Stop();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            return (value?.ToString() ?? "null", stopwatch.Elapsed.TotalMilliseconds, allocated);
        }
        finally
        {
            context.Unload();
        }
    }

    private static CompileStats MeasureCompilation(string assemblyPath, int rounds, out CompilationResult last)
    {
        var timings = new List<double>(rounds);
        var allocations = new List<long>(rounds);
        CompilationResult? result = null;
        for (var i = -2; i < rounds; i++)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            var stopwatch = Stopwatch.StartNew();
            using var set = AssemblySet.Open(assemblyPath, [Path.GetDirectoryName(assemblyPath)!, AssemblySet.FrameworkDirectory]);
            result = SharpJsCompiler.Compile(set);
            stopwatch.Stop();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            if (!result.Success)
                throw new InvalidOperationException("SharpJs compilation failed:\n" + string.Join("\n", result.Diagnostics));
            if (i >= 0)
            {
                timings.Add(stopwatch.Elapsed.TotalMilliseconds);
                allocations.Add(allocated);
            }
        }
        last = result!;
        timings.Sort();
        allocations.Sort();
        return new CompileStats(timings[timings.Count / 2], timings[0], timings[^1], allocations[allocations.Count / 2]);
    }

    private static void AssertDeterministic(CompilationResult first, string assemblyPath, int rounds)
    {
        using var set = AssemblySet.Open(assemblyPath, [Path.GetDirectoryName(assemblyPath)!, AssemblySet.FrameworkDirectory]);
        var second = SharpJsCompiler.Compile(set);
        if (!second.Success) throw new InvalidOperationException("second SharpJs compilation failed.");
        if (first.Files.Length != second.Files.Length)
            throw new InvalidOperationException("non-deterministic output file count.");
        for (var i = 0; i < first.Files.Length; i++)
        {
            if (first.Files[i].RelativePath != second.Files[i].RelativePath ||
                first.Files[i].Content != second.Files[i].Content)
                throw new InvalidOperationException($"non-deterministic output for {first.Files[i].RelativePath}.");
        }
        if (rounds < 1) throw new ArgumentOutOfRangeException(nameof(rounds));
    }

    private static int ParseAndCheckModules(CompilationResult compilation)
    {
        var parser = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 });
        var moduleCount = 0;
        var hasEntry = false;
        foreach (var file in compilation.Files)
        {
            if (!file.RelativePath.EndsWith(".js", StringComparison.OrdinalIgnoreCase) &&
                !file.RelativePath.EndsWith(".mjs", StringComparison.OrdinalIgnoreCase)) continue;
            try
            {
                parser.ParseModule(file.Content, file.RelativePath);
            }
            catch (ParseErrorException exception)
            {
                throw new InvalidOperationException($"invalid ES2022 in {file.RelativePath}: {exception.Message}", exception);
            }
            moduleCount++;
            if (file.RelativePath == ModuleFile && file.Content.Contains("export function Run", StringComparison.Ordinal))
                hasEntry = true;
        }
        if (!hasEntry) throw new InvalidOperationException($"{ModuleFile} does not export Run.");
        return moduleCount;
    }

    private static (string Stdout, double ElapsedMs, long AllocatedBytes) RunSharpJs(CompilationResult compilation, string outDir)
    {
        Directory.CreateDirectory(outDir);
        compilation.WriteTo(outDir);
        var runnerPath = Path.Combine(outDir, "__large-app-runner.mjs");
        File.WriteAllText(runnerPath, """
            const module = await import("./large-app.js");
            if (typeof module.Run !== "function") throw new TypeError("Run export is not callable");
            process.stdout.write(String(module.Run()) + "\n");
            """, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        long before = GC.GetAllocatedBytesForCurrentThread();
        var stopwatch = Stopwatch.StartNew();
        var result = NodeHostClient.RunFile(runnerPath);
        stopwatch.Stop();
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        if (result.ExitCode != 0)
            throw new InvalidOperationException($"embedded LibNode failed (exit {result.ExitCode}):\n{result.Stderr}");
        return (result.Stdout, stopwatch.Elapsed.TotalMilliseconds, allocated);
    }

    private static void Build(string project)
    {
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

    private static long Utf8Bytes(CompilationResult compilation)
    {
        long total = 0;
        foreach (var file in compilation.Files)
            if (Path.GetExtension(file.RelativePath) is ".js" or ".mjs")
                total += Encoding.UTF8.GetByteCount(file.Content);
        return total;
    }

    private static int ParseRounds(string? text)
    {
        if (text is null) return 11;
        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var rounds) || rounds < 1)
            throw new FormatException("--rounds must be a positive integer.");
        return rounds;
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
              LargeAppCompare run [--no-build] [--rounds <n>] [--out <dir>] [--project <dir>]
                  Build the real workload, compare CoreCLR vs SharpJs/Node, and record compile/memory metrics.
              LargeAppCompare compare <left-output> <right-output>
                  Compare two captured workload outputs.
            """);
        return 2;
    }

    private sealed record CompileStats(double MedianMs, double MinMs, double MaxMs, long MedianAllocated);

    private static class Canonical
    {
        public static string Quote(string text)
        {
            var builder = new StringBuilder(text.Length + 2).Append('"');
            foreach (var c in text)
            {
                switch (c)
                {
                    case '\\': builder.Append("\\\\"); break;
                    case '"': builder.Append("\\\""); break;
                    case '\n': builder.Append("\\n"); break;
                    case '\r': builder.Append("\\r"); break;
                    case '\t': builder.Append("\\t"); break;
                    default:
                        if (c < ' ') builder.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        else builder.Append(c);
                        break;
                }
            }
            return builder.Append('"').ToString();
        }
    }
}
