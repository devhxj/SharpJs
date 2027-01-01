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

        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.MethodTranslations, m => m.VisitedNodes.Contains("LdVirtFtn") && m.Structured);
        var module = Assert.Single(result.Files, f => f.RelativePath == "control.js").Content;
        Assert.DoesNotContain("$pc", module);
        // calli supplies the receiver in the argument list. Only the pointer
        // itself goes through the resolver.
        var runtime = Assert.Single(result.Files, f => f.RelativePath == "bcl/MemoryModule.js").Content;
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
    public async Task InstancePointerDoesNotImplyAClosedReceiver()
    {
        // 同一个 ldftn 可以交给 calli。显式的 null 接收者要等到方法中第一次解引用才抛出。
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("InstanceCalli", b =>
        {
            var signature = b.MethodSig(true, 0, r => r.Type().Int32(), p => p.Int32());
            var calli = b.Metadata.AddStandaloneSignature(signature);
            b.AddClass(TypeAttributes.Public, "", "Receiver",
            [
                new("Read", signature, Attributes: MethodAttributes.Public, Body: il =>
                {
                    il.LoadArgument(1);
                    il.OpCode(ILOpCode.Ret);
                }),
                new("Visit", signature, Attributes: MethodAttributes.Public, Body: il =>
                {
                    var dereference = il.DefineLabel();
                    il.LoadArgument(1);
                    il.Branch(ILOpCode.Brtrue, dereference);
                    il.LoadConstantI4(91);
                    il.OpCode(ILOpCode.Ret);
                    il.MarkLabel(dereference);
                    il.LoadArgument(0);
                    il.LoadArgument(1);
                    il.OpCode(ILOpCode.Callvirt);
                    il.Token(MetadataTokens.MethodDefinitionHandle(1));
                    il.OpCode(ILOpCode.Ret);
                })
            ], addModuleAttr: false);
            var visit = b.LastMethodHandle();
            b.AddStaticClass("", "Pointer",
            [
                new("Run", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()), Body: il =>
                {
                    il.OpCode(ILOpCode.Ldnull);
                    il.LoadArgument(0);
                    il.OpCode(ILOpCode.Ldftn);
                    il.Token(visit);
                    il.OpCode(ILOpCode.Calli);
                    il.Token(calli);
                    il.OpCode(ILOpCode.Ret);
                })
            ], modulePath: "pointer.js");
        });
        var run = Assembly.Load(File.ReadAllBytes(path)).GetType("Pointer", true)!.GetMethod("Run")!
            .CreateDelegate<Func<int, int>>();
        Assert.Equal(91, run(0));
        Assert.Throws<NullReferenceException>(() => run(1));
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "pointer.js");
        Assert.Single(Calls(module, "ResolveFunctionPointer"));
        await Execute(new DirectoryInfo(Path.GetDirectoryName(path)!), result, """
            import assert from "node:assert/strict";
            import { Run } from "./pointer.js";
            assert.equal(Run(0), 91);
            assert.throws(() => Run(1), { name: "System.NullReferenceException" });
            """);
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

        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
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

    [Fact]
    public async Task StoredPointerToActionConvertsItsArgumentBeforeTheSideEffect()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("ActionPointer", b =>
        {
            var action = b.AddTypeRef(b.CoreLib, "System", "Action`1");
            var closed = b.AddTypeSpec(t => t.GenericInstantiation(action, 1, false).AddArgument().Char());
            var ctor = b.AddMemberRef(closed, ".ctor", b.VoidMethodSig(true, 0, p => p.Object(), p => p.IntPtr()));
            var invoke = b.AddMemberRef(closed, "Invoke", b.VoidMethodSig(true, 0, p => p.GenericTypeParameter(0)));
            var field = new BlobBuilder();
            new BlobEncoder(field).FieldSignature().Int32();
            var result = MetadataTokens.FieldDefinitionHandle(1);
            var signature = b.VoidMethodSig(false, 0, p => p.Char());
            AssemblyBuilder.MethodSpec Store(string name, int delta) => new(name, signature, Body: il =>
            {
                il.LoadArgument(0);
                il.LoadConstantI4(delta);
                il.OpCode(ILOpCode.Add);
                il.OpCode(ILOpCode.Stsfld);
                il.Token(result);
                il.OpCode(ILOpCode.Ret);
            });
            b.AddStaticClass("", "Actions", [
                Store("First", 1), Store("Second", 2),
                new("Run", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()), Body: il =>
                {
                    var second = il.DefineLabel();
                    var join = il.DefineLabel();
                    il.LoadArgument(0);
                    il.Branch(ILOpCode.Brtrue, second);
                    il.OpCode(ILOpCode.Ldftn);
                    il.Token(MetadataTokens.MethodDefinitionHandle(1));
                    il.StoreLocal(0);
                    il.Branch(ILOpCode.Br, join);
                    il.MarkLabel(second);
                    il.OpCode(ILOpCode.Ldftn);
                    il.Token(MetadataTokens.MethodDefinitionHandle(2));
                    il.StoreLocal(0);
                    il.MarkLabel(join);
                    il.OpCode(ILOpCode.Ldnull);
                    il.LoadLocal(0);
                    il.OpCode(ILOpCode.Newobj);
                    il.Token(ctor);
                    il.LoadConstantI4('A');
                    il.OpCode(ILOpCode.Callvirt);
                    il.Token(invoke);
                    il.OpCode(ILOpCode.Ldsfld);
                    il.Token(result);
                    il.OpCode(ILOpCode.Ret);
                }, LocalSignature: b.AddStandaloneSignature([0x07, 0x01, 0x18]))
            ], modulePath: "actions.js", staticFields: [("Value", b.Metadata.GetOrAddBlob(field))]);
        });
        var method = Assembly.Load(File.ReadAllBytes(path)).GetType("Actions", true)!.GetMethod("Run")!;
        var run = method.CreateDelegate<Func<int, int>>();
        int[] expected = [run(0), run(1)];
        Assert.Equal([66, 67], expected);
        using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
        var compiled = SharpJsCompiler.Compile(set);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        Assert.Contains("charCodeAt", Assert.Single(compiled.Files, f => f.RelativePath == "actions.js").Content);
        var output = Path.Combine(Path.GetDirectoryName(path)!, "actions");
        compiled.WriteTo(output);
        var runner = Path.Combine(output, "run.mjs");
        await File.WriteAllTextAsync(runner, """
            import { Run } from "./actions.js";
            process.stdout.write(JSON.stringify([Run(0), Run(1)]));
            """, TestContext.Current.CancellationToken);
        var actual = await NodeHostClient.RunFileAsync(runner, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(actual.ExitCode == 0, actual.Stderr);
        Assert.Equal(expected, JsonSerializer.Deserialize<int[]>(actual.Stdout));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SharedPointerBindsOnlyAtTheDelegateConstructor(bool projected)
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("SharedPointer", b => WriteSharedPointer(b, projected));
        var method = Assembly.Load(File.ReadAllBytes(path)).GetType("Pointers", true)!.GetMethod("Run")!;
        var run = method.CreateDelegate<Func<int, string?, int>>();
        int[] expected = [run(0, null), run(0, "x"), run(1, null), run(1, "x")];
        Assert.Equal([224, 124, 668, 568], expected);

        using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Assert.Single(result.Files, f => f.RelativePath == "pointers.js").Content;
        Assert.Equal(projected, module.Contains("charCodeAt", StringComparison.Ordinal));
        // 两个 Invoke 的常量使用单码元字面量，直接 calli 仍接收数值。
        var literals = Nodes(Parse(result, "pointers.js")).OfType<Acornima.Ast.StringLiteral>().Select(n => n.Value).ToArray();
        Assert.Equal(projected, literals.Contains("\u0001"));
        Assert.Equal(projected, literals.Contains("\u0002"));
        Assert.DoesNotContain("\u0003", literals);
        Assert.DoesNotContain("fromCharCode", module);
        var output = Path.Combine(Path.GetDirectoryName(path)!, "modules");
        result.WriteTo(output);
        var runner = Path.Combine(output, "run.mjs");
        await File.WriteAllTextAsync(runner, """
            import { Run } from "./pointers.js";
            process.stdout.write(JSON.stringify([Run(0, null), Run(0, "x"), Run(1, null), Run(1, "x")]));
            """, TestContext.Current.CancellationToken);
        var actual = await NodeHostClient.RunFileAsync(runner, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(actual.ExitCode == 0, actual.Stderr);
        Assert.Equal(expected, JsonSerializer.Deserialize<int[]>(actual.Stdout));
    }

    /// <summary>控制流汇合后，同一局部变量依次用于绑定首参、普通静态委托和 calli。</summary>
    private static void WriteSharedPointer(AssemblyBuilder b, bool projected)
    {
        // char 需要在回调入口还原为码元，uint 返回值在 JS 层按无符号数表示。
        void Input(SignatureTypeEncoder type) { if (projected) type.Char(); else type.Int32(); }
        void Output(SignatureTypeEncoder type) { if (projected) type.UInt32(); else type.Int32(); }
        var unary = b.AddTypeRef(b.CoreLib, "System", "Func`2");
        var binary = b.AddTypeRef(b.CoreLib, "System", "Func`3");
        var closed = b.AddTypeSpec(t =>
        {
            var args = t.GenericInstantiation(unary, 2, false);
            Input(args.AddArgument());
            Output(args.AddArgument());
        });
        var open = b.AddTypeSpec(t =>
        {
            var args = t.GenericInstantiation(binary, 3, false);
            args.AddArgument().Object();
            Input(args.AddArgument());
            Output(args.AddArgument());
        });
        var ctor = b.VoidMethodSig(true, 0, p => p.Object(), p => p.IntPtr());
        var closedCtor = b.AddMemberRef(closed, ".ctor", ctor);
        var openCtor = b.AddMemberRef(open, ".ctor", ctor);
        var unaryInvoke = b.AddMemberRef(closed, "Invoke", b.MethodSig(true, 0,
            r => r.Type().GenericTypeParameter(1), p => p.GenericTypeParameter(0)));
        var binaryInvoke = b.AddMemberRef(open, "Invoke", b.MethodSig(true, 0,
            r => r.Type().GenericTypeParameter(2), p => p.GenericTypeParameter(0), p => p.GenericTypeParameter(1)));
        var score = b.MethodSig(false, 0, r => Output(r.Type()), p => p.Object(), Input);
        var calli = b.Metadata.AddStandaloneSignature(score);
        var locals = b.AddStandaloneSignature([0x07, 0x01, 0x18]); // native int
        AssemblyBuilder.MethodSpec Score(string name, int bonus) => new(name, score, Body: il =>
        {
            il.LoadArgument(0);
            il.OpCode(ILOpCode.Ldnull);
            il.OpCode(ILOpCode.Ceq);
            il.LoadArgument(1);
            il.OpCode(ILOpCode.Add);
            il.LoadConstantI4(bonus);
            il.OpCode(ILOpCode.Add);
            il.OpCode(ILOpCode.Ret);
        });
        b.AddStaticClass("", "Pointers",
        [
            Score("First", 0),
            Score("Second", 4),
            new("Run", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32(), p => p.String()), Body: il =>
            {
                var second = il.DefineLabel();
                var join = il.DefineLabel();
                il.LoadArgument(0);
                il.Branch(ILOpCode.Brtrue, second);
                il.OpCode(ILOpCode.Ldftn);
                il.Token(MetadataTokens.MethodDefinitionHandle(1));
                il.StoreLocal(0);
                il.Branch(ILOpCode.Br, join);
                il.MarkLabel(second);
                il.OpCode(ILOpCode.Ldftn);
                il.Token(MetadataTokens.MethodDefinitionHandle(2));
                il.StoreLocal(0);
                il.MarkLabel(join);

                // 百位为闭合委托的结果，十位直接传入非空首参，个位通过 calli 传入 null。
                il.LoadArgument(1);
                il.LoadLocal(0);
                il.OpCode(ILOpCode.Newobj);
                il.Token(closedCtor);
                il.LoadConstantI4(1);
                il.OpCode(ILOpCode.Callvirt);
                il.Token(unaryInvoke);
                il.LoadConstantI4(100);
                il.OpCode(ILOpCode.Mul);
                il.OpCode(ILOpCode.Ldnull);
                il.LoadLocal(0);
                il.OpCode(ILOpCode.Newobj);
                il.Token(openCtor);
                il.LoadString(b.Metadata.GetOrAddUserString("x"));
                il.LoadConstantI4(2);
                il.OpCode(ILOpCode.Callvirt);
                il.Token(binaryInvoke);
                il.LoadConstantI4(10);
                il.OpCode(ILOpCode.Mul);
                il.OpCode(ILOpCode.Add);
                il.OpCode(ILOpCode.Ldnull);
                il.LoadConstantI4(3);
                il.LoadLocal(0);
                il.OpCode(ILOpCode.Calli);
                il.Token(calli);
                il.OpCode(ILOpCode.Add);
                il.OpCode(ILOpCode.Ret);
            }, LocalSignature: locals)
        ], modulePath: "pointers.js");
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
