using System.Reflection.Metadata;
using System.Text.Json;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class SourceMapTests
{
    private static string Corpus(string project, string file) => Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory, "..", "..", "..", "..", "corpus", project, "bin", "Release", "net11.0", file));

    private static CompilationResult Compile(string path, bool enabled = true)
    {
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        return SharpJsCompiler.Compile(set, sourceMap: enabled);
    }

    [Theory]
    [InlineData("suspension", "Suspension.dll", "suspension.js", "Suspension.cs", "Trace = 1;", 20, 17)]
    [InlineData("suspension", "Suspension.dll", "suspension.js", "Suspension.cs", "Trace = Trace * 10 + 2", 26, 13)]
    [InlineData("suspension", "Suspension.dll", "suspension.js", "Suspension.cs", "yield seed * 2 | 0", 60, 9)]
    [InlineData("suspension", "Suspension.dll", "suspension.js", "Suspension.cs", "await 0", 61, 9)]
    [InlineData("async-delegates-generics", "AsyncDelegatesGenerics.dll", "async-cases.js", "AsyncDelegatesGenerics.cs", "Mark(\"B\")", 437, 13)]
    [InlineData("greetings", "Greetings.dll", "features/greetings.js", "Greetings.cs", "Hello, ", 7, 49)]
    [InlineData("ilspy-adoption", "ILSpyAdoption.dll", "ilspy-adoption.js", "ILSpyAdoption.cs", "DivideInt32(12, check)", 680, 14)]
    [InlineData("ilspy-adoption", "ILSpyAdoption.dll", "ilspy-adoption.js", "ILSpyAdoption.cs", "DivideInt32(6, step)", 681, 14)]
    [InlineData("ilspy-adoption", "ILSpyAdoption.dll", "ilspy-adoption.js", "ILSpyAdoption.cs", "return Math.imul(x, scale)", 619, 31)]
    [InlineData("exceptions", "Exceptions.dll", "exceptions.js", "Exceptions.cs", "null-arg", 32, 28)]
    [InlineData("exceptions", "Exceptions.dll", "exceptions.js", "Exceptions.cs", "null-reference", 424, 13)]
    [InlineData("two-modules", "TwoModules.dll", "a.js", "A.cs", "RecordFilter(accept)", 54, 42)]
    [InlineData("scenario-int32", "scenario-int32.dll", "scenario-int32.js", "ScenarioInt32.cs", "return a + b | 0;", 6, 44)]
    [InlineData("scenario-int32", "scenario-int32.dll", "scenario-int32.js", "ScenarioInt32.cs", " = RemainderInt32(x, y);", 79, 13)]
    [InlineData("scenario-boolean", "scenario-boolean.dll", "scenario-boolean.js", "ScenarioBoolean.cs", "DivideInt32(24, value)", 128, 9)]
    public async Task NodeReadsOriginalStatementPosition(string project, string dll, string jsPath,
        string sourceFile, string marker, int expectedLine, int expectedColumn)
    {
        var path = Corpus(project, dll);
        var result = Compile(path);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var plain = Compile(path, enabled: false);
        Assert.DoesNotContain(plain.Files, f => f.RelativePath.EndsWith(".map", StringComparison.Ordinal));
        Assert.Equal(plain.ModuleDependencies.ToArray(), result.ModuleDependencies.ToArray());
        var js = result.Files.Single(f => f.RelativePath == jsPath).Content;
        var sourceMap = result.Files.Single(f => f.RelativePath == jsPath + ".map").Content;
        Assert.Equal(plain.Files.Single(f => f.RelativePath == jsPath).Content
            + "//# sourceMappingURL=" + Path.GetFileName(jsPath) + ".map\n", js);
        Assert.Equal(sourceMap, Compile(path).Files.Single(f => f.RelativePath == jsPath + ".map").Content);
        using var json = JsonDocument.Parse(sourceMap);
        Assert.Equal(3, json.RootElement.GetProperty("version").GetInt32());
        Assert.False(json.RootElement.TryGetProperty("sourcesContent", out _));
        Assert.Equal(Path.GetFileName(jsPath), json.RootElement.GetProperty("file").GetString());

        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        result.WriteTo(dir);
        var runner = Path.Combine(dir, "resolve.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(runner, $$"""
            import { readFileSync } from "node:fs";
            import { SourceMap } from "node:module";
            const module = new URL("./{{jsPath}}", import.meta.url);
            const sourceMap = new SourceMap(JSON.parse(readFileSync(new URL(module.href + ".map"), "utf8")));
            const lines = readFileSync(module, "utf8").split("\n");
            const line = lines.findIndex(s => s.includes({{JsonSerializer.Serialize(marker)}}));
            const column = {{(marker == "RecordFilter(accept)" || marker.StartsWith("DivideInt32(", StringComparison.Ordinal) ? $"lines[line].indexOf({JsonSerializer.Serialize(marker)})" : "lines[line].length - lines[line].trimStart().length")}};
            const hit = sourceMap.findEntry(line, column);
            if (hit.generatedColumn !== column || hit.generatedLine !== line) throw Error("wrong generated location");
            process.stdout.write(JSON.stringify(hit));
            """, cancellation);
        var node = await NodeHostClient.RunFileAsync(runner, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
        using var mapped = JsonDocument.Parse(node.Stdout);
        Assert.EndsWith("/" + sourceFile, mapped.RootElement.GetProperty("originalSource").GetString(), StringComparison.Ordinal);
        Assert.Equal(expectedLine, mapped.RootElement.GetProperty("originalLine").GetInt32() + 1);
        Assert.Equal(expectedColumn, mapped.RootElement.GetProperty("originalColumn").GetInt32() + 1);
    }

    [Fact]
    public async Task InlinedCallMapsToTheThrowingExpression()
    {
        var result = Compile(Corpus("readable-structures", "ReadableStructures.dll"));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        result.WriteTo(dir);
        var runner = Path.Combine(dir, "inlined.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(runner, """
            import { readFileSync } from "node:fs";
            import { SourceMap } from "node:module";
            const url = new URL("./readable-structures.js", import.meta.url);
            const lines = readFileSync(url, "utf8").split("\n");
            const map = new SourceMap(JSON.parse(readFileSync(new URL(url.href + ".map"), "utf8")));
            const row = lines.findIndex(line => line.includes("DivideInt32(120, divisor)"));
            const col = lines[row].indexOf("DivideInt32(");
            const hit = map.findEntry(row, col);
            if (hit.generatedColumn <= lines[row].indexOf("return")) throw Error("missing expression mark");
            process.stdout.write(String(hit.originalLine + 1));
            """, token);
        var node = await NodeHostClient.RunFileAsync(runner, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("660", node.Stdout);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("mismatch")]
    [InlineData("malformed")]
    public void UnusableSymbolsNeverIntroduceInventedLocations(string state)
    {
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        var path = Path.Combine(dir, "Greetings.dll");
        var pdb = Path.ChangeExtension(path, ".pdb");
        File.Copy(Corpus("greetings", "Greetings.dll"), path);
        if (state == "mismatch") File.Copy(Corpus("exceptions", "Exceptions.pdb"), pdb);
        if (state == "malformed") File.WriteAllText(pdb, "invalid");
        var result = Compile(path);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Files, f => f.RelativePath == "features/greetings.js.map");
        Assert.DoesNotContain("sourceMappingURL", result.Files.Single(f => f.RelativePath == "features/greetings.js").Content, StringComparison.Ordinal);
        if (state == "malformed")
            Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.InvalidDebugSymbols && d.Severity == DiagnosticSeverity.Warning);
        File.Copy(Corpus("greetings", "Greetings.pdb"), pdb, overwrite: true);
        Assert.Contains(Compile(path).Files, f => f.RelativePath == "features/greetings.js.map");
    }

    [Fact]
    public void UnsupportedCallDiagnosticIncludesSequencePointAndIlOffset()
    {
        var path = Corpus("greetings", "Greetings.dll");
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        var bindings = new BindingTable([new BindingEntry("string System.String::Concat(string, string)",
            "", "test refusal", Kind: BindingKind.Reject)]);
        var result = ProducerFixture.Compile(set, bindings, sourceMap: true);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Severity == DiagnosticSeverity.Error
            && d.Message.Contains("Greetings.cs(7,49)", StringComparison.Ordinal)
            && d.Message.Contains("IL_", StringComparison.Ordinal));
    }

    [Fact]
    public void AsyncMethodMapsBothManagedAndRecoveredBodies()
    {
        var result = Compile(Corpus("extensions", "Extensions.dll"));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var native = result.Files.Single(f => f.RelativePath == "async-ext.js.map");
        Assert.Contains("Extensions.cs", native.Content, StringComparison.Ordinal);
        var js = result.Files.Single(f => f.RelativePath == "async-ext.js");
        Assert.Contains("export async function ValueTaskYield(", js.Content, StringComparison.Ordinal);
        Assert.Contains("sourceMappingURL=async-ext.js.map", js.Content, StringComparison.Ordinal);
    }

    [Fact]
    public void BootstrapModulesMapToTheirOwnSourceDocuments()
    {
        var result = Compile(Corpus("exceptions", "Exceptions.dll"));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var runtime = result.Files.Single(f => f.RelativePath == "bcl/ExceptionModule.js.map").Content;
        Assert.Contains("ExceptionModule.", runtime, StringComparison.Ordinal);
        Assert.DoesNotContain("Exceptions.cs", runtime, StringComparison.Ordinal);
        // 该模块的字符串操作可以全部内联，不再产生悬空的实现或映射。
        Assert.DoesNotContain(result.Files, f => f.RelativePath is "bcl/StringModule.js" or "bcl/StringModule.js.map");
        var strings = Compile(Corpus("bcl-bindings", "BclBindings.dll"));
        Assert.True(strings.Success, string.Join("\n", strings.Diagnostics));
        var bindings = strings.Files.Single(f => f.RelativePath == "bcl/StringModule.js.map").Content;
        Assert.Contains("StringModule.cs", bindings, StringComparison.Ordinal);
        Assert.DoesNotContain("BclBindings.cs", bindings, StringComparison.Ordinal);
    }

    [Fact]
    public void SymbolsPreserveDocumentChangesAndHiddenPointsWithinOneMethod()
    {
        var compilation = TranslationTest.CreateCompilation("Lines", [], """
            public static class Test
            {
                public static int Compute(int n)
                {
            #line 24 "first.cs"
                    n += 1;
            #line hidden
                    n += 2;
            #line 45 "second.cs"
                    return n;
            #line default
                }
            }
            """);
        using var pe = new MemoryStream();
        using var pdb = new MemoryStream();
        var emit = compilation.Emit(pe, pdb, cancellationToken: TestContext.Current.CancellationToken,
            options: new Microsoft.CodeAnalysis.Emit.EmitOptions(
                debugInformationFormat: Microsoft.CodeAnalysis.Emit.DebugInformationFormat.PortablePdb));
        Assert.True(emit.Success, string.Join("\n", emit.Diagnostics));
        pdb.Position = 0;
        using var provider = MetadataReaderProvider.FromPortablePdbStream(pdb);
        var reader = provider.GetMetadataReader();
        var symbols = new ILSpyPortableSymbols(reader, "Lines.pdb");
        var method = Assert.Single(reader.MethodDebugInformation).ToDefinitionHandle();
        var points = symbols.GetSequencePoints(method);
        Assert.Equal("Portable PDB", symbols.Description);
        Assert.Equal("Lines.pdb", symbols.SourceFileName);
        Assert.Equal([24, SequencePoint.HiddenLine, 45], points.Select(p => p.StartLine));
        Assert.Equal("first.cs", points[0].DocumentUrl);
        Assert.Equal("second.cs", points[2].DocumentUrl);
        Assert.Equal(0, points[0].Offset);
        Assert.True(points[2].Offset > points[1].Offset);
        Assert.Equal(45, points[2].EndLine);
        Assert.True(points[2].EndColumn > points[2].StartColumn);
    }
}
