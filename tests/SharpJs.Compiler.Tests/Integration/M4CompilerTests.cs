using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class M4CompilerTests
{
    [Fact]
    public void Compile_TlaModuleInCycle_ReportsSJS0013AndEmitsNoArtifacts()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("TlaCycleMod", b =>
        {
            b.AddStaticClass("", "ModB",
            [
                new("GetFromA", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(2)); // ModA.GetFromB
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "b.js");

            b.AddStaticClass("", "ModA",
            [
                new("GetFromB", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(1)); // ModB.GetFromA
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "a.js");
        });

        var result = SharpJsCompiler.Compile(set, topLevelAwaitModules: new HashSet<string>(StringComparer.Ordinal) { "b.js" });

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.TlaInCycle && d.Severity == DiagnosticSeverity.Error);
        Assert.Empty(result.Files);
    }

    [Fact]
    public void Compile_TlaModuleAcyclic_SucceedsAndEmitsTopLevelAwait()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("TlaAcyclicMod", b =>
        {
            b.AddStaticClass("", "ModB",
            [
                new("Value", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldc_i4_7);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "b.js");

            b.AddStaticClass("", "ModA",
            [
                new("CallB", b.MethodSig(false, 0, r => r.Type().Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Call);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(1)); // ModB.Value
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "a.js");
        });

        var result = SharpJsCompiler.Compile(set, topLevelAwaitModules: new HashSet<string>(StringComparer.Ordinal) { "b.js" });

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Diagnostics, static d => d.Id == DiagnosticIds.TlaInCycle);
        var modB = result.Files.Single(static f => f.RelativePath == "b.js");
        Assert.Contains("await ", modB.Content, StringComparison.Ordinal);
    }

    [Fact]
    public void Compile_GenericMonomorphization_EmitsSpecializedClassesAndMethods()
    {
        var dll = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "corpus", "async-delegates-generics", "bin", "Release", "net11.0", "AsyncDelegatesGenerics.dll"));
        using var set = AssemblySet.Open(dll, TestRuntime.SearchDirectories(dll));
        var result = SharpJsCompiler.Compile(set);

        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var delegatesJs = result.Files.Single(static f => f.RelativePath == "delegates.js").Content;
        var companion = Assert.Single(result.Files, f => f.RelativePath == "GenericBox.js").Content;
        Assert.Contains("class GenericBox {", delegatesJs);
        // int 实例完全局部化。跨模块的 string 实例仍需保留类型登记。
        Assert.DoesNotContain("\"GenericBox<System.Int32>\"", delegatesJs);
        Assert.Contains("this.Value = value | 0;", delegatesJs);
        Assert.Contains("export class GenericBox {", companion);
        Assert.Contains("\"GenericBox<System.String>\"", companion);
        Assert.Contains("import { GenericBox as GenericBox$1 }", delegatesJs);
        Assert.Contains("new GenericBox$1(s)", delegatesJs);
        Assert.Contains("new GenericBox(x)", delegatesJs);
        Assert.Contains("function Identity(value)", delegatesJs);
        Assert.Contains("Identity(42) + Identity(10)", delegatesJs);
        var text = Assert.Single(result.MethodTranslations, m => m.Method.Contains(" Identity(string)", StringComparison.Ordinal) &&
            m.Instantiation == "::<string>").JsName;
        Assert.Matches(@"^Identity\$[0-9a-f]{16}$", text);
        Assert.Contains($"function {text}(value)", delegatesJs);
        Assert.Contains($"{text}(\"hello\")", delegatesJs);
        var asyncDts = result.Files.Single(static f => f.RelativePath == "async-cases.d.ts").Content;
        Assert.Contains("Promise<number>", asyncDts, StringComparison.Ordinal);
        Assert.Contains("Promise<void>", asyncDts, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(SharpJs.Tests.SynchronousWaitCases.Calls), MemberType = typeof(SharpJs.Tests.SynchronousWaitCases))]
    public void ExplicitBlockingDenialsApplyToReachableHelpers(string call)
    {
        var result = Infrastructure.TranslationTest.CompileApplication(
            SharpJs.Tests.SynchronousWaitCases.Source(call), set => SharpJsCompiler.Compile(set));
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi &&
            d.Message.Contains("blocking-over-async", StringComparison.Ordinal));
    }

    [Fact]
    public void Compile_BlockingOverAsync_ReportsSJS0009()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BlockAsyncMod", b =>
        {
            var taskRef = b.AddTypeRef(b.CoreLib, "System.Threading.Tasks", "Task");
            var waitMethod = b.AddMemberRef(taskRef, "Wait", b.VoidMethodSig(true, 0));
            b.AddStaticClass("", "Blocker",
            [
                new("WaitOnTask", b.VoidMethodSig(false, 0, p => p.Type(taskRef, isValueType: false)), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Ldarg_0);
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(waitMethod);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "blocker.js");
        });

        var result = SharpJsCompiler.Compile(set);

        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, static d => d.Id == DiagnosticIds.UnmappedApi && d.Severity == DiagnosticSeverity.Error);
    }
}
