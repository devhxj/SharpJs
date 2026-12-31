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
    protected static CompilationResult CompileCase(DirectoryInfo dir, string name, bool maps, string category = "objects-members",
        bool runtimeAsync = false)
    {
        var source = Path.Combine(AppContext.BaseDirectory, "../../../../conformance/language", category, name + ".cs");
        var result = CompileProgram(dir, File.ReadAllText(source), runtimeAsync, maps, name);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        // async 入口可能只负责启动状态机，所有可见序列点都在同源文件的 MoveNext 中。
        // 只接受确实指向本次样本的映射，依赖模块自己的映射不能替代样本。
        var sampleMaps = result.Files.Where(f => f.RelativePath.EndsWith(".js.map", StringComparison.Ordinal) &&
            f.Content.Contains("\"Example0.cs\"", StringComparison.Ordinal)).ToArray();
        Assert.Equal(maps, sampleMaps.Length != 0);
        foreach (var map in sampleMaps)
        {
            var js = Assert.Single(result.Files, f => f.RelativePath == map.RelativePath[..^4]);
            Assert.Contains("//# sourceMappingURL=" + Uri.EscapeDataString(Path.GetFileName(map.RelativePath)), js.Content);
        }
        return result;
    }

    /// <summary>从实际翻译证据定位模块内的闭合实现，避免测试重新实现名称分配或猜测摘要。</summary>
    protected static string ClosedName(CompilationResult result, string method, string argument, string path = "probe.js")
    {
        var module = Assert.Single(result.Reachability.Modules, m => m.OutputPath == path);
        return Assert.Single(result.MethodTranslations, m => m.Assembly == module.Assembly.Name &&
            m.Method.StartsWith(module.TypeName + "::", StringComparison.Ordinal) &&
            m.Method.Contains(" " + method + "(", StringComparison.Ordinal) &&
            m.Instantiation == "::<" + argument + ">").JsName;
    }

    /// <summary>优化后可能只剩某个重载。以精确的 CIL 声明定位已翻译的候选，独立检查最终 AST 是否保留了它。</summary>
    protected static void AssertStaticMethod(CompilationResult result, string path, string signature, bool emitted)
    {
        var name = Assert.Single(result.MethodTranslations, m => m.Method == signature).JsName;
        var matches = Nodes(Parse(result, path)).OfType<MethodDefinition>()
            .Where(m => m.Static && m.Key is Identifier key && key.Name == name);
        if (emitted) Assert.Single(matches);
        else Assert.Empty(matches);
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

    /// <summary>要求 Roslyn 实际生成 runtime-async CIL，防止工具链忽略特性开关时重复测试状态机。</summary>
    protected static CompilationResult CompileProgram(DirectoryInfo dir, string source, bool runtimeAsync, bool maps = false,
        string name = "Async")
    {
        var options = new CSharpParseOptions(LanguageVersion.CSharp15);
        if (runtimeAsync) options = options.WithFeatures([KeyValuePair.Create("runtime-async", "on")]);
        var tree = CSharpSyntaxTree.ParseText(source, options, "Example0.cs", System.Text.Encoding.UTF8);
        var compilation = CreateCompilation(name, []).AddSyntaxTrees(tree);
        var path = Path.Combine(dir.FullName, name + ".dll");
        EmitAssembly(path, true, compilation);
        using var set = AssemblySet.Open(path, [dir.FullName, TestRuntime.Directory]);
        var metadata = set.Main.Metadata;
        Assert.Equal(runtimeAsync, metadata.MethodDefinitions.Any(handle =>
            (metadata.GetMethodDefinition(handle).ImplAttributes & System.Reflection.MethodImplAttributes.Async) != 0));
        return SharpJsCompiler.Compile(set, sourceMap: maps);
    }

    /// <summary>用同一份 Release 映像对照 CoreCLR 与 SharpJs。每个公开入口接收一个 int，返回 int 或 Task&lt;int&gt;。</summary>
    /// <remarks>先检查生成模块的结构，再按声明顺序调用全部入口，保留调用间共享状态。</remarks>
    protected static async Task CompareExports(string source, int[] inputs, Action<Module> inspect,
        IReadOnlyDictionary<string, Func<int, (int Clr, int Number)>>? numberCases = null)
    {
        var dir = Directory.CreateTempSubdirectory("sharpjs-exports-");
        try
        {
            var path = Path.Combine(dir.FullName, "Probe.dll");
            EmitAssembly(path, true, source);
            var type = System.Reflection.Assembly.Load(File.ReadAllBytes(path)).GetType("Probe", true)!;
            var methods = type.GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.DeclaredOnly);
            Assert.NotEmpty(methods);
            var expected = new Dictionary<string, int[]>();
            var asynchronous = new List<string>();
            foreach (var method in methods)
            {
                if (method.ReturnType == typeof(Task<int>))
                {
                    asynchronous.Add(method.Name);
                    var invoke = method.CreateDelegate<Func<int, Task<int>>>();
                    var values = new int[inputs.Length];
                    for (int i = 0; i < inputs.Length; i++) values[i] = await invoke(inputs[i]);
                    expected.Add(method.Name, values);
                }
                else expected.Add(method.Name, inputs.Select(method.CreateDelegate<Func<int, int>>()).ToArray());
            }
            // 仅为会跨过 binary64 有效位数的运算分别提供两个独立的期望值。两端都要精确命中。
            if (numberCases != null)
                foreach (var (name, compute) in numberCases)
                {
                    var cases = inputs.Select(compute).ToArray();
                    Assert.Equal(cases.Select(c => c.Clr), expected[name]);
                    Assert.Contains(cases, c => c.Clr != c.Number);
                    expected[name] = cases.Select(c => c.Number).ToArray();
                }
            using var set = AssemblySet.Open(path, [dir.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            inspect(Parse(result, "probe.js"));
            await Execute(dir, result, $$"""
                import * as probe from "./probe.js";
                import assert from "node:assert/strict";
                const inputs = {{System.Text.Json.JsonSerializer.Serialize(inputs)}};
                const asynchronous = new Set({{System.Text.Json.JsonSerializer.Serialize(asynchronous)}});
                for (const [name, expected] of Object.entries({{System.Text.Json.JsonSerializer.Serialize(expected)}})) {
                    const actual = [];
                    for (const x of inputs) {
                        const value = probe[name](x);
                        assert.equal(value instanceof Promise, asynchronous.has(name), name);
                        actual.push(asynchronous.has(name) ? await value : value);
                    }
                    assert.deepEqual(actual, expected, name);
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    internal static CompilationResult CompileApplication(string code, Func<AssemblySet, CompilationResult> compile)
    {
        var directory = Directory.CreateTempSubdirectory("sharpjs-translation-");
        try
        {
            var path = Path.Combine(directory.FullName, "Example.dll");
            EmitAssembly(path, code);
            using var set = AssemblySet.Open(path, [directory.FullName, TestRuntime.Directory]);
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
        EmitAssembly(path, symbols, CreateCompilation(Path.GetFileNameWithoutExtension(path), references, sources));
    }

    private static void EmitAssembly(string path, bool symbols, CSharpCompilation compilation)
    {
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
