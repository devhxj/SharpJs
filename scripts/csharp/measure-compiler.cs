#:project ../../src/SharpJs.Compiler/SharpJs.Compiler.csproj
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using SharpJs.Compiler;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
int rounds = args.Length == 0 ? 11 : int.Parse(args[0]);
if (rounds <= 0) throw new ArgumentOutOfRangeException(nameof(rounds));
if (args.Length > 1)
{
    var inputs = args.Skip(1).Select(Path.GetFullPath).ToArray();
    Console.WriteLine($"Runtime {Environment.Version}, {inputs.Length} explicit inputs, {rounds} measured rounds");
    Measure("compile:inputs", false, inputs);
    return;
}
var paths = Directory.GetDirectories("tests/corpus").Order(StringComparer.Ordinal)
    .Where(dir => File.Exists(Path.Combine(dir, "case.txt")))
    .Select(dir =>
    {
        var name = File.ReadLines(Path.Combine(dir, "case.txt"))
            .FirstOrDefault(line => line.StartsWith("assembly:", StringComparison.Ordinal))?[9..].Trim();
        return Path.GetFullPath(Path.Combine(dir, "bin/Release/net11.0", name ?? Path.GetFileName(dir) + ".dll"));
    }).ToArray();
if (paths.Length == 0) throw new InvalidOperationException("No corpus found.");
Console.WriteLine($"Runtime {Environment.Version}, {paths.Length} inputs, {rounds} measured rounds");
Measure("scan:greetings", true, [paths.Single(p => Path.GetFileName(p) == "Greetings.dll")]);
Measure("compile:greetings", false, [paths.Single(p => Path.GetFileName(p) == "Greetings.dll")]);
Measure("compile:all", false, paths);

void Measure(string label, bool scanOnly, string[] inputs)
{
    var elapsed = new List<double>();
    var bytes = new List<long>();
    long jsBytes = 0;
    string? expected = null;
    for (int pass = -2; pass < rounds; pass++)
    {
        var output = new List<string>();
        var before = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        foreach (var input in inputs)
        {
            using var set = AssemblySet.Open(input, [Path.GetDirectoryName(input)!, AssemblySet.FrameworkDirectory]);
            if (scanOnly)
            {
                var formatter = new TypeNameFormatter(set);
                var diagnostics = new List<Diagnostic>();
                var table = BindingScanner.LoadAndScan(set, BindingTable.Default, formatter, diagnostics);
                var modules = ModuleScanner.Scan(set, formatter, diagnostics);
                if (diagnostics.Count > 0) throw new InvalidOperationException(string.Join("\n", diagnostics));
                output.AddRange(table.Entries.Select(e => e.FullSignature));
                output.AddRange(table.ExtraRuntimeTypes);
                output.AddRange(modules.Select(m => m.OutputPath));
            }
            else
            {
                var result = SharpJsCompiler.Compile(set);
                if (!result.Success) throw new InvalidOperationException(string.Join("\n", result.Diagnostics));
                foreach (var file in result.Files)
                {
                    output.Add(file.RelativePath);
                    output.Add(file.Content);
                }
            }
        }
        var ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        if (pass == -2) Console.WriteLine($"{label} first={ms:F3}ms allocated={allocated}");
        if (!scanOnly && expected is null)
        {
            // The compilation output alternates relative paths and file contents.
            for (int i = 0; i < output.Count; i += 2)
                if (Path.GetExtension(output[i]) is ".js" or ".mjs")
                    jsBytes += Encoding.UTF8.GetByteCount(output[i + 1]);
        }
        var digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\0', output))));
        expected ??= digest;
        if (digest != expected) throw new InvalidOperationException($"Non-deterministic {label} output");
        if (pass < 0) continue;
        elapsed.Add(ms);
        bytes.Add(allocated);
    }
    elapsed.Sort();
    bytes.Sort();
    var size = scanOnly ? "" : $" jsBytes={jsBytes}";
    using var process = Process.GetCurrentProcess();
    Console.WriteLine($"{label} median={elapsed[rounds / 2]:F3}ms min={elapsed[0]:F3}ms max={elapsed[^1]:F3}ms allocated={bytes[rounds / 2]} peakWorkingSet={process.PeakWorkingSet64}{size} sha256={expected}");
}
