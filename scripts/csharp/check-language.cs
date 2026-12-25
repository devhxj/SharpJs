#:project ../../src/SharpJs.Compiler/SharpJs.Compiler.csproj
#:project ../../src/SharpJs.NodeHost/SharpJs.NodeHost.csproj
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
#:property CETCompat=false

using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Acornima.Ast;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SharpJs.Compiler;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;

const string root = "tests/conformance/language";
var manifest = File.ReadAllLines(Path.Combine(root, "cases.txt"));
var sources = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)
    .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/')).Order(StringComparer.Ordinal).ToArray();
if (!sources.SequenceEqual(manifest) || sources.Count(p => p.StartsWith("audit/", StringComparison.Ordinal)) != 96 ||
    sources.Count(p => !p.StartsWith("audit/", StringComparison.Ordinal) && !p.StartsWith("m13-", StringComparison.Ordinal)) != 111 ||
    sources.Select(Path.GetFileNameWithoutExtension).Distinct(StringComparer.OrdinalIgnoreCase).Count() != sources.Length)
    throw new InvalidDataException("Review cases.txt and ensure each language case has a unique assembly name.");
int[] inputs = [-1, 0, 3];
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
    .Where(p => Path.GetDirectoryName(p) == Path.TrimEndingDirectorySeparator(AssemblySet.FrameworkDirectory))
    .Append(typeof(SharpJs.Web.ESModuleAttribute).Assembly.Location)
    .Distinct(StringComparer.Ordinal).Select(p => MetadataReference.CreateFromFile(p)).ToArray();
var options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
    optimizationLevel: OptimizationLevel.Release, deterministic: true, allowUnsafe: true);
