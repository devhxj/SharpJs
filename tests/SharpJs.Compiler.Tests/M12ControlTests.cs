using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>
/// M12 focused coverage for hand-written control-flow CIL that ordinary C#
/// cannot emit. TryFault is already covered by M3ExceptionTests.
/// </summary>
public sealed class M12ControlTests : TranslationTest
{
    [Fact]
    public async Task HandWrittenLdVirtFtnThroughCalliMatchesCoreClr()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("M12Control", b =>
        {
            var objectCtor = b.AddMemberRef(b.ObjectRef, ".ctor", b.VoidMethodSig(true, 0));
            var locals = b.AddStandaloneSignature([0x07, 0x02, 0x1C, 0x18]);
            var calli = b.AddStandaloneSignature(CalliSignature(b));

            b.AddClass(
                TypeAttributes.Public | TypeAttributes.BeforeFieldInit,
                "",
                "Base",
                [
                    new(".ctor", b.VoidMethodSig(true, 0),
                        Attributes: MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName,
                        Body: enc => { enc.LoadArgument(0); enc.OpCode(ILOpCode.Call); enc.Token(objectCtor); enc.OpCode(ILOpCode.Ret); }),
                    new("Twice", b.MethodSig(true, 0, r => r.Type().Int32(), p => p.Int32()),
                        Attributes: MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.NewSlot | MethodAttributes.HideBySig,
                        Body: enc => { enc.LoadArgument(1); enc.LoadConstantI4(10); enc.OpCode(ILOpCode.Add); enc.OpCode(ILOpCode.Ret); }),
                ],
                addModuleAttr: false);

            b.AddStaticClass("", "ControlCases",
            [
                new("VirtualPointer", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()), Body: enc =>
                {
                    enc.OpCode(ILOpCode.Newobj);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(1)); // Base::.ctor
                    enc.OpCode(ILOpCode.Dup);
                    enc.OpCode(ILOpCode.Ldvirtftn);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(2)); // Base::Twice
                    enc.StoreLocal(1);
                    enc.LoadArgument(0);
                    enc.LoadLocal(1);
                    enc.OpCode(ILOpCode.Calli);
                    enc.Token(calli);
                    enc.OpCode(ILOpCode.Ret);
                }, LocalSignature: locals, MaxStack: 5),
            ], modulePath: "control.js");
        });

        var assembly = Assembly.Load(File.ReadAllBytes(path));
        var type = assembly.GetType("ControlCases", true)!;
        var virtualPointer = type.GetMethod("VirtualPointer")!.CreateDelegate<Func<int, int>>();
        Assert.Equal(15, virtualPointer(5));

        using var set = AssemblySet.Open(path, [Path.GetDirectoryName(path)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.MethodTranslations, m => m.VisitedNodes.Contains("LdVirtFtn") && m.Structured);
        var module = Assert.Single(result.Files, f => f.RelativePath == "control.js").Content;
        Assert.DoesNotContain("$pc", module);
        // The generated adapter takes the receiver as its first parameter.
        // bind(null, receiver) supplies that parameter while leaving `this`
        // unbound; verify the exact helper contract in the emitted runtime.
        var runtime = Assert.Single(result.Files, f => f.RelativePath == "runtime.mjs").Content;
        Assert.Contains("function ResolveFunctionPointer", runtime);

        var output = Path.Combine(Path.GetDirectoryName(path)!, "m12-control");
        result.WriteTo(output);
        var runner = Path.Combine(output, "run.mjs");
        await File.WriteAllTextAsync(runner, """
            import { VirtualPointer } from "./control.js";
            process.stdout.write(JSON.stringify([VirtualPointer(5)]));
            """, TestContext.Current.CancellationToken);
        var run = await NodeHostClient.RunFileAsync(runner, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(run.ExitCode == 0, run.Stderr);
        using var json = JsonDocument.Parse(run.Stdout);
        Assert.Equal(15, json.RootElement[0].GetInt32());
    }

    [Fact]
    public async Task HandWrittenStaticFunctionPointerThroughCalliStillMatchesCoreClr()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("M12StaticCalli", b =>
        {
            var calli = b.AddStandaloneSignature(StaticCalliSignature(b));
            b.AddStaticClass("", "StaticCalliCases",
            [
                new("AddTen", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()), Body: enc =>
                {
                    enc.LoadArgument(0);
                    enc.LoadConstantI4(10);
                    enc.OpCode(ILOpCode.Add);
                    enc.OpCode(ILOpCode.Ret);
                }),
                new("Invoke", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()), Body: enc =>
                {
                    enc.LoadArgument(0);
                    enc.OpCode(ILOpCode.Ldftn);
                    enc.Token(MetadataTokens.MethodDefinitionHandle(1));
                    enc.OpCode(ILOpCode.Calli);
                    enc.Token(calli);
                    enc.OpCode(ILOpCode.Ret);
                }),
            ], modulePath: "static-calli.js");
        });

        var assembly = Assembly.Load(File.ReadAllBytes(path));
        var type = assembly.GetType("StaticCalliCases", true)!;
        var invoke = type.GetMethod("Invoke")!.CreateDelegate<Func<int, int>>();
        Assert.Equal(15, invoke(5));

        using var set = AssemblySet.Open(path, [Path.GetDirectoryName(path)!, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.MethodTranslations, m => m.VisitedNodes.Contains("CallIndirect") && m.Structured);
        var output = Path.Combine(Path.GetDirectoryName(path)!, "static-calli");
        result.WriteTo(output);
        var runner = Path.Combine(output, "run.mjs");
        await File.WriteAllTextAsync(runner, """
            import { Invoke } from "./static-calli.js";
            process.stdout.write(JSON.stringify([Invoke(5)]));
            """, TestContext.Current.CancellationToken);
        var run = await NodeHostClient.RunFileAsync(runner, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(run.ExitCode == 0, run.Stderr);
        using var json = JsonDocument.Parse(run.Stdout);
        Assert.Equal(15, json.RootElement[0].GetInt32());
    }

    private static byte[] CalliSignature(AssemblyBuilder b) => CalliSignature(b, instance: true);

    private static byte[] StaticCalliSignature(AssemblyBuilder b) => CalliSignature(b, instance: false);

    private static byte[] CalliSignature(AssemblyBuilder b, bool instance)
    {
        var blob = new BlobBuilder();
        var encoder = new BlobEncoder(blob).MethodSignature(SignatureCallingConvention.Default, 0, instance);
        encoder.Parameters(1, out var ret, out var parameters);
        ret.Type().Int32();
        parameters.AddParameter().Type().Int32();
        return blob.ToArray();
    }
}
