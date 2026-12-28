using Differential;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>对同一映像比较优化前的实际词法树、验证闭包、诊断和可观察行为。</summary>
public sealed class ManagedFrameworkPipelineTests : TranslationTest
{
    private const string Source = """
        using SharpJs.Web;
        [ESModule("operations.mjs")]
        public static class Operations
        {
            public static int Pick(int left, int right) => System.Math.Max(left, right);
            public static int Pointer(int left, int right) =>
                new System.Func<int, int, int>(System.Math.Max)(left, right);
            public static bool IsNan(double x) => double.IsNaN(x);
            public static bool Positive(double x) => double.IsPositiveInfinity(x);
            public static bool Negative(double x) => double.IsNegativeInfinity(x);
            public static bool NaNF(float x) => float.IsNaN(x);
            public static bool PositiveF(float x) => float.IsPositiveInfinity(x);
            public static bool NegativeF(float x) => float.IsNegativeInfinity(x);
        }
        """;

    private static (CompilationResult Baseline, CompilationResult Optimized, List<string> Tree)
        ComparePipelines(string path)
    {
        CompilationResult Translate(bool enabled, List<string> snapshot)
        {
            using var set = AssemblySet.Open(path, [AssemblySet.FrameworkDirectory]);
            using var compilation = new CompilationSession(set, sourceMap: true, optimizations: enabled ? new() : null,
                observeBaseline: tree => new Snapshot(snapshot).ReadTree(tree));
            var result = compilation.Emit();
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            return result;
        }
        var before = new List<string>();
        var after = new List<string>();
        var baseline = Translate(false, before);
        var optimized = Translate(true, after);
        Assert.Equal(before, after);
        Assert.Equal(baseline.Diagnostics.ToArray(), optimized.Diagnostics.ToArray());
        Assert.Equal(baseline.Reachability.Methods.Select(m => (m.Assembly.Name, m.DisplayName, m.Inst.Key)),
            optimized.Reachability.Methods.Select(m => (m.Assembly.Name, m.DisplayName, m.Inst.Key)));
        Assert.DoesNotContain(baseline.MethodTranslations, t => t.CompletedStages.Contains("WhitelistOptimization"));
        return (baseline, optimized, before);
    }

