using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class ModuleGraphTests
{
    private const string Entry = "sub/entry#1%.js";
    private const MethodAttributes Cctor = MethodAttributes.Private | MethodAttributes.Static |
        MethodAttributes.SpecialName | MethodAttributes.RTSpecialName;

    [Fact]
    public void PruningTracksAllImportsAndDistinguishesValuesFromPropertyKeys()
    {
        var program = new Acornima.Parser().ParseModule("""
            import { old } from "./a.js";
            import { dead as select, live as key, unused as name } from "./a.js";
            import { pick, other } from "./a.js";
            import "./a.js";
            export { other as name };
            export { forward as old } from "./a.js";
            export class Box { select() { return { name: this.select, pick, [key]: this[key] }; } }
            """);
        var documents = new List<ModuleDocument> { new("app.js", program, false, null, null) };
        var helpers = new SortedSet<string>(["old", "dead", "live", "unused", "pick", "other", "forward"], StringComparer.Ordinal);
        RuntimeImports.Prune(documents, "a.js", helpers);
        Assert.Equal(["forward", "live", "other", "pick"], helpers.ToArray());
        var imports = Assert.Single(documents).Program.Body.OfType<Acornima.Ast.ImportDeclaration>().ToArray();
        Assert.Equal(["key", "pick", "other"], imports.SelectMany(i => i.Specifiers).Select(s => s.Local.Name));
        Assert.Single(imports, i => i.Specifiers.Count == 0);
    }

    [Theory]
    [InlineData("export * from './a.js';")]
    [InlineData("import * as ns from './a.js'; export { ns };")]
    public void NamespaceAccessKeepsTheCompleteExportSet(string source)
    {
        var program = new Acornima.Parser().ParseModule(source);
        var documents = new List<ModuleDocument> { new("app.js", program, false, null, null) };
        var helpers = new SortedSet<string>(["first", "second"], StringComparer.Ordinal);
        RuntimeImports.Prune(documents, "a.js", helpers);
        Assert.Equal(["first", "second"], helpers.ToArray());
        Assert.Same(program, Assert.Single(documents).Program);
    }

    [Theory]
    [InlineData(Entry)]
    [InlineData("target.js")]
    public void TlaCycleThroughInternalTypeRejectsAllArtifacts(string awaited)
    {
        using var fixture = new MetadataFixture();
        using var set = CreateBridge(fixture, readField: false);
        var result = SharpJsCompiler.Compile(set, topLevelAwaitModules: new HashSet<string> { awaited });

        var error = Assert.Single(result.Diagnostics, d => d.Id == DiagnosticIds.TlaInCycle);
        Assert.Equal(DiagnosticSeverity.Error, error.Severity);
        Assert.Contains("target.js", error.Message, StringComparison.Ordinal);
        Assert.Contains(awaited, error.Message, StringComparison.Ordinal);
        Assert.Contains(new ModuleDependency(Entry, "target.js"), result.ModuleDependencies);
        Assert.Contains(new ModuleDependency("target.js", Entry), result.ModuleDependencies);
        Assert.Empty(result.Files);
    }

    [Fact]
    public void UnrelatedTlaImporterOfACycleIsAllowed()
    {
        using var fixture = new MetadataFixture();
        using var set = CreateBridge(fixture, readField: false);
        var result = SharpJsCompiler.Compile(set, topLevelAwaitModules: new HashSet<string> { "upstream.js" });
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains("await Promise.resolve()", result.Files.Single(f => f.RelativePath == "upstream.js").Content, StringComparison.Ordinal);
        Assert.Contains("../target.js", result.Files.Single(f => f.RelativePath == Entry).Content, StringComparison.Ordinal);
        Assert.Contains("_Bridge {", result.Files.Single(f => f.RelativePath == Entry).Content, StringComparison.Ordinal);
        Assert.Contains("./sub/entry%231%25.js", result.Files.Single(f => f.RelativePath == "target.js").Content, StringComparison.Ordinal);
    }

    [Fact]
    public async Task BindingCallingInternalTypeCanCallBackIntoModule()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BindingBridge", b =>
        {
            var sig = b.MethodSig(false, 0, r => r.Type().Int32());
            b.AddStaticClass("", "Entry",
            [
                new("Call", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(3))),
                new("Result", sig, Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldc_i4_7);
                    enc.OpCode(ILOpCode.Ret);
                })
            ], modulePath: "entry.mjs");
            b.AddStaticClass("", "Api", [new("Read", sig, Body: null)], addModuleAttr: false);
            b.AddStaticClass("", "Polyfill",
                [new("Read", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(5)))],
                addModuleAttr: false);
            b.AddStaticClass("", "Helper",
                [new("Invoke", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(2)))],
                addModuleAttr: false);
        });
        var method = MetadataTokens.MethodDefinitionHandle(4);
        const string signature = "int32 Api::Read()";
        var name = JsNaming.HashName(signature);
        var table = new BindingTable([new BindingEntry(signature, name, "static bridge",
            SelfHosted: new SelfHostedBinding(set.Main, method, MetadataTokens.GetToken(method), name, "bridge/polyfill.js"))]);
        var result = ProducerFixture.Compile(set, table);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(new ModuleDependency("entry.mjs", "bridge/polyfill.js"), result.ModuleDependencies);
        Assert.Contains(new ModuleDependency("bridge/polyfill.js", "entry.mjs"), result.ModuleDependencies);
        Assert.Contains("class $BindingBridge_Helper", result.Files.Single(f => f.RelativePath == "bridge/polyfill.js").Content);
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(dir);
        var file = Path.Combine(dir, "bridge.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, "import { Call } from './entry.mjs'; process.stdout.write(String(Call()));", cancellation);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("7", node.Stdout);

        var blocked = ProducerFixture.Compile(set, table, new HashSet<string> { "entry.mjs" });
        Assert.Empty(blocked.Files);
        Assert.Contains(blocked.Diagnostics, d => d.Id == DiagnosticIds.TlaInCycle && d.Message.Contains("bridge/polyfill.js", StringComparison.Ordinal));
    }

    [Fact]
    public async Task StaticOnlyCallEmitsOwnerAndRunsItsInitializerInNode()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("StaticOnly", b =>
        {
            var sig = b.VoidMethodSig(false, 0);
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().Int32();
            b.AddStaticClass("", "Entry",
                [new("Invoke", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(2)))],
                modulePath: "entry.mjs");
            b.AddStaticClass("", "State", [], modulePath: "state.mjs",
                staticFields: [("Counter", b.Metadata.GetOrAddBlob(field))]);
            b.AddStaticClass("", "Helper",
            [
                new("Run", sig, Body: AssemblyBuilder.RetBody),
                new(".cctor", sig, Attributes: Cctor, Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldc_i4_7);
                    enc.OpCode(ILOpCode.Stsfld);
                    enc.Token(MetadataTokens.FieldDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Ret);
                })
            ], addModuleAttr: false);
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Reachability.Types, t => t.DisplayName == "Helper");
        Assert.Contains(result.Reachability.Methods, m => m.DisplayName.Contains("Helper::void .cctor()", StringComparison.Ordinal));
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(dir);
        var runner = Path.Combine(dir, "run.mjs");
        await File.WriteAllTextAsync(runner, """
            import { Invoke } from "./entry.mjs";
            import { Counter } from "./state.mjs";
            Invoke();
            process.stdout.write(String(Counter));
            """, TestContext.Current.CancellationToken);
        var executed = await NodeHostClient.RunFileAsync(runner, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(executed.ExitCode == 0, executed.Stderr);
        Assert.Equal("7", executed.Stdout);
    }

    [Fact]
    public async Task LocalInitializerReadsModuleStorageAfterDeclarations()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("InternalRead", b =>
        {
            var sig = b.VoidMethodSig(false, 0);
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().Int32();
            b.AddStaticClass("", "Entry",
                [new("Run", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(2)))],
                modulePath: "entry.js", staticFields: [("Value", b.Metadata.GetOrAddBlob(field))]);
            b.AddStaticClass("", "Helper",
            [
                new("Run", sig, Body: AssemblyBuilder.RetBody),
                new(".cctor", sig, Attributes: Cctor, Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldsfld);
                    enc.Token(MetadataTokens.FieldDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Ldc_i4_7);
                    enc.OpCode(ILOpCode.Add);
                    enc.OpCode(ILOpCode.Stsfld);
                    enc.Token(MetadataTokens.FieldDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Ret);
                })
            ], addModuleAttr: false);
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Diagnostics, d => d.Id == DiagnosticIds.SyncCycleCctorTdz);
        var script = Assert.Single(result.Files, f => f.RelativePath == "entry.js").Content;
        var fieldPosition = script.IndexOf("let Value", StringComparison.Ordinal);
        var classPosition = script.IndexOf("class $InternalRead_Helper", StringComparison.Ordinal);
        Assert.True(classPosition >= 0 && classPosition < fieldPosition && fieldPosition < script.LastIndexOf("Value =", StringComparison.Ordinal), script);
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(dir);
        var runner = Path.Combine(dir, "run.mjs");
        await File.WriteAllTextAsync(runner, """
            import { Run, Value } from "./entry.js";
            Run();
            Run();
            process.stdout.write(String(Value));
            """, TestContext.Current.CancellationToken);
        var executed = await NodeHostClient.RunFileAsync(runner, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(executed.ExitCode == 0, executed.Stderr);
        Assert.Equal("7", executed.Stdout);
    }

    [Fact]
    public void CctorFieldReadWithReturnPathThroughInternalTypesWarns()
    {
        using var fixture = new MetadataFixture();
        using var set = CreateBridge(fixture, readField: true);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var warning = Assert.Single(result.Diagnostics, d => d.Id == DiagnosticIds.SyncCycleCctorTdz);
        Assert.Contains(Entry, warning.Message, StringComparison.Ordinal);
        Assert.Equal(DiagnosticSeverity.Warning, warning.Severity);
        Assert.NotEmpty(result.Files);
    }

    private static AssemblySet CreateBridge(MetadataFixture fixture, bool readField) =>
        fixture.OpenSingle("ViaInternal", b =>
        {
            // entry (Bridge) -> target -> entry. Upstream only points into the cycle.
            var sig = b.VoidMethodSig(false, 0);
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().Int32();
            b.AddStaticClass("", "Entry",
            [
                new("Run", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(3))),
                new("Finish", sig, Body: AssemblyBuilder.RetBody)
            ], modulePath: Entry, staticFields: [("Value", b.Metadata.GetOrAddBlob(field))]);
            b.AddStaticClass("", "Bridge",
                [new("Forward", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(4)))],
                addModuleAttr: false);
            b.AddStaticClass("", "Target",
            [
                new("Back", sig, Body: readField ? AssemblyBuilder.RetBody : AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(2))),
                new(".cctor", sig, Attributes: Cctor, Body: enc =>
                {
                    if (readField)
                    {
                        enc.OpCode(ILOpCode.Ldsfld);
                        enc.Token(MetadataTokens.FieldDefinitionHandle(1));
                        enc.OpCode(ILOpCode.Pop);
                    }
                    enc.OpCode(ILOpCode.Ret);
                })
            ], modulePath: "target.js");
            b.AddStaticClass("", "Upstream",
                [new("Start", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(1)))],
                modulePath: "upstream.js");
        });

    [Theory]
    [InlineData("./sub/entry%231%25.js", true)]
    [InlineData("./other/../sub/entry%231%25.js", true)]
    [InlineData("./sub/entry%231%25.js?copy=1", true)]
    [InlineData("sub/entry%231%25.js", false)]
    [InlineData("../../sub/entry%231%25.js", false)]
    [InlineData("./sub/entry#1%.js", false)]
    public void RelativeImportResolvesLocalUrlWithoutTreatingPackageNamesAsPaths(string specifier, bool cyclic)
    {
        var parser = new Acornima.Parser();
        var entry = new ModuleDocument(Entry, parser.ParseModule("import '../peer.js';"), true, null, null);
        var peer = new ModuleDocument("peer.js", parser.ParseModule($"import '{specifier}';"), false, null, null);
        var errors = new List<Diagnostic>();
        var edges = ModuleGraph.Link([entry, peer], errors, Modules.GeneratedModules.Defaults);
        Assert.Contains(new ModuleDependency(Entry, "peer.js"), edges);
        Assert.Equal(cyclic, edges.Contains(new ModuleDependency("peer.js", Entry)));
        Assert.Equal(cyclic, errors.Any(d => d.Id == DiagnosticIds.TlaInCycle));
    }

    [Fact]
    public void MissingPlannedModuleFailsBeforePrinting()
    {
        var document = new ModuleDocument("entry.js", new Acornima.Parser().ParseModule("import './planned.js';"), false, null, null);
        var errors = new List<Diagnostic>();
        ModuleGraph.Link([document], errors, new Modules.GeneratedModules("runtime.mjs", ["planned.js"]));
        var error = Assert.Single(errors, d => d.Id == DiagnosticIds.UnmappedApi);
        Assert.Contains("planned.js", error.Message, StringComparison.Ordinal);
    }
}
