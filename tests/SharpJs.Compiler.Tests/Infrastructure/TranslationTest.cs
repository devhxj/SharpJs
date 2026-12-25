using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests.Infrastructure;

/// <summary>Roslyn supplies a Release implementation assembly. Only the tests depend on it.</summary>
public abstract class TranslationTest
{
    private static readonly Lazy<MetadataReference[]> References = new(() =>
    {
        var paths = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Where(p => Path.GetDirectoryName(p) == Path.TrimEndingDirectorySeparator(AssemblySet.FrameworkDirectory))
            .Append(typeof(Web.ESModuleAttribute).Assembly.Location)
            .Append(typeof(Runtime.RuntimeModule).Assembly.Location)
            .Distinct(StringComparer.Ordinal);
        return paths.Select(p => (MetadataReference)MetadataReference.CreateFromFile(p)).ToArray();
    });

    protected static string CompileAndEmit(string code, string modulePath) =>
        CompileAndEmitAll(code)[modulePath];

    protected static IReadOnlyDictionary<string, string> CompileAndEmitAll(string code)
    {
        var result = Compile(code);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result.Files.ToDictionary(f => f.RelativePath, f => f.Content, StringComparer.Ordinal);
    }

    protected static CompilationResult Compile(string code, string? bindingPath = null)
    {
        var directory = Directory.CreateTempSubdirectory("sharpjs-translation-");
        try
        {
            var path = Path.Combine(directory.FullName, "Example.dll");
            EmitAssembly(path, code);
            using var set = AssemblySet.Open(path, [directory.FullName, AssemblySet.FrameworkDirectory]);
            return SharpJsCompiler.Compile(set, extraBindingAssemblyPaths: bindingPath is null ? null : [bindingPath]);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    protected static void EmitAssembly(string path, params string[] sources) => EmitAssembly(path, false, sources);

    protected static void EmitAssembly(string path, bool symbols, params string[] sources)
    {
        var trees = sources.Select((source, index) => CSharpSyntaxTree.ParseText(source,
            new CSharpParseOptions(LanguageVersion.CSharp15), path: $"Example{index}.cs", encoding: System.Text.Encoding.UTF8));
        var compilation = CSharpCompilation.Create(Path.GetFileNameWithoutExtension(path), trees,
            References.Value, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
                optimizationLevel: OptimizationLevel.Release, deterministic: true, allowUnsafe: true));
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