var language = new CSharpParseOptions(LanguageVersion.CSharp15);
var output = args switch
{
    [] => Directory.CreateTempSubdirectory("sharpjs-language-"),
    ["--out", var path] => Directory.CreateDirectory(path),
    _ => throw new ArgumentException("Expected [--out DIR].")
};
var reports = new List<Report>();
var parser = new Acornima.Parser(new Acornima.ParserOptions { EcmaVersion = Acornima.EcmaVersion.ES2022 });
try
{
    foreach (var relative in sources)
    {
        var path = Path.Combine(root, relative);
        var name = Path.GetFileNameWithoutExtension(path);
        var area = relative[..relative.LastIndexOf('/')];
        var folder = output.CreateSubdirectory(name).FullName;
        var phase = "input";
        var emitted = false;
        try
        {
            var source = CSharpSyntaxTree.ParseText(File.ReadAllText(path), language, name + ".cs", Encoding.UTF8);
            var compilation = CSharpCompilation.Create(name, [source], references, options);
            var dll = Path.Combine(folder, name + ".dll");
            using (var stream = File.Create(dll))
            {
                var built = compilation.Emit(stream);
                if (!built.Success) throw new InvalidDataException(string.Join("\n", built.Diagnostics));
            }
            phase = "coreclr";
            var entry = Assembly.Load(File.ReadAllBytes(dll)).GetType("Entry", throwOnError: true)!
                .GetMethod("Run", BindingFlags.Static | BindingFlags.Public, [typeof(int)])
                ?? throw new MissingMethodException("Entry.Run(int)");
            var expected = new List<object>();
            foreach (int x in inputs)
            {
                var value = entry.Invoke(null, [x]);
                expected.Add(value switch
                {
                    int n => n,
                    Task<int> task => await task,
                    ValueTask<int> task => await task,
                    IEnumerable<int> items => items.ToArray(),
                    IEnumerable<string> items => items.ToArray(),
                    _ => throw new InvalidDataException($"Unexpected return from {entry}")
                });
            }
            phase = "compile";
            using var set = AssemblySet.Open(dll, [folder, AssemblySet.FrameworkDirectory]);
            var result = SharpJsCompiler.Compile(set);
            if (!result.Success)
            {
                if (result.Files.Length != 0) throw new InvalidDataException("Diagnostic with partial outputs.");
                reports.Add(new(area, name, false, "diagnostic", string.Join(" | ", result.Diagnostics)));
                continue;
            }
            emitted = true;
            phase = "structure";
            if (!result.MethodTranslations.Any(m => m.Assembly == name))
                throw new InvalidDataException($"Missing method translations for {name}.");
            foreach (var m in result.MethodTranslations)
                if (!m.Structured || m.Provider != "ILSpy" || m.Profile != "ilspy-estree-v3" ||
                    m.FallbackReason != null || !m.VisitedNodes.Contains("ILFunction"))
                    throw new InvalidDataException($"{m.Method} {m.Profile} {m.FallbackReason} {string.Join(" ", m.Decisions)}");
            foreach (var file in result.Files)
                if (Path.GetExtension(file.RelativePath) is ".js" or ".mjs")
                    CheckStructure(parser.ParseModule(file.Content), file.RelativePath);
            result.WriteTo(folder);
            phase = "determinism";
            using (var second = AssemblySet.Open(dll, [folder, AssemblySet.FrameworkDirectory]))
            {
                var again = SharpJsCompiler.Compile(second);
                if (!again.Success || !again.Files.Select(f => (f.RelativePath, f.Content))
                    .SequenceEqual(result.Files.Select(f => (f.RelativePath, f.Content))))
                    throw new InvalidDataException("Recompilation produced different output.");
            }
            phase = "runtime";
            var script = Path.Combine(folder, "compare.mjs");
            File.Copy(Path.Combine(root, "compare.mjs"), script, overwrite: true);
            await File.WriteAllTextAsync(Path.Combine(folder, "inputs.mjs"),
                $"export const inputs = {JsonSerializer.Serialize(inputs)};");
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var node = await NodeHostClient.RunFileAsync(script, cancellationToken: timeout.Token);
            if (node.ExitCode != 0) throw new InvalidOperationException(node.Stderr);
            var actual = JsonNode.Parse(node.Stdout) ?? throw new InvalidDataException("Empty JS output.");
            if (actual["error"] is { } error)
                reports.Add(new(area, name, true, actual["stage"]!.GetValue<string>(), error.GetValue<string>()));
            else if (!JsonNode.DeepEquals(JsonSerializer.SerializeToNode(expected), actual["outputs"]))
                reports.Add(new(area, name, true, "mismatch", $"CoreCLR {JsonSerializer.Serialize(expected)} JS {actual["outputs"]?.ToJsonString()}"));
            else reports.Add(new(area, name, true, "pass", ""));
        }
        catch (Exception error)
        {
            reports.Add(new(area, name, emitted, phase, error.ToString()));
        }
    }

    foreach (var row in reports.Where(r => r.Status != "pass"))
        Console.Error.WriteLine($"{row.Area}/{row.Name} {row.Status} {row.Detail.Split('\n')[0]}");
    foreach (var group in reports.GroupBy(r => r.Area)) Summarize(group.Key, group.ToArray());
    Summarize("Total", reports);
    if (args.Length != 0)
        File.WriteAllText(Path.Combine(output.FullName, "results.json"),
            JsonSerializer.Serialize(reports, new JsonSerializerOptions { WriteIndented = true }));
    return reports.All(r => r.Status == "pass") ? 0 : 1;
}
finally
{
    if (args.Length == 0) output.Delete(true);
}

static void CheckStructure(Node program, string path)
{
    var pending = new Stack<Node>();
    pending.Push(program);
    while (pending.TryPop(out var node))
    {
        if (node is VariableDeclarator { Id: Identifier { Name: var name } } &&
            name.StartsWith('s') && int.TryParse(name.AsSpan(1), out _))
            throw new InvalidDataException($"{path} contains a stack slot declaration {name}.");
        if (node is SwitchStatement { Discriminant: Identifier { Name: var state } } &&
            (state == "$pc" || state.StartsWith("$pc", StringComparison.Ordinal) && int.TryParse(state.AsSpan(3), out _)))
            throw new InvalidDataException($"{path} contains a program counter dispatcher.");
        foreach (var child in node.ChildNodes) pending.Push(child);
    }
}

static void Summarize(string area, IReadOnlyList<Report> results)
{
    var counts = results.GroupBy(r => r.Status).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => $"{g.Key}={g.Count()}");
    Console.WriteLine($"{area} compiled={results.Count(r => r.Compiled)}/{results.Count} " + string.Join(" ", counts));
}

sealed record Report(string Area, string Name, bool Compiled, string Status, string Detail);
