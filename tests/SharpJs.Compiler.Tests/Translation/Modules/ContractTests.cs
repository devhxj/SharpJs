using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class ContractTests : TranslationTest
{
    [Fact]
    public void ApplicationReferencesContainOnlyThePublicWebContractFromSharpJs()
    {
        var app = CreateCompilation("Business", [], """
            [SharpJs.Web.Chunk("app.js")]
            public static class App { public static int Abs(int value) => System.Math.Abs(value); }
            """);
        var references = app.ReferencedAssemblyNames.Select(r => r.Name);
        Assert.Equal(["SharpJs.Web"], references.Where(name => name.StartsWith("SharpJs.", StringComparison.Ordinal)));
        Assert.NotNull(app.GetTypeByMetadataName("SharpJs.Web.ChunkAttribute"));
        Assert.Null(app.GetTypeByMetadataName("SharpJs.BCL.Contracts.JazorAttribute"));
        Assert.Null(app.GetTypeByMetadataName("SharpJs.BCL.Contracts.Op"));
        Assert.Null(app.GetTypeByMetadataName("SharpJs.BCL.Contracts.RuntimeOp"));
    }

    [Fact]
    public void AttributeEnumWidthComesFromItsReferencedDefinition()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var api = Path.Combine(dir.FullName, "Enums.dll");
            EmitAssembly(api, """
                namespace Vendor;
                public enum Mode : byte { Test = 255 }
                public sealed class TagAttribute(Mode value, string text) : System.Attribute { }
                """);
            var path = Path.Combine(dir.FullName, "Client.dll");
            EmitAssembly(path, false, [Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(api)], """
                using Vendor;
                [Tag(Mode.Test, "after byte")] public class Client { }
                """);
            using var set = AssemblySet.Open(path);
            Assert.True(set.Main.TryFindType("Client", out var client));
            var handles = set.Main.Metadata.GetTypeDefinition(client).GetCustomAttributes();
            var formatter = new TypeNameFormatter(set);
            Assert.False(Assert.Single(AttributeDecoder.Decode(set.Main, handles, formatter)).ArgumentsComplete);
            set.LoadFile(api);
            var decoded = Assert.Single(AttributeDecoder.Decode(set.Main, handles, formatter));
            Assert.True(decoded.ArgumentsComplete);
            Assert.Equal([byte.MaxValue, "after byte"], decoded.Arguments.ToArray());
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData("SharpJs.BCL")]
    [InlineData("SharpJs.Web")]
    public void AssemblyNameCollisionCannotSelectTheWrongBindingProducer(string name)
    {
        var dir = Directory.CreateTempSubdirectory("sharpjs-identity-");
        try
        {
            var path = Path.Combine(dir.FullName, name + ".dll");
            EmitAssembly(path, """
                [SharpJs.Web.Chunk("app.js")]
                public static class App { public static int Get() => 1; }
                """);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            var analysis = SharpJsCompiler.Analyze(set);
            Assert.Equal("app.js", Assert.Single(analysis.Modules).OutputPath);
            var result = SharpJsCompiler.Compile(set);
            Assert.Equal(analysis.Diagnostics.ToArray(), result.Diagnostics.ToArray());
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
    [InlineData("a.b")]
    [InlineData("a-b")]
    public void InvalidExplicitNameIsRejected(string name)
    {
        var code = $$"""
            using SharpJs.Web;
            [Chunk("api.js")]
            public static class Api
            {
                [Wire("{{name}}")] public static double Value() => 1;
            }
            """;
        AssertDiagnostic(code, "SJS0014");
    }

    [Fact]
    public void AliasesCannotOverwriteAnotherExport()
    {
        var code = """
            using SharpJs.Web;
            [Chunk("api.js")]
            public static class Api
            {
                [Wire("value")] public static string Name() => "text";
                public static int value;
            }
            """;
        var files = CompileAndEmitAll(code);
        Assert.Contains("export let value = 0;", files["api.js"]);
        Assert.Contains("export function Name()", files["api.js"]);
        Assert.Equal("export let value: number;\nexport function Name(): string;\n", files["api.d.ts"]);
    }

    [Fact]
    public void ExportWithAManagedBodyCannotDeclareAnExternTemplate()
    {
        AssertDiagnostic("""
            using SharpJs.Web;
            [Chunk("entry.js")]
            public static class Entry
            {
                [Snippet("0")] public static int Value() => 1;
            }
            """, DiagnosticIds.InvalidInlineTemplate);
    }

    [Fact]
    public void WireAloneDoesNotProvideAnExternConversion()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Wire("Number")]
            public class LocalValue
            {
                public static extern implicit operator LocalValue(decimal value);
                public static implicit operator LocalValue(int value) => new LocalValue();
            }
            [Chunk("entry.js")]
            public static class Entry
            {
                public static LocalValue Convert(decimal value) => value;
            }
            """);
        Assert.Empty(result.Files);
        var error = Assert.Single(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi);
        Assert.Contains("Convert", error.Message);
        Assert.Contains("IL_", error.Message);
        Assert.Contains("LocalValue::op_Implicit(System.Decimal)", error.Message);
    }

    [Fact]
    public void InlineCannotReplaceACSharpImplementation()
    {
        var code = """
            using SharpJs.Web;
            [Chunk("api.js")]
            public static class Api
            {
                [Snippet("0")] private static int Value() => 1;
                public static int Get() => Value();
            }
            """;
        AssertDiagnostic(code, "SJS0015");
    }

    [Theory]
    [InlineData("Twice(x)")]
    [InlineData("new System.Func<double, double>(Twice)(x)")]
    public void OutOfRangePlaceholderStopsEmission(string invocation)
    {
        var code = $$"""
            using SharpJs.Web;
            [Chunk("api.js")]
            public static class Api
            {
                [Snippet("__arg2")] private static extern double Twice(double x);
                public static double Get(double x) => {{invocation}};
            }
            """;
        AssertDiagnostic(code, "SJS0015");
    }

    [Fact]
    public void CompilerGeneratedHelperNamesDoNotInterceptBusinessMethods()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("app.js")]
            public static class Api
            {
                public static int Read(int index) => InlineArrayElementRef(42, index);
                private static int InlineArrayElementRef(int value, int index) => value + index;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Reachability.Methods, m => m.DisplayName.Contains("InlineArrayElementRef", StringComparison.Ordinal));
        Assert.DoesNotContain(result.Reachability.BoundReferences, b => b.FullSignature.Contains("InlineArrayElementRef", StringComparison.Ordinal));
        Assert.Empty(result.GeneratedModules.Paths);
    }

    [Fact]
    public void PublicRealmAndPackDoNotRegisterAnApplicationHost()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Realm, Wire("Promise")]
            public static class LocalPromise
            {
                [Wire("all")] public static extern IPromise All([Pack] params IPromise[] items);
            }
            [Chunk("app.js")]
            public static class App
            {
                public static IPromise Read(IPromise[] items) => LocalPromise.All(items);
            }
            """);
        Assert.Empty(result.Files);
        var error = Assert.Single(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi);
        Assert.Contains("LocalPromise::All", error.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BusinessHostLookalikeCannotRegisterAProjection(bool mapped)
    {
        var dir = Directory.CreateTempSubdirectory("sharpjs-host-");
        try
        {
            var path = Path.Combine(dir.FullName, "ExternalProjection.dll");
            EmitAssembly(path, $$"""
                using SharpJs.Web;
                namespace SharpJs.Web
                {
                    internal sealed class RealmAttribute : System.Attribute { }
                }
                [Realm, Wire("Math")]
                internal static class ExternalMath
                {
                    {{(mapped ? "[Wire(\"sqrt\")]" : "")}}
                    public static extern double Root(double x);
                    [Wire("Nested")]
                    public static class Nested
                    {
                        [Wire("abs")] public static extern double Abs(double x);
                    }
                }
                [Chunk("app.js")]
                public static class App
                {
                    public static double Read(double x) => ExternalMath.Root(x);
                }
                """);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            Assert.True(set.Main.TryFindType("ExternalMath/Nested", out var nested));
            Assert.False(WebProjection.IsHost(set.Main, nested));
            var result = SharpJsCompiler.Compile(set);
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("ExternalMath::Root", StringComparison.Ordinal));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    // 以下两个反例自己伪造同名类型，仅经过业务编译入口，不链接内部契约。
    [Fact]
    public void ConsumerDefinedBindingMetadataDoesNotChangeBclSemantics()
    {
        var code = SharpJs.Tests.LookalikeMetadata.Definitions + """
            internal static class Override
            {
                [Jazor(Op.Import, "float64 System.Math::Sqrt(float64)")]
                public static double Ignore(double x) => 0;
            }
            [SharpJs.Web.Chunk("math.js")]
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
    public void ApplicationModuleCannotUseLookalikeMetadataToLiftARejection()
    {
        var result = Compile(SharpJs.Tests.LookalikeMetadata.Definitions + """
            [SharpJs.Web.Chunk("business.js")]
            public static class Business
            {
                [Jazor(Op.Import, "string System.String::IsInterned(string)")]
                public static string Replacement(string s) => s;
                public static string? Lookup(string s) => string.IsInterned(s);
            }
            """);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi &&
            d.Message.Contains("IsInterned") && d.Message.Contains("CLR intern pool"));
    }
}
