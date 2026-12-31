using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpJs.Web;
using Xunit;

namespace SharpJs.Analyzer.Tests;

public sealed partial class AnalyzerTests
{
    private static ImmutableArray<MetadataReference> BaseReferences => SharpJs.Tests.ApplicationReferences.Default;

    private static Task<ImmutableArray<Diagnostic>> RunAsync(string source, params DiagnosticAnalyzer[] analyzers) =>
        AnalyzeAsync("SharpJsAnalyzerTest", source, BaseReferences, analyzers);

    private static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(string assemblyName, string source,
        ImmutableArray<MetadataReference> references, params DiagnosticAnalyzer[] analyzers)
    {
        var parseOptions = new CSharpParseOptions(LanguageVersion.Latest);
        var tree = CSharpSyntaxTree.ParseText(source, parseOptions);
        var compilation = CSharpCompilation.Create(
            assemblyName,
            [tree],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var cscErrors = compilation.GetDiagnostics().Where(static d => d.Severity == DiagnosticSeverity.Error).ToArray();
        Assert.Empty(cscErrors);

        var withAnalyzers = compilation.WithAnalyzers([.. analyzers]);
        return await withAnalyzers.GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task ModuleContract_ValidModule_ProducesNoDiagnostics()
    {
        const string source = """
            using System.Threading.Tasks;
            using SharpJs.Web;

            [Chunk("features/greetings.js")]
            public static class Greetings
            {
                public static string Create(string name) => $"Hello, {name}";
                public static async Task<int> DelayAsync()
                {
                    await Task.Delay(1);
                    return 42;
                }
            }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer(), new ContractAttributeAnalyzer());
        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task ModuleContract_MissingAndEmptyPath_ReportsSJS0001()
    {
        const string source = """
            using SharpJs.Web;

            [Chunk]
            public static class MissingPath { }

            [Chunk("   ")]
            public static class BlankPath { }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());
        Assert.Equal(2, diagnostics.Count(static d => d.Id == "SJS0001"));
    }

    [Fact]
    public async Task ModuleContract_NonStaticClass_ReportsSJS0002()
    {
        const string source = """
            using SharpJs.Web;

            [Chunk("bad.js")]
            public sealed class NotStatic { }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());
        var diag = Assert.Single(diagnostics);
        Assert.Equal("SJS0002", diag.Id);
    }

    [Fact]
    public async Task ModuleContract_OnlyImplicitDeclarationsFromOneDocumentShareTheOutput()
    {
        const string first = """
            namespace Sales;
            [SharpJs.Web.Chunk] public static class East { public static int Read() => 1; }
            [SharpJs.Web.Chunk] public static class West { public static int Read() => 2; }
            """;
        var token = TestContext.Current.CancellationToken;
        var source = CSharpSyntaxTree.ParseText(first, path: "src/Orders.cs", cancellationToken: token);
        var assembly = CSharpCompilation.Create("Example", [source], BaseReferences,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var analyzer = new ModuleContractAnalyzer();
        Assert.Empty(await assembly.WithAnalyzers([analyzer]).GetAnalyzerDiagnosticsAsync(token));
        foreach (var chunk in new[] { "Chunk", "Chunk(\"Sales/Orders.js\")" })
        {
            var duplicate = CSharpSyntaxTree.ParseText($"namespace Sales; [SharpJs.Web.{chunk}] public static class Other {{ }}",
                path: "generated/Orders.cs", cancellationToken: token);
            var diagnostics = await assembly.AddSyntaxTrees(duplicate).WithAnalyzers([analyzer]).GetAnalyzerDiagnosticsAsync(token);
            Assert.Equal(3, diagnostics.Length);
            Assert.All(diagnostics, d => Assert.Equal("SJS0003", d.Id));
            Assert.Equal(2, diagnostics.Count(d => d.Location.SourceTree == source));
            Assert.Single(diagnostics, d => d.Location.SourceTree == duplicate);
        }
    }

    [Fact]
    public async Task ModuleContract_DuplicatePath_ReportsSJS0003OnBothClasses()
    {
        const string source = """
            using SharpJs.Web;

            [Chunk("dup.js")]
            public static class First { }

            [Chunk("dup.js")]
            public static class Second { }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());
        Assert.Equal(2, diagnostics.Count(static d => d.Id == "SJS0003"));
    }

