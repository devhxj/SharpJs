using System.Diagnostics;
using System.Text.Json;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using Xunit;

[assembly: AssemblyFixture(typeof(SharpJs.Compiler.Tests.Infrastructure.TranslationEvidence))]

namespace SharpJs.Compiler.Tests.Infrastructure;

/// <summary>Collect actual visits from completed ESTree bodies, including hand-assembled CIL fixtures.</summary>
public sealed class TranslationEvidence : IObserver<DiagnosticListener>,
    IObserver<KeyValuePair<string, object?>>, IDisposable
{
    private readonly string? path = Environment.GetEnvironmentVariable("SHARPJS_VISITS");
    private readonly IDisposable? discovery;
    private IDisposable? subscription;
    private readonly SortedDictionary<string, string> examples = new(StringComparer.Ordinal);

    public TranslationEvidence()
    {
        if (!string.IsNullOrWhiteSpace(path))
            discovery = DiagnosticListener.AllListeners.Subscribe(this);
    }

    public void OnNext(DiagnosticListener listener)
    {
        if (listener.Name == "SharpJs.Compiler.ESTree") subscription = listener.Subscribe(this);
    }

    public void OnNext(KeyValuePair<string, object?> item)
    {
        if (item.Key != "MethodBody" || item.Value is not ValueTuple<MethodTranslation, FunctionBody> pair) return;
        var method = pair.Item1;
        if (!method.Structured || method.Provider != "ILSpy") return;
        var name = method.Assembly + "/" + method.Method;
        lock (examples)
        {
            foreach (string node in method.VisitedNodes)
                if (!examples.TryGetValue(node, out var previous) || string.CompareOrdinal(name, previous) < 0)
                    examples[node] = name;
        }
    }

    public void OnError(Exception error) => throw error;
    public void OnCompleted() { }

    public void Dispose()
    {
        discovery?.Dispose();
        subscription?.Dispose();
        if (string.IsNullOrWhiteSpace(path)) return;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, JsonSerializer.Serialize(examples));
    }
}
