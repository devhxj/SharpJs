using Differential;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>对同一映像比较优化前的实际词法树、验证闭包、诊断和可观察行为。</summary>
public sealed class ManagedFrameworkPipelineTests : TranslationTest
{
    [Fact]
    public async Task ClosedGenericQueriesChooseManagedElementComparisonsAndRetainOrdinaryCalls()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("search.js")]
            public static class Search
            {
                static int calls;
                static bool IsBitwiseEquatable<T>() { calls++; return true; }
                static int Find<T>(ReadOnlySpan<T> data, T item) where T : IEquatable<T> =>
                    IsBitwiseEquatable<T>() ? data.IndexOf(item) : -2;
                public static int Check() =>
                    Find<char>("face", 'c') * 10 + Find<byte>(new byte[] { 7, 9 }, 9) + calls * 100;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Reachability.Methods, m =>
            m.DisplayName.Contains("System.PackedSpanHelpers::") ||
            m.DisplayName.Contains("System.Runtime.CompilerServices.RuntimeHelpers::generic<1> bool IsBitwiseEquatable"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Check } from "./search.js";
                assert.equal(Check(), 221);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task StackProbeReportsPressureAndRecoversAfterUnwinding()
    {
        var result = Compile("""
            using System;
            using System.Runtime.CompilerServices;
            [SharpJs.Web.Chunk("reserve.js")]
            public static class Reserve
            {
                public static int Depth()
                {
                    if (RuntimeHelpers.TryEnsureSufficientExecutionStack()) return Depth() + 1;
                    return 0;
                }
                public static bool Recovered()
                {
                    RuntimeHelpers.EnsureSufficientExecutionStack();
                    return RuntimeHelpers.TryEnsureSufficientExecutionStack();
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Depth, Recovered } from "./reserve.js";
                assert.ok(Depth() > 0);
                assert.equal(Recovered(), true);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void PrivateFieldWithoutTargetWritesDoesNotRequireBlockingCalls()
    {
        const string source = """
            using System;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("field.js")]
            public static class Target
            {
                public static void Run()
                {
                    var service = new Service();
                    service.Connect();
                    service.Close();
                }
            }
            public sealed class Service
            {
                private Task pending;
                public void Connect()
                {
                    if (OperatingSystem.IsBrowser()) return;
                    pending = Task.Delay(1);
                }
                public void Close()
                {
                    var item = pending;
                    if (item != null)
                    {
                        pending = null;
                        try { item.Wait(TimeSpan.FromSeconds(1)); }
                        catch (Exception) { }
                    }
                }
            }
            """;
        var result = Compile(source);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        foreach (var replacement in new[]
        {
            "public void Other() { pending = Task.Delay(5); }",
            "public ref Task Address() => ref pending;",
            "public class Nested { public void Other(Service s) { s.pending = Task.Delay(5); } }"
        })
        {
            var rejected = Compile(source.Replace("private Task pending;", "private Task pending; " + replacement));
            Assert.Contains(rejected.Diagnostics, d => d.Message.Contains("blocking-over-async"));
        }
    }

    [Fact]
    public async Task UnallocatedManagedInterfaceRetainsNullCheckAndArgumentOrder()
    {
        var result = Compile("""
            using System;
            using System.Windows.Input;
            [SharpJs.Web.Chunk("empty-interface.js")]
            public static class Entry
            {
                static int calls;
                static object Argument() { calls++; return null; }
                static bool Check(ICommand command) => command.CanExecute(Argument());
                public static int Run()
                {
                    try { Check(null); }
                    catch (NullReferenceException) { return calls; }
                    return -1;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./empty-interface.js";
                assert.equal(Run(), 1);
                assert.equal(Run(), 2);
                """);
        }
        finally { dir.Delete(true); }

        // 原生 Number 可以满足 IConvertible，但不能凭空在数字上生成接口方法。
        var rejected = Compile("""
            using System;
            [SharpJs.Web.Chunk("native-interface.js")]
            public static class Entry
            {
                static int Read(IConvertible value) => value.ToInt32(null);
                public static int Run() => Read(42);
            }
            """);
        Assert.Contains(rejected.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("IConvertible"));
    }

    [Fact]
    public async Task TargetSpecificNullFactoryPreservesArgumentsAndOtherEffects()
    {
        const string source = """
            using System;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("factory.js")]
            public static class Entry
            {
                public static int Run(bool flag) => new Service().Run(flag);
            }
            public sealed class Service
            {
                private Task pending;
                private int calls;
                private static Task Start(Service owner, int count, bool flag)
                {
                    owner.calls = 10 * owner.calls + count;
                    if (flag) return null;
                    if (OperatingSystem.IsBrowser()) return null;
                    return Task.Delay(1);
                }
                public int Run(bool flag)
                {
                    pending = Start(this, ++calls, flag);
                    pending?.Wait();
                    return calls;
                }
            }
            """;
        var result = Compile(source);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Reachability.Methods, method => method.DisplayName.Contains("Task::"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./factory.js";
                assert.equal(Run(false), 11);
                assert.equal(Run(true), 11);
                """);
        }
        finally { dir.Delete(true); }
        var rejected = Compile(source.Replace("if (flag) return null;", "if (flag) return Task.Delay(5);"));
        Assert.Contains(rejected.Diagnostics, d => d.Message.Contains("blocking-over-async"));
    }

    [Fact]
    public async Task TargetConstantsControlReachableBlocksWithoutChangingApplicationQueries()
    {
        var result = Compile("""
            using System;
            using System.Runtime.InteropServices;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("target.js")]
            public static class Target
            {
                static int calls;
                static bool IsBrowser() { calls++; return false; }
                static bool IsOSPlatform(string name) { calls++; return name == "test"; }
                static string Name() { calls++; return "WINDOWS"; }
                public static bool Empty()
                {
                    try { return RuntimeInformation.IsOSPlatform(OSPlatform.Create("")); }
                    catch (ArgumentException) { return true; }
                }
                public static int Branch()
                {
                    if (!OperatingSystem.IsBrowser()) Task.Delay(1).Wait();
                    if (System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported) Task.Delay(1).Wait();
                    if (System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeCompiled) Task.Delay(1).Wait();
                    if (!OperatingSystem.IsOSPlatform("BRoWSeR")) Task.Delay(1).Wait();
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) Task.Delay(1).Wait();
                    if (!RuntimeInformation.IsOSPlatform(OSPlatform.Create("browser"))) Task.Delay(1).Wait();
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Create(Name()))) return -3;
                    if (!IsOSPlatform("test")) return -4;
                    if (OperatingSystem.IsMacOS() || OperatingSystem.IsWindowsVersionAtLeast(10, 0, 15063)) Task.Delay(1).Wait();
                    if (OperatingSystem.IsWindowsVersionAtLeast(++calls)) return -2;
                    if (System.Runtime.Intrinsics.X86.Sse2.IsSupported) Task.Delay(1).Wait();
                    if (IsBrowser()) return -1;
                    return calls;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Reachability.Methods, method => method.DisplayName.Contains("Task::"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Branch, Empty } from "./target.js";
                assert.equal(Branch(), 4);
                assert.equal(Branch(), 8);
                assert.equal(Empty(), true);
                """);
        }
        finally { dir.Delete(true); }
        var rejected = Compile("""
            [SharpJs.Web.Chunk("target.js")]
            public static class Target
            {
                public static void Branch(bool condition)
                {
                    if (System.OperatingSystem.IsBrowser() && condition)
                        System.Threading.Tasks.Task.Delay(1).Wait();
                }
            }
            """);
        Assert.Contains(rejected.Diagnostics, d => d.Message.Contains("blocking-over-async"));
    }

    [Fact]
    public async Task BrowserGuardRunsInNode()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("guard.js")]
            public static class Guard
            {
                public static int Start()
                {
                    if (!OperatingSystem.IsBrowser()) throw new PlatformNotSupportedException("browser required");
                    return 42;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Reachability.Methods, method => method.DisplayName.Contains("System.OperatingSystem::"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Start } from "./guard.js";
                assert.equal(Start(), 42);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task BrowserTargetIsIndependentOfHostAndThreading()
    {
        const string source = """
            [SharpJs.Web.Chunk("platform.js")]
            public static class Platform
            {
                public static bool Browser() => System.OperatingSystem.IsBrowser();
                public static bool Other() => Example.OperatingSystem.IsBrowser();
                public static bool Dynamic() => System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported;
                public static bool Compiled() => System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeCompiled;
                public static bool UserFeature() => Example.RuntimeFeature.IsDynamicCodeSupported;
            }
            namespace Example
            {
                public static class OperatingSystem { public static bool IsBrowser() => false; }
                public static class RuntimeFeature { public static bool IsDynamicCodeSupported => true; }
            }
            """;
        var result = Compile(source);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Empty(result.GeneratedModules.Paths);
        var module = Parse(result, "platform.js");
        var body = Functions(module)["Browser"].Body.Body;
        Assert.True(Assert.Single(body) is Acornima.Ast.ReturnStatement
            { Argument: Acornima.Ast.BooleanLiteral { Value: true } });
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Browser, Other, Dynamic, Compiled, UserFeature } from "./platform.js";
                assert.equal(Browser(), true);
                assert.equal(Other(), false);
                assert.equal(Dynamic(), false);
                assert.equal(Compiled(), false);
                assert.equal(UserFeature(), true);
                """);
        }
        finally { dir.Delete(true); }
    }

    private const string Source = """
        using SharpJs.Web;
        [Chunk("operations.mjs")]
        public static class Operations
        {
            public static int Pick(int left, int right) => System.Math.Max(left, right);
            public static int Pointer(int left, int right) =>
                new System.Func<int, int, int>(System.Math.Max)(left, right);
            public static System.Func<int, int, int> Escaped() => new(System.Math.Max);
            public static bool IsNan(double x) => double.IsNaN(x);
            public static bool Positive(double x) => double.IsPositiveInfinity(x);
            public static bool Negative(double x) => double.IsNegativeInfinity(x);
            public static bool NaNF(float x) => float.IsNaN(x);
            public static bool PositiveF(float x) => float.IsPositiveInfinity(x);
            public static bool NegativeF(float x) => float.IsNegativeInfinity(x);
        }
        """;

    /// <summary>核对分析入口与编译入口的 CIL 闭包。只在原地改写前记录一次已验证的 ILAst。</summary>
    private static (CompilationResult Result, List<string> Tree) CompileVerified(string path)
    {
        using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
        var analysis = SharpJsCompiler.Analyze(set);
        var snapshot = new List<string>();
        using var compilation = new CompilationSession(set, sourceMap: true,
            observeBaseline: new BaselineSnapshot(snapshot).ReadTree);
        var result = compilation.Emit();
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Equal(analysis.Methods.Select(m => (m.Assembly.Name, m.DisplayName, m.Inst.Key)),
            result.Reachability.Methods.Select(m => (m.Assembly.Name, m.DisplayName, m.Inst.Key)));
        return (result, snapshot);
    }

    [Fact]
    public async Task SameTypedCallsPrecedeOptimizationAndEscapedTargetSurvives()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Operations.dll");
            EmitAssembly(path, true, Source);
            var (result, before) = CompileVerified(path);
            Assert.Contains(before, s => s.Contains("int32 System.Math::Max(int32, int32)"));
            var actual = result.MethodTranslations.SelectMany(m => m.Decisions)
                .Where(s => s.StartsWith("ILAst whitelist: ", StringComparison.Ordinal)).Order(StringComparer.Ordinal);
            Assert.Equal(new[]
            {
                "bool System.Double::IsNaN(float64)", "bool System.Double::IsNegativeInfinity(float64)",
                "bool System.Double::IsPositiveInfinity(float64)", "bool System.Single::IsNaN(float32)",
                "bool System.Single::IsNegativeInfinity(float32)", "bool System.Single::IsPositiveInfinity(float32)",
                "int32 System.Math::Max(int32, int32)", "int32 System.Math::Max(int32, int32)"
            }.Select(s => "ILAst whitelist: " + s), actual);
            AssertStaticMethod(result, "operations.mjs", "System.Math::int32 Max(int32, int32)", emitted: true);
            AssertStaticMethod(result, "operations.mjs", "System.Double::bool IsNaN(float64)", emitted: false);
            AssertStaticMethod(result, "operations.mjs", "System.Single::bool IsNaN(float32)", emitted: false);
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as o from "./operations.mjs";
                assert.equal(o.Pick(-3, 2), 2);
                assert.equal(o.Pointer(8, -2), 8);
                assert.equal(o.Escaped()(-7, 3), 3);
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
                [SharpJs.Web.Chunk("integer.js")]
                public static class Integer
                {
                    public static int Abs(int x) => System.Math.Abs(x);
                    public static long Wide(long x) => System.Math.Abs(x);
                    public static int Clamp(int x, int min, int max) => System.Math.Clamp(x, min, max);
                }
                """);
            var (result, _) = CompileVerified(path);
            var (overflow, invalid) = CoreClrLeg.ObserveInvariant(() => (
                Assert.Throws<OverflowException>(() => Math.Abs(int.MinValue)).Message,
                Assert.Throws<ArgumentException>(() => Math.Clamp(0, int.MaxValue, int.MinValue)).Message));
            var methods = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib").ToArray();
            var references = result.Reachability.BoundReferences;
            var math = Assert.Single(result.Files, f => f.RelativePath == "bcl/MathModule.js").Content;
            var resource = Assert.Single(references, r => r.FullSignature == "string System.SR::get_Overflow_NegateTwosCompNum()");
            Assert.Equal(BindingKind.Inline, resource.Binding.Kind);
            Assert.Equal(System.Text.Json.JsonSerializer.Serialize(overflow), resource.Binding.InlineTemplate);
            var coreMath = Assert.Single(result.Files, f => f.RelativePath == "integer.js").Content;
            Assert.Contains(resource.Binding.InlineTemplate!, coreMath);
            Assert.DoesNotContain("SRModule.js", coreMath);
            Assert.DoesNotContain("MathOps.ClampShort", math);
            Assert.DoesNotContain("ThrowInvalidUnsignedBounds", math);
            Assert.All(methods, m => Assert.Equal("ILSpy", m.Provider));
            foreach (var key in new[]
            {
                "System.Math::int32 Abs(int32)",
                "System.Math::void ThrowNegateTwosCompOverflow()", "System.Math::int32 Clamp(int32, int32, int32)"
            })
                Assert.Contains(methods, m => m.Method == key);
            Assert.Equal(new[]
            {
                "generic<1> void System.Math::ThrowMinMaxException(int32, int32)",
                "int64 System.Math::Abs(int64)"
            }, references.Where(r => r.Binding.SelfHosted != null).Select(r => r.FullSignature));
            Assert.Contains("MathOps.ClampMessage", math);
            Assert.DoesNotContain("MathOps.AbsI32", math);
            await Execute(dir, result, $$"""
                import assert from "node:assert/strict";
                import * as m from "./integer.js";
                const overflow = {{System.Text.Json.JsonSerializer.Serialize(overflow)}};
                const invalid = {{System.Text.Json.JsonSerializer.Serialize(invalid)}};
                assert.equal(m.Abs(-2147483647), 2147483647);
                assert.equal(m.Wide(-9007199254740993n), 9007199254740993n);
                assert.equal(m.Clamp(3, 4, 4), 4);
                assert.equal(m.Clamp(-2, -3, 1), -2);
                assert.throws(() => m.Abs(-2147483648), { name: "System.OverflowException", message: overflow });
                assert.throws(() => m.Wide(-(1n << 63n)), { name: "System.OverflowException", message: overflow });
                assert.throws(() => m.Clamp(0, 2147483647, -2147483648), { name: "System.ArgumentException", message: invalid });
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void OnlyTheRequestedIntegerResourcesAreEmitted()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("abs.js")]
            public static class Absolute { public static int Run(short x) => System.Math.Abs(x); }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var math = Assert.Single(result.Files, f => f.RelativePath == "abs.js").Content;
        Assert.Contains("Negating the minimum value of a twos complement number is invalid.", math);
        Assert.DoesNotContain("SRModule.js", math);
        Assert.DoesNotContain("bcl/MathModule.js", result.GeneratedModules.Paths);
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
                [SharpJs.Web.Chunk("floating.js")]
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
            var (result, _) = CompileVerified(path);
            var methods = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib").ToArray();
            var references = result.Reachability.BoundReferences;
            Assert.True(result.GeneratedModules.Contains("bcl/UnsafeModule.js"));
            Assert.False(result.GeneratedModules.Contains("bcl/MathModule.js"));
            Assert.All(methods, m => Assert.Equal("ILSpy", m.Provider));
            foreach (var key in new[]
            {
                "System.Single::bool IsFinite(float32)", "System.Single::bool IsInfinity(float32)",
                "System.Math::float64 ScaleB(float64, int32)",
                "System.Math::float64 Min(float64, float64)", "System.Math::float64 Max(float64, float64)",
                "System.BitConverter::uint32 SingleToUInt32Bits(float32)",
                "System.BitConverter::float64 Int64BitsToDouble(int64)"
            })
                Assert.Contains(methods, m => m.Method == key);
            Assert.Contains(references, r => r.FullSignature == "bool System.Double::IsFinite(float64)");
            Assert.Contains(references, r => r.FullSignature == "bool System.Double::IsInfinity(float64)");
            Assert.Contains(references, r => r.FullSignature == "float64 System.Math::Abs(float64)");
            Assert.Contains(references, r => r.FullSignature ==
                "generic<2> uint32 System.Runtime.CompilerServices.Unsafe::BitCast(float32)");
            var producer = Assert.Single(result.Files, f => f.RelativePath == "bcl/UnsafeModule.js").Content;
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
                [SharpJs.Web.Chunk("bits.js")]
                public static class Bits
                {
                    public static long Signed(double x) => Unsafe.BitCast<double, long>(x);
                    public static ulong Unsigned(double x) => Unsafe.BitCast<double, ulong>(x);
                    public static long Constant() => Unsafe.BitCast<double, long>(double.NaN);
                }
                """);
            var (result, _) = CompileVerified(path);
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

            var other = Path.Combine(dir.FullName, "Different.dll");
            EmitAssembly(other, """
                [SharpJs.Web.Chunk("other.js")]
                public static class Other
                {
                    public static int Different(double x) =>
                        System.Runtime.CompilerServices.Unsafe.BitCast<double, int>(x);
                }
                """);
            using var set = AssemblySet.Open(other);
            var unresolved = SharpJsCompiler.Compile(set);
            Assert.Empty(unresolved.Files);
            Assert.Empty(unresolved.Reachability.BoundReferences);
            Assert.Contains(unresolved.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("BitCast"));
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task BinarySpanAndUtf8LiteralRetainDistinctStorageInOneMethod()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("data.js")]
            public static class Entry
            {
                public static int Read(int i)
                {
                    ReadOnlySpan<byte> binary = new byte[] { 255, 1, 0, 254, 128 };
                    ReadOnlySpan<byte> text = "A\0中"u8;
                    return binary[i] * 256 + text[i];
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        // 两个构造器都接收 RVA 地址和长度。只允许文本变为字面量，二进制读取必须保留原站点。
        var read = Assert.Single(result.MethodTranslations, m => m.VisitedNodes.Contains("LdStrUtf8"));
        Assert.Equal(ILAstPipeline.ExecutionProfile, read.Profile);
        Assert.Contains("LdsFlda", read.VisitedNodes);
        var script = Parse(result, "data.js");
        Assert.Single(Calls(script, "MemoryMark"));
        Assert.Single(Calls(script, "MemoryRelease"));
        Assert.Single(Assert.Single(Calls(script, "RvaPointer")).Arguments);
        var rva = Functions(Parse(result, "bcl/MemoryModule.js"))["RvaPointer"];
        Assert.Empty(Calls(rva, "HostValue"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Read } from "./data.js";
                import { MemoryMark, MemoryRelease, RvaPointer, SpanFromPointer } from "./bcl/MemoryModule.js";
                // 两个同时有效的地址和释放后重新取得的窗口都不能改到解码缓存。
                const mark = MemoryMark();
                const open = () => RvaPointer("\xff\x01\x00\xfe\x80");
                const view = p => SpanFromPointer(p, 5, 1, "Uint8", Uint8Array).$arr;
                const a = open();
                const b = open();
                assert.notEqual(a, b);
                view(a)[0] = 0;
                assert.equal(view(a)[0], 0);
                assert.equal(view(b)[0], 255);
                MemoryRelease(mark);
                assert.deepEqual([0, 1, 2, 3, 4].map(Read), [0xff41, 0x0100, 0x00e4, 0xfeb8, 0x80ad]);
                """);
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
                [SharpJs.Web.Chunk("read.mjs")]
                public static class Entry
                {
                    public static int Other(int i) => Data.Read(i);
                    public static int Local(int i) { System.ReadOnlySpan<byte> data = "abc"u8; return data[i]; }
                }
                """);
            using var set = AssemblySet.Open(app, [dir.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set, sourceMap: true);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.All(result.MethodTranslations, m => Assert.Equal(ILAstPipeline.ExecutionProfile, m.Profile));
            Assert.Contains(result.MethodTranslations, m => m.Assembly == "Read" && m.VisitedNodes.Contains("LdStrUtf8"));
            Assert.Contains(result.MethodTranslations, m => m.Assembly == "Data" && m.VisitedNodes.Contains("LdsFlda"));
            var entry = Parse(result, "read.mjs");
            var data = Assert.Single(entry.Body.OfType<Acornima.Ast.ImportDeclaration>(),
                import => import.Specifiers.OfType<Acornima.Ast.ImportSpecifier>().Any(i =>
                    i.Imported is Acornima.Ast.Identifier { Name: "Data" }));
            var script = Parse(result, data.Source.Value[2..]);
            Assert.DoesNotContain(result.Files, file => file.Content.Contains("PrivateImplementationDetails", StringComparison.Ordinal));
            // 只有仍在使用原始地址的 Data.Read 需要回收内存，Local 已经恢复为 UTF-8 字面量。
            Assert.Empty(Calls(entry, "MemoryMark"));
            Assert.Empty(Calls(entry, "MemoryRelease"));
            Assert.Single(Calls(script, "MemoryMark"));
            Assert.Single(Calls(script, "MemoryRelease"));
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Local, Other } from "./read.mjs";
                assert.deepEqual([0, 1, 2].map(Local), [97, 98, 99]);
                assert.deepEqual([0, 1, 2].map(Other), [120, 121, 122]);
                """);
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
                [SharpJs.Web.Chunk("counts.mjs")]
                public static class Counts
                {
                    public static int Count(uint n) => BitOperations.PopCount(n);
                    public static int Leading(uint n) => BitOperations.LeadingZeroCount(n);
                    public static int Trailing(uint n) => BitOperations.TrailingZeroCount(n);
                    public static int Signed(int n) => BitOperations.TrailingZeroCount(n);
                    public static int Log(uint n) => BitOperations.Log2(n);
                    public static int CountWide(ulong n) => BitOperations.PopCount(n);
                    public static int LeadingWide(ulong n) => BitOperations.LeadingZeroCount(n);
                    public static int TrailingWide(ulong n) => BitOperations.TrailingZeroCount(n);
                    public static int LogWide(ulong n) => BitOperations.Log2(n);
                    static int calls;
                    static uint Next() { calls++; return 64; }
                    public static int Sequence() => BitOperations.TrailingZeroCount(Next()) * 10 + calls;
                }
                """);
            var (result, _) = CompileVerified(path);
            var random = new Random(104729);
            var values = Enumerable.Range(0, 64).SelectMany(i => new[] { 1UL << i, (1UL << i) - 1 })
                .Concat(Enumerable.Range(0, 128).Select(_ => unchecked((ulong)random.NextInt64(long.MinValue, long.MaxValue))))
                .Append(ulong.MaxValue);
            // 直接传递无符号 64 位字面量，计数由独立的 CLR 位运算核对。
            var rows = string.Join(",\n", values.Select(value =>
            {
                return $"[{value}n,{(uint)value},{uint.PopCount((uint)value)},{uint.LeadingZeroCount((uint)value)},{uint.Log2((uint)value)}," +
                    $"{ulong.PopCount(value)},{ulong.LeadingZeroCount(value)},{ulong.Log2(value)}," +
                    $"{uint.TrailingZeroCount((uint)value)},{int.TrailingZeroCount((int)value)},{ulong.TrailingZeroCount(value)}]";
            }));
            Assert.Contains(result.MethodTranslations, m => m.Assembly == "System.Private.CoreLib" &&
                m.Method.Contains("BitOperations::") && m.Provider == "ILSpy");
            Assert.All(result.MethodTranslations.Where(m => m.Method.Contains("BitOperations::")),
                m => Assert.Equal(ILAstPipeline.ExecutionProfile, m.Profile));
            Assert.Contains(result.Files, f => f.RelativePath == "bcl/NumericModule.js" && f.Content.Contains("PopulationCount"));
            Assert.DoesNotContain(result.Files, f => f.RelativePath == "bcl/X86Module.js");
            Assert.DoesNotContain(result.Files, f => f.RelativePath is "bcl/MemoryModule.js" or "bcl/SpanModule.js");
            var js = Assert.Single(result.Files, f => f.RelativePath == "counts.mjs").Content;
            Assert.Contains("return Math.clz32(n);", js);
            Assert.Contains("31 - Math.clz32(n & -n)", js);
            Assert.Contains("31 - Math.clz32(n | 1)", js);
            Assert.DoesNotContain("Unsupported32", js);
            Assert.DoesNotContain("Unsupported64", js);
            await Execute(dir, result, $$"""
                import assert from "node:assert/strict";
                import * as bits from "./counts.mjs";
                for (const [n, lo, ...expected] of [{{rows}}]) {
                  assert.deepEqual([bits.Count(lo), bits.Leading(lo), bits.Log(lo),
                      bits.CountWide(n), bits.LeadingWide(n), bits.LogWide(n),
                      bits.Trailing(lo), bits.Signed(lo), bits.TrailingWide(n)], expected, String(n));
                }
                assert.equal(bits.Sequence(), 61);
                """);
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
                [SharpJs.Web.Chunk("hardware.mjs")]
                public static class Hardware
                {
                    static uint count;
                    static uint Next() => ++count;
                    public static bool Available() => Popcnt.IsSupported || Popcnt.X64.IsSupported ||
                        Lzcnt.IsSupported || Lzcnt.X64.IsSupported || Bmi1.IsSupported || Bmi1.X64.IsSupported ||
                        X86Base.IsSupported || X86Base.X64.IsSupported;
                    public static uint Count() => Popcnt.PopCount(Next());
                    public static ulong CountWide() => Popcnt.X64.PopCount(Next());
                    public static uint Leading() => Lzcnt.LeadingZeroCount(Next());
                    public static ulong LeadingWide() => Lzcnt.X64.LeadingZeroCount(Next());
                    public static uint Trailing() => Bmi1.TrailingZeroCount(Next());
                    public static ulong TrailingWide() => Bmi1.X64.TrailingZeroCount(Next());
                    public static uint Calls() => count;
                }
                """);
            var (result, _) = CompileVerified(path);
            Assert.Contains(result.Files, f => f.RelativePath == "bcl/X86Module.js");
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as cpu from "./hardware.mjs";
                assert.equal(cpu.Available(), false);
                for (const invoke of [cpu.Count, cpu.CountWide, cpu.Leading, cpu.LeadingWide, cpu.Trailing, cpu.TrailingWide]) {
                  const before = cpu.Calls();
                  assert.throws(invoke, error => error.name === "System.PlatformNotSupportedException");
                  assert.equal(cpu.Calls(), before + 1);
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData("return System.Runtime.Intrinsics.X86.Bmi2.IsSupported ? 1 : 0;", "Bmi2::get_IsSupported", "IL_0000")]
    [InlineData("return (int)System.Runtime.Intrinsics.X86.Bmi1.AndNot(1, 2);", "Bmi1::AndNot", "IL_0002")]
    [InlineData("System.Runtime.Intrinsics.X86.X86Base.Pause(); return 1;", "X86Base::Pause", "IL_0000")]
    public void UnmappedX86PlaceholdersIdentifyTheExactCall(string body, string target, string offset)
    {
        // 非 x86 的 CoreLib 可以直接返回 false 或抛出平台异常，只有 x86 映像含这些递归占位体。
        if (System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture is not
            (System.Runtime.InteropServices.Architecture.X64 or System.Runtime.InteropServices.Architecture.X86)) return;
        var code = $$"""
            [SharpJs.Web.Chunk("hardware.mjs")]
            public static class Hardware { public static int Run() { {{body}} } }
            """;
        var result = Compile(code);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains(target) &&
            d.Message.Contains(offset + " 是需要 VM 替换的递归内建占位体"));
    }

    [Fact]
    public async Task GenericTypeGuardsKeepOnlyProvenAlternativesPerInstantiation()
    {
        var result = Compile("""
            using System.Runtime.CompilerServices;
            [SharpJs.Web.Chunk("closed.mjs")]
            public static class Guards
            {
                static int Read<T>(T value)
                {
                    if (typeof(T) == typeof(int)) return Unsafe.As<T, int>(ref value);
                    if (typeof(T) != typeof(string)) return -1;
                    return Unsafe.As<T, string>(ref value).Length;
                }
                public static int Run() => 100 * Read(7) + 10 * Read("abc") + Read(4d);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./closed.mjs";
                assert.equal(Run(), 729);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void RuntimeTypeOperandCannotDischargeInvalidReferenceReinterpretation()
    {
        var result = Compile("""
            using System.Runtime.CompilerServices;
            [SharpJs.Web.Chunk("unknown.mjs")]
            public static class Guards
            {
                static int Read<T>(T value, System.Type other)
                {
                    if (typeof(T) == other) return Unsafe.As<T, int>(ref value);
                    return 0;
                }
                public static int Run(object input) => Read("abc", input.GetType());
            }
            """);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("Unsafe::As"));
    }

    [Fact]
    public void UnsafeReferenceCastIsAnIdentityWithoutVmStubOrImport()
    {
        const string code = """
            [SharpJs.Web.Chunk("unsafe.mjs")]
            public static class Reinterpret
            {
                public static object Bits(object x) => System.Runtime.CompilerServices.Unsafe.As<object>(x);
            }
            """;
        var result = Compile(code);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Empty(result.GeneratedModules.Paths);
        var body = Functions(Parse(result, "unsafe.mjs"))["Bits"].Body.Body;
        Assert.True(Assert.Single(body) is Acornima.Ast.ReturnStatement
            { Argument: Acornima.Ast.Identifier { Name: "x" } });
    }

    [Fact]
    public async Task ManagedReferencesPreserveIdentityAndReinterpretStorageOnlyWhenRequired()
    {
        var result = Compile("""
            using System.Runtime.CompilerServices;
            [SharpJs.Web.Chunk("addresses.mjs")]
            public static class Addresses
            {
                private enum ShortCode : short { None }
                public static float Bits(int x) => Unsafe.As<int, float>(ref x);
                public static int Alias(short x) => (int)Unsafe.As<short, ShortCode>(ref x);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Assert.Single(result.Files, f => f.RelativePath == "addresses.mjs").Content;
        Assert.Contains("./bcl/UnsafeModule.js", module);
        Assert.Contains("Format: \"Int32\"", module);
        Assert.Contains("Format: \"Float32\"", module);
        Assert.Equal(2, module.Split("Size: 4").Length - 1);
        Assert.DoesNotContain("\"Int16\"", module);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Bits, Alias } from "./addresses.mjs";
                assert.equal(Bits(0x3f800000), 1);
                assert.equal(Alias(-5), -5);
                """);
        }
        finally { dir.Delete(true); }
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
            [SharpJs.Web.Chunk("local.mjs")]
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
            [Chunk("operations.mjs")]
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
                public static long WideBox(long value)
                {
                    var box = new System.Runtime.CompilerServices.StrongBox<long>(value);
                    box.Value++;
                    return box.Value;
                }
                private struct Inner { public int Count; }
                private struct Outer { public Inner Item; }
                public static int ValueBox(int value)
                {
                    var original = new Outer { Item = new Inner { Count = value } };
                    var box = new System.Runtime.CompilerServices.StrongBox<Outer>(original);
                    original.Item.Count++;
                    var copy = box.Value;
                    box.Value.Item.Count += 2;
                    return original.Item.Count * 100 + copy.Item.Count * 10 + box.Value.Item.Count;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var implemented = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib").ToList();
        Assert.Contains(implemented, t => t.Method.Contains("BitOperations::"));
        Assert.Contains(implemented, t => t.Method.Contains("StrongBox") && t.Instantiation == "<int32>");
        Assert.Contains(implemented, t => t.Method.Contains("StrongBox") && t.Instantiation == "<int64>");
        Assert.DoesNotContain(implemented, t => t.Method.Contains("System.Array::") && t.Method.Contains(" Empty("));
        Assert.Contains(result.Files, f => f.RelativePath == "bcl/ArrayModule.js");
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
                assert.equal(o.WideBox(42n), 43n);
                assert.equal(o.ValueBox(4), 546);
                assert.equal(o.WideBox(9007199254740993n), 9007199254740994n);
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
                [SharpJs.Web.Chunk("minimal.mjs")]
                public static class Minimal { public static int Max(int x,int y) => System.Math.Max(x,y); }
                """);
            using var set = AssemblySet.Open(path);
            var result = SharpJsCompiler.Compile(set);
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("System.Math::Max"));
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
                [SharpJs.Web.Chunk("groups.mjs")]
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
            var (result, tree) = CompileVerified(path);
            Assert.Contains(tree, s => s.Contains("System.Collections.Generic.List<System.Int32>"));
            Assert.Contains(result.MethodTranslations, m => m.CompletedStages.Contains("WhitelistOptimization"));
            Assert.False(result.GeneratedModules.Contains("bcl/MathModule.js"));
            Assert.Contains(new ModuleDependency("groups.mjs", "bcl/EnumerableModule.js"), result.ModuleDependencies);
            Assert.Contains(new ModuleDependency("groups.mjs", "bcl/ListT1Module.js"), result.ModuleDependencies);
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
            [SharpJs.Web.Chunk("factory.js")]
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
                [SharpJs.Web.Chunk("targets.mjs")]
                public static class Targets
                {
                    [SharpJs.Web.Snippet("__arg2 * 10 + __arg1")]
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
            var (result, tree) = CompileVerified(path);
            Assert.Contains(tree, s => s.Contains(nameof(IrHostCallTarget)));
            Assert.Contains(tree, s => s.Contains(nameof(IrInlineCallTarget)));
            Assert.Contains(tree, s => s.Contains(nameof(RuntimeOp.ObjectString)));
            Assert.Contains(tree, s => s.Contains(nameof(RuntimeOp.TaskFromResult)));
            Assert.DoesNotContain(result.MethodTranslations, t =>
                t.Assembly == "System.Private.CoreLib" && t.Method == "System.Double::bool IsFinite(float64)");
            Assert.False(result.GeneratedModules.Contains("bcl/MathModule.js"));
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
                [Chunk("clear.mjs")]
                public static class Screen
                {
                    public static void Clear() => Console.Clear();
                }
                [Chunk("output.mjs")]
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
            var (result, _) = CompileVerified(path);
            AssertScriptEqual("""
                export function Clear() {
                  console.clear();
                }
                //# sourceMappingURL=clear.mjs.map

                """, Assert.Single(result.Files, f => f.RelativePath == "clear.mjs").Content);
            var module = Assert.Single(result.Files, f => f.RelativePath == "output.mjs").Content;
            Assert.Contains("console.log(`${a}bbbb`);", module);
            Assert.Contains("console.log(\"%d\", n);", module);
            Assert.Contains("console.time(\"work\");", module);
            Assert.Contains("console.count();", module);
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { Clear } from "./clear.mjs";
                import * as output from "./output.mjs";
                const calls = [];
                const original = globalThis.console;
                const lookalike = { $type: "System.Int32", get value() { throw new Error("unexpected unbox"); } };
                try {
                  globalThis.console = new Proxy({}, { get: (_, key) => (...args) => calls.push([key, ...args]) });
                  output.Write(42);
                  output.Native(7);
                  assert.equal(output.Shared(lookalike), 43);
                  const failure = new Error("console unavailable");
                  let attempts = 0;
                  globalThis.console = { clear() { attempts++; throw failure; } };
                  assert.throws(Clear, error => error === failure);
                  assert.equal(attempts, 1);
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
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task GlobalExtensionsNestedHostsAndWebIdlRunTogether()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            [Chunk("platform.mjs")]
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
            [Chunk("timespan.mjs")]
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

    [Fact]
    public async Task CrossPlatformCoreLibBoundariesPreservePosixAndBrowserSemantics()
    {
        var result = Compile("""
            using System;
            using System.Diagnostics;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using SharpJs.Web;

            [Chunk("portable.mjs")]
            public static class PortableRuntime
            {
                public static bool RandomSeedAndClock()
                {
                    var local = new Random();
                    int a = local.Next(100);
                    int b = Random.Shared.Next(100);
                    long start = Stopwatch.GetTimestamp();
                    long end = Stopwatch.GetTimestamp();
                    return a >= 0 && a < 100 && b >= 0 && b < 100 &&
                        Stopwatch.Frequency == 1_000_000_000L && end >= start &&
                        Stopwatch.GetElapsedTime(start, start + Stopwatch.Frequency).Ticks == TimeSpan.TicksPerSecond;
                }

                public static string PosixPaths() => string.Join("|", new[]
                {
                    AppContext.BaseDirectory,
                    Path.DirectorySeparatorChar.ToString(),
                    Path.Combine("one", "two", "three", "four"),
                    Path.Join("one/", "/two", "three", "four"),
                    Path.GetFullPath("/a/b/../c//./d/"),
                    Path.GetFullPath("/x/../../.."),
                    Path.GetFullPath("b/../c", "/a/"),
                    Path.GetFullPath("./data/../test"),
                    Path.IsPathRooted(@"C:\a").ToString(),
                    Uri.TryCreate("/images/a.png", UriKind.Absolute, out var uri) ? uri.Scheme + ":" + uri.AbsoluteUri : "invalid"
                });

                public static string CaseSensitiveDirectoryAndMappedView()
                {
                    Directory.CreateDirectory("/case-check");
                    File.WriteAllText("/case-check/A.ttf", "lower");
                    File.WriteAllText("/case-check/A.TTF", "upper");
                    int lowerMatches = 0;
                    foreach (var name in Directory.EnumerateFiles("/case-check", "*.ttf", SearchOption.TopDirectoryOnly))
                        if (name == "/case-check/A.ttf") lowerMatches++;
                    File.WriteAllBytes("/case-check/map.bin", new byte[8200]);
                    using var stream = new FileStream("/case-check/map.bin", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using var map = MemoryMappedFile.CreateFromFile(stream, null, 0, MemoryMappedFileAccess.Read, HandleInheritability.None, leaveOpen: true);
                    using var tail = map.CreateViewAccessor(4099, 0, MemoryMappedFileAccess.Read);
                    string pastEnd = "none";
                    try { using var bad = map.CreateViewAccessor(9900, 7, MemoryMappedFileAccess.Read); }
                    catch (ArgumentOutOfRangeException) { pastEnd = "range"; }
                    return $"{lowerMatches}/{File.ReadAllText("/case-check/A.ttf")}/{File.ReadAllText("/case-check/A.TTF")}/{tail.Capacity}/{pastEnd}";
                }

                public static string CultureSnapshots()
                {
                    var fa = new CultureInfo("fa-IR");
                    var zh = new CultureInfo("zh-CN");
                    var en = new CultureInfo("en-US");
                    var sample = new DateTime(2025, 6, 12, 13, 2, 5);
                    var disposed = new ObjectDisposedException("stream").Message;
                    var unmatched = new System.Runtime.CompilerServices.SwitchExpressionException((object)"missing").Message;
                    return $"{fa.DateTimeFormat.ShortestDayNames[0]}|{zh.DateTimeFormat.ShortestDayNames[0]}|{en.DateTimeFormat.ShortestDayNames[0]}|{sample.ToString("tt", fa)}|{Environment.NewLine == "\n"}|{disposed.Contains("\nObject name: 'stream'.")}|{unmatched.Contains("\nUnmatched value was missing.")}";
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));

        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import * as p from "./portable.mjs";
                assert.equal(p.RandomSeedAndClock(), true);
                assert.equal(
                  p.PosixPaths(),
                  "/|/|one/two/three/four|one//two/three/four|/a/c/d/|/|/a/c|/test|False|file:file:///images/a.png"
                );
                assert.equal(p.CaseSensitiveDirectoryAndMappedView(), "1/lower/upper/4101/range");
                assert.equal(p.CultureSnapshots(), "۱ش|周日|Su|ب.ظ.|True|True|True");
                """);
        }
        finally { directory.Delete(recursive: true); }
    }
}
