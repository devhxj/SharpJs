using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>同一份白名单可以连接到独立构建的实现，缺失、不兼容或来源不符的声明必须阻断发射。</summary>
public sealed class ProducerLinkTests : TranslationTest
{
    private const string Implementation = """
        using SharpJs.Web;
        using SharpJs.BCL.Contracts;
        [Chunk("math.js")]
        static class Ops
        {
            [Wire("divide"), Jazor(Op.Import, RuntimeOp.DivI4)]
            private static int Apply(int x, int y) => x / y;
        }
        """;

    [Theory]
    [InlineData("extern bool Query(int x);", "generic<1> bool Probe::Check()")]
    [InlineData("extern int Query();", "generic<1> bool Probe::Check()")]
    [InlineData("extern bool Query<T>();", "generic<1> bool Probe::Check()")]
    [InlineData("bool Query() => true;", "generic<1> bool Probe::Check()")]
    [InlineData("extern bool Query();", "generic<2> bool Probe::Check()")]
    [InlineData("extern bool Query();", "generic<1> int32 Probe::Check()")]
    [InlineData("extern bool Query();", "generic<1> bool Probe::Check(int32)")]
    public void ClosedTypeQueriesMustBeBooleanAndHaveNoRuntimeArguments(string declaration, string signature)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "operations.dll");
            ProducerFixture.Emit(path, $$"""
                using SharpJs.Web;
                using SharpJs.BCL.Contracts;
                [Chunk("types.js")]
                static class Ops
                {
                    [Jazor(Op.Compile, RuntimeOp.ContainsManagedReferences, "{{signature}}")]
                    public static {{declaration}}
                }
                """);
            using var set = AssemblySet.Open(path);
            var failure = Assert.Throws<InvalidDataException>(() => ProducerFixture.Read(set, set.Main));
            Assert.Contains("Invalid closed type query", failure.Message);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void StableSignatureSurvivesReorderedTypeAndMethodRows()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "operations.dll");
            ProducerFixture.Emit(path, Implementation);
            BindingDeclarations source;
            int token;
            using (var first = AssemblySet.Open(path))
            {
                first.LoadFile(typeof(SharpJs.BCL.RuntimeModule).Assembly.Location);
                var formatter = new TypeNameFormatter(first);
                (source, _) = BindingDeclarationReader.Read(first.Main, formatter);
                token = BindingScanner.Attach(first.Main, source, formatter).Operations[RuntimeOp.DivI4].Token;
            }
            ProducerFixture.Emit(path, "class Before { public void Added() {} }",
                Implementation.Replace("    [Wire", "    static long Apply(long x, long y) => x - y;\n    [Wire", StringComparison.Ordinal));
            using var current = AssemblySet.Open(path);
            var linked = BindingScanner.Attach(current.Main, source, new(current));
            var target = linked.Operations[RuntimeOp.DivI4];
            Assert.NotEqual(token, target.Token);
            Assert.Equal(target.Token, MetadataTokens.GetToken(target.Handle));
            Assert.Equal("divide", Assert.Single(linked.Modules).Names[target.Handle]);
            var method = current.Main.Metadata.GetMethodDefinition(target.Handle);
            Assert.Equal("int32 Apply(int32, int32)", Naming.MethodSignatureText(method.DecodeSignature(new TypeNameFormatter(current), Instantiation.Empty), "Apply"));
        }
        finally { directory.Delete(true); }
    }

    [Theory]
    [InlineData("static class Ops", "static class Other")]
    [InlineData("static class Ops", "class Ops")]
    [InlineData("math.js", "replaced.js")]
    [InlineData("divide", "other")]
    [InlineData("int Apply", "long Apply")]
    [InlineData("int x", "byte x")]
    [InlineData("int Apply", "int ApplyOther")]
    public void IncompatibleImplementationsNeverInheritTheOldMethodRow(string original, string change)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "operations.dll");
            ProducerFixture.Emit(path, Implementation);
            BindingDeclarations source;
            using (var first = AssemblySet.Open(path))
            {
                first.LoadFile(typeof(SharpJs.BCL.RuntimeModule).Assembly.Location);
                (source, _) = BindingDeclarationReader.Read(first.Main, new(first));
            }
            ProducerFixture.Emit(path, Implementation.Replace(original, change, StringComparison.Ordinal));
            using var current = AssemblySet.Open(path);
            Assert.Throws<InvalidDataException>(() => BindingScanner.Attach(current.Main, source, new(current)));
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void ApplicationCannotFillTheToolProducerSlotEvenWithAnIdenticalCopy()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, BindingScanner.BclAssemblyFileName);
            File.Copy(typeof(SharpJs.BCL.RuntimeModule).Assembly.Location, path);
            using var set = AssemblySet.Open(path);
            var diagnostics = new List<Diagnostic>();
            var table = BindingScanner.LoadBuiltIns(set, diagnostics);
            Assert.Empty(table.Operations);
            Assert.Equal(DiagnosticIds.UnmappedApi, Assert.Single(diagnostics).Id);
        }
        finally { directory.Delete(true); }
    }

    [Theory]
    [InlineData("0.0.40.0", true, false)]
    [InlineData("0.1.40.0", true, true)]
    [InlineData("0.5.0.0", true, true)]
    [InlineData("1.0.0.0", true, false)]
    [InlineData("0.1.0.0", false, false)]
    public void ApplicationPlatformRequiresCompatibleVersionAndPublicProtocol(string version, bool complete, bool accepted)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, BindingScanner.CoreWebAssemblyFileName);
            var source = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../src/SharpJs.Web"));
            var entry = Path.Combine(directory.FullName, "Program.dll");
            EmitAssembly(entry, """[SharpJs.Web.Chunk("entry.js")] public static class Entry { public static int Read() => 1; }""");
            EmitAssembly(path, $"global using System; [assembly: System.Reflection.AssemblyVersion(\"{version}\")]",
                File.ReadAllText(Path.Combine(source, "IShapeObject.cs")), File.ReadAllText(Path.Combine(source, "Attributes.cs")),
                File.ReadAllText(Path.Combine(source, "Contract/ChunkAttribute.cs")).Replace("string export", complete ? "string export" : "int number", StringComparison.Ordinal)
                    .Replace("Export = export;", complete ? "Export = export;" : "Export = number.ToString();", StringComparison.Ordinal));
            using var set = AssemblySet.Open(entry, [directory.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.Equal(path, set.Find(ContractNames.WebAssembly)?.Path);
            if (accepted)
            {
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                Assert.Contains("export function Read()", Assert.Single(result.Files, f => f.RelativePath == "entry.js").Content);
            }
            else
            {
                Assert.Empty(result.Files);
                Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains(ContractNames.WebAssembly));
            }
        }
        finally { directory.Delete(true); }
    }
}
