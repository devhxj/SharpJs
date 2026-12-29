using Acornima.Ast;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests.Infrastructure;

/// <summary>Roslyn supplies a Release implementation assembly. Only the tests depend on it.</summary>
public abstract class TranslationTest
{
    /// <summary>遍历最终 JS 的语法节点，避免字符串、注释和导入名被误计为实际调用。</summary>
    protected static IEnumerable<Node> Nodes(Node root)
    {
        foreach (var child in root.ChildNodes)
        {
            yield return child;
            foreach (var nested in Nodes(child)) yield return nested;
        }
    }

    protected static IEnumerable<CallExpression> Calls(Node root, string name) =>
        Nodes(root).Prepend(root).OfType<CallExpression>()
            .Where(c => c.Callee is Identifier id && id.Name == name);

    protected static IEnumerable<CallExpression> MemberCalls(Node root, string name) =>
        Nodes(root).Prepend(root).OfType<CallExpression>().Where(c =>
            c.Callee is MemberExpression { Property: Identifier id } && id.Name == name);

    protected static Module Parse(CompilationResult result, string path) =>
        new Acornima.Parser().ParseModule(Assert.Single(result.Files, file => file.RelativePath == path).Content);

    /// <summary>按声明模块和原导出名找局部标识符。同名导入的别名由本次模块图决定。</summary>
    protected static string ImportedName(Module module, string path, string export)
    {
        var declaration = Assert.Single(module.Body.OfType<ImportDeclaration>(), d => d.Source.Value == path);
        return Assert.Single(declaration.Specifiers.OfType<ImportSpecifier>(),
            s => s.Imported is Identifier id && id.Name == export).Local.Name;
    }

    /// <summary>编译与 CoreCLR 对照相同的语言样本，保留 PDB 以检查两种 Source Map 配置的结构。</summary>
    protected static CompilationResult CompileCase(DirectoryInfo dir, string name, bool optimize, bool maps,
        string category = "objects-members")
    {
        var path = Path.Combine(dir.FullName, name + ".dll");
        var source = Path.Combine(AppContext.BaseDirectory, "../../../../conformance/language", category, name + ".cs");
        EmitAssembly(path, true, File.ReadAllText(source));
        using var set = AssemblySet.Open(path, [dir.FullName, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set, sourceMap: maps, whitelistOptimizations: optimize);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Equal(maps, result.Files.Any(f => f.RelativePath == "probe.js.map"));
        return result;
    }

    /// <summary>按声明名索引模块顶层的函数，排除局部函数和类方法。</summary>
    protected static Dictionary<string, FunctionDeclaration> Functions(Module module) =>
        module.Body.Select(n => n is ExportNamedDeclaration e ? e.Declaration : n)
            .OfType<FunctionDeclaration>().ToDictionary(f => f.Id!.Name);

    /// <summary>核对所有生成依赖中是否还存在某个函数。定位具体实现时仍需按声明模块分别解析。</summary>
    protected static HashSet<string> DependencyFunctions(CompilationResult result) =>
        result.GeneratedModules.Paths.SelectMany(path => Functions(Parse(result, path)).Keys).ToHashSet(StringComparer.Ordinal);

    /// <summary>检查语言样本约定的整数结果，并在同一模块实例中验证附加的 JS 行为。</summary>
    protected static Task Expect(DirectoryInfo dir, CompilationResult result, int offset, string checks = "", int scale = 1) =>
        Execute(dir, result, $$"""
            import { Run } from "./probe.js";
            import assert from "node:assert/strict";
            for (const x of [-1, 0, 3]) assert.equal(await Run(x), x * {{scale}} + {{offset}});
            {{checks}}
            """);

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
