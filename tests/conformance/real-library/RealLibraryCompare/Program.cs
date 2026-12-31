using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;

namespace RealLibraryCompare;

/// <summary>
/// M13 real-library comparator. It runs unmodified published NuGet assemblies
/// through a thin ES module on CoreCLR and through SharpJs plus embedded LibNode,
/// verifies that real third-party methods are reached and emitted, checks the
/// stable workload result, and enforces deterministic recompilation and Node output.
/// </summary>
internal static class Program
{
    private const string ModuleFile = "real-library.js";
    private const string EntryType = "RealLibrary.RealLibraryModule";
    private const string EntryMethod = "Run";
    private const string DecompilerAssembly = "ICSharpCode.Decompiler";
    private const string FastenshteinAssembly = "Fastenshtein";
    private static readonly int[] PackedSizes = [31, 53, 54, 64, 193];

    private static readonly (string Assembly, string Type, string Method)[] RequiredRealMethods =
    [
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.Interval", "Contains"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.Interval", "Intersect"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.Interval", "get_InclusiveEnd"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.LongInterval", "Intersect"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.LongInterval", "Inclusive"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.LongInterval", "get_InclusiveEnd"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.NewLine", "IsNewLine"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.NewLine", "GetDelimiterLength"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.NewLine", "GetDelimiterType"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.NewLine", "GetString"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.NewLine", "TryGetDelimiterLengthAndType"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "Set"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "Clear"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "ClearAll"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "Any"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "All"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "SetEquals"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "IsSubsetOf"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "IsSupersetOf"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "IsProperSubsetOf"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "IsProperSupersetOf"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "Overlaps"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "UnionWith"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "IntersectWith"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "get_Item"),
        (DecompilerAssembly, "ICSharpCode.Decompiler.Util.BitSet", "set_Item"),
        (FastenshteinAssembly, "Fastenshtein.Levenshtein", ".ctor"),
        (FastenshteinAssembly, "Fastenshtein.Levenshtein", "get_StoredLength"),
        (FastenshteinAssembly, "Fastenshtein.Levenshtein", "DistanceFrom"),
        (FastenshteinAssembly, "Fastenshtein.Levenshtein", "Distance"),
        (FastenshteinAssembly, "Fastenshtein.AutoCompleteLevenshtein", "Distance"),
    ];

    private static readonly string[] RequiredThirdPartyAssemblies =
    [
        DecompilerAssembly,
        FastenshteinAssembly,
    ];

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
        var outDir = Path.GetFullPath(Option(args, "--out") ?? Path.Combine("tests", "conformance", "real-library", "out"));
        var projectDir = Path.GetFullPath(Option(args, "--project") ?? Path.Combine("tests", "conformance", "real-library", "RealLibrary"));
        var project = Path.Combine(projectDir, "RealLibrary.csproj");
        if (!File.Exists(project)) throw new FileNotFoundException($"RealLibrary project not found: {project}");
        if (build) Build(project);

        var assemblyPath = Path.Combine(projectDir, "bin", "Release", "net11.0", "RealLibrary.dll");
        if (!File.Exists(assemblyPath)) throw new FileNotFoundException($"Build the real-library project first: {assemblyPath}");

        var searchDirectories = SearchDirectories(assemblyPath, projectDir);
        var coreClr = RunCoreClr(assemblyPath);
        var expected = coreClr.Lines;
        var compileRounds = MeasureCompilation(assemblyPath, searchDirectories, rounds, out var compilation);
        if (!compilation.Success)
            throw new InvalidOperationException("SharpJs compilation failed:\n" + string.Join("\n", compilation.Diagnostics));

        var modules = CheckRecompilation(compilation, assemblyPath, searchDirectories);

        var nodeResult = RunSharpJs(compilation, outDir);
        var nodeRepeat = RunSharpJs(compilation, outDir);
        if (!string.Equals(nodeResult.Stdout, nodeRepeat.Stdout, StringComparison.Ordinal))
            throw new InvalidOperationException("non-deterministic Node execution output.");

