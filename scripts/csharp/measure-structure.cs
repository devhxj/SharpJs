#!/usr/bin/env dotnet
#:include ../../tests/Infrastructure/TestRuntime.cs
#:project ../../src/SharpJs.Compiler/SharpJs.Compiler.csproj
#:include ToolingContract.cs
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Globalization;
using SharpJs.Compiler;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Tooling;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
int rounds = args.Length == 0 ? 31 : int.Parse(args[0]);
if (rounds < 1) throw new ArgumentOutOfRangeException(nameof(rounds));
// Measure separately from the uninstrumented compiler benchmark.
var stages = new Dictionary<string, double>();
using var listener = new MeterListener();
listener.InstrumentPublished = (instrument, sink) =>
{
    if (instrument.Meter.Name == "SharpJs.Compiler.ILAst" && instrument.Name == "sharpjs.stage.duration")
        sink.EnableMeasurementEvents(instrument);
};
listener.SetMeasurementEventCallback<double>((_, value, tags, _) =>
{
    var stage = (string)tags[0].Value!;
    stages[stage] = stages.GetValueOrDefault(stage) + value;
});
listener.Start();
var timings = new Dictionary<string, List<double>>();
var dll = Path.GetFullPath(args.Length > 1
    ? args[1]
    : ToolingContract.Corpus.LocateCaseAssembly("readable-structures")
        ?? throw new FileNotFoundException("readable-structures: build the corpus first; no assembly under bin/Release."));
using var set = AssemblySet.Open(dll, SharpJs.Tests.TestRuntime.SearchDirectories(dll));
for (int i = -2; i < rounds; i++)
{
    stages.Clear();
    var result = SharpJsCompiler.Compile(set);
    if (!result.Success || stages.Count == 0) throw new InvalidOperationException(string.Join("\n", result.Diagnostics));
    if (i < 0) continue;
    foreach (var (name, value) in stages)
    {
        if (!timings.TryGetValue(name, out var list)) timings[name] = list = [];
        list.Add(value);
    }
    if (i != 0) continue;
    var methods = result.MethodTranslations.Where(t => t.Assembly == "ReadableStructures").ToArray();
    Console.WriteLine($"methods={methods.Length} maxRevisited={methods.Max(m => m.Revisited)} " +
        $"spills={methods.Sum(m => m.Spills)} iterationBindings={methods.Sum(m => m.IterationBindings)}");
    foreach (var group in methods.SelectMany(m => m.Decisions).GroupBy(d => d).OrderBy(g => g.Key, StringComparer.Ordinal))
        Console.WriteLine($"{group.Key} count={group.Count()}");
    foreach (var item in methods.Where(m => !m.Structured)) Console.WriteLine($"{item.Method} {item.FallbackReason}");
}
foreach (var (name, ms) in timings.Select(t => (t.Key, t.Value.Order().ElementAt(rounds / 2))).OrderByDescending(t => t.Item2))
    Console.WriteLine($"{name} median={ms:F3}ms");
