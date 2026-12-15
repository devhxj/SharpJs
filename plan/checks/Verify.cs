#!/usr/bin/env dotnet
#:property LangVersion=15.0
#:property PublishAot=false
#nullable enable
using System.Diagnostics;
using System.Text.RegularExpressions;

const string checks = "plan/checks";
if (!File.Exists($"{checks}/GraphProbe/GraphProbe.csproj"))
{
    Console.Error.WriteLine("Run Verify.cs from the Disguiser repository root.");
    return 2;
}

string localTool = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "disguiser", "lean-4.8.0", "bin", OperatingSystem.IsWindows() ? "lean.exe" : "lean");
var lean = Environment.GetEnvironmentVariable("LEAN") ?? (File.Exists(localTool) ? localTool : "lean");
var temp = Directory.CreateTempSubdirectory("disguiser-proofs-");
try
{
    await Run("dotnet", "--version");
    await Run(lean, "--version");
    foreach (string project in new[] { "SyntaxCases", "GraphCases", "GraphProbe" })
    {
        await Run("dotnet", "build", $"{checks}/{project}", "-c", "Release", "-warnaserror");
    }
    await Run("dotnet", "run", "--project", $"{checks}/SyntaxCases", "-c", "Release", "--no-build");
    foreach (var (project, mode) in new[] { ("SyntaxCases", "--syntax"), ("GraphCases", "--check") })
    {
        await Run("dotnet", "run", "--project", $"{checks}/GraphProbe", "-c", "Release", "--no-build",
            "--", $"{checks}/{project}/{project}.csproj", mode);
    }
    foreach (string file in new[] { "ModelCheck", "TraceCheck" })
    {
        await Run("dotnet", "run", "--file", $"{checks}/{file}.cs", "-c", "Release");
    }
    await Run("dotnet", "run", "--file", $"{checks}/TraceCheck.cs", "-c", "Release", "--no-build",
        "--", $"{checks}/Traces/escaped-cycle.trace");

    int total = 0;
    foreach (var (name, count) in new[] { ("HeapCut", 6), ("PointsTo", 5), ("CallSummary", 6),
        ("Cleanup", 6), ("Filter", 4), ("Rethrow", 8), ("Implicit", 7), ("Resume", 18), ("Instance", 6) })
    {
        string source = $"{checks}/{name}.lean";
        var declarations = Regex.Matches(File.ReadAllText(source), @"(?m)^theorem (\w+)")
            .Select(match => match.Groups[1].Value).ToArray();
        string output = await Run(lean, $"--root={checks}", "-o", Path.Combine(temp.FullName, name + ".olean"), source);
        if (declarations.Length != count || output.Contains("depends on axioms", StringComparison.Ordinal) ||
            declarations.Any(id => !output.Contains($"'{name}.{id}' does not depend on any axioms", StringComparison.Ordinal)))
        {
            throw new InvalidOperationException($"Missing or untrusted proof in {source}");
        }
        total += count;
    }
    Console.WriteLine($"Preflight PASS: {total} axiom-free theorems. Native execution and GC audit pending.");
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
finally
{
    temp.Delete(recursive: true);
}

async Task<string> Run(string program, params string[] arguments)
{
    var info = new ProcessStartInfo(program) { RedirectStandardOutput = true, UseShellExecute = false };
    foreach (string arg in arguments)
    {
        info.ArgumentList.Add(arg);
    }
    if (program == lean)
    {
        info.Environment["LEAN_PATH"] = temp.FullName;
    }
    using var process = Process.Start(info) ?? throw new InvalidOperationException($"Could not start {program}");
    string output = await process.StandardOutput.ReadToEndAsync();
    await process.WaitForExitAsync();
    Console.Write(output);
    if (process.ExitCode != 0)
    {
        throw new InvalidOperationException($"{program} {string.Join(" ", arguments)} exited with {process.ExitCode}");
    }
    return output;
}
