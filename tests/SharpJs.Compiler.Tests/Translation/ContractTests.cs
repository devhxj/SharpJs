using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class ContractTests : TranslationTest
{
    [Theory]
    [InlineData("public static int Other(int value) => value;")]
    [InlineData("public static void Other() { }")]
    [InlineData("public static int Other<T>() => 0;")]
    [InlineData("public static int Other() => 1;")]
    public void InvalidOrDuplicateDefaultFactoryStopsEmission(string declaration)
    {
        var dir = Directory.CreateTempSubdirectory("sharpjs-default-");
        try
        {
            var path = Path.Combine(dir.FullName, "Factories.dll");
            EmitAssembly(path, """
                namespace SharpJs.Bindings;
                internal enum Op { Discard = 0, Allowed = 1, Alias = 2, Import = 3, Inline = 4, Compile = 5 }
                internal sealed class JazorAttribute(Op op, string member) : System.Attribute
                {
                    public string? DefaultValueFor { get; set; }
                }
                """, $$"""
                using SharpJs.Bindings;
                internal static class Factories
                {
                    [Jazor(Op.Import, "ldsfld int32 Demo::Zero", DefaultValueFor = "Demo")]
                    public static int Zero() => 0;

                    [Jazor(Op.Import, "ldsfld int32 Demo::Other", DefaultValueFor = "Demo")]
                    {{declaration}}
                }
                """);
            var result = Compile("""
                [SharpJs.Web.ESModule("app.js")]
                public static class App { public static int Get() => 1; }
                """, path);
            Assert.False(result.Success);
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("DefaultValueFor", StringComparison.Ordinal));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public void AssemblyNameCollisionCannotSelectTheWrongBindingProducer()
    {
        var dir = Directory.CreateTempSubdirectory("sharpjs-identity-");
        try
        {
            var path = Path.Combine(dir.FullName, "SharpJs.Bindings.Core.dll");
            EmitAssembly(path, """
                [SharpJs.Web.ESModule("app.js")]
                public static class App { public static int Get() => 1; }
                """);
            using var set = AssemblySet.Open(path, [AssemblySet.FrameworkDirectory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains(path, StringComparison.Ordinal));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("new")]
    [InlineData("a.b")]
    [InlineData("__set_value")]
    [InlineData("Math")]
    public void InvalidOrReservedExplicitNameIsRejected(string name)
    {
        var code = $$"""
            using SharpJs.Web;
            [ESModule("api.js")]
            public static class Api
            {
                [ESName("{{name}}")] public static double Value() => 1;
            }
            """;
        AssertDiagnostic(code, "SJS0014");
    }

    [Fact]
    public void AliasesCannotOverwriteAnotherExport()
    {
        var code = """
            using SharpJs.Web;
            [ESModule("api.js")]
            public static class Api
            {
                [ESName("value")] public static string Name() => "text";
                public static int value;
            }
            """;
        AssertDiagnostic(code, "SJS0008");
    }

    [Fact]
    public void InlineCannotReplaceACSharpImplementation()
    {
        var code = """
            using SharpJs.Web;
            [ESModule("api.js")]
            public static class Api
            {
                [ESInline("0")] private static int Value() => 1;
                public static int Get() => Value();
            }
            """;
        AssertDiagnostic(code, "SJS0015");
    }

    [Fact]
    public void OutOfRangePlaceholderStopsEmission()
    {
        var code = """
            using SharpJs.Web;
            [ESModule("api.js")]
            public static class Api
            {
                [ESInline("__arg2")] private static extern double Twice(double x);
                public static double Get(double x) => Twice(x);
            }
            """;
        AssertDiagnostic(code, "SJS0015");
    }

    [Fact]
    public void CompilerGeneratedHelperNamesDoNotInterceptBusinessMethods()
    {
        var result = Compile("""
            using SharpJs.Web;
            [ESModule("app.js")]
            public static class Api
            {
                public static int Read(int index) => InlineArrayElementRef(42, index);
                private static int InlineArrayElementRef(int value, int index) => value + index;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Reachability.Methods, m => m.DisplayName.Contains("InlineArrayElementRef", StringComparison.Ordinal));
        Assert.DoesNotContain(result.Reachability.BoundReferences, b => b.FullSignature.Contains("InlineArrayElementRef", StringComparison.Ordinal));
        Assert.DoesNotContain(result.Files, f => f.RelativePath == "runtime.mjs");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExplicitHostRegistrationUsesTheProducingAssemblyAndType(bool mapped)
    {
        var dir = Directory.CreateTempSubdirectory("sharpjs-host-");
        try
        {
            var path = Path.Combine(dir.FullName, "ExternalProjection.dll");
            EmitAssembly(path, $$"""
                using SharpJs.Web;
                namespace SharpJs.Web
                {
                    internal sealed class ESHostAttribute : System.Attribute { }
                }
                [ESHost, ESName("Math")]
                internal static class ExternalMath
                {
                    {{(mapped ? "[ESName(\"sqrt\")]" : "")}}
                    public static extern double Root(double x);
                }
                [ESModule("app.js")]
                public static class App
                {
                    public static double Read(double x) => ExternalMath.Root(x);
                }
                """);
            using var set = AssemblySet.Open(path, [AssemblySet.FrameworkDirectory]);
            var result = SharpJsCompiler.Compile(set, extraBindingAssemblyPaths: [path]);
            if (!mapped)
            {
                Assert.Empty(result.Files);
                Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("ExternalMath::Root", StringComparison.Ordinal));
                return;
            }
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            AssertScriptEqual("""
                export function Read(x) {
                  return Math.sqrt(x);
                }

                """, Assert.Single(result.Files, f => f.RelativePath == "app.js").Content);
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public void ConsumerDefinedBindingMetadataDoesNotChangeBclSemantics()
    {
        var code = """
            using SharpJs.Bindings;
            using SharpJs.Web;
            namespace SharpJs.Bindings
            {
                internal enum Op { Import = 3 }
                internal sealed class JazorAttribute(Op op, string member) : System.Attribute { }
            }
            internal static class Override
            {
                [Jazor(Op.Import, "float64 System.Math::Sqrt(float64)")]
                public static double Ignore(double x) => 0;
            }
            [ESModule("math.js")]
            public static class Api
            {
                public static double Root(double x) => System.Math.Sqrt(x);
            }
            """;

        AssertScriptEqual("""
            export function Root(x) {
              return Math.sqrt(x);
            }

            """, CompileAndEmit(code, "math.js"));
    }

    [Fact]
    public void ManifestProvidesAnInternalContractOnlyExplicitProducersCanApply()
    {
        const string api = """
            public static class Vendor
            {
                public static double Twice(double value) => value * 2;
            }
            """;
        const string consumer = """
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static double Read(double x) => Vendor.Twice(x);
            }
            """;
        var dir = Directory.CreateTempSubdirectory("sharpjs-manifest-");
        try
        {
            var path = Path.Combine(dir.FullName, "Vendor.dll");
            EmitAssembly(path, api);
            using var set = AssemblySet.Open(path, [AssemblySet.FrameworkDirectory]);
            var diagnostics = new List<Diagnostic>();
            var files = BindingManifestGenerator.Generate(set, ["Vendor"], new TypeNameFormatter(set),
                BindingTable.Default, diagnostics, "Example.Bindings");
            Assert.Empty(diagnostics);
            var contract = Assert.Single(files, f => f.RelativePath == "JazorContract.cs").Content;
            var scaffold = Assert.Single(files, f => f.RelativePath == "module/VendorModule.cs").Content;
            var bindingPath = Path.Combine(dir.FullName, "VendorBindings.dll");
            EmitAssembly(bindingPath, contract, scaffold);
            using var producer = LoadedAssembly.Open(bindingPath);
            Assert.DoesNotContain(producer.Metadata.TypeDefinitions, handle =>
                producer.Metadata.GetTypeDefinition(handle).Attributes.HasFlag(System.Reflection.TypeAttributes.Public));

            var code = api + "\n" + consumer;
            Assert.True(Compile(code).Success);
            var result = Compile(code, bindingPath);
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("Vendor::Twice", StringComparison.Ordinal));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }
}