    [Fact]
    public async Task ModuleContract_NormalizedAndCompanionPaths_MatchCompilerDiagnostics()
    {
        const string source = """
            using SharpJs.Web;
            [Chunk(@"lib\a.js")] public static class First { }
            [Chunk("./lib/a.js")] public static class Second { }
            [Chunk("b.mjs")] public static class Third { }
            [Chunk("b.d.mts")] public static class Fourth { }
            [Chunk("c.js")] public static class Fifth { }
            [Chunk("c.d.ts/sub.js")] public static class Sixth { }
            [Chunk(".sharpjs.hash/sub.js")] public static class Reserved { }
            [Chunk("runtime.mjs/sub.js")] public static class Ordinary { }
            [Chunk("a\tb.js")] public static class Control { }
            [Chunk("sub/runtime.mjs")] public static class Valid { }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());

        Assert.Equal(2, diagnostics.Count(static d => d.Id == "SJS0001"));
        Assert.Equal(6, diagnostics.Count(static d => d.Id == "SJS0003"));
        Assert.Equal(8, diagnostics.Select(static d => d.Location.SourceSpan).Distinct().Count());
    }

    [Fact]
    public async Task ModuleContract_ExportedGenericAndOverload_ReportsOnlyGenericErasure()
    {
        const string source = """
            using SharpJs.Web;

            [Chunk("mod.js")]
            public static class Mod
            {
                public static T Echo<T>(T value) => value;
                public static int Add(int a) => a;
                public static int Add(int a, int b) => a + b;
            }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());
        Assert.Equal("SJS0007", Assert.Single(diagnostics).Id);
        Assert.Equal(DiagnosticSeverity.Warning, diagnostics[0].Severity);
    }

    [Fact]
    public async Task ModuleContract_EncodedFieldAndMethodCollision_IsAllocatedByCompiler()
    {
        const string source = """
            using SharpJs.Web;
            [Chunk("conflict.js")]
            public static class Conflict
            {
                public const int λ = 1;
                public static int _3BB() => 2;
            }
            """;
        Assert.Empty(await RunAsync(source, new ModuleContractAnalyzer()));
    }

    [Fact]
    public async Task ModuleContract_ReservedWordAndPropertyAccessorCollision_HandledAccurately()
    {
        const string source = """
            using SharpJs.Web;

            [Chunk("esc.js")]
            public static class Escaped
            {
                public static int @default() => 1;
                [Wire("default")] public static int Value { get; }
                [Wire("Map")] public static int Cache;
                [Wire("Map")] public static int Read() => Cache;
                public static int get_Value(int x) => x;
            }
            """;
        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());
        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task ModuleContract_ExplicitRejectAlsoAppliesOutsideModulesWithItsReason()
    {
        var diagnostics = await RunAsync("""
            using SharpJs.Web;
            [Chunk("math.js")]
            public static class Numbers
            {
                public static double Allowed(double x) => System.Math.Acos(x);
                public static double InverseCosh(double x) => System.Math.Acosh(x);
                public static double InverseTanh(double x) => System.Math.Atanh(x);
                public static string Check(string text) => string.IsInterned(text);
            }
            public static class Other
            {
                public static double InverseCosh() => System.Math.Acosh(2.0);
                public static double InverseTanh() => System.Math.Atanh(0.5);
                public static string Reject() => string.IsInterned("sample");
                public static void Output() => System.Console.WriteLine("text");
            }
            """, new ModuleContractAnalyzer());
        var blocked = diagnostics.Where(d => d.Id == "SJS0009").ToArray();
        Assert.Equal(2, blocked.Length);
        Assert.All(blocked, d => Assert.Contains("intern pool", d.GetMessage()));
        Assert.DoesNotContain(blocked, d => d.GetMessage().Contains("Acosh"));
        Assert.DoesNotContain(blocked, d => d.GetMessage().Contains("Atanh"));
        Assert.DoesNotContain(blocked, d => d.GetMessage().Contains("WriteLine"));
    }

    [Fact]
    public async Task ModuleContract_JsImportAndBlockingAsync_ReportsSJS0009OnlyInsideModule()
    {
        const string source = """
            using System.Runtime.InteropServices.JavaScript;
            using System.Threading.Tasks;
            using SharpJs.Web;

            internal static class Interop
            {
                [JSImport("globalThis.foo")]
                internal static extern void Foo();
            }

            public static class NonModuleHost
            {
                public static void CallHost()
                {
                    Interop.Foo();
                    Task.CompletedTask.Wait();
                    var _ = Task.FromResult(1).Result;
                }
            }

            [Chunk("blocked.js")]
            public static class BlockedModule
            {
                public static void CallJsImport() => Interop.Foo();
                public static void CallWait() => Task.CompletedTask.Wait();
                public static int CallResult() => Task.FromResult(42).Result;
                public static int CallGetResult() => Task.FromResult(7).GetAwaiter().GetResult();
            }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());
        Assert.Equal(3, diagnostics.Count(static d => d.Id == "SJS0009"));
        Assert.DoesNotContain(diagnostics, d => d.GetMessage().Contains(".Result"));
    }

    [Fact]
    public async Task ContractAttribute_EmptyArgs_ReportsSJS0014ExceptEnumEmptyWireValue()
    {
        const string source = """
            using SharpJs.Web;

            public enum WireMode
            {
                [Wire("")]
                Empty,
                [Wire("   ")]
                Whitespace,
            }

            public static class Contracts
            {
                [Wire("")]
                public static void BadMethod() { }

                [Snippet("  ")]
                public static extern void BadInline();

                [Wire("")]
                public static int BadNonEnumName { get; set; }

                [Snippet(template: " ")]
                public static extern void BadNamedTemplate();

                [Wire(name: "   ")]
                public static int BadNamedWire { get; set; }
            }
            """;

        var diagnostics = await RunAsync(source, new ContractAttributeAnalyzer());
        Assert.Equal(6, diagnostics.Count(static d => d.Id == "SJS0014"));
    }

    [Theory]
    [InlineData("Business")]
    [InlineData("SharpJs.BCL")]
    public async Task ModuleContract_UsesMappedNamesForOverloadsAndCollisions(string assemblyName)
    {
        const string source = """
            using SharpJs.Web;
            [Chunk("api.js")]
            public static class Api
            {
                [Wire("readNumber")] public static int Read(int a) => a;
                [Wire("readText")] public static string Read(string a) => a;
                [Wire("readText")] public static int Current;
                [Wire("not-a-name")] public static void Invalid() { }
                [Snippet("__arg1")] private static int Shadow(int a) => 0;
            }
            """;
        var diagnostics = await AnalyzeAsync(assemblyName, source, BaseReferences, new ModuleContractAnalyzer(), new ContractAttributeAnalyzer());
        Assert.Single(diagnostics, d => d.Id == "SJS0014");
        Assert.Single(diagnostics, d => d.Id == "SJS0015");
        Assert.Equal(2, diagnostics.Length);
    }

    [Fact]
    public void ConsumerContract_ExposesWebDeclarationsAndKeepsCompilerContractsInternal()
    {
        var web = typeof(ChunkAttribute).Assembly;
        var exported = web.GetExportedTypes();
        Assert.Contains(typeof(IShapeObject), exported);
        Assert.Empty(typeof(IShapeObject).GetMembers());
        Assert.Equal([typeof(ChunkAttribute), typeof(PackAttribute), typeof(RealmAttribute), typeof(ShapeAttribute), typeof(SnippetAttribute),
                typeof(SpreadAttribute), typeof(StringAttribute), typeof(WireAttribute)],
            exported.Where(t => typeof(Attribute).IsAssignableFrom(t)).OrderBy(t => t.Name, StringComparer.Ordinal));
        Assert.DoesNotContain(exported, t => t.Name is "BindingOp" or "Op" or "RuntimeOp" or "JazorAttribute" or
            "PropsAttribute" or "EmitsAttribute");
        Assert.Null(web.GetType("SharpJs.Web.ESImportAttribute"));
    }

    [Fact]
    public async Task ContractAttribute_IgnoresBusinessAttributesNamedJazor()
    {
        var diagnostics = await RunAsync(SharpJs.Tests.LookalikeMetadata.Definitions + """
            internal static class Lookalike
            {
                [Jazor(Op.Import, "   ")]
                public static void EmptyMember() { }
            }
            """, new ContractAttributeAnalyzer());
        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task ContractAttribute_InvalidInlineExpression_ReportsSJS0015()
    {
        const string source = """
            using SharpJs.Web;
            public static class Binding
            {
                [Snippet("__arg0 + __arg1")]
                public static extern int Invalid(int value);

                [Snippet("(__arg1 + 1")]
                public static extern int Malformed(int value);

                [Snippet("'__arg1'")]
                public static extern string Literal(int value);

                [Snippet("await __arg1")]
                public static extern int AwaitInSync(int value);

                [Snippet("async () => await __arg1")]
                public static extern object AsyncCallback(int value);
            }
            """;

        var diagnostics = await RunAsync(source, new ContractAttributeAnalyzer());
        Assert.Equal(3, diagnostics.Count(static d => d.Id == "SJS0015"));
    }
}
