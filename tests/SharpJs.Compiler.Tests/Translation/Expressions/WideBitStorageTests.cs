using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class WideBitStorageTests : TranslationTest
{
    [Fact]
    public Task ZeroTestsCombineBitwiseTruncationsAtTheResult() =>
        CompareExports("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                static ulong Bits(int x) => x == 0 ? 0UL : 0x8000000000000001UL;
                public static int Single(int x) => (Bits(x) & (1UL << x)) != 0 ? 1 : 0;
                public static int Reverse(int x) => ((1UL << x) & Bits(x)) == 0 ? 1 : 0;
                public static int Nested(int x) => (((Bits(x) + 1) | (1UL << x)) ^ (3UL << x)) != 0 ? 1 : 0;
                public static int Plain(int x) => (Bits(x) & Bits(-x)) == 0 ? 1 : 0;
                public static int Shift(int x) => (Bits(x) & (2UL << x)) != 0 ? 1 : 0;
                public static int Signed(int x) => ((long)Bits(x) & (1L << x)) > 0 ? 1 : 0;
                public static int Wrapped(int x) => (ulong)(long)x + 1UL > 0 ? 1 : 0;
                public static int Order(int x) => Bits(x) > 100UL ? 1 : 0;
            }
            """, [int.MinValue, -65, -1, 0, 1, 31, 32, 62, 63, 64, 127, int.MaxValue], module =>
            {
                var methods = Functions(module);
                foreach (var name in new[] { "Single", "Reverse", "Nested" })
                {
                    Assert.Single(Calls(methods[name], "Bits"));
                    var width = Assert.Single(Truncations(name));
                    Assert.Contains(Nodes(methods[name]).OfType<CallExpression>(), c =>
                        c.Callee == width && c.Arguments is [_, NonLogicalBinaryExpression { Operator: Operator.BitwiseAnd or Operator.BitwiseXor }]);
                }
                Assert.Empty(Truncations("Plain"));
                foreach (var name in new[] { "Shift", "Signed", "Wrapped", "Order" })
                    Assert.Single(Truncations(name));

                IEnumerable<MemberExpression> Truncations(string name) =>
                    Nodes(methods[name]).OfType<MemberExpression>().Where(m =>
                        m.Property is Identifier { Name: "asUintN" or "asIntN" });
            });

    [Fact]
    public Task LoopMasksKeepLowBitsAcrossStoresAndSignedShifts() =>
        CompareExports("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Bits(int x)
                {
                    ulong bits = 1;
                    for (int i = 0; i < 3; i++) bits |= 1UL << (x + i);
                    return (int)bits ^ (int)(bits >> 32) ^ (int)(bits & 1);
                }

                public static int Signed(int x)
                {
                    long bits = 5;
                    for (int i = 0; i < 2; i++) bits ^= 1L << (x + i);
                    bits = ~bits;
                    return (short)bits + (int)(bits >> 60) + (int)(bits >>> 60);
                }

                public static int Compare(int x)
                {
                    ulong bits = 1;
                    for (int i = 0; i < 2; i++) bits |= 1UL << (x + i);
                    return (bits != 0 ? 1 : 0) + (bits == 0x6000000000000001UL ? 2 : 0)
                        + ((bits & 0x4000000000000003UL) == 0x4000000000000003UL ? 4 : 0);
                }

                public static int Choice(int x)
                {
                    ulong bits = 1;
                    for (int i = 0; i < 2; i++) bits |= 1UL << (x + i);
                    int low = (short)(x < 60 ? bits : 0x4000000000000005UL);
                    int other = (int)((x < 60 ? 0x4000000000000007UL : bits) & 15);
                    return (x < 60 ? bits : 0x4000000000000003UL) == 0x4000000000000001UL ? -1 : low ^ other;
                }

                private static int calls;
                private static int Next(int x) => x + calls++;
                public static int Effects(int x)
                {
                    calls = 0;
                    ulong bits = 1;
                    for (int i = 0; i < 2; i++) bits |= 1UL << Next(x);
                    return calls * 10 + ((bits & 1) != 0 ? 1 : 0);
                }
            }
            """, [-65, -1, 0, 1, 31, 32, 51, 52, 53, 60, 61, 62, 63, 64, 65], module =>
            {
                var methods = Functions(module);
                foreach (var name in new[] { "Bits", "Signed", "Compare", "Choice", "Effects" })
                    Assert.Contains(Nodes(methods[name]).OfType<VariableDeclarator>(), local => local.Init is BigIntLiteral);
                Assert.Single(Calls(methods["Effects"], "Next"));
                Assert.Empty(module.Body.OfType<ImportDeclaration>());
            });

    [Fact]
    public Task PrivateCallsPreserveMasksAcrossReturnsAndArguments() =>
        CompareExports("""
            struct Set
            {
                private ulong bits;

                private static ulong Range(int x)
                {
                    if (x < 0) return ulong.MaxValue;
                    ulong mask = 1;
                    for (int i = 0; i < 3; i++) mask |= 1UL << (x + i);
                    return mask;
                }

                public void Add(int x) => bits |= Range(x);
                public int Check(int x) => (int)bits ^ (int)(bits >> 32) ^ (int)(bits >> x);
            }

            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private static int calls;
                private static int Next(int x) => x + calls++;
                private static ulong Choose(ulong mask, int x)
                {
                    switch (x)
                    {
                        case 0: return 0x4000000000000001UL;
                        case 1: return 0x4000000000000002UL;
                        case 2: return 0x4000000000000003UL;
                        case 3: return 0x4000000000000004UL;
                        case 4: return 0x4000000000000005UL;
                        default: return x < 0 ? mask : mask | (1UL << x);
                    }
                }

                private static int Low(ulong bits, int x) => (int)(bits & 63) + (int)((bits >> x) & 1);
                public static int Pass(int x)
                {
                    calls = 0;
                    ulong mask = 1;
                    for (int i = 0; i < 2; i++) mask |= 1UL << Next(x);
                    int value = Low(Choose(mask, Next(x - 2)), x);
                    return calls * 100 + value + Low(0x4000000000000005UL, x);
                }

                public static int Fields(int x)
                {
                    Set set = default;
                    set.Add(x);
                    set.Add(x + 1);
                    return set.Check(x);
                }
            }
            """, [-65, -1, 0, 1, 2, 3, 4, 5, 31, 32, 51, 52, 53, 60, 61, 62, 63, 64], module =>
            {
                var methods = Functions(module);
                Assert.Equal(2, Calls(methods["Pass"], "Next").Count());
                Assert.Empty(Calls(methods["Choose"], "Number"));
                Assert.Contains(Nodes(methods["Pass"]).OfType<VariableDeclarator>(), local => local.Init is BigIntLiteral);
            });

    [Fact]
    public Task DelegateAndNumericUsesKeepPrivateSignaturesExact() =>
        CompareExports("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private static ulong Make(int x)
                {
                    ulong bits = 1;
                    for (int i = 0; i < 2; i++) bits |= 1UL << (x + i);
                    return bits;
                }

                private static ulong Mixed(ulong bits, int x) => bits | (1UL << x);

                public static int Invoke(int x)
                {
                    System.Func<int, ulong> f = Make;
                    return (int)(Make(x) & 7) + (int)(f(x) + 2);
                }

                public static int Arithmetic(int x)
                {
                    ulong mask = 1;
                    for (int i = 0; i < 2; i++) mask |= 1UL << (x + i);
                    return (int)(Mixed(mask, x) & 7) + (int)(Mixed(mask, x) + 2);
                }
            }
            """, [0, 1, 3, 5, 13, 26, 31, 32, 47, 50, 51, 52, 53, 62, 63], module =>
            {
                var methods = Functions(module);
                Assert.Contains(Nodes(methods["Make"]).OfType<VariableDeclarator>(), local => local.Init is BigIntLiteral);
                Assert.Empty(Calls(methods["Mixed"], "Number"));
            });

    [Fact]
    public Task ArrayAndNumericBoundariesRetainAllBits() =>
        CompareExports("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private static ulong Build(int x)
                {
                    ulong value = 1;
                    for (int i = 0; i < 2; i++) value |= 1UL << (x + i);
                    return value;
                }

                public static int Array(int x)
                {
                    var array = new ulong[] { Build(x) };
                    return (int)(array[0] & 1);
                }

                public static int SameResult(int x) => (int)(Build(x) & 1);

                public static int Numeric(int x)
                {
                    ulong bits = 1;
                    for (int i = 0; i < 2; i++) bits |= 1UL << (x + i);
                    return (int)((bits + 2) & 1);
                }
            }
            """, [0, 1, 49, 50, 51, 52, 53, 60, 61], module =>
            {
                var methods = Functions(module);
                foreach (var name in new[] { "Build", "Numeric" })
                    Assert.Contains(Nodes(methods[name]).OfType<VariableDeclarator>(), local => local.Init is BigIntLiteral);
            });

    [Fact]
    public Task BinaryViewsPreserveAllBitsOfNestedFields() =>
        CompareExports("""
            using System;
            using System.Runtime.InteropServices;

            struct Bits
            {
                private ulong bits;
                public void Add(int x) => bits |= 1UL << x;
                public int Low() => (int)(bits & 31);
            }
            struct Entry { public Bits Value; }

            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Bytes(int x)
                {
                    var entries = new Entry[1];
                    entries[0].Value.Add(0);
                    entries[0].Value.Add(x);
                    var bytes = MemoryMarshal.AsBytes(entries.AsSpan());
                    int before = bytes[0];
                    bytes[0] = 11;
                    return before * 100 + entries[0].Value.Low();
                }
            }
            """, [0, 8, 31, 32, 51, 52, 53, 54, 55, 56, 57, 62, 63], module =>
            {
                var bits = Assert.Single(Nodes(module).OfType<PropertyDefinition>(),
                    p => p.Key is Identifier { Name: "bits" });
                Assert.IsType<BigIntLiteral>(bits.Value);
            });

    [Fact]
    public Task ModuleMasksKeepPrivatePublicAndAliasedFieldsExact() =>
        CompareExports("""
            [SharpJs.Web.Chunk("peer.js")]
            public static class Peer
            {
                internal static ulong Bits;
                public static int Low() => (int)(Bits & 1);
            }

            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private static ulong bits;
                public static ulong Visible;
                private static ulong aliased;
                private static void Reset(ref ulong target) => target = 1;

                public static int Private(int x)
                {
                    bits = 1;
                    bits |= 1UL << x;
                    return (int)(bits & 1);
                }

                public static int CrossModule(int x)
                {
                    Peer.Bits = 1;
                    Peer.Bits |= 1UL << x;
                    return Peer.Low();
                }

                public static int Exported(int x)
                {
                    Visible = 1;
                    Visible |= 1UL << x;
                    return (int)(Visible & 1);
                }

                public static int Address(int x)
                {
                    Reset(ref aliased);
                    aliased |= 1UL << x;
                    return (int)(aliased & 1);
                }
            }
            """, [0, 7, 31, 32, 51, 52, 53, 61, 62], module =>
            {
                var fields = Nodes(module).OfType<VariableDeclarator>();
                Expression? Initial(string name) => Assert.Single(fields, f => f.Id is Identifier id && id.Name == name).Init;
                Assert.IsType<BigIntLiteral>(Initial("bits"));
                Assert.IsType<BigIntLiteral>(Initial("Visible"));
                Assert.IsType<BigIntLiteral>(Initial("aliased"));
            });

    [Fact]
    public Task WorkerSharedMasksHaveAnExactInitialValue() =>
        CompareExports("""
            using System.Threading;

            [SharpJs.Web.Chunk("jobs.js")]
            public static class Jobs
            {
                public static void Schedule() => new Thread(Probe.SetBit).Start();
            }

            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private static ulong shared;
                internal static void SetBit() => shared |= 1;

                public static int Low(int x)
                {
                    shared = 1UL << x;
                    SetBit();
                    return (int)(shared & 1);
                }
            }
            """, [1, 31, 32, 52, 53, 61, 62], module =>
            {
                // Schedule 使该静态字段被登记为共享存储。这里仅执行本地读写，跨 Worker 调度由 threading 语料覆盖。
                var field = Assert.Single(Nodes(module).OfType<ObjectProperty>(), p => p.Key is Identifier { Name: "shared" });
                Assert.IsType<BigIntLiteral>(field.Value);
            });

    [Fact]
    public Task FieldIdentitySeparatesClosedTypesAndCopiesOfValueTypes()
    {
        const string code = """
            struct Flags<T>
            {
                private ulong bits;
                public void Add(int index) => bits |= 1UL << index;
                public bool Has(int index) => (bits & (1UL << index)) != 0;
                public int Number() => (int)(bits + 1);
            }

            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Copy(int x)
                {
                    Flags<int> flags = default;
                    flags.Add(0);
                    flags.Add(x);
                    var other = flags;
                    other.Add(4);
                    return (flags.Has(0) ? 1 : 0) + (flags.Has(4) ? 2 : 0)
                        + (other.Has(4) ? 4 : 0) + (other.Has(x) ? 8 : 0);
                }
                public static int Arithmetic(int x)
                {
                    Flags<long> flags = default;
                    flags.Add(x & 7);
                    return flags.Number();
                }
            }
            """;
        // 同名闭合类可以分到独立模块。按各自的初始化器检查两份存储，不能只检查入口文件。
        var result = Compile(code);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var fields = result.GeneratedModules.Paths.Append("probe.js").SelectMany(path => Nodes(Parse(result, path)))
            .OfType<PropertyDefinition>().Where(p => p.Key is Identifier { Name: "bits" }).ToArray();
        Assert.Equal(2, fields.Length);
        Assert.All(fields, field => Assert.IsType<BigIntLiteral>(field.Value));
        return CompareExports(code, [-1, 0, 4, 31, 32, 52, 53, 62, 63, 64], module =>
            Assert.Empty(Calls(Functions(module)["Arithmetic"], "BigInt")));
    }

    [Fact]
    public async Task AddressTakenAndReturnedStorageUsesBigIntAtEveryBoundary()
    {
        var result = Compile("""
            sealed class State
            {
                private ulong bits;
                public void Add(int index) => bits |= 1UL << index;
                private static void Set(ref ulong value) => value |= 1;
                public void Mark() => Set(ref bits);
                public bool Has(int index) => (bits & (1UL << index)) != 0;
            }

            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static bool Address(int x)
                {
                    var state = new State();
                    state.Add(x);
                    state.Mark();
                    return state.Has(0);
                }

                public static ulong Export(int x)
                {
                    ulong bits = 1;
                    for (int i = 0; i < 2; i++) bits |= 1UL << (x + i);
                    return bits;
                }

                public static long Add(long x) => x + 1;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "probe.js");
        Assert.IsType<BigIntLiteral>(Assert.Single(Nodes(module).OfType<PropertyDefinition>(),
            p => p.Key is Identifier { Name: "bits" }).Value);
        Assert.Contains(Nodes(Functions(module)["Export"]).OfType<VariableDeclarator>(), d => d.Init is BigIntLiteral);
        Assert.Empty(Calls(Functions(module)["Add"], "BigInt"));
        var declaration = Assert.Single(result.Files, file => file.RelativePath == "probe.d.ts").Content;
        Assert.Contains("export function Export(x: number): bigint;", declaration);
        Assert.Contains("export function Add(x: bigint): bigint;", declaration);
        var dir = Directory.CreateTempSubdirectory("sharpjs-mask-");
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Address, Export, Add } from "./probe.js";
                for (const x of [0, 31, 50, 51, 52, 53, 62, 63]) {
                    assert.equal(Address(x), true);
                    assert.equal(Export(x), BigInt.asUintN(64, 1n | 1n << BigInt(x) | 1n << BigInt((x + 1) & 63)));
                }
                assert.equal(typeof Export(62), "bigint");
                assert.equal(Add(2n ** 52n), 2n ** 52n + 1n);
                assert.equal(Add(2n ** 53n), 2n ** 53n + 1n);
                assert.equal(Add(0x7fffffffffffffffn), -0x8000000000000000n);
                """);
        }
        finally { dir.Delete(true); }
    }
}
