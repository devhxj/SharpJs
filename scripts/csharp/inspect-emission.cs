#!/usr/bin/env dotnet
#:project ../../src/SharpJs.Compiler/SharpJs.Compiler.csproj
#:include ToolingContract.cs
using System.Text;
using System.Text.Json;
using Acornima;
using Acornima.Ast;
using SharpJs.Tooling;

// Inspect the two differential runs. Generated entry shims for the runner are not compiler output.
var plain = args.Length >= 1 ? args[0] : ToolingContract.DifferentialPaths.SharpJs;
var mapped = args.Length >= 2 ? args[1] : ToolingContract.DifferentialPaths.MappedSharpJs;
var modules = Modules(plain);
if (modules.Count == 0 || !modules.SetEquals(Modules(mapped)))
    throw new InvalidDataException("Build both differential outputs from the same input set.");

var parser = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 });
long bytes = 0;
int clones = 0, nullChecks = 0;
int dispatchers = 0, exceptionDispatchers = 0, slots = 0, maps = 0;
foreach (var path in modules.Order(StringComparer.Ordinal))
{
    var input = File.ReadAllBytes(Path.Combine(plain, path));
    bytes += input.Length;
    var script = Encoding.UTF8.GetString(input);
    var stack = new Stack<Node>();
    stack.Push(parser.ParseModule(script));
    while (stack.TryPop(out var node))
    {
        if (node is CallExpression { Callee: Identifier helper })
        {
            if (helper.Name == "Clone") clones++;
            if (helper.Name == "EnsureNotNull") nullChecks++;
        }
        if (node is SwitchStatement { Discriminant: Identifier { Name: var state } } &&
            (state == "$pc" || state.StartsWith("$pc", StringComparison.Ordinal) &&
                int.TryParse(state.AsSpan(3), out _))) dispatchers++;
        if (node is TryStatement { Block.Body: [SwitchStatement { Discriminant: Identifier { Name: "$pc" } }] })
            exceptionDispatchers++;
        if (node is VariableDeclarator { Id: Identifier id } && id.Name.Length > 1 &&
            id.Name[0] == 's' && int.TryParse(id.Name.AsSpan(1), out _)) slots++;
        foreach (var child in node.ChildNodes) stack.Push(child);
    }

    var counterpart = Path.Combine(mapped, path);
    var annotated = File.ReadAllBytes(counterpart);
    var expected = input;
    if (File.Exists(counterpart + ".map"))
    {
        using var json = JsonDocument.Parse(File.ReadAllBytes(counterpart + ".map"));
        var map = json.RootElement;
        if (map.GetProperty("version").GetInt32() != 3 ||
            map.GetProperty("file").GetString() != Path.GetFileName(path) ||
            map.GetProperty("sources").GetArrayLength() == 0 ||
            string.IsNullOrEmpty(map.GetProperty("mappings").GetString()))
            throw new InvalidDataException($"Invalid map for {path}");
        var trailer = "//# sourceMappingURL=" + Uri.EscapeDataString(Path.GetFileName(path)) + ".map\n";
        expected = [.. input, .. Encoding.UTF8.GetBytes(trailer)];
        maps++;
    }
    if (!annotated.AsSpan().SequenceEqual(expected))
        throw new InvalidDataException($"Mapped JS differs from default JS in {path}");
}
if (maps == 0 || Directory.GetFiles(mapped, "*.map", SearchOption.AllDirectories).Length != maps)
    throw new InvalidDataException("Missing or unpaired maps.");
Console.WriteLine($"modules={modules.Count} bytes={bytes} dispatchers={dispatchers} " +
    $"exceptionDispatchers={exceptionDispatchers} otherDispatchers={dispatchers - exceptionDispatchers} slotDecls={slots} maps={maps} cloneCalls={clones} nullCheckCalls={nullChecks}");

if (dispatchers != 0 || slots != 0)
    throw new InvalidDataException("Unexpected dispatcher or typed stack variable in the ordinary corpus.");

static HashSet<string> Modules(string root) => Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
    .Where(path => Path.GetExtension(path) is ".js" or ".mjs" && Path.GetFileName(path) != "__runner.mjs")
    .Select(path => Path.GetRelativePath(root, path)).ToHashSet(StringComparer.Ordinal);