    [Fact]
    public async Task SameTypedCallsPrecedeOptimizationAndEscapedTargetSurvives()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Operations.dll");
            EmitAssembly(path, true, Source);
            var (baseline, optimized, before) = ComparePipelines(path);
            Assert.Contains(before, s => s.Contains("int32 System.Math::Max(int32, int32)"));
            var actual = optimized.MethodTranslations.SelectMany(m => m.Decisions)
                .Where(s => s.StartsWith("ILAst whitelist: ", StringComparison.Ordinal)).Order(StringComparer.Ordinal);
            Assert.Equal(new[]
            {
                "bool System.Double::IsNaN(float64)", "bool System.Double::IsNegativeInfinity(float64)",
                "bool System.Double::IsPositiveInfinity(float64)", "bool System.Single::IsNaN(float32)",
                "bool System.Single::IsNegativeInfinity(float32)", "bool System.Single::IsPositiveInfinity(float32)",
                "int32 System.Math::Max(int32, int32)"
            }.Select(s => "ILAst whitelist: " + s), actual);
            var types = Assert.Single(optimized.Files, f => f.RelativePath == "operations.mjs").Content;
            Assert.Contains("static Max__int32_int32", types);
            Assert.DoesNotContain("IsNaN__", types);
            foreach (var result in new[] { baseline, optimized })
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import * as o from "./operations.mjs";
                    assert.equal(o.Pick(-3, 2), 2);
                    assert.equal(o.Pointer(8, -2), 8);
                    for (const x of [NaN, -Infinity, Infinity, 0, -0, 1, 1e100]) {
                        assert.equal(o.IsNan(x), Number.isNaN(x));
                        assert.equal(o.Positive(x), x === Infinity);
                        assert.equal(o.Negative(x), x === -Infinity);
                        assert.equal(o.NaNF(x), Number.isNaN(Math.fround(x)));
                        assert.equal(o.PositiveF(x), Math.fround(x) === Infinity);
                        assert.equal(o.NegativeF(x), Math.fround(x) === -Infinity);
                    }
                    """);
        }
        finally { dir.Delete(recursive: true); }
    }

    [Fact]
    public async Task IntegerChecksPreserveTheOriginalThrowAndUseOnlyDeclaredResources()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Integer.dll");
            EmitAssembly(path, true, """
                [SharpJs.Web.ESModule("integer.js")]
                public static class Integer
                {
                    public static int Abs(int x) => System.Math.Abs(x);
                    public static long Wide(long x) => System.Math.Abs(x);
                    public static int Clamp(int x, int min, int max) => System.Math.Clamp(x, min, max);
                }
                """);
            var (baseline, optimized, _) = ComparePipelines(path);
            Assert.Equal(baseline.Files.ToArray(), optimized.Files.ToArray());
            var (overflow, invalid) = CoreClrLeg.ObserveInvariant(() => (
                Assert.Throws<OverflowException>(() => Math.Abs(int.MinValue)).Message,
                Assert.Throws<ArgumentException>(() => Math.Clamp(0, int.MaxValue, int.MinValue)).Message));
            foreach (var result in new[] { baseline, optimized })
            {
                var methods = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib").ToArray();
                var references = result.Reachability.BoundReferences;
                var math = Assert.Single(result.Files, f => f.RelativePath == "clr/MathModule.js").Content;
                Assert.True(result.GeneratedModules.Contains("clr/SRModule.js"));
                Assert.DoesNotContain("MathOps.ClampShort", math);
                Assert.DoesNotContain("ThrowInvalidUnsignedBounds", math);
                Assert.All(methods, m => Assert.Equal("ILSpy", m.Provider));
                foreach (var key in new[]
                {
                    "System.Math::int32 Abs(int32)", "System.Math::int64 Abs(int64)",
                    "System.Math::void ThrowNegateTwosCompOverflow()", "System.Math::int32 Clamp(int32, int32, int32)"
                })
                    Assert.Contains(methods, m => m.Method == key);
                Assert.Equal(new[]
                {
                    "generic<1> void System.Math::ThrowMinMaxException(int32, int32)",
                    "string System.SR::get_Overflow_NegateTwosCompNum()"
                }, references.Where(r => r.Binding.SelfHosted != null).Select(r => r.FullSignature));
                Assert.Contains("MathOps.ClampMessage", math);
                Assert.DoesNotContain("MathOps.AbsI32", math);
                await Execute(dir, result, $$"""
                    import assert from "node:assert/strict";
                    import * as m from "./integer.js";
                    const overflow = {{System.Text.Json.JsonSerializer.Serialize(overflow)}};
                    const invalid = {{System.Text.Json.JsonSerializer.Serialize(invalid)}};
                    assert.equal(m.Abs(-2147483647), 2147483647);
                    assert.equal(m.Wide(-9223372036854775807n), 9223372036854775807n);
                    assert.equal(m.Clamp(3, 4, 4), 4);
                    assert.equal(m.Clamp(-2, -3, 1), -2);
                    assert.throws(() => m.Abs(-2147483648), { $type: "System.OverflowException", message: overflow });
                    assert.throws(() => m.Wide(-9223372036854775808n), { $type: "System.OverflowException", message: overflow });
                    assert.throws(() => m.Clamp(0, 2147483647, -2147483648), { $type: "System.ArgumentException", message: invalid });
                    """);
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void OnlyTheRequestedIntegerResourcesAreEmitted()
    {
        var result = Compile("""
            [SharpJs.Web.ESModule("abs.js")]
            public static class Absolute { public static int Run(short x) => System.Math.Abs(x); }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains("clr/SRModule.js", result.GeneratedModules.Paths);
        Assert.DoesNotContain("clr/MathModule.js", result.GeneratedModules.Paths);
        Assert.DoesNotContain(result.Files, f => f.Content.Contains("Argument_MinMaxValue", StringComparison.Ordinal));
    }

    [Fact]
    public async Task FloatingPointAlgorithmsUseCoreLibAndOnlyImportBitConversions()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Floating.dll");
            EmitAssembly(path, true, """
                using System;
                [SharpJs.Web.ESModule("floating.js")]
                public static class Floating
                {
                    private static int calls;
                    private static double Next(double value) { calls++; return value; }
                    public static int Calls() => calls;
                    public static bool Finite(double x) => double.IsFinite(x);
                    public static bool FiniteF(float x) => float.IsFinite(x);
                    public static bool Infinite(double x) => double.IsInfinity(Next(x));
                    public static bool InfiniteF(float x) => float.IsInfinity(x);
                    public static double Abs(double x) => Math.Abs(x);
                    public static double Min(double x, double y) => Math.Min(x, y);
                    public static double Max(double x, double y) => Math.Max(x, y);
                    public static double Scale(double x, int n) => Math.ScaleB(x, n);
                }
                """);
            var (baseline, optimized, _) = ComparePipelines(path);
            foreach (var result in new[] { baseline, optimized })
            {
                var methods = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib").ToArray();
                var references = result.Reachability.BoundReferences;
                Assert.True(result.GeneratedModules.Contains("clr/UnsafeModule.js"));
                Assert.False(result.GeneratedModules.Contains("clr/MathModule.js"));
                Assert.All(methods, m => Assert.Equal("ILSpy", m.Provider));
                foreach (var key in new[]
                {
                    "System.Single::bool IsFinite(float32)", "System.Single::bool IsInfinity(float32)",
                    "System.Double::bool IsFinite(float64)", "System.Double::bool IsInfinity(float64)",
                    "System.Math::float64 Abs(float64)", "System.Math::float64 ScaleB(float64, int32)",
                    "System.Math::float64 Min(float64, float64)", "System.Math::float64 Max(float64, float64)",
                    "System.BitConverter::uint32 SingleToUInt32Bits(float32)",
                    "System.BitConverter::float64 Int64BitsToDouble(int64)"
                })
                    Assert.Contains(methods, m => m.Method == key);
                Assert.Contains(references, r => r.FullSignature ==
                    "generic<2> uint32 System.Runtime.CompilerServices.Unsafe::BitCast(float32)");
                var producer = Assert.Single(result.Files, f => f.RelativePath == "clr/UnsafeModule.js").Content;
                Assert.Single(producer.Split("new DataView(").Skip(1));
                Assert.DoesNotContain("Math.pow(", producer);
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import * as o from "./floating.js";
                    const samples = [NaN, Infinity, -Infinity, 0, -0, Number.MIN_VALUE, Number.MAX_VALUE, -1.5];
                    for (const x of samples) {
                        assert.equal(o.Finite(x), Number.isFinite(x));
                        assert.equal(o.FiniteF(x), Number.isFinite(Math.fround(x)));
                        assert.equal(o.Infinite(x), Math.abs(x) === Infinity);
                        assert.equal(o.InfiniteF(x), Math.abs(Math.fround(x)) === Infinity);
                        assert.equal(o.Abs(x), Math.abs(x));
                        for (const y of samples) {
                            assert.equal(o.Min(x, y), Math.min(x, y));
                            assert.equal(o.Max(x, y), Math.max(x, y));
                        }
                    }
                    assert.equal(o.Calls(), samples.length);
                    assert.equal(o.Scale(-0, 1024), -0);
                    assert.equal(o.Scale(0.5, 1024), 2 ** 1023);
                    assert.equal(o.Scale(2, -1075), Number.MIN_VALUE);
                    """);
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ClosedBitCastSharesItsProducerButNeverCapturesADifferentWidth()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Bits.dll");
            EmitAssembly(path, true, """
                using System.Runtime.CompilerServices;
                [SharpJs.Web.ESModule("bits.js")]
                public static class Bits
                {
                    public static long Signed(double x) => Unsafe.BitCast<double, long>(x);
                    public static ulong Unsigned(double x) => Unsafe.BitCast<double, ulong>(x);
                    public static long Constant() => Unsafe.BitCast<double, long>(double.NaN);
                }
                """);
            var (baseline, optimized, _) = ComparePipelines(path);
            foreach (var result in new[] { baseline, optimized })
            {
                var targets = result.Reachability.BoundReferences.Select(r => r.Binding.SelfHosted).ToArray();
                Assert.Equal(2, targets.Length);
                Assert.Equal("DoubleBits", Assert.Single(targets.Distinct())!.ExportName);
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import * as bits from "./bits.js";
                    assert.equal(bits.Signed(-0), -(1n << 63n));
                    assert.equal(bits.Unsigned(-0), 1n << 63n);
                    assert.equal(bits.Constant(), -2251799813685248n);
                    """);
            }

            var other = Path.Combine(dir.FullName, "Different.dll");
            EmitAssembly(other, """
                [SharpJs.Web.ESModule("other.js")]
                public static class Other
                {
                    public static int Different(double x) =>
                        System.Runtime.CompilerServices.Unsafe.BitCast<double, int>(x);
                }
                """);
            CompilationResult Unresolved(bool enabled)
            {
                using var set = AssemblySet.Open(other);
                var result = SharpJsCompiler.Compile(set, whitelistOptimizations: enabled);
                Assert.Empty(result.Files);
                Assert.Empty(result.Reachability.BoundReferences);
                Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("BitCast"));
                return result;
            }
            Assert.Equal(Unresolved(false).Diagnostics.ToArray(), Unresolved(true).Diagnostics.ToArray());
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task IdenticalRvaTokensKeepTheirDefiningImages()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            // 两个程序集的首个字段都是四字节的 int32。按主映像解释另一个令牌也不会越界，
            // 需要核对实际数据才能识别静默错译。
            var library = Path.Combine(dir.FullName, "Data.dll");
            var app = Path.Combine(dir.FullName, "Read.dll");
            EmitAssembly(library, true, """
                public static class Data
                {
                    public static int Read(int i) { System.ReadOnlySpan<byte> data = "xyz"u8; return data[i]; }
                }
                """);
            EmitAssembly(app, true, [Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(library)], """
                [SharpJs.Web.ESModule("read.mjs")]
                public static class Entry
                {
                    public static int Other(int i) => Data.Read(i);
                    public static int Local(int i) { System.ReadOnlySpan<byte> data = "abc"u8; return data[i]; }
                }
                """);
            foreach (var enabled in new[] { false, true })
            {
                using var set = AssemblySet.Open(app, [dir.FullName, AssemblySet.FrameworkDirectory]);
                var result = SharpJsCompiler.Compile(set, sourceMap: true, whitelistOptimizations: enabled);
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                Assert.All(result.MethodTranslations, m => Assert.Equal(ILAstPipeline.ExecutionProfile, m.Profile));
                Assert.Contains(result.MethodTranslations, m => m.Assembly == "Read" && m.VisitedNodes.Contains("LdStrUtf8"));
                Assert.Contains(result.MethodTranslations, m => m.Assembly == "Data" && m.VisitedNodes.Contains("LdsFlda"));
                var script = Assert.Single(result.Files, f => f.RelativePath == "read.mjs").Content;
                Assert.DoesNotContain("PrivateImplementationDetails", script);
                // 只有仍在使用原始地址的 Data.Read 需要回收内存，Local 已经恢复为 UTF-8 字面量。
                Assert.Equal(1, script.Split("MemoryMark(").Length - 1);
                Assert.Equal(1, script.Split("MemoryRelease(").Length - 1);
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import { Local, Other } from "./read.mjs";
                    assert.deepEqual([0, 1, 2].map(Local), [97, 98, 99]);
                    assert.deepEqual([0, 1, 2].map(Other), [120, 121, 122]);
                    """);
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task BitOperationsKeepManagedFallbackAndDropUnreachableHardwareImports()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "BitCounts.dll");
            EmitAssembly(path, true, """
                using System.Numerics;
                [SharpJs.Web.ESModule("counts.mjs")]
                public static class Counts
                {
                    public static int Count(uint n) => BitOperations.PopCount(n);
                    public static int Leading(uint n) => BitOperations.LeadingZeroCount(n);
                    public static int Log(uint n) => BitOperations.Log2(n);
                    public static int CountWide(ulong n) => BitOperations.PopCount(n);
                    public static int LeadingWide(ulong n) => BitOperations.LeadingZeroCount(n);
                    public static int LogWide(ulong n) => BitOperations.Log2(n);
                }
                """);
            var (baseline, optimized, _) = ComparePipelines(path);
            var random = new Random(104729);
            var values = Enumerable.Range(0, 64).SelectMany(i => new[] { 1UL << i, (1UL << i) - 1 })
                .Concat(Enumerable.Range(0, 128).Select(_ => unchecked((ulong)random.NextInt64(long.MinValue, long.MaxValue))))
                .Append(ulong.MaxValue);
            var rows = string.Join(",\n", values.Select(n =>
                $"[{n}n,{uint.PopCount((uint)n)},{uint.LeadingZeroCount((uint)n)},{uint.Log2((uint)n)}," +
                $"{ulong.PopCount(n)},{ulong.LeadingZeroCount(n)},{ulong.Log2(n)}]"));
            foreach (var result in new[] { baseline, optimized })
            {
                Assert.Contains(result.MethodTranslations, m => m.Assembly == "System.Private.CoreLib" &&
                    m.Method.Contains("BitOperations::") && m.Provider == "ILSpy");
                Assert.All(result.MethodTranslations.Where(m => m.Method.Contains("BitOperations::")),
                    m => Assert.Equal(ILAstPipeline.ExecutionProfile, m.Profile));
                Assert.DoesNotContain(result.Files, f => f.RelativePath == "clr/X86Module.js");
                var js = Assert.Single(result.Files, f => f.RelativePath == "counts.mjs").Content;
                Assert.DoesNotContain("Unsupported32", js);
                Assert.DoesNotContain("Unsupported64", js);
                await Execute(dir, result, $$"""
                    import assert from "node:assert/strict";
                    import * as bits from "./counts.mjs";
                    for (const [n, ...expected] of [{{rows}}]) {
                      const lo = Number(BigInt.asUintN(32, n));
                      assert.deepEqual([bits.Count(lo), bits.Leading(lo), bits.Log(lo),
                          bits.CountWide(n), bits.LeadingWide(n), bits.LogWide(n)], expected, String(n));
                    }
                    """);
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task DirectHardwareCallsEvaluateArgumentsOnceAndThrowOnThePortableTarget()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Hardware.dll");
            EmitAssembly(path, true, """
                using System.Runtime.Intrinsics.X86;
                [SharpJs.Web.ESModule("hardware.mjs")]
                public static class Hardware
                {
                    static uint count;
                    static uint Next() => ++count;
                    public static bool Available() => Popcnt.IsSupported || Popcnt.X64.IsSupported ||
                        Lzcnt.IsSupported || Lzcnt.X64.IsSupported || X86Base.IsSupported || X86Base.X64.IsSupported;
                    public static uint Count() => Popcnt.PopCount(Next());
                    public static ulong CountWide() => Popcnt.X64.PopCount(Next());
                    public static uint Leading() => Lzcnt.LeadingZeroCount(Next());
                    public static ulong LeadingWide() => Lzcnt.X64.LeadingZeroCount(Next());
                    public static uint Calls() => count;
                }
                """);
            var (baseline, optimized, _) = ComparePipelines(path);
            foreach (var result in new[] { baseline, optimized })
            {
                Assert.Contains(result.Files, f => f.RelativePath == "clr/X86Module.js");
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import * as cpu from "./hardware.mjs";
                    assert.equal(cpu.Available(), false);
                    for (const invoke of [cpu.Count, cpu.CountWide, cpu.Leading, cpu.LeadingWide]) {
                      const before = cpu.Calls();
                      assert.throws(invoke, error => error.$type === "System.PlatformNotSupportedException");
                      assert.equal(cpu.Calls(), before + 1);
                    }
                    """);
            }
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData("return System.Runtime.Intrinsics.X86.Bmi1.IsSupported ? 1 : 0;", "Bmi1::get_IsSupported", "IL_0000")]
    [InlineData("return (int)System.Runtime.Intrinsics.X86.Bmi1.AndNot(1, 2);", "Bmi1::AndNot", "IL_0002")]
    [InlineData("System.Runtime.Intrinsics.X86.X86Base.Pause(); return 1;", "X86Base::Pause", "IL_0000")]
    public void UnmappedX86PlaceholdersIdentifyTheExactCall(string body, string target, string offset)
    {
        // 非 x86 的 CoreLib 可以直接返回 false 或抛出平台异常，只有 x86 映像含这些递归占位体。
        if (System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture is not
            (System.Runtime.InteropServices.Architecture.X64 or System.Runtime.InteropServices.Architecture.X86)) return;
        var code = $$"""
            [SharpJs.Web.ESModule("hardware.mjs")]
            public static class Hardware { public static int Run() { {{body}} } }
            """;
        CompilationResult Run(bool enabled) =>
            CompileApplication(code, set => SharpJsCompiler.Compile(set, whitelistOptimizations: enabled));
        var baseline = Run(false);
        var optimized = Run(true);
        Assert.Empty(baseline.Files);
        Assert.Empty(optimized.Files);
        Assert.Equal(baseline.Diagnostics.ToArray(), optimized.Diagnostics.ToArray());
        Assert.Contains(baseline.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains(target) &&
            d.Message.Contains(offset + " 是需要 VM 替换的递归内建占位体"));
    }

    [Fact]
    public void CoreLibIntrinsicThrowStubIsNotAManagedFallback()
    {
        const string code = """
            [SharpJs.Web.ESModule("unsafe.mjs")]
            public static class Reinterpret
            {
                public static float Bits(int x) => System.Runtime.CompilerServices.Unsafe.As<int, float>(ref x);
            }
            """;
        CompilationResult Run(bool enabled) =>
            CompileApplication(code, set => SharpJsCompiler.Compile(set, whitelistOptimizations: enabled));
        var baseline = Run(false);
        var optimized = Run(true);
        Assert.Empty(baseline.Files);
        Assert.Empty(optimized.Files);
        Assert.Equal(baseline.Diagnostics.ToArray(), optimized.Diagnostics.ToArray());
        Assert.Contains(baseline.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("Unsafe::As") &&
            d.Message.Contains("异常占位体"));
    }

    [Fact]
    public async Task ApplicationLookalikesKeepTheirOwnCapabilityAndTerminatingRecursion()
    {
        var result = Compile("""
            namespace System.Runtime.CompilerServices { class IntrinsicAttribute : Attribute {} }
            namespace System.Runtime.Intrinsics.X86
            {
                [CompilerServices.Intrinsic]
                static class Popcnt
                {
                    internal static bool IsSupported => true;
                    internal static uint PopCount(uint value) => value == 0 ? 10 : PopCount(value - 1) + 1;
                }
            }
            [SharpJs.Web.ESModule("local.mjs")]
            public static class Local
            {
                public static uint Run(uint n) => System.Runtime.Intrinsics.X86.Popcnt.IsSupported
                    ? System.Runtime.Intrinsics.X86.Popcnt.PopCount(n) : 0;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Reachability.BoundReferences);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./local.mjs";
                assert.equal(Run(0), 10);
                assert.equal(Run(7), 17);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ClosedFrameworkStorageAndNestedCallsUseTheOrdinaryEmitter()
    {
        var result = Compile("""
            using SharpJs.Web;
            [ESModule("operations.mjs")]
            public static class Operations
            {
                public static int Rotate(int value, int bits) => int.RotateLeft(value, bits);
                public static int Sign(short value) => System.Math.Sign(value);
                public static bool Shared() => object.ReferenceEquals(System.Array.Empty<int>(), System.Array.Empty<int>());
                public static bool Separate() => object.ReferenceEquals(System.Array.Empty<int>(), System.Array.Empty<long>());
                public static int Box(int value)
                {
                    var box = new System.Runtime.CompilerServices.StrongBox<int>(value);
                    box.Value++;
                    return box.Value;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var implemented = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib").ToList();
        Assert.Contains(implemented, t => t.Method.Contains("BitOperations::"));
        Assert.Contains(implemented, t => t.Method.Contains("StrongBox"));
        Assert.Contains(implemented, t => t.Instantiation == "::<int32>");
        Assert.Contains(implemented, t => t.Instantiation == "::<int64>");
        Assert.All(implemented, t => Assert.Equal("ILSpy", t.Provider));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as o from "./operations.mjs";
                assert.equal(o.Rotate(-2147483648, 1), 1);
                assert.equal(o.Sign(-32768), -1);
                assert.equal(o.Shared(), true);
                assert.equal(o.Separate(), false);
                assert.equal(o.Box(46), 47);
                """);
        }
        finally { dir.Delete(recursive: true); }
    }

    [Fact]
    public void OptimizationAloneCannotSupplyAnImplementation()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Minimal.dll");
            EmitAssembly(path, """
                [SharpJs.Web.ESModule("minimal.mjs")]
                public static class Minimal { public static int Max(int x,int y) => System.Math.Max(x,y); }
                """);
            CompilationResult Translate(bool enabled)
            {
                using var set = AssemblySet.Open(path);
                return SharpJsCompiler.Compile(set, whitelistOptimizations: enabled);
            }
            var baseline = Translate(false);
            var optimized = Translate(true);
            Assert.Empty(baseline.Files);
            Assert.Empty(optimized.Files);
            Assert.Contains(baseline.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("System.Math::Max"));
            Assert.Equal(baseline.Diagnostics.ToArray(), optimized.Diagnostics.ToArray());
        }
        finally { dir.Delete(recursive: true); }
    }

    [Fact]
    public async Task MethodGroupsKeepTheOriginalTargetAndApplyClosedArgumentsAtInvocation()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Groups.dll");
            EmitAssembly(path, true, """
                using System;
                using System.Linq;
                using System.Collections.Generic;
                delegate List<int> Create();
                [SharpJs.Web.ESModule("groups.mjs")]
                public static class Groups
                {
                    public static int Max(int x, int y) => Math.Max(x, y);
                    public static int Pointer(int x, int y) => new Func<int, int, int>(Math.Max)(x, y);
                    public static unsafe int Indirect(int x)
                    {
                        delegate* managed<IEnumerable<int>, List<int>> materialize = &Enumerable.ToList<int>;
                        return materialize(new[] { x })[0];
                    }
                    public static int Collect(int value)
                    {
                        IEnumerable<int> source = new[] { value };
                        var open = new Func<IEnumerable<int>, List<int>>(Enumerable.ToList<int>);
                        var bound = new Func<List<int>>(source.ToList);
                        var custom = new Create(source.ToList);
                        var find = new Func<Predicate<int>, int>(bound().Find);
                        return open(source)[0] * 100 + custom()[0] * 10 + find(n => n > 0);
                    }
                }
                """);
            var (baseline, optimized, tree) = ComparePipelines(path);
            Assert.Contains(tree, s => s.Contains("System.Collections.Generic.List<int32>"));
            Assert.Contains(optimized.MethodTranslations, m => m.CompletedStages.Contains("WhitelistOptimization"));
            foreach (var result in new[] { baseline, optimized })
            {
                Assert.False(result.GeneratedModules.Contains("clr/MathModule.js"));
                Assert.Contains(new ModuleDependency("groups.mjs", "clr/EnumerableModule.js"), result.ModuleDependencies);
                Assert.Contains(new ModuleDependency("groups.mjs", "clr/ListT1Module.js"), result.ModuleDependencies);
                await Execute(directory, result, """
                    import assert from "node:assert/strict";
                    import * as g from "./groups.mjs";
                    assert.equal(g.Max(-4, 8), 8);
                    assert.equal(g.Pointer(9, -3), 9);
                    assert.equal(g.Indirect(-7), -7);
                    assert.equal(g.Collect(4), 444);
                    assert.equal(g.Collect(-2), -220);
                    """);
            }
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void IndirectCallPreservesUnusedParameterPositionsAndEffectsBeforeReturningACopy()
    {
        var invocation = BoundInvocation.Bind(new IrInvocation(
            [StackType.Object, StackType.ManagedRef, StackType.Int32],
            [new IrStoreIndirect(1, 2, false, MarshallingTable.For(new TypeInfo("int32", TypeSource.Other))),
             new IrCopy(0, StackType.Int32, 2)]), isInstance: false);

        var effect = Assert.Single(invocation.Prefix);
        Assert.Null(effect.Name);
        Assert.IsType<BoundStoreIndirect>(effect.Value.Operation);
        Assert.Equal(3, invocation.Parameters.Length);
        Assert.Equal(invocation.Parameters[1], Assert.IsType<CapturedValue>(effect.Value.Children[0]).Name);
        Assert.Equal(invocation.Parameters[2], Assert.IsType<CapturedValue>(invocation.Result).Name);
        Assert.Same(invocation.Result, effect.Value.Children[1]);
    }

    [Fact]
    public void MethodGroupRejectsAFactoryThatOnlyHasMeaningInsideAnExpressionTree()
    {
        var result = Compile("""
            using System;
            using System.Linq.Expressions;
            [SharpJs.Web.ESModule("factory.js")]
            public static class Factory
            {
                public static bool Create() =>
                    new Func<object, ConstantExpression>(Expression.Constant)(null) != null;
            }
            """);
        Assert.False(result.Success);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" &&
            d.Message.Contains("Expression::Constant(object)") && d.Message.Contains("独立的间接调用"));
    }

    [Fact]
    public async Task MethodPointersValidateAliasesHostCallsTemplatesAndRuntimeOperations()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Targets.dll");
            EmitAssembly(path, true, """
                using System;
                using System.Threading.Tasks;
                [SharpJs.Web.ESModule("targets.mjs")]
                public static class Targets
                {
                    [SharpJs.Web.ESInline("__arg2 * 10 + __arg1")]
                    private static extern int Pair(int left, int right);
                    public static int Swap(int n) => new Func<int, int, int>(Pair)(n++, n);
                    public static double Root(double x) => new Func<double, double>(Math.Sqrt)(x);
                    public static unsafe double Power(double x)
                    {
                        delegate* managed<double, double, double> power = &Math.Pow;
                        return power(x, 3);
                    }
                    public static bool Finite(double x) => new Func<double, bool>(double.IsFinite)(x);
                    public static string Format(int x) => new Func<string>(((char)x).ToString)();
                    public static Task<bool> Complete(bool x) => new Func<bool, Task<bool>>(Task.FromResult)(x);
                    public static string Join(string separator)
                    {
                        var items = new SharpJs.Web.Array<string>();
                        var join = new Func<string, string>(items.Join);
                        var push = new Action<string>(items.Push);
                        push("x");
                        push("y");
                        return join(separator);
                    }
                }
                """);
            var (baseline, optimized, tree) = ComparePipelines(path);
            Assert.Contains(tree, s => s.Contains(nameof(IrHostCallTarget)));
            Assert.Contains(tree, s => s.Contains(nameof(IrInlineCallTarget)));
            Assert.Contains(tree, s => s.Contains(nameof(RuntimeOp.ObjectString)));
            Assert.Contains(tree, s => s.Contains(nameof(RuntimeOp.TaskFromResult)));
            foreach (var result in new[] { baseline, optimized })
            {
                Assert.Contains(result.MethodTranslations, t =>
                    t.Assembly == "System.Private.CoreLib" && t.Method == "System.Double::bool IsFinite(float64)");
                Assert.False(result.GeneratedModules.Contains("clr/MathModule.js"));
                await Execute(directory, result, """
                    import assert from "node:assert/strict";
                    import * as t from "./targets.mjs";
                    assert.equal(t.Swap(3), 43);
                    assert.equal(t.Root(16), 4);
                    assert.equal(t.Power(-3), -27);
                    assert.equal(t.Finite(-0), true);
                    assert.equal(t.Finite(Infinity), false);
                    assert.equal(t.Format(65), "A");
                    assert.equal(await t.Complete(true), true);
                    assert.equal(await t.Complete(false), false);
                    assert.equal(t.Join(null), "x,y");
                    assert.equal(t.Join("/"), "x/y");
                    """);
            }
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task GlobalConsoleExtensionsAndFrameworkOutputUseTheSameHost()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Output.dll");
            EmitAssembly(path, true, """
                using System;
                using SharpJs.Web;
                [ESModule("output.mjs")]
                public static class Output
                {
                    public static void Write(int a) => Console.WriteLine($"{a}bbbb");
                    public static string Return(int n, string suffix) => $"`${{{n}}}\r\n\\{suffix}";
                    public static string Format(int n) => $"{n:D3}";
                    public static int Shared(object input)
                    {
                        object[] data = [42, true, '中', input];
                        Console.Log(data);
                        var log = new Action<object[]>(Console.Log);
                        log(data);
                        var dir = new Action<object>(Console.Dir);
                        dir(data[2]);
                        return (int)data[0] + ((bool)data[1] ? 1 : 0);
                    }
                    public static void Native(int n)
                    {
                        Console.Assert(true, n);
                        Console.Assert(false, "%d", n);
                        Global.Clear();
                        Console.Count();
                        Console.CountReset("work");
                        Console.Debug(n);
                        Console.Debug("%d", n);
                        Console.Dir(n);
                        Console.Error(n);
                        Console.Error("%d", n);
                        Console.Group(n);
                        Console.GroupCollapsed(n);
                        Console.GroupEnd();
                        Console.Info(n);
                        Console.Info("%d", n);
                        Console.Log(n);
                        Console.Log("%d", n);
                        Console.Table(n);
                        Console.Time("work");
                        Console.TimeEnd("work");
                        Console.TimeLog();
                        Console.TimeLog("work", n);
                        Console.Trace(n);
                        Console.Warn(n);
                        Console.Warn("%d", n);
                        Console.Clear();
                        Console.Log("hello");
                        Console.Log(n++, n++, true);
                        Console.Log(new object[] { "a", "b" });
                    }
                }
                """);
            var (baseline, optimized, _) = ComparePipelines(path);
            foreach (var result in new[] { baseline, optimized })
            {
                var module = Assert.Single(result.Files, f => f.RelativePath == "output.mjs").Content;
                Assert.Contains("console.log(`${a}bbbb`);", module);
                Assert.Contains("console.log(\"%d\", n);", module);
                Assert.Contains("console.time(\"work\");", module);
                Assert.Contains("console.count();", module);
                await Execute(directory, result, """
                    import assert from "node:assert/strict";
                    import * as output from "./output.mjs";
                    const calls = [];
                    const original = globalThis.console;
                    const lookalike = { $type: "System.Int32", get value() { throw new Error("unexpected unbox"); } };
                    try {
                      globalThis.console = new Proxy({}, { get: (_, key) => (...args) => calls.push([key, ...args]) });
                      output.Write(42);
                      output.Native(7);
                      assert.equal(output.Shared(lookalike), 43);
                    } finally { globalThis.console = original; }
                    assert.equal(output.Return(-2, null), "`${-2}\r\n\\");
                    assert.equal(output.Format(7), "007");
                    assert.deepEqual(calls, [
                      ["log", "42bbbb"], ["assert", true, 7], ["assert", false, "%d", 7], ["clear"],
                      ["count"], ["countReset", "work"], ["debug", 7], ["debug", "%d", 7], ["dir", 7],
                      ["error", 7], ["error", "%d", 7], ["group", 7], ["groupCollapsed", 7], ["groupEnd"],
                      ["info", 7], ["info", "%d", 7], ["log", 7], ["log", "%d", 7], ["table", 7],
                      ["time", "work"], ["timeEnd", "work"], ["timeLog"], ["timeLog", "work", 7],
                      ["trace", 7], ["warn", 7], ["warn", "%d", 7], ["clear"], ["log", "hello"],
                      ["log", 7, 8, true], ["log", "a", "b"],
                      ["log", 42, true, "中", lookalike], ["log", 42, true, "中", lookalike], ["dir", "中"]
                    ]);
                    assert.equal(calls.at(-2)[4], lookalike);
                    """);
            }
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task GlobalExtensionsNestedHostsAndWebIdlRunTogether()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            [ESModule("platform.mjs")]
            public static class Platform
            {
                public static int Count(int n) => (int)Math.Clz32(n);
                public static string Code(int n) => String.FromCharCode(n);
                public static string Keys() => JSON.Stringify(Object.Keys("ab"));
                public static bool Test() => Array.IsArray(Object.Keys("ab"));
                public static string Host() => new URL("https://example.org/").Hostname;
                public static string Language() => new Intl.Locale("de-DE").Language;
                public static string Format(int n) => new Intl.NumberFormat("en-US").Format((Number)n);
                public static string Part() => new Intl.NumberFormat("en-US").FormatToParts((Number)7)[0].Type;
                public static string Options() => JSON.Stringify(
                    AnimationEventInit.OptionalAnimationNameElapsedTimePseudoElement("slide", 1.5));
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import * as p from "./platform.mjs";
                assert.equal(p.Count(1), 31);
                assert.equal(p.Code(65), "A");
                assert.equal(p.Keys(), '["0","1"]');
                assert.equal(p.Test(), true);
                assert.equal(p.Host(), "example.org");
                assert.equal(p.Language(), "de");
                assert.equal(p.Format(1234), "1,234");
                assert.equal(p.Part(), "integer");
                assert.deepEqual(JSON.parse(p.Options()), { animationName: "slide", elapsedTime: 1.5 });
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task FrameworkValueTypeFieldsAndConstructorsUseTheOrdinaryEmitter()
    {
        var result = Compile("""
            using SharpJs.Web;
            [ESModule("timespan.mjs")]
            public static class TimeSpanOperations
            {
                public static long Construct(long ticks) => new System.TimeSpan(ticks).Ticks;
                public static long ZeroTicks() => System.TimeSpan.Zero.Ticks;
                public static long MaxTicks() => System.TimeSpan.MaxValue.Ticks;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));

        var framework = result.MethodTranslations
            .Where(t => t.Assembly == "System.Private.CoreLib" && t.Method.Contains("TimeSpan", StringComparison.Ordinal))
            .ToArray();
        Assert.Contains(framework, t => t.Method.Contains(".ctor", StringComparison.Ordinal));
        Assert.Contains(framework, t => t.Method.Contains("get_Ticks", StringComparison.Ordinal));
        Assert.Contains(framework, t => t.Method.Contains(".cctor", StringComparison.Ordinal));
        Assert.All(framework, translation => Assert.Equal("ILSpy", translation.Provider));

        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import * as operations from "./timespan.mjs";
                assert.equal(operations.Construct(-42n), -42n);
                assert.equal(operations.ZeroTicks(), 0n);
                assert.equal(operations.MaxTicks(), 9223372036854775807n);
                """);
        }
        finally { directory.Delete(recursive: true); }
    }

    private static async Task Execute(DirectoryInfo dir, CompilationResult result, string code)
    {
        var output = dir.CreateSubdirectory(Guid.NewGuid().ToString("N"));
        result.WriteTo(output.FullName);
        var check = Path.Combine(output.FullName, "check.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(check, code, token);
        var run = await NodeHostClient.RunFileAsync(check, cancellationToken: token);
        Assert.True(run.ExitCode == 0, run.Stderr);
    }

    // 回调返回后原节点可能被就地改写。在此读取实际操作、签名、类型、来源与子项顺序，不保留树引用。
    private sealed class Snapshot(List<string> result) : LexicalFlowVisitor
    {
        internal void ReadTree(StructuredMethodIr tree)
        {
            result.Add($"{tree.Method.DisplayName} {tree.Body?.GetType().Name} {tree.Suspension}");
            Visit(tree.Body, Root);
        }
        protected override void Read(ILInstruction node, Scope scope)
        {
            var payload = node switch
            {
                Instruction { Operation: BoundCall { Target: IrInternalStaticCallTarget target } call } =>
                    $"{target.Assembly.Name} {target.Handle.GetHashCode()} {target.Signature} {call.Arity} {call.CloneReturn}",
                Instruction instruction => instruction.Operation.ToString(),
                Transfer transfer => transfer.End.ToString(),
                LdLoc load => $"{load.Variable.Kind} {load.Variable.Index} {load.IsAddress}",
                StLoc store => $"{store.Variable?.Kind} {store.Variable?.Index}",
                DelegateValue value => value.Method.ToString(),
                _ => ""
            };
            result.Add($"{node.GetType().Name} {node.ResultType} {node.Origin} {node.Children.Length} {payload}");
            var invocation = node switch
            {
                DelegateValue value => value.Method.Invocation,
                Instruction { Operation: BoundLoadFunction pointer } => pointer.Invocation,
                _ => null
            };
            if (invocation != null)
            {
                result.Add(string.Join(",", invocation.Parameters));
                foreach (var step in invocation.Prefix) Read(step.Value, scope);
                Read(invocation.Result, scope);
            }
            if (node is ContainerValue region) Visit(region.Body, scope);
            else foreach (var child in node.Children) Read(child, scope);
        }
    }
}
