using System.Collections.Immutable;
using System.Runtime.InteropServices.JavaScript;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpJs.Web;
using Xunit;

namespace SharpJs.Analyzer.Tests;

public sealed class AnalyzerTests
{
    private static readonly Lazy<ImmutableArray<MetadataReference>> BaseReferences = new(() =>
    {
        var trusted = (string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty;
        var refs = trusted
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(static path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToList();

        // Reference the public SharpJs.Web contract and the BCL's JS interop attributes.
        foreach (var path in new[]
        {
            typeof(ESModuleAttribute).Assembly.Location,
            typeof(JSImportAttribute).Assembly.Location,
        })
        {
            if (refs.All(r => !string.Equals((r as PortableExecutableReference)?.FilePath, path, StringComparison.OrdinalIgnoreCase)))
                refs.Add(MetadataReference.CreateFromFile(path));
        }

        return [.. refs];
    });

    private static async Task<ImmutableArray<Diagnostic>> RunAsync(string source, params DiagnosticAnalyzer[] analyzers)
    {
        var parseOptions = new CSharpParseOptions(LanguageVersion.Latest);
        var tree = CSharpSyntaxTree.ParseText(source, parseOptions);
        var compilation = CSharpCompilation.Create(
            "SharpJsAnalyzerTest",
            [tree],
            BaseReferences.Value,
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

            [ESModule("features/greetings.js")]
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

            [ESModule]
            public static class MissingPath { }

            [ESModule("   ")]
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

            [ESModule("bad.js")]
            public sealed class NotStatic { }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());
        var diag = Assert.Single(diagnostics);
        Assert.Equal("SJS0002", diag.Id);
    }

    [Fact]
    public async Task ModuleContract_DuplicatePath_ReportsSJS0003OnBothClasses()
    {
        const string source = """
            using SharpJs.Web;

            [ESModule("dup.js")]
            public static class First { }

            [ESModule("dup.js")]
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
            [ESModule(@"lib\a.js")] public static class First { }
            [ESModule("./lib/a.js")] public static class Second { }
            [ESModule("b.mjs")] public static class Third { }
            [ESModule("b.d.mts")] public static class Fourth { }
            [ESModule("c.js")] public static class Fifth { }
            [ESModule("c.d.ts/sub.js")] public static class Sixth { }
            [ESModule("runtime.mjs/sub.js")] public static class Reserved { }
            [ESModule("a\tb.js")] public static class Control { }
            [ESModule("sub/runtime.mjs")] public static class Valid { }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());

        Assert.Equal(2, diagnostics.Count(static d => d.Id == "SJS0001"));
        Assert.Equal(6, diagnostics.Count(static d => d.Id == "SJS0003"));
        Assert.Equal(8, diagnostics.Select(static d => d.Location.SourceSpan).Distinct().Count());
    }

    [Fact]
    public async Task ModuleContract_ExportedGenericAndOverload_ReportsSJS0007AndSJS0008()
    {
        const string source = """
            using SharpJs.Web;

            [ESModule("mod.js")]
            public static class Mod
            {
                public static T Echo<T>(T value) => value;
                public static int Add(int a) => a;
                public static int Add(int a, int b) => a + b;
            }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());
        Assert.Contains(diagnostics, static d => d.Id == "SJS0007" && d.Severity == DiagnosticSeverity.Warning);
        Assert.Contains(diagnostics, static d => d.Id == "SJS0008" && d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public async Task ModuleContract_EncodedFieldAndMethodCollision_ReportsSJS0008()
    {
        const string source = """
            using SharpJs.Web;
            [ESModule("conflict.js")]
            public static class Conflict
            {
                public const int λ = 1;
                public static int _3BB() => 2;
            }
            """;
        var diagnostic = Assert.Single(await RunAsync(source, new ModuleContractAnalyzer()));
        Assert.Equal("SJS0008", diagnostic.Id);
        Assert.Contains("_3BB", diagnostic.GetMessage(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ModuleContract_ReservedWordAndPropertyAccessorCollision_HandledAccurately()
    {
        const string source = """
            using SharpJs.Web;

            [ESModule("esc.js")]
            public static class Escaped
            {
                public static int @default() => 1;
                public static int Value { get; }
                public static int get_Value(int x) => x;
            }
            """;
        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());
        var diag = Assert.Single(diagnostics);
        Assert.Equal("SJS0008", diag.Id);
        Assert.Equal(DiagnosticSeverity.Error, diag.Severity);
        Assert.Contains("get_Value", diag.GetMessage(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ModuleContract_GeneratedDiscardRowsApplyOnlyToMatchingModuleCalls()
    {
        var diagnostics = await RunAsync("""
            using SharpJs.Web;
            [ESModule("math.js")]
            public static class Numbers
            {
                public static double Allowed(double x) => System.Math.Acos(x);
                public static double First() => System.Math.Acosh(2.0);
                public static double Second() => System.Math.Atanh(0.5);
                public static string Check(string text) => string.IsInterned(text);
            }
            public static class Other
            {
                public static double Native() => System.Math.Acosh(2.0);
            }
            """, new ModuleContractAnalyzer());
        var blocked = diagnostics.Where(d => d.Id == "SJS0009").ToArray();
        Assert.Equal(3, blocked.Length);
        Assert.Contains(blocked, d => d.GetMessage().Contains("Acosh"));
        Assert.Contains(blocked, d => d.GetMessage().Contains("Atanh"));
        Assert.Contains(blocked, d => d.GetMessage().Contains("IsInterned"));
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

            [ESModule("blocked.js")]
            public static class BlockedModule
            {
                public static void CallJsImport() => Interop.Foo();
                public static void CallWait() => Task.CompletedTask.Wait();
                public static int CallResult() => Task.FromResult(42).Result;
                public static int CallGetResult() => Task.FromResult(7).GetAwaiter().GetResult();
            }
            """;

        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer());
        Assert.Equal(4, diagnostics.Count(static d => d.Id == "SJS0009"));
    }

    [Fact]
    public async Task ContractAttribute_EmptyArgs_ReportsSJS0014ExceptEnumEmptyWireValue()
    {
        const string source = """
            using SharpJs.Web;

            public enum WireMode
            {
                [ESName("")]
                Empty,
                [ESName("   ")]
                Whitespace,
            }

            public static class Contracts
            {
                [ESName("")]
                public static void BadMethod() { }

                [ESInline("  ")]
                public static extern void BadInline();

                [ESName("")]
                public static int BadNonEnumName { get; set; }

                [ESInline(template: " ")]
                public static extern void BadNamedTemplate();

                [ESName(name: "   ")]
                public static int BadNamedESName { get; set; }
            }
            """;

        var diagnostics = await RunAsync(source, new ContractAttributeAnalyzer());
        Assert.Equal(6, diagnostics.Count(static d => d.Id == "SJS0014"));
    }

    [Fact]
    public async Task ModuleContract_UsesMappedNamesForOverloadsAndCollisions()
    {
        const string source = """
            using SharpJs.Web;
            [ESModule("api.js")]
            public static class Api
            {
                [ESName("readNumber")] public static int Read(int a) => a;
                [ESName("readText")] public static string Read(string a) => a;
                [ESName("readText")] public static int Current;
                [ESName("not-a-name")] public static void Invalid() { }
                [ESInline("__arg1")] private static int Shadow(int a) => 0;
            }
            """;
        var diagnostics = await RunAsync(source, new ModuleContractAnalyzer(), new ContractAttributeAnalyzer());
        Assert.Contains("readText", Assert.Single(diagnostics, d => d.Id == "SJS0008").GetMessage());
        Assert.Single(diagnostics, d => d.Id == "SJS0014");
        Assert.Single(diagnostics, d => d.Id == "SJS0015");
        Assert.Equal(3, diagnostics.Length);
    }

    [Fact]
    public void ConsumerContract_OnlyExposesModuleNameAndInline()
    {
        var web = typeof(ESModuleAttribute).Assembly;
        Assert.Equal(["ESInlineAttribute", "ESModuleAttribute", "ESNameAttribute"],
            web.GetExportedTypes().Where(t => typeof(Attribute).IsAssignableFrom(t))
                .Select(t => t.Name).Order(StringComparer.Ordinal));
        Assert.DoesNotContain(web.GetExportedTypes(), t => t.Name is "BindingOp" or "Op" or "JazorAttribute");
        Assert.Null(web.GetType("SharpJs.Web.ESImportAttribute"));
    }

    [Fact]
    public async Task ContractAttribute_EmptyJazorMemberOrInlineValue_ReportsSJS0014()
    {
        const string source = """
            namespace SharpJs.Bindings
            {
                internal enum Op { Discard = 0, Allowed = 1, Alias = 2, Import = 3, Inline = 4, Compile = 5 }
                internal sealed class JazorAttribute : System.Attribute
                {
                    public JazorAttribute(string value) { }
                    public JazorAttribute(Op op, string member, string? value = null, string? modulePath = null) { }
                }
            }

            namespace Demo
            {
                using SharpJs.Bindings;
                internal static class BadBindings
                {
                    [Jazor(Op.Import, "   ")]
                    public static void EmptyMember() { }

                    [Jazor("  ")]
                    public static extern void EmptyShorthand();
                }
            }
            """;

        var diagnostics = await RunAsync(source, new ContractAttributeAnalyzer());
        Assert.Equal(2, diagnostics.Count(static d => d.Id == "SJS0014"));
    }

    [Fact]
    public async Task ContractAttribute_InvalidInlineExpression_ReportsSJS0015()
    {
        const string source = """
            using SharpJs.Web;
            public static class Binding
            {
                [ESInline("__arg0 + __arg1")]
                public static extern int Invalid(int value);

                [ESInline("(__arg1 + 1")]
                public static extern int Malformed(int value);

                [ESInline("'__arg1'")]
                public static extern string Literal(int value);

                [ESInline("await __arg1")]
                public static extern int AwaitInSync(int value);

                [ESInline("async () => await __arg1")]
                public static extern object AsyncCallback(int value);
            }
            """;

        var diagnostics = await RunAsync(source, new ContractAttributeAnalyzer());
        Assert.Equal(3, diagnostics.Count(static d => d.Id == "SJS0015"));
    }
}