        var actual = nodeResult.Stdout.TrimEnd('\r', '\n');
        const string expectedResult = "-5584335993553533312";
        if (expected != expectedResult)
            throw new InvalidOperationException($"CoreCLR workload changed from {expectedResult} to {expected}.");
        var diff = expected == actual ? 0 : 1;
        var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        File.WriteAllText(Path.Combine(outDir, "coreclr.txt"), expected + "\n", utf8NoBom);
        File.WriteAllText(Path.Combine(outDir, "sharpjs.txt"), actual + "\n", utf8NoBom);

        var realMethods = compilation.Reachability.Methods.Count(m => RequiredThirdPartyAssemblies.Contains(m.Assembly.Name, StringComparer.Ordinal));
        var realTypes = compilation.Reachability.Types.Count(t => RequiredThirdPartyAssemblies.Contains(t.Assembly.Name, StringComparer.Ordinal));
        Console.WriteLine($"coreclr={Canonical.Quote(expected)}");
        Console.WriteLine($"sharpjs={Canonical.Quote(actual)}");
        Console.WriteLine($"modules={modules} files={compilation.Files.Length} methods={compilation.MethodTranslations.Length} " +
            $"realMethods={realMethods} realTypes={realTypes} jsBytes={Utf8Bytes(compilation)}");
        Console.WriteLine($"coreclrMs={coreClr.ElapsedMs.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"coreclrAlloc={coreClr.AllocatedBytes}");
        Console.WriteLine($"compileMedianMs={compileRounds.MedianMs.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"compileMinMs={compileRounds.MinMs.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"compileMaxMs={compileRounds.MaxMs.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"compileAllocMedian={compileRounds.MedianAllocated}");
        Console.WriteLine($"nodeMs={nodeResult.ElapsedMs.ToString("F3", CultureInfo.InvariantCulture)} " +
            $"nodeAlloc={nodeResult.AllocatedBytes}");
        Console.WriteLine("deterministic=true nodeRepeat=true");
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
        var context = new AssemblyLoadContext("RealLibraryCoreClr", isCollectible: true);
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
            var packed = type.GetMethod("PackedBits", BindingFlags.Public | BindingFlags.Static)
                ?? throw new MissingMethodException("CoreCLR method 'PackedBits' not found.");
            foreach (int size in PackedSizes)
                if (packed.Invoke(null, [size]) is not int bits || bits != PackedResult(size, round: false))
                    throw new InvalidOperationException($"PackedBits({size}) did not match the exact word model.");
            long before = GC.GetAllocatedBytesForCurrentThread();
            var stopwatch = Stopwatch.StartNew();
            var value = method.Invoke(null, null);
            stopwatch.Stop();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            var text = value is IFormattable formattable
                ? formattable.ToString(null, CultureInfo.InvariantCulture)
                : value?.ToString();
            return (text ?? "null", stopwatch.Elapsed.TotalMilliseconds, allocated);
        }
        finally
        {
            context.Unload();
        }
    }

    private static List<string> SearchDirectories(string assemblyPath, string projectDir)
    {
        var directories = new List<string>
        {
            Path.GetDirectoryName(assemblyPath)!,
            SharpJs.Tests.TestRuntime.Directory,
        };
        var assets = Path.Combine(projectDir, "obj", "project.assets.json");
        if (File.Exists(assets))
            directories.AddRange(ProjectAssetsReader.GetRuntimeSearchDirectories(assets));
        return directories;
    }

    private static CompileStats MeasureCompilation(
        string assemblyPath,
        IReadOnlyList<string> searchDirectories,
        int rounds,
        out CompilationResult last)
    {
        var timings = new List<double>(rounds);
        var allocations = new List<long>(rounds);
        CompilationResult? result = null;
        for (var i = -2; i < rounds; i++)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            var stopwatch = Stopwatch.StartNew();
            using var set = AssemblySet.Open(assemblyPath, searchDirectories);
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

    private static HashSet<string> RequiredClassNames(CompilationResult compilation)
    {
        if (compilation.Diagnostics.Any(d => d.Id == "SJS0009"))
            throw new InvalidOperationException("unmapped API diagnostics:\n" + string.Join("\n", compilation.Diagnostics));

        foreach (var assembly in RequiredThirdPartyAssemblies)
        {
            var reached = compilation.Reachability.Methods.Any(m => m.Assembly.Name == assembly);
            if (!reached)
                throw new InvalidOperationException($"third-party assembly was not reached: {assembly}");
        }

        var classes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (assembly, type, method) in RequiredRealMethods)
        {
            var reached = new HashSet<int>();
            foreach (var member in compilation.Reachability.Methods.Where(m => m.Assembly.Name == assembly))
            {
                var metadata = member.Assembly.Metadata;
                var definition = metadata.GetMethodDefinition(member.Handle);
                if (!metadata.StringComparer.Equals(definition.Name, method) ||
                    member.Assembly.TypeName(definition.GetDeclaringType()) != type) continue;
                reached.Add(member.Token);
                classes.Add(metadata.GetString(metadata.GetTypeDefinition(definition.GetDeclaringType()).Name));
            }
            if (reached.Count == 0)
                throw new InvalidOperationException($"real library method was not reached: {assembly}::{type}::{method}");
            if (!compilation.MethodTranslations.Any(t => t.Assembly == assembly && reached.Contains(t.Token)))
                throw new InvalidOperationException($"missing translated body: {assembly}::{type}::{method}");
        }

        var reachedDefinitions = compilation.Reachability.Methods
            .Where(m => RequiredThirdPartyAssemblies.Contains(m.Assembly.Name, StringComparer.Ordinal))
            .Select(m => (m.Assembly.Name, m.Token))
            .ToHashSet();
        var emittedRealBodies = compilation.MethodTranslations
            .Where(t => RequiredThirdPartyAssemblies.Contains(t.Assembly, StringComparer.Ordinal) &&
                reachedDefinitions.Contains((t.Assembly, t.Token)))
            .ToList();
        foreach (var body in emittedRealBodies)
            if (!body.Structured || body.Profile != "ilspy-estree-v3" || !body.VisitedNodes.Contains("ILFunction"))
                throw new InvalidOperationException($"unstructured library body: {body.Method} {body.FallbackReason}");

        return classes;
    }

    private static int CheckRecompilation(
        CompilationResult first,
        string assemblyPath,
        IReadOnlyList<string> searchDirectories)
    {
        using var set = AssemblySet.Open(assemblyPath, searchDirectories);
        var second = SharpJsCompiler.Compile(set);
        if (!second.Success)
            throw new InvalidOperationException("second SharpJs compilation failed:\n" + string.Join("\n", second.Diagnostics));
        if (first.GeneratedModules != second.GeneratedModules || !first.ModuleDependencies.SequenceEqual(second.ModuleDependencies))
            throw new InvalidOperationException("non-deterministic generated module metadata.");
        if (first.Files.Length != second.Files.Length)
            throw new InvalidOperationException($"non-deterministic output file count ({first.Files.Length} vs {second.Files.Length}).");
        for (var i = 0; i < first.Files.Length; i++)
        {
            var left = first.Files[i];
            var right = second.Files[i];
            if (left.RelativePath != right.RelativePath)
                throw new InvalidOperationException($"non-deterministic output path: {left.RelativePath} vs {right.RelativePath}.");
            var leftBytes = Encoding.UTF8.GetBytes(left.Content);
            var rightBytes = Encoding.UTF8.GetBytes(right.Content);
            if (!leftBytes.AsSpan().SequenceEqual(rightBytes))
                throw new InvalidOperationException($"non-deterministic output bytes for {left.RelativePath}.");
        }
        // The measured runs have released their PE readers. Resolve declaring types while this set is alive.
        return ParseAndCheckModules(second, RequiredClassNames(second));
    }

    private static int ParseAndCheckModules(CompilationResult compilation, HashSet<string> missing)
    {
        var parser = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 });
        var moduleCount = 0;
        var hasEntry = false;
        foreach (var file in compilation.Files)
        {
            if (!file.RelativePath.EndsWith(".js", StringComparison.Ordinal) &&
                !file.RelativePath.EndsWith(".mjs", StringComparison.Ordinal)) continue;
            var module = parser.ParseModule(file.Content, file.RelativePath);
            moduleCount++;
            // Static classes have no instance type tag. A tag in a string literal also cannot prove emission.
            foreach (var statement in module.Body)
            {
                var declaration = statement is ExportNamedDeclaration export ? export.Declaration : statement;
                if (declaration is ClassDeclaration { Id: { } id }) missing.Remove(id.Name);
                if (file.RelativePath == ModuleFile && statement is ExportNamedDeclaration
                    { Declaration: FunctionDeclaration { Id.Name: EntryMethod } }) hasEntry = true;
            }
        }
        if (!hasEntry) throw new InvalidOperationException($"{ModuleFile} does not export Run.");
        if (missing.Count != 0)
            throw new InvalidOperationException($"missing library class declarations: {string.Join(", ", missing.Order())}");
        return moduleCount;
    }

    /// <summary>Compare the unmodified library's packed words with an independent model.
    /// A stored signed 64-bit word on the number path rounds at each write, including the union.</summary>
    private static int PackedResult(int size, bool round)
    {
        long Store(long value) => round ? (long)(double)value : value;
        var words = new long[(size + 63) / 64];
        var odd = new long[words.Length];
        for (int i = 0; i < size; i += 3) words[i / 64] = Store(words[i / 64] | 1L << (i % 64));
        for (int i = 1; i < size; i += 2) odd[i / 64] = Store(odd[i / 64] | 1L << (i % 64));
        int result = words.Where((word, i) => (word & odd[i]) != 0).Any() ? 17 : 0;
        for (int i = 0; i < words.Length; i++) words[i] = Store(words[i] | odd[i]);
        result = result * 31 + (odd.Where((word, i) => (word & ~words[i]) != 0).Any() ? 0 : 1);
        for (int i = 0; i < words.Length; i++) words[i] = Store(words[i] & odd[i]);
        result = result * 31 + (words.SequenceEqual(odd) ? 1 : 0);
        for (int i = size - 1; i >= 0; i--)
        {
            long bit = 1L << (i % 64);
            result = unchecked(result * 31 + ((words[i / 64] & bit) == 0 ? 0 : i));
            words[i / 64] = Store(words[i / 64] & ~bit);
        }
        return unchecked(result * 31 + (words.Any(word => word != 0) ? 1 : 0));
    }

    private static (string Stdout, double ElapsedMs, long AllocatedBytes) RunSharpJs(CompilationResult compilation, string outDir)
    {
        Directory.CreateDirectory(outDir);
        compilation.WriteTo(outDir);
        var runnerPath = Path.Combine(outDir, "__real-library-runner.mjs");
        var packed = string.Join(",", PackedSizes.Select(size => FormattableString.Invariant($"[{size},{PackedResult(size, round: true)}]")));
        File.WriteAllText(runnerPath, $$"""
            const module = await import("./real-library.js");
            if (typeof module.Run !== "function") throw new TypeError("Run export is not callable");
            for (const [size, expected] of [{{packed}}]) {
              const actual = module.PackedBits(size);
              if (actual !== expected) throw new Error(`PackedBits(${size}) expected ${expected}, got ${actual}`);
            }
            const result = module.Run();
            if (typeof result !== "bigint") throw new TypeError("Exact checksum must be bigint");
            process.stdout.write(String(result) + "\n");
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
        if (text is null) return 5;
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
              RealLibraryCompare run [--no-build] [--rounds <n>] [--out <dir>] [--project <dir>]
                  Build the real library wrapper, compare CoreCLR vs SharpJs/Node, and verify deterministic output.
              RealLibraryCompare compare <left-output> <right-output>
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
