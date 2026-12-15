#!/usr/bin/env dotnet
#:property LangVersion=15.0
#:property PublishAot=false
#:include TraceVerifier.cs
#nullable enable
using static GraphProbe.TraceVerifier;

if (args is [var path])
{
    try
    {
        var result = Verify(File.ReadLines(path));
        Console.WriteLine($"Trace PASS: allocations={result.Allocations}, batches={result.Batches}, peak={result.Peak} bytes");
    }
    catch (Exception error) when (error is InvalidDataException or IOException or OverflowException)
    {
        Console.Error.WriteLine(error.Message);
        Environment.ExitCode = 1;
    }
    return;
}
if (args.Length != 0)
{
    throw new ArgumentException("TraceCheck.cs [trace-file]");
}

// Counterexamples exercise the checker independently of any compiler.
string[] valid =
[
    "alloc a 16", "root local a", "edge a Next a", "root saved a",
    "root local -", "read a", "check 0", "root saved -", "free exit a", "end"
];
if (Verify(valid) != (1, 1, 16L, 1, 0L))
{
    throw new InvalidOperationException("Bad cycle accounting");
}
foreach (int rounds in new[] { 10, 100, 1000 })
{
    var trace = new List<string> { "alloc holder 8", "root cache holder" };
    for (int i = 0; i < rounds; i++)
    {
        trace.AddRange([$"alloc a{i} 16", $"alloc b{i} 16", $"edge holder Item a{i}",
            $"edge a{i} Next b{i}", $"edge b{i} Next a{i}", "check 0", "edge holder Item -",
            $"free round{i} a{i} b{i}", "check 0"]);
    }
    trace.AddRange(["root cache -", "free final holder", "end"]);
    if (Verify(trace) != (1 + 2 * rounds, rounds + 1, 40L, 3, 0L))
    {
        throw new InvalidOperationException("Unexpected retained allocation");
    }
}

(string Reason, string[] Events)[] failures =
[
    ("root", ["alloc x 8", "root result x", "free exit x"]),
    ("incoming", ["alloc x 8", "alloc y 8", "edge x Next y", "free exit y"]),
    ("not-live", ["alloc x 8", "free one x", "free two x"]),
    ("not-live", ["alloc x 8", "free one x", "read x"]),
    ("duplicate", ["alloc x 8", "free one x x"]),
    ("reuse", ["alloc x 8", "free one x", "alloc x 8"]),
    ("retention", ["alloc x 8", "edge x Next x", "check 0"]),
    ("unfinished", ["alloc x 8", "end"]),
    ("truncated", ["alloc x 8", "free exit x"]),
    ("after-end", ["alloc x 8", "free exit x", "end", "read x"]),
    ("format", ["alloc x -1"])
];
foreach (var (reason, events) in failures)
{
    try
    {
        Verify(events);
    }
    catch (InvalidDataException error) when (error.Message.EndsWith(" " + reason, StringComparison.Ordinal))
    {
        continue;
    }
    throw new InvalidOperationException($"Expected rejection for {reason}");
}
Console.WriteLine($"Trace checker PASS: synthetic cycles, 10/100/1000 rounds, {failures.Length} negative cases");
