#!/usr/bin/env dotnet
#:project ../../src/SharpJs.Compiler/SharpJs.Compiler.csproj
#:include ToolingContract.cs
#:property PublishAot=false

using System.Text.Json;
using ICSharpCode.Decompiler.IL;
using SharpJs.Tooling;

// Count accepted visitors, never raw descendants in ignored/rejected plans.
if (args.Length == 0) throw new ArgumentException("Pass the JSONL from measure-estree.cs.");
var valid = typeof(ILInstruction).Assembly.GetTypes()
    .Where(t => !t.IsAbstract && t.IsSubclassOf(typeof(ILInstruction)) && t.Namespace == typeof(ILInstruction).Namespace)
    .Select(t => t.Name).ToHashSet(StringComparer.Ordinal);
if (!valid.Remove(nameof(InvalidExpression)) || !valid.Remove(nameof(InvalidBranch)) ||
    valid.Count != ToolingContract.Gates.ILSpyInstructionCount)
    throw new InvalidDataException("Review the ILSpy surface and the baselines in tests/SharpJs.Compiler.Tests/ILAst/*.tsv.");
var examples = new SortedDictionary<string, string>(StringComparer.Ordinal);
int count = 0;
var tests = args is [.., "--tests", _] ? args[^1] : null;
foreach (string input in tests == null ? args : args[..^2])
foreach (string line in File.ReadLines(input))
{
    using var row = JsonDocument.Parse(line);
    var item = row.RootElement;
    var shape = item.GetProperty("shape");
    var name = item.GetProperty("Assembly").GetString() + "/" + item.GetProperty("Method").GetString();
    if (!item.GetProperty("Structured").GetBoolean() || item.GetProperty("Provider").GetString() != ToolingContract.Provider ||
        item.GetProperty("Profile").GetString() != ToolingContract.ExecutionProfile ||
        shape.GetProperty("Slots").GetInt32() != 0 || shape.GetProperty("Dispatchers").GetInt32() != 0)
        throw new InvalidDataException("Unstructured output for " + name);
    var visits = item.GetProperty("VisitedNodes").EnumerateArray().Select(n => n.GetString()!).ToArray();
    if (!visits.Contains(nameof(ILFunction))) throw new InvalidDataException("Missing translated root for " + name);
    foreach (string node in visits)
    {
        if (!valid.Contains(node)) throw new InvalidDataException($"Unexpected {node} for {name}");
        examples.TryAdd(node, name);
    }
    count++;
}
var required = new[]
{
    nameof(IfInstruction), nameof(BinaryNumericInstruction), nameof(Comp), nameof(Branch), nameof(SwitchInstruction),
    nameof(SwitchSection), nameof(StringToInt), nameof(LdElema), nameof(LdElemaInlineArray), nameof(LdTypeToken),
    nameof(LdcDecimal), nameof(LockInstruction), nameof(UsingInstruction), nameof(TryCatchHandler), nameof(TryFinally),
    nameof(Await), nameof(YieldReturn), nameof(DeconstructInstruction), nameof(MatchInstruction), nameof(LdVirtDelegate)
};
if (count == 0) throw new InvalidDataException("No corpus translations.");
Console.WriteLine($"{count} translated bodies, {examples.Count}/{valid.Count} node kinds observed in corpus");
var missing = required.Except(examples.Keys).ToList();
if (tests != null)
{
    var observed = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(tests))!;
    foreach (var (node, name) in observed)
    {
        if (!valid.Contains(node) || string.IsNullOrWhiteSpace(name)) throw new InvalidDataException(node);
        examples.TryAdd(node, "test: " + name);
    }
    missing.AddRange(valid.Except(examples.Keys));
    Console.WriteLine($"Combined visits: {examples.Count}/{valid.Count} valid ILSpy node kinds");
}
foreach (var (node, name) in examples) Console.WriteLine($"{node}\t{name}");
Console.WriteLine("Not observed in these inputs: " + string.Join(", ", valid.Except(examples.Keys).Order(StringComparer.Ordinal)));
if (missing.Count != 0) throw new InvalidDataException("Missing required coverage for " + string.Join(", ", missing));
