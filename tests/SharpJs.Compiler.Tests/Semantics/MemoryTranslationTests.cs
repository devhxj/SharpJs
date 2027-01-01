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
    public Task NativeAddressesBecomeTypedReferencesOnlyAtManagedBoundaries() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static unsafe class Probe
        {
            private static int Bump(ref int x) => ++x;
            private static ref T At<T>(T* pointer) where T : unmanaged => ref *pointer;
            private static void Ignore(ref int x) { }

            public static int Call(int x)
            {
                byte* bytes = stackalloc byte[8];
                int* p = (int*)(bytes + 1);
                *p = x;
                int first = Bump(ref *p);
                int second = Bump(ref At(p));
                return first + second + *p;
            }
            public static int Choose(int x)
            {
                int* p = stackalloc int[] { x };
                ref int cell = ref (x > 0 ? ref *p : ref x);
                ++cell;
                return cell + *p;
            }
            public static int Unsigned(int x)
            {
                ushort* p = stackalloc ushort[] { (ushort)x };
                ref ushort item = ref At(p);
                item++;
                return p[0] + item;
            }
            public static int Defer(int x)
            {
                int* pointer = null;
                Ignore(ref *pointer);
                return x;
            }
        }
        """, [int.MinValue, -1, 0, 3, int.MaxValue], module =>
        {
            var functions = Functions(module);
            Assert.Single(Calls(functions["Call"], "MemoryReference"));
            Assert.Single(Calls(functions["Choose"], "MemoryReference"));
            Assert.Empty(Calls(functions["Bump"], "MemoryReference"));
        });

    [Fact]
    public async Task UnalignedWindowsAliasPinnedAndStackStorageUntilTheirOwnScopeEnds()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("probe.js")]
            public static unsafe class Api
            {
                public static int Access(int x)
                {
                    byte* bytes = stackalloc byte[32];
                    *(int*)(bytes + 1) = x;
                    var ints = new Span<int>(bytes + 1, 3);
                    ints[1] = ints[0] + 7;
                    *(ushort*)(bytes + 5) = 45;
                    return (int)bytes[1] + *(int*)(bytes + 5) + ints[1];
                }
                public static int Pin(int x)
                {
                    var bytes = new byte[32];
                    int total = 0;
                    for (int i = 0; i < x; i++)
                    {
                        fixed (byte* p = bytes)
                        {
                            *(int*)(p + 1) = i;
                            if (i % 2 == 0) continue;
                            total += p[1];
                        }
                    }
                    return total;
                }
                public static int Pins(int x)
                {
                    var bytes = new byte[32];
                    fixed (byte* p = bytes)
                    {
                        fixed (byte* q = &bytes[1]) { if (q != p + 1) return -1; }
                        *(int*)(p + 1) = x;
                        return (int)bytes[1];
                    }
                }
                public static long Wide(long n)
                {
                    byte* p = stackalloc byte[32];
                    *(long*)(p + 3) = n;
                    var w = new Span<ulong>(p + 3, 3);
                    w[1] = 0xFFFFFFFFFFFFFFFFUL;
                    w[2] = 0;
                    w[..2].CopyTo(w[1..]);
                    ulong[] data = w.ToArray();
                    return data[2] == ulong.MaxValue ? (long)w[1] : -2;
                }
                public static double Floating(double n)
                {
                    byte* p = stackalloc byte[24];
                    var w = new Span<double>(p + 3, 2);
                    w[0] = n;
                    *(double*)(p + 11) = w[0] + 0.5;
                    return w[1];
                }
                public static long PinWide(long x)
                {
                    long[] a = [1, 2, 3, 4, 5];
                    fixed (long* p = a)
                    fixed (long* q = &a[1])
                    {
                        if (p + 1 != q || p[4] != 5) return -1;
                        a[1] = x;
                        if (*q != x) return -2;
                        var bytes = new Span<byte>(p, 40);
                        bytes[8] = 0x23;
                        if (a[1] != ((x & ~255L) | 0x23)) return -3;
                        new Span<long>(p, 2).CopyTo(a.AsSpan(1));
                        if (a[1] != 1 || p[2] != ((x & ~255L) | 0x23)) return -4;
                        a.AsSpan(2, 2).CopyTo(new Span<long>(p, 2));
                        return *p + a[1];
                    }
                }
                public static double PinDouble(double x)
                {
                    double[] items = [x];
                    fixed (double* p = items) *p += 1.25;
                    return items[0];
                }
                public static int Nested(int n)
                {
                    int sum = 0;
                    byte* last = null;
                    for (int i = 0; i < n; i++)
                    {
                        var bytes = new byte[8];
                        try
                        {
                            fixed (byte* p = bytes)
                            {
                                byte* slot = stackalloc byte[8];
                                last = slot;
                                *last = (byte)i;
                                p[1] = 3;
                                if (i == 2) throw new InvalidOperationException();
                            }
                        }
                        catch (InvalidOperationException) { sum++; }
                        finally { sum += bytes[1]; }
                        sum += *last;
                    }
                    return sum;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var module = Assert.Single(result.Files, f => f.RelativePath == "bcl/MemoryModule.js").Content;
        Assert.Contains("new DataView(", module);
        Assert.Contains("MemoryRelease(", js);
        Assert.Contains(result.MethodTranslations, m => m.Method.Contains(" Pin(") && m.VisitedNodes.Contains("PinnedRegion"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.deepEqual([p.Access(1), p.Access(65536), p.Access(-7)], [91, 131162, 339]);
                assert.equal(p.Pins(0x1234), 0x34);
                assert.equal(p.Pin(1024), 65536);
                assert.equal(p.Nested(5), 26);
                assert.equal(p.Wide(-99n), -99n);
                assert.equal(p.Wide(9007199254740993n), 9007199254740993n);
                assert.equal(p.Wide(-(1n << 63n)), -(1n << 63n));
                assert.equal(p.Floating(1.25), 1.75);
                assert.equal(p.PinWide(0x1234n), 0x1223n + 4n);
                assert.equal(p.PinWide(-7n), -256n + 0x23n + 4n);
                assert.equal(p.PinDouble(-1.75), -0.5);
                """);
        }
        finally { dir.Delete(true); }
    }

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
        using var set = AssemblySet.Open(path, [directory, TestRuntime.Directory]);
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
            [SharpJs.Web.Chunk("pin.js")]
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
        using var set = AssemblySet.Open(path, [dir, TestRuntime.Directory]);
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
            [SharpJs.Web.Chunk("args.js")]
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
            [SharpJs.Web.Chunk("generic.js")]
            public static class GenericMemory
            {
                public static unsafe int Size<T>() where T : unmanaged => sizeof(T);
            }
            """);
        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnsupportedGenericExport);
    }
}
