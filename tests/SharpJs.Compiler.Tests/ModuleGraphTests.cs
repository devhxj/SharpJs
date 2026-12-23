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
        Assert.Contains("__types.js", error.Message, StringComparison.Ordinal);
        Assert.Contains(awaited, error.Message, StringComparison.Ordinal);
        Assert.Contains(new ModuleDependency(Entry, "__types.js"), result.ModuleDependencies);
        Assert.Contains(new ModuleDependency("__types.js", "target.js"), result.ModuleDependencies);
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
        Assert.Contains("../__types.js", result.Files.Single(f => f.RelativePath == Entry).Content, StringComparison.Ordinal);
        Assert.Contains("./target.js", result.Files.Single(f => f.RelativePath == "__types.js").Content, StringComparison.Ordinal);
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
        var table = new BindingTable([new BindingEntry(signature, name, "", "static bridge",
            SelfHosted: new SelfHostedBinding(set.Main, method, MetadataTokens.GetToken(method), name))]);
        var result = SharpJsCompiler.Compile(set, table);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(new ModuleDependency("entry.mjs", "__bindings.js"), result.ModuleDependencies);
        Assert.Contains(new ModuleDependency("__bindings.js", "__types.js"), result.ModuleDependencies);
        Assert.Contains(new ModuleDependency("__types.js", "entry.mjs"), result.ModuleDependencies);
        var dir = Path.GetDirectoryName(set.Main.Path)!;
        result.WriteTo(dir);
        var file = Path.Combine(dir, "bridge.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, "import { Call } from './entry.mjs'; process.stdout.write(String(Call()));", cancellation);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("7", node.Stdout);

        var blocked = SharpJsCompiler.Compile(set, table, new HashSet<string> { "entry.mjs" });
        Assert.Empty(blocked.Files);
        Assert.Contains(blocked.Diagnostics, d => d.Id == DiagnosticIds.TlaInCycle && d.Message.Contains("__bindings.js", StringComparison.Ordinal));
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
    public void InternalTypeInitializerReadingEntryFieldAlsoWarns()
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
                    enc.OpCode(ILOpCode.Pop);
                    enc.OpCode(ILOpCode.Ret);
                })
            ], addModuleAttr: false);
        });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var warning = Assert.Single(result.Diagnostics, d => d.Id == DiagnosticIds.SyncCycleCctorTdz);
        Assert.Contains("__types.js", warning.Message, StringComparison.Ordinal);
        Assert.Contains("entry.js", warning.Message, StringComparison.Ordinal);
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
            // entry -> __types.js (Bridge) -> target -> entry. Upstream only points into the cycle.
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
    [InlineData("./entry%231%25.js", true)]
    [InlineData("../sub/entry%231%25.js", true)]
    [InlineData("./entry%231%25.js?copy=1", true)]
    [InlineData("entry%231%25.js", false)]
    [InlineData("../../sub/entry%231%25.js", false)]
    [InlineData("./entry#1%.js", false)]
    public void RelativeImportResolvesLocalUrlWithoutTreatingPackageNamesAsPaths(string specifier, bool cyclic)
    {
        using var fixture = new MetadataFixture();
        using var set = Import(fixture, specifier);
        var result = SharpJsCompiler.Compile(set, topLevelAwaitModules: new HashSet<string> { Entry });
        Assert.Equal(cyclic, result.Diagnostics.Any(d => d.Id == DiagnosticIds.TlaInCycle));
        Assert.Equal(cyclic, result.Files.IsEmpty);
        Assert.Equal(!cyclic, result.Success);
    }

    [Fact]
    public void MissingReservedModuleFailsBeforePrinting()
    {
        using var fixture = new MetadataFixture();
        using var set = Import(fixture, "../__types.js");
        var result = SharpJsCompiler.Compile(set);
        Assert.Empty(result.Files);
        var error = Assert.Single(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi);
        Assert.Contains("__types.js", error.Message, StringComparison.Ordinal);
    }

    private static AssemblySet Import(MetadataFixture fixture, string specifier) =>
        fixture.OpenSingle("ExplicitImport", b =>
        {
            var sig = b.VoidMethodSig(false, 0);
            b.AddStaticClass("", "Entry",
            [
                new("External", sig, Attributes: MethodAttributes.Private | MethodAttributes.Static, Body: null),
                new("Run", sig, Body: AssemblyBuilder.CallRetBody(MetadataTokens.MethodDefinitionHandle(1)))
            ], modulePath: Entry);
            var attr = b.AddTypeRef(b.CoreLib, "SharpJs.Web", "ESImportAttribute");
            var ctor = b.AddMemberRef(attr, ".ctor", b.VoidMethodSig(true, 0, p => p.String(), p => p.String()));
            var data = new BlobBuilder();
            data.WriteUInt16(1);
            data.WriteSerializedString(specifier);
            data.WriteSerializedString("Run");
            data.WriteUInt16(0);
            b.Metadata.AddCustomAttribute(MetadataTokens.MethodDefinitionHandle(1), ctor, b.Metadata.GetOrAddBlob(data));
        });
}
