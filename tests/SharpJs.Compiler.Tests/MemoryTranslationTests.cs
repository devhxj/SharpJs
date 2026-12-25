using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class MemoryTranslationTests : TranslationTest
{
    [Fact]
    public async Task MemoryBlocksMatchCoreClrAndPreserveIndependentBuffers()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("MemoryBlocks", b =>
        {
            var locals = b.AddStandaloneSignature([0x07, 0x02, 0x18, 0x18]);
            var word = b.AddTypeRef(b.CoreLib, "System", "Int32");
            b.AddStaticClass("", "Blocks",
            [
                new("Copy", b.MethodSig(false, 0, r => r.Type().Int32(), p => p.Int32()),
                    Body: enc =>
                    {
                        void Size() { enc.OpCode(ILOpCode.Sizeof); enc.Token(word); }
                        void Allocate(int index)
                        {
                            Size();
                            enc.OpCode(ILOpCode.Conv_u);
                            enc.OpCode(ILOpCode.Localloc);
                            enc.StoreLocal(index);
                        }
                        Allocate(0);
                        Allocate(1);
                        enc.LoadLocal(0);
                        enc.LoadArgument(0);
                        Size();
                        enc.OpCode(ILOpCode.Initblk);
                        enc.LoadLocal(1);
                        enc.LoadLocal(0);
                        Size();
                        enc.OpCode(ILOpCode.Cpblk);
                        enc.LoadLocal(0);
                        enc.LoadConstantI4(42);
                        enc.OpCode(ILOpCode.Stind_i1);
                        enc.LoadLocal(1);
                        enc.OpCode(ILOpCode.Ldind_i4);
                        enc.LoadLocal(0);
                        enc.OpCode(ILOpCode.Ldind_u1);
                        enc.OpCode(ILOpCode.Xor);
                        enc.OpCode(ILOpCode.Ret);
                    }, LocalSignature: locals)
            ], modulePath: "blocks.js");
        });
        var copy = Assembly.Load(File.ReadAllBytes(path)).GetType("Blocks", true)!
            .GetMethod("Copy")!.CreateDelegate<Func<int, int>>();
        int[] inputs = [0, 1, -1, 258];
        var expected = inputs.Select(copy).ToArray();
        Assert.Equal([42, 0x0101012B, -43, 0x02020228], expected);
        var directory = Path.GetDirectoryName(path)!;
        using var set = AssemblySet.Open(path, [directory, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var method = Assert.Single(result.MethodTranslations, m => m.Assembly == "MemoryBlocks");
        Assert.True(method.Structured);
        foreach (var kind in new[] { "LocAlloc", "Cpblk", "Initblk", "SizeOf" })
            Assert.Contains(kind, method.VisitedNodes);
        await CheckOutput(result, directory, """
            import { Copy } from "./blocks.js";
            process.stdout.write(JSON.stringify([0, 1, -1, 258].map(x => Copy(x))));
            """, expected);
    }

    [Fact]
    public async Task FixedArrayWritesAndSizeOfUseTheOriginalStorageAndLayout()
    {
        const string module = """
            using System.Runtime.InteropServices;
            [SharpJs.Web.ESModule("pin.js")]
            public static class Pin
            {
                [StructLayout(LayoutKind.Sequential, Pack = 2)]
                struct Pair { public byte First; public int Last; }
                [StructLayout(LayoutKind.Explicit, Size = 17)]
                struct Union { [FieldOffset(3)] public int A; [FieldOffset(4)] public short B; }
                [System.Runtime.CompilerServices.InlineArray(5)]
                struct Five { private Pair first; }
                enum Flag : ushort { First }
                struct Nested { public byte Header; public Pair Payload; public Flag Flag; }
                public static unsafe int Run(int x)
                {
                    var data = new[] { x, 2 };
                    fixed (int* p = data)
                        p[1] = p[0] + sizeof(Pair);
                    return data[1] + sizeof(Union) * 100 + sizeof(Five) * 10000 + sizeof(Nested) * 1000000;
                }
            }
            """;
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        var path = Path.Combine(dir, "PinLayout.dll");
        EmitAssembly(path, module);
        var run = Assembly.Load(File.ReadAllBytes(path)).GetType("Pin", true)!
            .GetMethod("Run")!.CreateDelegate<Func<int, int>>();
        Assert.Equal(10_301_708, run(2));
        using var set = AssemblySet.Open(path, [dir, AssemblySet.FrameworkDirectory]);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var method = Assert.Single(result.MethodTranslations, m => m.Assembly == "PinLayout");
        foreach (var name in new[] { "PinnedRegion", "GetPinnableReference", "SizeOf" })
            Assert.True(method.VisitedNodes.Contains(name), name + " " + string.Join(", ", method.Decisions));
        await CheckOutput(result, dir, """
            import { Run } from "./pin.js";
            process.stdout.write(JSON.stringify([Run(2), Run(-1)]));
            """, [run(2), run(-1)]);
    }

    [Fact]
    public async Task ArglistCountsOnlyOptionalArguments()
    {
        // CoreCLR on Unix does not execute managed varargs. Compile Roslyn's
        // real vararg signature and exercise the actual JS arguments object.
        var result = Compile("""
            using System;
            [SharpJs.Web.ESModule("args.js")]
            public static class Arguments
            {
                public static int Count(int first, __arglist)
                {
                    ArgIterator args = new ArgIterator(__arglist);
                    return args.GetRemainingCount() + first;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.MethodTranslations, m => m.VisitedNodes.Contains("Arglist"));
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        await CheckOutput(result, dir, """
            import { Count } from "./args.js";
            process.stdout.write(JSON.stringify([Count(1), Count(2, 11), Count(3, 22, 33)]));
            """, [1, 3, 5]);
    }

    private static async Task CheckOutput(CompilationResult result, string dir, string script, int[] expected)
    {
        result.WriteTo(dir);
        var path = Path.Combine(dir, "check.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(path, script, cancellation);
        var run = await NodeHostClient.RunFileAsync(path, cancellationToken: cancellation);
        Assert.True(run.ExitCode == 0, run.Stderr);
        Assert.Equal(System.Text.Json.JsonSerializer.Serialize(expected), run.Stdout);
    }

    [Fact]
    public void MemoryNodesInErasedGenericBodiesRemainRejected()
    {
        var result = Compile("""
            [SharpJs.Web.ESModule("generic.js")]
            public static class GenericMemory
            {
                public static unsafe int Size<T>() where T : unmanaged => sizeof(T);
            }
            """);
        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnsupportedGenericExport);
    }
}
