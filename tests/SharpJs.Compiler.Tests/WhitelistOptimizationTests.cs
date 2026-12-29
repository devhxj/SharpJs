using System.Text;
using Acornima;
using Acornima.Ast;
using Microsoft.CodeAnalysis;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>同一份实现 DLL 必须先经过相同的结构化翻译，只有候选改写和最终依赖可以不同。</summary>
public sealed class WhitelistOptimizationTests : TranslationTest
{
    private const string Comparer = "System.Collections.Generic.EqualityComparer<T>";
    private const string Default = Comparer + " " + Comparer + "::get_Default()";
    private const string Equal = "instance bool " + Comparer + "::Equals(T, T)";
    private const string Hash = "instance int32 " + Comparer + "::GetHashCode(T)";
    private const string Scalars = """
        using System.Collections.Generic;
        [SharpJs.Web.ESModule("scalar.mjs")]
        public static class Scalar
        {
            public static bool Same(int a, int b) => EqualityComparer<int>.Default.Equals(a, b);
            public static int Code(int n) => EqualityComparer<int>.Default.GetHashCode(n);
        }
        """;

    private static string Close(string signature) => signature.Replace("T", "int32", StringComparison.Ordinal);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ScalarConsumersHaveTheSameVerifiedInputsAndCanEliminateTheLastImport(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Scalar.dll");
            EmitAssembly(path, true, Scalars);
            CompilationResult Translate(bool enabled, List<string> snapshot, OptimizationIndex? rules = null)
            {
                using var set = AssemblySet.Open(path, [AssemblySet.FrameworkDirectory]);
                var reader = new BaselineSnapshot(snapshot);
                using var compilation = new CompilationSession(set, sourceMap: maps,
                    optimizations: enabled ? new(rules) : null, observeBaseline: tree =>
                    {
                        // 只比较输入程序集。最后一个 Import 消失后，按需编译的自举模块也应消失。
                        if (tree.Method.DisplayName.StartsWith("Scalar::", StringComparison.Ordinal)) reader.ReadTree(tree);
                    });
                var result = compilation.Emit();
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                return result;
            }
            var before = new List<string>();
            var after = new List<string>();
            var baseline = Translate(false, before);
            var optimized = Translate(true, after);
            Assert.Equal(before, after);
            Assert.Contains(before, s => s.Contains(Close(Equal)));
            Assert.Contains(before, s => s.Contains(Close(Hash)));
            Assert.Equal(2, before.Count(s => s.Contains(Close(Default))));
            Assert.Equal(baseline.Diagnostics.ToArray(), optimized.Diagnostics.ToArray());
            Assert.Equal(baseline.Reachability.Methods.Select(m => (m.Assembly.Name, m.DisplayName, m.Inst.Key)),
                optimized.Reachability.Methods.Select(m => (m.Assembly.Name, m.DisplayName, m.Inst.Key)));
            Assert.Equal(baseline.Files.ToArray(), Translate(true, [], new(new())).Files.ToArray());
            Assert.Equal(optimized.Files.ToArray(), Translate(true, []).Files.ToArray());
            Assert.Equal(baseline.Files.Where(f => f.RelativePath.EndsWith(".d.ts", StringComparison.Ordinal)),
                optimized.Files.Where(f => f.RelativePath.EndsWith(".d.ts", StringComparison.Ordinal)));
            Assert.True(ScriptBytes(optimized) < ScriptBytes(baseline));
            Assert.Contains("bcl/EqualityComparerT1Module.js", baseline.GeneratedModules.Paths);
            Assert.Empty(optimized.GeneratedModules.Paths);
            Assert.Empty(optimized.ModuleDependencies);
            var functions = Functions(Parse(optimized, "scalar.mjs"));
            Assert.True(Assert.Single(Nodes(functions["Same"]).OfType<ReturnStatement>()).Argument is
                BinaryExpression { Operator: Operator.StrictEquality, Left: Identifier { Name: "a" }, Right: Identifier { Name: "b" } });
            Assert.True(Assert.Single(Nodes(functions["Code"]).OfType<ReturnStatement>()).Argument is
                BinaryExpression { Operator: Operator.BitwiseOr, Left: Identifier { Name: "n" }, Right: NumericLiteral { Value: 0 } });
            foreach (var result in new[] { baseline, optimized })
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import { Same, Code } from "./scalar.mjs";
                    for (const n of [-2147483648, -1, 0, 1, 2147483647]) {
                        assert.equal(Same(n, n), true);
                        assert.equal(Same(n, ~n), false);
                        assert.equal(Code(n), n);
                    }
                    """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void ScalarProjectionRequiresBothResolvedDeclarationsAndExactOperandOrder()
    {
        var rules = WhiteList.CreateOptimizations();
        var equal = Assert.Single(rules.Candidates, c => c.Signature == Equal);
        var hash = Assert.Single(rules.Candidates, c => c.Signature == Hash);
        void Check(OptimizationCandidate candidate, bool expected, string? exclude = null, string? scope = null)
        {
            var entries = new OptimizationDeclarations { Candidates = { candidate } };
            if (exclude != null) entries.Exclusions.Add(new(exclude, scope, "excluded"));
            var result = CompileApplication(Scalars, set =>
            {
                using var session = new CompilationSession(set, optimizations: new(new OptimizationIndex(entries)));
                return session.Emit();
            });
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var actual = result.MethodTranslations.SelectMany(t => t.Decisions)
                .Where(s => s.StartsWith("ILAst whitelist: ", StringComparison.Ordinal));
            Assert.Equal(expected ? ["ILAst whitelist: " + Close(candidate.Signature)] : Array.Empty<string>(), actual);
            var calls = Calls(Parse(result, "scalar.mjs"), "EqualityComparerDefault");
            Assert.Equal(expected ? 1 : 2, calls.Count());
        }
        foreach (var candidate in new[] { equal, hash })
        {
            Check(candidate, true);
            Check(candidate with { MethodToken = 0 }, false);
            Check(candidate with { ProducerId = Guid.Empty }, false);
            Check(candidate, true, Default, "Unrelated");
            Check(candidate, false, Default);
            Check(candidate, false, Close(Default), typeof(int).Assembly.GetName().Name);
            Check(candidate, false, candidate.Signature);
            Check(candidate, false, Close(candidate.Signature));
        }
        foreach (var expression in new[] { "__arg3 === __arg2", "__arg2 === __arg2", "__arg2 == __arg3", "(" })
            Check(equal with { Expression = expression }, false);
        foreach (var expression in new[] { "__arg1 | 0", "__arg2 | 1", "__arg2 >>> 0" })
            Check(hash with { Expression = expression }, false);
    }

    private const string Selection = """
        using SharpJs.Web;
        [ESModule("select.js")]
        public static class Selection
        {
            public static int Pick(int a, int b) => System.Math.Max(a, b);
        }
        """;

    [Fact]
    public void EmptyOptimizationIndexPreservesTheCompleteBaseline()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Selection.dll");
            EmitAssembly(path, true, Selection);
            CompilationResult Translate(bool enabled, OptimizationIndex? rules = null)
            {
                using var set = AssemblySet.Open(path, [AssemblySet.FrameworkDirectory]);
                using var compilation = new CompilationSession(set, sourceMap: true, optimizations: enabled ? new(rules) : null);
                return compilation.Emit();
            }

            var baseline = Translate(false);
            var empty = Translate(true, new OptimizationIndex(new OptimizationDeclarations()));
            var optimized = Translate(true);
            Assert.True(baseline.Success, string.Join("\n", baseline.Diagnostics));
            Assert.Equal(baseline.Diagnostics.ToArray(), empty.Diagnostics.ToArray());
            Assert.Equal(baseline.Reachability.Methods.Select(m => m.DisplayName),
                empty.Reachability.Methods.Select(m => m.DisplayName));
            Assert.Equal(baseline.Files.ToArray(), empty.Files.ToArray());
            Assert.Equal(baseline.ModuleDependencies.ToArray(), empty.ModuleDependencies.ToArray());
            Assert.False(empty.GeneratedModules.Contains("bcl/MathModule.js"));
            Assert.Contains(optimized.MethodTranslations, t => t.CompletedStages.Contains("WhitelistOptimization"));
            Assert.True(ScriptBytes(optimized) < ScriptBytes(empty));
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void ImportCandidateMustReferToTheAttachedImageAndMethod()
    {
        const string key = "int32 System.Math::Max(int32, int32)";
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Selection.dll");
            EmitAssembly(path, Selection);
            var producer = Path.Combine(directory.FullName, "Producer.dll");
            ProducerFixture.Emit(producer, """
                using SharpJs.BCL.Contracts;
                [SharpJs.Web.ESModule("ops/selection.js")]
                internal static class Mapping
                {
                    [Jazor(Op.Import, "int32 System.Math::Max(int32, int32)",
                        Optimize = "__arg1 >= __arg2 ? __arg1 : __arg2", DifferentialCase = "MathOps.MinMax")]
                    public static int Pick(int a, int b) => a >= b ? a : b;
                }
                """);
            using var inputs = AssemblySet.Open(path, [AssemblySet.FrameworkDirectory]);
            var valid = Assert.Single(ProducerFixture.Read(inputs, inputs.LoadFile(producer)).Optimizations.Candidates,
                c => c.Signature == key);
            CompilationResult Translate(OptimizationCandidate candidate)
            {
                using var set = AssemblySet.Open(path, [AssemblySet.FrameworkDirectory]);
                var image = set.LoadFile(producer);
                var table = BindingScanner.LoadBuiltIns(set, []).AttachProducer(set, image, out _);
                var index = new OptimizationIndex(new() { Candidates = { candidate } });
                using var compilation = new CompilationSession(set, optimizations: new(index), bindings: table);
                return compilation.Emit();
            }
            Assert.Contains(Translate(valid).MethodTranslations, t => t.CompletedStages.Contains("WhitelistOptimization"));
            foreach (var stale in new[] { valid with { ProducerId = Guid.Empty }, valid with { MethodToken = 0 } })
            {
                var result = Translate(stale);
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                Assert.Contains("ops/selection.js", FileOf(result, "select.js"));
                Assert.DoesNotContain(result.MethodTranslations, t => t.CompletedStages.Contains("WhitelistOptimization"));
            }
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void InlineAdapterDoesNotAuthorizeAnImplicitOptimization()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var producer = Path.Combine(directory.FullName, "Inline.dll");
            ProducerFixture.Emit(producer, """
                using SharpJs.BCL.Contracts;
                internal static class Flags
                {
                    [Jazor(Op.Inline, "bool System.Double::IsNaN(float64)", "Number.isNaN(__arg1)",
                        DifferentialCase = "MathOps.DoubleFlags")]
                    public static extern bool Test(double x);
                }
                """);
            var path = Path.Combine(directory.FullName, "Flags.dll");
            EmitAssembly(path, """
                [SharpJs.Web.ESModule("flags.js")]
                public static class Flags { public static bool Test(double x) => double.IsNaN(x); }
                """);
            CompilationResult Translate(bool enabled)
            {
                using var set = AssemblySet.Open(path, [AssemblySet.FrameworkDirectory]);
                return ProducerFixture.CompileWithProducer(set, producer, enabled);
            }
            var baseline = Translate(false);
            var enabled = Translate(true);
            Assert.True(enabled.Success, string.Join("\n", enabled.Diagnostics));
            Assert.Equal(baseline.Files.ToArray(), enabled.Files.ToArray());
            Assert.DoesNotContain(enabled.MethodTranslations, t => t.CompletedStages.Contains("WhitelistOptimization"));
            Assert.Contains("Number.isNaN(", FileOf(enabled, "flags.js"));
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void ExclusionsMatchBothClosedAndOpenSignaturesWithinTheActualAssembly()
    {
        const string open = "generic<1> T System.Array::Pick(T, T)";
        const string closed = "generic<1> int32 System.Array::Pick(int32, int32)";
        const string other = "generic<1> int64 System.Array::Pick(int64, int64)";
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        Assert.True(set.Main.TryFindType("System.Array", out var handle));
        var scope = WhiteListLookup.Scope(set, set.Main.DefinitionType(handle));
        var rules = new OptimizationDeclarations();
        var candidate = new OptimizationCandidate(open, null, "__arg1", "example", Guid.Empty, 1);
        rules.Candidates.Add(candidate);
        rules.Exclusions.Add(new(open, "Unrelated", null));
        rules.Exclusions.Add(new(closed, set.Main.Name.ToLowerInvariant(), "only int"));
        var index = new OptimizationIndex(rules);
        Assert.Null(index.Find(scope, closed));
        Assert.Same(candidate, index.Find(scope, other));
        Assert.Null(index.Find(scope, "generic<1> int64 System.Array::Pick(int64, int32)"));
        Assert.Null(index.Find(scope with { IsFramework = false }, other));

        rules.Candidates.Add(candidate with { Signature = other, TargetAssembly = set.Main.Name });
        rules.Candidates.Add(candidate with { Signature = other, TargetAssembly = "Vendor" });
        rules.Exclusions.Add(new(open, null, "all framework instances"));
        var excluded = new OptimizationIndex(rules);
        Assert.Null(excluded.Find(scope, other));
        Assert.Equal("all framework instances", excluded.Exclusion(scope, other)?.Note);
        Assert.Null(excluded.Find(scope with { IsFramework = false }, other));
        Assert.Equal(other, excluded.Find(new("Vendor", false), other)?.Signature);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VerifiedSelectionLeavesOnlyTheEntryModule(bool sourceMap)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Selection.dll");
            EmitAssembly(path, true, Selection);
            CompilationResult Translate(bool enabled)
            {
                using var set = AssemblySet.Open(path, [directory.FullName, AssemblySet.FrameworkDirectory]);
                var result = SharpJsCompiler.Compile(set, sourceMap: sourceMap, whitelistOptimizations: enabled);
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                return result;
            }

            using var inputs = AssemblySet.Open(path, [directory.FullName, AssemblySet.FrameworkDirectory]);
            Assert.NotEqual(IncrementalCache.ComputeInputHash(inputs),
                IncrementalCache.ComputeInputHash(inputs, whitelistOptimizations: false));
            var baseline = Translate(false);
            var optimized = Translate(true);
            Assert.Equal(baseline.Diagnostics.ToArray(), optimized.Diagnostics.ToArray());
            Assert.Equal(baseline.Files.ToArray(), Translate(false).Files.ToArray());
            Assert.Equal(optimized.Files.ToArray(), Translate(true).Files.ToArray());

            var before = Assert.Single(baseline.MethodTranslations, t => t.Assembly == "Selection");
            var after = Assert.Single(optimized.MethodTranslations, t => t.Assembly == "Selection");
            Assert.Equal(before.VisitedNodes.ToArray(), after.VisitedNodes.ToArray());
            Assert.Equal(before.CompletedStages.Append("WhitelistOptimization"), after.CompletedStages);
            Assert.Contains("ILAst whitelist: int32 System.Math::Max(int32, int32)", after.Decisions);
            Assert.Equal(FileOf(baseline, "select.d.ts"), FileOf(optimized, "select.d.ts"));
            Assert.Equal(sourceMap, optimized.Files.Any(f => f.RelativePath == "select.js.map"));
            Assert.Empty(baseline.ModuleDependencies);
            Assert.Contains(".Max__int32_int32(a, b)", FileOf(baseline, "select.js"));
            Assert.Contains("static Max__int32_int32", FileOf(baseline, "select.js"));
            Assert.All(new[] { baseline, optimized }, result =>
            {
                Assert.DoesNotContain(result.Reachability.BoundReferences, b => b.FullSignature.Contains("System.Math::Max"));
                Assert.Equal("ILSpy", Assert.Single(result.MethodTranslations, t => t.Assembly == "System.Private.CoreLib").Provider);
            });
            Assert.Empty(optimized.ModuleDependencies);
            Assert.DoesNotContain("class ", FileOf(optimized, "select.js"));
            Assert.Empty(optimized.GeneratedModules.Paths);
            Assert.Contains("return a >= b ? a : b;", FileOf(optimized, "select.js"));
            Assert.True(ScriptBytes(optimized) < ScriptBytes(baseline));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void EachSignedOverloadTakesItsOwnProvenRewrite()
    {
        var result = Compile("""
            using SharpJs.Web;
            [ESModule("compare.js")]
            public static class Compare
            {
                public static int Smaller(int a, int b) => System.Math.Min(a, b);
                public static int Larger(int a, int b) => System.Math.Max(a, b);
                public static long SmallerLong(long a, long b) => System.Math.Min(a, b);
                public static long LargerLong(long a, long b) => System.Math.Max(a, b);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var decisions = result.MethodTranslations.SelectMany(t => t.Decisions)
            .Where(d => d.StartsWith("ILAst whitelist:", StringComparison.Ordinal)).Order(StringComparer.Ordinal);
        Assert.Equal([
            "ILAst whitelist: int32 System.Math::Max(int32, int32)",
            "ILAst whitelist: int32 System.Math::Min(int32, int32)",
            "ILAst whitelist: int64 System.Math::Max(int64, int64)",
            "ILAst whitelist: int64 System.Math::Min(int64, int64)"
        ], decisions);
        Assert.Empty(result.ModuleDependencies);
    }

    [Fact]
    public async Task SameSignatureFromBusinessAssemblyRetainsItsOwnBody()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var library = Path.Combine(directory.FullName, "Business.dll");
            var path = Path.Combine(directory.FullName, "Entry.dll");
            EmitAssembly(library, """
                namespace System;
                public static class Math
                {
                    public static int Abs(int x) => x + 100;
                    // 同一签名、同一方法体证明，只有目标程序集不同。
                    public static int Max(int a, int b) => a >= b ? a : b;
                }
                """);
            var local = MetadataReference.CreateFromFile(library, new MetadataReferenceProperties(aliases: ["local"]));
            EmitAssembly(path, false, [local], """
                extern alias local;
                using SharpJs.Web;
                [ESModule("identity.mjs")]
                public static class Entry
                {
                    public static int Framework(int x) => System.Math.Abs(x);
                    public static int SameName(int x) => local::System.Math.Abs(x);
                    public static int Original(int a, int b) => local::System.Math.Max(a, b);
                    public static int Candidate(int a, int b) => System.Math.Max(a, b);
                }
                """);
            var cancellation = TestContext.Current.CancellationToken;
            foreach (var enabled in new[] { false, true })
            {
                using var set = AssemblySet.Open(path, [directory.FullName, AssemblySet.FrameworkDirectory]);
                var result = SharpJsCompiler.Compile(set, whitelistOptimizations: enabled);
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                Assert.Equal(2, result.MethodTranslations.Count(t => t.Assembly == "Business"));
                var rewritten = result.MethodTranslations.Where(t => t.CompletedStages.Contains("WhitelistOptimization"));
                if (enabled) Assert.Contains("Candidate", Assert.Single(rewritten).Method);
                else Assert.Empty(rewritten);
                var output = directory.CreateSubdirectory(enabled ? "optimized" : "baseline");
                result.WriteTo(output.FullName);
                var check = Path.Combine(output.FullName, "check.mjs");
                await File.WriteAllTextAsync(check, """
                    import assert from "node:assert/strict";
                    import * as entry from "./identity.mjs";
                    assert.equal(entry.SameName(-7), 93);
                    assert.equal(entry.Framework(-7), 7);
                    assert.throws(() => entry.Framework(-2147483648), e => e.$type === "System.OverflowException");
                    assert.equal(entry.Original(3, 8), 8);
                    assert.equal(entry.Candidate(3, 8), 8);
                    """, cancellation);
                var node = await NodeHostClient.RunFileAsync(check, cancellationToken: cancellation);
                Assert.True(node.ExitCode == 0, node.Stderr);
            }
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void UnlistedScalarOverloadsUseCoreLibBodiesAndRequireAnImplementationAssembly()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Scalar.dll");
            EmitAssembly(path, """
                using SharpJs.Web;
                [ESModule("scalar.js")]
                public static class Scalar
                {
                    public static short Max(short a, short b) => System.Math.Max(a, b);
                    public static short Min(short a, short b) => System.Math.Min(a, b);
                }
                """);
            foreach (var enabled in new[] { false, true })
            {
                using var set = AssemblySet.Open(path, [AssemblySet.FrameworkDirectory]);
                var result = SharpJsCompiler.Compile(set, whitelistOptimizations: enabled);
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                var bodies = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib").ToArray();
                Assert.Equal(2, bodies.Length);
                Assert.All(bodies, t =>
                {
                    Assert.True(t.Structured);
                    Assert.Equal("ILSpy", t.Provider);
                    Assert.DoesNotContain("WhitelistOptimization", t.CompletedStages);
                });
                var script = FileOf(result, "scalar.js");
                Assert.Contains("static Max__int16_int16", script);
                Assert.Contains("static Min__int16_int16", script);
                Assert.DoesNotContain("constructor(", script);
                Assert.Empty(result.GeneratedModules.Paths);

                using var unresolved = AssemblySet.Open(path);
                var missing = SharpJsCompiler.Compile(unresolved, whitelistOptimizations: enabled);
                Assert.Empty(missing.Files);
                Assert.Contains(missing.Diagnostics, d => d.Id == "SJS0009" &&
                    d.Message.Contains("System.Math::Max(int16, int16)") && d.Message.Contains("IL_"));
            }
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void DiscardedApproximationReportsTheActualNativeBoundary()
    {
        var result = Compile("""
            using SharpJs.Web;
            [ESModule("native.js")]
            public static class Native
            {
                public static double Invoke(double x) => System.Math.Acosh(x);
            }
            """);
        Assert.Empty(result.Files);
        var diagnostic = Assert.Single(result.Diagnostics, d => d.Id == "SJS0009");
        Assert.Contains("System.Math::Acosh", diagnostic.Message);
        Assert.Contains("IL_", diagnostic.Message);
        Assert.Contains("无可读取的托管 IL 方法体", diagnostic.Message);
    }

    [Fact]
    public void EffectfulOperandsRetainOnlyTheStillReferencedFunction()
    {
        var result = Compile("""
            using SharpJs.Web;
            [ESModule("select.js")]
            public static class Selection
            {
                private static int value;
                private static int Next() => ++value;
                public static int Both(int a, int b) => System.Math.Min(a, b) + System.Math.Max(a, b);
                public static int SideEffects() => System.Math.Max(Next(), Next());
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var script = FileOf(result, "select.js");
        Assert.Contains("a >= b ? a : b", script);
        Assert.Contains("a <= b ? a : b", script);
        Assert.Contains("(Next(), Next())", script);
        Assert.Contains("static Max__int32_int32", script);
        Assert.DoesNotContain("static Min__int32_int32", script);
        Assert.Empty(result.ModuleDependencies);
    }

    [Theory]
    [InlineData("Discard", true)]
    [InlineData("Reject", false)]
    public void ExplicitPolicyIsIndependentOfTheOptimizationSwitch(string operation, bool allowed)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Selection.dll");
            var rules = Path.Combine(directory.FullName, "Rules.dll");
            EmitAssembly(path, Selection);
            ProducerFixture.Emit(rules, $$"""
                using SharpJs.BCL.Contracts;
                internal static class Rules
                {
                    [Jazor(Op.{{operation}}, "int32 System.Math::Max(int32, int32)", Note = "policy for int32 only")]
                    public static extern int Pick(int a, int b);
                    [Jazor(Op.Reject, "int64 System.Math::Max(int64, int64)", Note = "unreachable overload")]
                    public static extern long Pick(long a, long b);
                }
                """);
            CompilationResult Translate(bool enabled)
            {
                using var set = AssemblySet.Open(path, [directory.FullName, AssemblySet.FrameworkDirectory]);
                return ProducerFixture.CompileWithProducer(set, rules, whitelistOptimizations: enabled);
            }

            var baseline = Translate(false);
            var enabled = Translate(true);
            Assert.Equal(allowed, baseline.Success);
            Assert.Equal(baseline.Diagnostics.ToArray(), enabled.Diagnostics.ToArray());
            Assert.Equal(baseline.Files.ToArray(), enabled.Files.ToArray());
            if (allowed)
            {
                Assert.Empty(enabled.Diagnostics);
                Assert.Contains("static Max__int32_int32", FileOf(enabled, "select.js"));
            }
            else
            {
                Assert.Empty(enabled.Files);
                var diagnostic = Assert.Single(enabled.Diagnostics);
                Assert.Equal("SJS0009", diagnostic.Id);
                Assert.Contains("policy for int32 only", diagnostic.Message);
                Assert.Contains("IL_", diagnostic.Message);
            }
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("__arg1 <= __arg2 ? __arg1 : __arg2")]
    [InlineData("__arg1 >= __arg2 ? __arg2 : __arg1")]
    [InlineData("__arg3")]
    [InlineData("(")]
    public void UnprovenCandidatePreservesTheActualImport(string candidate)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Custom.dll");
            ProducerFixture.Emit(path, $$"""
                using SharpJs.BCL.Contracts;
                [SharpJs.Web.ESModule("ops/selection.js")]
                public static class Mapping
                {
                    [Jazor(Op.Import, "int32 System.Math::Max(int32, int32)", Optimize = "{{candidate}}",
                        DifferentialCase = "MathOps.MinMax")]
                    public static int Pick(int a, int b) => a >= b ? a : b;
                }
                """);
            var result = ProducerFixture.CompileWithProducer(Selection, path);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Empty(result.Diagnostics);
            Assert.Contains("ops/selection.js", FileOf(result, "select.js"));
            Assert.DoesNotContain(result.MethodTranslations, m => m.CompletedStages.Contains("WhitelistOptimization"));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private static string FileOf(CompilationResult result, string path) =>
        Assert.Single(result.Files, f => f.RelativePath == path).Content;

    private static int ScriptBytes(CompilationResult result) => result.Files
        .Where(f => Path.GetExtension(f.RelativePath) is ".js" or ".mjs")
        .Sum(f => Encoding.UTF8.GetByteCount(f.Content));
}
