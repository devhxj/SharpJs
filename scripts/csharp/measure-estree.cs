#:project ../../src/SharpJs.Compiler/SharpJs.Compiler.csproj
#:property PublishAot=false

using System.Diagnostics;
using System.Text.Json;
using Acornima.Ast;
using SharpJs.Compiler;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

// Capture method identity before module wrapping and name mangling. Count
// local functions under their own token, never as part of the outer body.
var rows = new List<(MethodTranslation Method, Shape Shape)>();
using var subscriptions = new MethodObserver(rows);
using var discovery = DiagnosticListener.AllListeners.Subscribe(subscriptions);
var inputs = args.Length == 0 ? Directory.GetFiles("tests/corpus", "case.txt", SearchOption.AllDirectories)
    .Order(StringComparer.Ordinal).Select(path =>
    {
        string directory = Path.GetDirectoryName(path)!;
        string? dll = File.ReadLines(path).FirstOrDefault(l => l.StartsWith("assembly:", StringComparison.Ordinal))?[9..].Trim();
        return Path.Combine(directory, "bin/Release/net11.0", dll ?? Path.GetFileName(directory) + ".dll");
    }) : args.AsEnumerable();
int total = 0;
foreach (var path in inputs)
{
    rows.Clear();
    string dll = Path.GetFullPath(path);
    using var set = AssemblySet.Open(dll, [Path.GetDirectoryName(dll)!, AssemblySet.FrameworkDirectory]);
    var result = SharpJsCompiler.Compile(set);
    if (!result.Success) throw new InvalidDataException(string.Join("\n", result.Diagnostics));
    if (!result.MethodTranslations.SequenceEqual(rows.Select(r => r.Method)))
        throw new InvalidDataException($"Missing or misordered method body in {path}");
    foreach (var (method, shape) in rows)
    {
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            Input = Path.GetFileName(dll), method.Assembly, method.Token, method.Instantiation, method.Method,
            method.Provider, method.EngineVersion, method.Profile, method.Structured, method.FallbackReason, method.Offset,
            method.Blocks, method.Spills, method.Decisions, method.Warnings, method.VisitedNodes, shape
        }));
        total++;
    }
}
if (total == 0) throw new InvalidDataException("No method bodies observed.");

sealed class MethodObserver(List<(MethodTranslation, Shape)> rows) :
    IObserver<DiagnosticListener>, IObserver<KeyValuePair<string, object?>>, IDisposable
{
    private IDisposable? subscription;
    public void OnNext(DiagnosticListener listener)
    {
        if (listener.Name == "SharpJs.Compiler.ESTree") subscription = listener.Subscribe(this);
    }
    public void OnNext(KeyValuePair<string, object?> item)
    {
        if (item.Key == "MethodBody" && item.Value is ValueTuple<MethodTranslation, FunctionBody> pair)
            rows.Add((pair.Item1, Shape.Measure(pair.Item2)));
    }
    public void OnError(Exception error) => throw error;
    public void OnCompleted() { }
    public void Dispose() => subscription?.Dispose();
}

sealed record Shape(int Slots, int Dispatchers, int Labels, int LabelDepth, int Clones, int NestedClones)
{
    public static Shape Measure(FunctionBody root)
    {
        int slots = 0, dispatchers = 0, labels = 0, maxDepth = 0, clones = 0, nested = 0;
        Visit(root, 0);
        return new(slots, dispatchers, labels, maxDepth, clones, nested);

        void Visit(Node node, int depth)
        {
            if (node is FunctionDeclaration) return;
            if (node is VariableDeclarator { Id: Identifier id } && id.Name.StartsWith('s') &&
                int.TryParse(id.Name.AsSpan(1), out _)) slots++;
            if (node is SwitchStatement { Discriminant: Identifier { Name: var state } } &&
                (state == "$pc" || state.StartsWith("$pc", StringComparison.Ordinal) &&
                    int.TryParse(state.AsSpan(3), out _))) dispatchers++;
            if (node is LabeledStatement { Label.Name: ['$', ..] })
            {
                labels++;
                maxDepth = Math.Max(maxDepth, ++depth);
            }
            if (node is CallExpression { Callee: Identifier { Name: "Clone" } } call)
            {
                clones++;
                if (call.Arguments is [CallExpression { Callee: Identifier { Name: "Clone" } }, ..]) nested++;
            }
            foreach (var child in node.ChildNodes) Visit(child, depth);
        }
    }
}
