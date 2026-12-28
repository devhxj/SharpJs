using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests.Infrastructure;

/// <summary>Roslyn supplies a Release implementation assembly. Only the tests depend on it.</summary>
public abstract class TranslationTest
{
    /// <summary>每次执行使用独立目录，防止 Node 的模块缓存让不同优化配置共享已加载的模块。</summary>
    protected static async Task Execute(DirectoryInfo dir, CompilationResult result, string code)
    {
        var output = dir.CreateSubdirectory(Guid.NewGuid().ToString("N"));
        result.WriteTo(output.FullName);
        var check = Path.Combine(output.FullName, "check.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(check, code, token);
        var run = await NodeHostClient.RunFileAsync(check, cancellationToken: token);
        Assert.True(run.ExitCode == 0, run.Stderr);
    }

    protected static string CompileAndEmit(string code, string modulePath) =>
        CompileAndEmitAll(code)[modulePath];

    protected static IReadOnlyDictionary<string, string> CompileAndEmitAll(string code)
    {
        var result = Compile(code);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result.Files.ToDictionary(f => f.RelativePath, f => f.Content, StringComparer.Ordinal);
    }

    protected static CompilationResult Compile(string code) =>
        CompileApplication(code, set => SharpJsCompiler.Compile(set));

    internal static CompilationResult CompileApplication(string code, Func<AssemblySet, CompilationResult> compile)
    {
        var directory = Directory.CreateTempSubdirectory("sharpjs-translation-");
        try
        {
            var path = Path.Combine(directory.FullName, "Example.dll");
            EmitAssembly(path, code);
            using var set = AssemblySet.Open(path, [directory.FullName, AssemblySet.FrameworkDirectory]);
            return compile(set);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    protected internal static void EmitAssembly(string path, params string[] sources) => EmitAssembly(path, false, sources);

    protected static void EmitAssembly(string path, bool symbols, params string[] sources) =>
        EmitAssembly(path, symbols, [], sources);

    /// <summary>额外引用允许用 extern alias 区分同名类型，保留真实的跨程序集 MemberRef。</summary>
    protected internal static CSharpCompilation CreateCompilation(string name, MetadataReference[] references, params string[] sources)
    {
        var trees = sources.Select((source, index) => CSharpSyntaxTree.ParseText(source,
            new CSharpParseOptions(LanguageVersion.CSharp15), path: $"Example{index}.cs", encoding: System.Text.Encoding.UTF8));
        return CSharpCompilation.Create(name, trees,
            SharpJs.Tests.ApplicationReferences.Default.Concat(references), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
                optimizationLevel: OptimizationLevel.Release, deterministic: true, allowUnsafe: true));
    }

    protected static void EmitAssembly(string path, bool symbols, MetadataReference[] references, params string[] sources)
    {
        var compilation = CreateCompilation(Path.GetFileNameWithoutExtension(path), references, sources);
        using var output = File.Create(path);
        using var pdb = symbols ? File.Create(Path.ChangeExtension(path, ".pdb")) : null;
        var result = compilation.Emit(output, pdb, options: symbols ? new Microsoft.CodeAnalysis.Emit.EmitOptions(
            debugInformationFormat: Microsoft.CodeAnalysis.Emit.DebugInformationFormat.PortablePdb,
            pdbFilePath: Path.ChangeExtension(path, ".pdb")) : null);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
    }

    protected static void AssertScriptEqual(string expected, string actual) =>
        Assert.Equal(expected.ReplaceLineEndings("\n"), actual.ReplaceLineEndings("\n"));

    protected static void AssertDiagnostic(string code, string id)
    {
        var result = Compile(code);
        Assert.False(result.Success);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == id && d.Severity == Diagnostics.DiagnosticSeverity.Error);
    }
}
