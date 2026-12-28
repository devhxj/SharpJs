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
        ComparePipelines(string path, bool framework)
    {
        CompilationResult Translate(bool enabled, List<string> snapshot)
        {
            using var set = AssemblySet.Open(path, framework ? [AssemblySet.FrameworkDirectory] : []);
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
            var (baseline, optimized, before) = ComparePipelines(path, framework: true);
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

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task IntegerChecksPreserveTheOriginalThrowAndUseOnlyDeclaredResources(bool framework)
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
            var (baseline, optimized, _) = ComparePipelines(path, framework);
            Assert.Equal(baseline.Files.ToArray(), optimized.Files.ToArray());
            var (overflow, invalid) = CoreClrLeg.ObserveInvariant(() => (
                Assert.Throws<OverflowException>(() => Math.Abs(int.MinValue)).Message,
                Assert.Throws<ArgumentException>(() => Math.Clamp(0, int.MaxValue, int.MinValue)).Message));
            foreach (var result in new[] { baseline, optimized })
            {
                var methods = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib").ToArray();
                var references = result.Reachability.BoundReferences;
                var math = Assert.Single(result.Files, f => f.RelativePath == "clr/MathModule.js").Content;
                Assert.Equal(framework, result.GeneratedModules.Contains("clr/SRModule.js"));
                Assert.DoesNotContain("MathOps.ClampShort", math);
                Assert.DoesNotContain("ThrowInvalidUnsignedBounds", math);
                if (framework)
                {
                    Assert.All(methods, m => Assert.Equal("ILSpy", m.Provider));
                    foreach (var key in new[]
                    {
                        "System.Math::int32 Abs(int32)", "System.Math::int64 Abs(int64)",
                        "System.Math::void ThrowNegateTwosCompOverflow()", "System.Math::int32 Clamp(int32, int32, int32)"
                    })
                        Assert.Contains(methods, m => m.Method == key);
                    Assert.DoesNotContain(references, r => r.Binding.Fallback);
                    Assert.Equal(new[]
                    {
                        "generic<1> void System.Math::ThrowMinMaxException(int32, int32)",
                        "string System.SR::get_Overflow_NegateTwosCompNum()"
                    }, references.Where(r => r.Binding.SelfHosted != null).Select(r => r.FullSignature));
                    Assert.Contains("MathOps.ClampMessage", math);
                    Assert.DoesNotContain("MathOps.AbsI32", math);
                }
                else
                {
                    Assert.Empty(methods);
                    Assert.Equal(3, references.Count(r => r.Binding.Fallback));
                    Assert.Contains("MathOps.AbsI32", math);
                    Assert.DoesNotContain("ThrowMinMaxException(", math);
                }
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

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task FloatingPointAlgorithmsUseManagedBodiesWhenAvailable(bool framework)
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
            var (baseline, optimized, _) = ComparePipelines(path, framework);
            foreach (var result in new[] { baseline, optimized })
            {
                var methods = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib").ToArray();
                var references = result.Reachability.BoundReferences;
                Assert.Equal(framework, result.GeneratedModules.Contains("clr/UnsafeModule.js"));
                Assert.Equal(!framework, result.GeneratedModules.Contains("clr/MathModule.js"));
                if (framework)
                {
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
                    Assert.DoesNotContain(references, r => r.Binding.Fallback);
                    Assert.Contains(references, r => r.FullSignature ==
                        "generic<2> uint32 System.Runtime.CompilerServices.Unsafe::BitCast(float32)");
                    var producer = Assert.Single(result.Files, f => f.RelativePath == "clr/UnsafeModule.js").Content;
                    Assert.Single(producer.Split("new DataView(").Skip(1));
                    Assert.DoesNotContain("Math.pow(", producer);
                }
                else
                {
                    Assert.Empty(methods);
                    Assert.Equal(8, references.Count(r => r.Binding.Fallback));
                }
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
            var (baseline, optimized, _) = ComparePipelines(path, framework: true);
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
    public void NoImplementationImageUsesAdapterAndSameRulesWithoutTemplates()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Minimal.dll");
            EmitAssembly(path, """
                [SharpJs.Web.ESModule("minimal.mjs")]
                public static class Minimal { public static int Max(int x,int y) => System.Math.Max(x,y); }
                """);
            foreach (var enabled in new[] { true, false })
            {
                using var set = AssemblySet.Open(path);
                var result = SharpJsCompiler.Compile(set, whitelistOptimizations: enabled);
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                Assert.Contains(result.Reachability.BoundReferences, r => r.Binding.Fallback && r.Binding.SelfHosted != null);
                Assert.Equal(!enabled, result.Files.Any(f => f.RelativePath == "clr/MathModule.js"));
            }
        }
        finally { dir.Delete(recursive: true); }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task MethodGroupsKeepTheOriginalTargetAndApplyClosedArgumentsAtInvocation(bool framework)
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
            var (baseline, optimized, tree) = ComparePipelines(path, framework);
            Assert.Contains(tree, s => s.Contains("System.Collections.Generic.List<int32>"));
            Assert.Contains(optimized.MethodTranslations, m => m.CompletedStages.Contains("WhitelistOptimization"));
            foreach (var result in new[] { baseline, optimized })
            {
                Assert.Equal(!framework, result.GeneratedModules.Contains("clr/MathModule.js"));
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

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task MethodPointersValidateAliasesHostCallsTemplatesAndRuntimeOperations(bool framework)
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
            var (baseline, optimized, tree) = ComparePipelines(path, framework);
            Assert.Contains(tree, s => s.Contains(nameof(IrHostCallTarget)));
            Assert.Contains(tree, s => s.Contains(nameof(IrInlineCallTarget)));
            Assert.Contains(tree, s => s.Contains(nameof(RuntimeOp.ObjectString)));
            Assert.Contains(tree, s => s.Contains(nameof(RuntimeOp.TaskFromResult)));
            foreach (var result in new[] { baseline, optimized })
            {
                Assert.Equal(framework, result.MethodTranslations.Any(t =>
                    t.Assembly == "System.Private.CoreLib" && t.Method == "System.Double::bool IsFinite(float64)"));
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
