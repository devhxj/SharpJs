using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>从真实生产者 DLL 验证声明、方法身份、导入别名和模块求值。</summary>
public sealed class DeclaredModuleTests : TranslationTest
{
    private static CompilationResult CompileWithProducer(string source, string app)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Producer.dll");
            ProducerFixture.Emit(path, source);
            return ProducerFixture.CompileWithProducer(app, path);
        }
        finally { dir.Delete(true); }
    }

    private static async Task Execute(CompilationResult result, string script)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            result.WriteTo(dir.FullName);
            var runner = Path.Combine(dir.FullName, "check.mjs");
            var cancellation = TestContext.Current.CancellationToken;
            await File.WriteAllTextAsync(runner, script, cancellation);
            var execution = await NodeHostClient.RunFileAsync(runner, cancellationToken: cancellation);
            Assert.True(execution.ExitCode == 0, execution.Stderr);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void WebDeclarationOwnsTheCallAndStillHonorsExplicitRestrictions()
    {
        const string source = """
            using SharpJs.Web;
            [ESModule("web.js")]
            public static class Entry { public static void Run() => Global.Clear(); }
            """;
        const string member = "void SharpJs.Web.Global::Clear()";
        var direct = CompileWithProducer($$"""
            using SharpJs.BCL.Contracts;
            static class Proposal
            {
                [Jazor(Op.Inline, "{{member}}", "other.clear()", TargetAssembly = "SharpJs.Web")]
                public static extern void Clear();
            }
            """, source);
        Assert.True(direct.Success, string.Join("\n", direct.Diagnostics));
        var script = Assert.Single(direct.Files, f => f.RelativePath == "web.js").Content;
        Assert.Contains("console.clear()", script);
        Assert.DoesNotContain("other.clear", script);
        Assert.DoesNotContain(direct.Reachability.BoundReferences, b => b.FullSignature == member);

        var restricted = CompileWithProducer($$"""
            using SharpJs.BCL.Contracts;
            static class Policy
            {
                [Jazor(Op.Reject, "{{member}}", TargetAssembly = "SharpJs.Web", Note = "preserve log history")]
                public static extern void Clear();
            }
            """, source);
        Assert.Empty(restricted.Files);
        Assert.Contains(restricted.Reachability.BoundReferences, b => b.FullSignature == member);
        var error = Assert.Single(restricted.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi);
        Assert.Contains(member, error.Message);
        Assert.Contains("preserve log history", error.Message);
    }

    [Fact]
    public void MonitorEventsFollowTheResolvedOperationAndDoNotSurviveAnImportOverride()
    {
        const string application = """
            using System.Threading;
            [SharpJs.Web.ESModule("guard.js")]
            public static class Guard
            {
                public static void Protect(object key)
                {
                    Monitor.Enter(key);
                    try { Use(); }
                    finally { Monitor.Exit(key); }
                }
                private static void Use() { }
            }
            """;
        var runtime = Compile(application);
        Assert.True(runtime.Success, string.Join("\n", runtime.Diagnostics));
        var sites = Assert.Single(runtime.MethodTranslations, m => m.Method.Contains("Protect(")).Protocols;
        Assert.Single(sites, p => p.Kind == "monitor.enter");
        Assert.Single(sites, p => p.Kind == "monitor.exit");
        var custom = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("trace.js")]
            static class Trace
            {
                [Jazor(Op.Import, "void System.Threading.Monitor::Enter(object)")]
                public static void Begin(object key) { }
                [Jazor(Op.Import, "void System.Threading.Monitor::Exit(object)")]
                public static void End(object key) { }
            }
            """, application);
        Assert.True(custom.Success, string.Join("\n", custom.Diagnostics));
        Assert.Contains(custom.Files, f => f.RelativePath == "trace.js");
        var replaced = Assert.Single(custom.MethodTranslations, m => m.Method.Contains("Protect(")).Protocols;
        Assert.DoesNotContain(replaced, p => p.Kind is "monitor.enter" or "monitor.exit");
    }

    [Fact]
    public async Task OnlyTheDeclaringFactoryRequestsSequenceMetadata()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            static class Factories
            {
                [Jazor(Op.Import, "instance void System.Collections.Generic.Stack<T>::.ctor()",
                    modulePath: "facts.js", PassSequenceType = true)]
                public static object Describe(string types, object box) => new object[] { types, box };

                [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::.ctor()", modulePath: "facts.js")]
                public static object Plain() => "unchanged";
            }
            """, """
            using System.Collections.Generic;
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static object Words() => new Stack<string>();
                public static object Numbers() => new Stack<int>();
                public static object Plain() => new List<int>();
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        await Execute(result, """
            import assert from "node:assert/strict";
            import { Words, Numbers, Plain } from "./app.js";
            assert.deepEqual(Array.from(Words()), ["System.Collections.Generic.Stack<string>", null]);
            assert.deepEqual(Array.from(Numbers()), ["System.Collections.Generic.Stack<int32>", "System.Int32"]);
            assert.equal(Plain(), "unchanged");
            """);
    }

    [Fact]
    public async Task ResultDefaultsFollowTheClosedSignatureOfTheRequestingImport()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("fallback.js")]
            static class Factory
            {
                [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::FirstOrDefault(System.Collections.Generic.IEnumerable<T>)",
                    PassResultDefault = true)]
                public static object Empty(object items, object fallback, int copy) => fallback;
            }
            """, """
            using System.Linq;
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static long Integer() => new long[0].FirstOrDefault();
                public static string Reference() => new string[0].FirstOrDefault();
                public static int Index() => new System.Index[0].FirstOrDefault().Value;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Files, f => f.RelativePath == "fallback.js");
        Assert.Contains(result.Files, f => f.RelativePath == "bcl/IndexModule.js" && f.Content.Contains("function Start("));
        await Execute(result, """
            import assert from "node:assert/strict";
            import { Integer, Reference, Index } from "./app.js";
            assert.equal(Integer(), 0n);
            assert.equal(Reference(), null);
            assert.equal(Index(), 0);
            """);
    }

    [Theory]
    [InlineData("Value(new List<(System.Index, int)>().Find(_ => false).Item1)", true, 17)]
    [InlineData("Value((new (System.Index, int)[1])[0].Item1)", true, 17)]
    [InlineData("Read(null)", true, 17)]
    [InlineData("Explicit(null)", false, 23)]
    [InlineData("new List<System.Index?>().Find(_ => false).HasValue ? 1 : 0", false, 0)]
    public async Task OnlyConstructedDefaultsKeepTheFactoryAndItsPrivateCallees(string expression, bool usesFactory, int expected)
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("defaults.js")]
            static class Defaults
            {
                private static System.Index Make() => new System.Index(17);
                [Jazor(Op.Import, "System.Index System.Index::get_Start()", DefaultValueFor = "System.Index")]
                public static System.Index Create() => Make();
            }
            """, $$"""
            using System.Collections.Generic;
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                // 调用实例属性会引入 Index 临时局部量，其独立的初始化可能掩盖隐式工厂缺失。
                private static int Value(System.Index value) => value.Value;
                private static int Read(System.Index? value) => Value(value.GetValueOrDefault());
                private static int Explicit(System.Index? value) => Value(value.GetValueOrDefault(new System.Index(23)));
                public static int Run() => {{expression}};
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Equal(usesFactory, result.Reachability.Methods.Any(m =>
            m.Assembly.Name == ProducerFixture.AssemblyName && m.DisplayName.Contains("Make(")));
        Assert.Equal(usesFactory, result.ModuleDependencies.Contains(new ModuleDependency("app.js", "defaults.js")));
        Assert.Equal(usesFactory, result.Files.Any(f => f.RelativePath == "defaults.js"));
        await Execute(result, $$"""
            import assert from "node:assert/strict";
            import { Run } from "./app.js";
            assert.equal(Run(), {{expected}});
            """);
    }

    [Theory]
    [InlineData("default(KeyValuePair<int, string>).Key", true)]
    [InlineData("(new KeyValuePair<int, string>[1])[0].Key", true)]
    [InlineData("new KeyValuePair<int, string>(3, null).Key", true)]
    [InlineData("(new KeyValuePair<string, int>[1])[0].Value", false)]
    [InlineData("(new KeyValuePair<int, string>?[1])[0].HasValue ? 1 : 0", false)]
    public void ComponentFactoryPreservesClosedRestrictionsAndNullableDefaults(string expression, bool rejected)
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            static class Rules
            {
                [Jazor(Op.Reject, "instance void System.Collections.Generic.KeyValuePair<int32, string>::.ctor(int32, string)",
                    TargetAssembly = "System.Private.CoreLib", Note = "restricted pair")]
                public static extern void Block();
            }
            """, $$"""
            using System.Collections.Generic;
            [SharpJs.Web.ESModule("pairs.js")]
            public static class App
            {
                public static int Run() => {{expression}};
            }
            """);
        Assert.Equal(!rejected, result.Success);
        if (!rejected) Assert.Empty(result.Diagnostics);
        else
        {
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("restricted pair"));
        }
    }

    [Fact]
    public async Task DelegateConstructsNestedDefaultsOnlyWhenInvokedAndKeepsPrivateDependencies()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("inner/defaults.js")]
            static class Defaults
            {
                private static int calls;
                private static System.Index Make() => new System.Index(++calls);
                [Jazor(Op.Import, "System.Index System.Index::get_Start()", "$v0", DefaultValueFor = "System.Index")]
                public static System.Index Create() => Make();
            }
            """, """
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                private static int Read(Index value) => value.Value;
                public static int Run(bool invoke)
                {
                    var items = new List<(Index, int)>();
                    Func<Predicate<(Index, int)>, (Index, int)> find = items.Find;
                    if (!invoke) return 0;
                    return Read(find(_ => false).Item1) * 10 + Read(find(_ => false).Item1);
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Reachability.Methods, m => m.Assembly.Name == ProducerFixture.AssemblyName &&
            m.DisplayName.Contains("Make("));
        Assert.Contains(new ModuleDependency("app.js", "inner/defaults.js"), result.ModuleDependencies);
        Assert.Contains(new ModuleDependency("app.js", "bcl/ListT1Module.js"), result.ModuleDependencies);
        await Execute(result, """
            import assert from "node:assert/strict";
            import { Run } from "./app.js";
            assert.equal(Run(false), 0);
            assert.equal(Run(true), 12);
            assert.equal(Run(true), 34);
            """);
    }

    [Fact]
    public async Task MethodGroupAloneRetainsAnExplicitInterfaceImplementation()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("compare.js")]
            static class Carrier
            {
                [Jazor(Op.Import, "instance int32 System.Collections.Generic.IComparer<T>::Compare(T, T)")]
                public static int Compare(object self, object left, object right) => -1;
            }
            """, """
            using System;
            using System.Collections.Generic;
            sealed class User : IComparer<int>
            {
                int IComparer<int>.Compare(int a, int b) => a - b;
            }
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                private static Func<int, int, int> Bind(IComparer<int> comparer) => comparer.Compare;
                public static int Run() => Bind(new User())(7, 4);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.Reachability.Methods, m => m.Assembly.Name == "Example" && m.DisplayName.Contains(".Compare("));
        await Execute(result, """
            import assert from "node:assert/strict";
            import { Run } from "./app.js";
            assert.equal(Run(), 3);
            """);
    }

    [Fact]
    public void MethodGroupCannotBypassARejectedDefaultFactory()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            static class Rules
            {
                [Jazor(Op.Reject, "System.Index System.Index::get_Start()", Note = "forbidden default")]
                public static extern System.Index Start();
            }
            """, """
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static object Run() => new Func<Predicate<Index>, Index>(new List<Index>().Find);
            }
            """);
        Assert.False(result.Success);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains("forbidden default"));
    }

    [Fact]
    public async Task SharedImplementationDoesNotMergeMethodGroupIdentities()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("ops/shared.js")]
            static class Comparison
            {
                [Jazor(Op.Import, "int32 System.Math::Sign(int32)", "$p1")]
                [Jazor(Op.Import, "int32 System.Int32::Sign(int32)", "$p1")]
                public static int Sign(int x) => x == 0 ? 0 : x < 0 ? -1 : 1;
            }
            """, """
            using System;
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static int Run()
                {
                    var first = new Func<int, int>(Math.Sign);
                    var again = new Func<int, int>(Math.Sign);
                    var second = new Func<int, int>(int.Sign);
                    return first == again && first != second ? first(-3) - second(5) : 0;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Single(result.ModuleDependencies, d => d.ToModule == "ops/shared.js");
        await Execute(result, """
            import assert from "node:assert/strict";
            import { Run } from "./app.js";
            assert.equal(Run(), -2);
            """);
    }

    [Fact]
    public async Task OnlyTheAddressedModuleMethodBlocksNativeAsyncRecovery()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("ops.js")]
            static class Comparison
            {
                [Jazor(Op.Import, "int32 System.Math::Sign(int32)", "Pause")]
                public static int Sign(int x) => x == 0 ? 0 : x < 0 ? -1 : 1;
            }
            """, """
            using System;
            using System.Threading.Tasks;
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static int Read(int x) => new Func<int, int>(Math.Sign)(x);
                public static async Task<int> Pause(int n) { await Task.Yield(); return n; }
                public static async Task<int> Held(int n) { await Task.Yield(); return n; }
                public static object Address() => new Func<int, Task<int>>(Held);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var script = Assert.Single(result.Files, f => f.RelativePath == "app.js").Content;
        Assert.Contains("async function Pause(", script);
        Assert.DoesNotContain("async function Held(", script);
        await Execute(result, """
            import assert from "node:assert/strict";
            import { Pause, Read, Address } from "./app.js";
            assert.equal(await Pause(13), 13);
            assert.equal(Read(-10), -1);
            assert.equal(typeof Address(), "function");
            """);
    }

    [Fact]
    public void AnImplicitNestedDefaultCannotBypassARejectedFactory()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            static class Restrictions
            {
                [Jazor(Op.Reject, "System.Index System.Index::get_Start()", Note = "restricted default")]
                public static extern System.Index Start();
            }
            """, """
            using System.Collections.Generic;
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static int Read() => new List<(System.Index, int)>().Find(_ => false).Item2;
            }
            """);
        Assert.False(result.Success);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains("restricted default"));
    }

    [Fact]
    public void DeclarationsWithoutAnImportNeverBecomeApplicationRoots()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("app.js")]
            public static class Rules
            {
                [Jazor(Op.Discard, "int32 System.Math::Sign(int32)")]
                public static extern int Sign(int value);
                [Jazor(Op.Reject, "int32 System.Math::Sign(int16)", Note = "internal restriction")]
                public static extern int Denied(short value);
            }
            [SharpJs.Web.ESModule("ops/inlined.js")]
            public static class Implementation
            {
                [Jazor(Op.Inline, "int32 System.Math::Abs(int32)", "Math.abs(__arg1)")]
                public static extern int Abs(int value);
            }
            """, """
            [SharpJs.Web.ESModule("app.js")]
            public static class App { public static int Read(int value) => System.Math.Abs(value); }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Equal("app.js", Assert.Single(result.Reachability.Modules).OutputPath);
        Assert.Equal(["app.d.ts", "app.js"], result.Files.Select(f => f.RelativePath));
        Assert.Contains("Math.abs(", result.Files.Single(f => f.RelativePath == "app.js").Content);
        Assert.Empty(result.GeneratedModules.Paths);
    }

    [Fact]
    public async Task RewrittenSelectionDoesNotKeepAMatchingPropertyNameOrAConstantOnlyModule()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("ops/order.js")]
            internal static class Comparison
            {
                private const int Unused = 42;
                [Jazor(Op.Import, "int32 System.Math::Max(int32, int32)", "select",
                    Optimize = "__arg1 >= __arg2 ? __arg1 : __arg2", DifferentialCase = "MathOps.MinMax")]
                public static int Choose(int a, int b) => a >= b ? a : b;
            }
            """, """
            sealed class Box { public int select; }
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static int Pick(int a, int b) => new Box { select = System.Math.Max(a, b) }.select;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.MethodTranslations, m => m.CompletedStages.Contains("WhitelistOptimization"));
        var app = Assert.Single(result.Files, f => f.RelativePath == "app.js").Content;
        Assert.Contains(".select", app);
        Assert.DoesNotContain("ops/order.js", app);
        Assert.DoesNotContain(result.ModuleDependencies, d => d.ToModule == "ops/order.js");
        Assert.DoesNotContain("ops/order.js", result.GeneratedModules.Paths);
        Assert.DoesNotContain(result.Files, f => f.RelativePath == "ops/order.js");
        await Execute(result, """
            import assert from "node:assert/strict";
            import { Pick } from "./app.js";
            assert.equal(Pick(-7, -4), -4);
            """);
    }

    [Fact]
    public async Task InternalModuleDoesNotReserveAnUnwrittenDeclaration()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("ops/number.js")]
            internal static class Implementation
            {
                [Jazor(Op.Import, "int32 System.Math::Sign(int32)")]
                public static int Sign(int x) => x == 0 ? 0 : x < 0 ? -1 : 1;
            }
            """, """
            [SharpJs.Web.ESModule("ops/number.d.ts/app.js")]
            public static class App { public static int Read(int x) => System.Math.Sign(x); }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Equal(["ops/number.d.ts/app.d.ts", "ops/number.d.ts/app.js", "ops/number.js"],
            result.Files.Select(f => f.RelativePath));
        await Execute(result, """
            import assert from "node:assert/strict";
            import { Read } from "./ops/number.d.ts/app.js";
            assert.equal(Read(-9), -1);
            """);
    }

    [Fact]
    public async Task SharedMethodKeepsTheImportOfTheDeclarationWithoutACandidate()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("ops/shared.js")]
            internal static class Comparison
            {
                [Jazor(Op.Import, "int32 System.Math::Max(int32, int32)", "pick",
                    Optimize = "__arg1 >= __arg2 ? __arg1 : __arg2", DifferentialCase = "MathOps.MinMax")]
                [Jazor(Op.Import, "int32 System.Int32::Max(int32, int32)", "pick")]
                public static int Choose(int a, int b) => a >= b ? a : b;
            }
            """, """
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static int First(int a, int b) => System.Math.Max(a, b);
                public static int Second(int a, int b) => int.Max(a, b);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var rewrite = Assert.Single(result.MethodTranslations, m => m.CompletedStages.Contains("WhitelistOptimization"));
        Assert.Contains("ILAst whitelist: int32 System.Math::Max(int32, int32)", rewrite.Decisions);
        var app = Assert.Single(result.Files, f => f.RelativePath == "app.js").Content;
        Assert.Contains("return a >= b ? a : b;", app);
        Assert.Contains("return pick(a, b);", app);
        Assert.Contains("ops/shared.js", app);
        var producer = Assert.Single(result.Files, f => f.RelativePath == "ops/shared.js").Content;
        Assert.Contains("int32 System.Int32::Max(int32, int32)", producer);
        Assert.DoesNotContain("System.Math::Max", producer);
        Assert.DoesNotContain("MathOps.MinMax", producer);
        await Execute(result, """
            import assert from "node:assert/strict";
            import * as entry from "./app.js";
            assert.equal(entry.First(-5, 1), 1);
            assert.equal(entry.Second(9, 4), 9);
            """);
    }

    [Fact]
    public void SharedExportDocumentsOnlyUsedRowsIncludingDelegateTargets()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("ops/shared.js")]
            internal static class Comparison
            {
                [Jazor(Op.Import, "int32 System.Math::Sign(int16)", DifferentialCase = "unused")]
                [Jazor(Op.Import, "int32 System.Math::Sign(int32)", DifferentialCase = "pointer")]
                [Jazor(Op.Import, "int32 System.Int32::Sign(int32)", DifferentialCase = "direct")]
                public static int Sign(int x) => x == 0 ? 0 : x < 0 ? -1 : 1;
            }
            """, """
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static int Direct(int x) => int.Sign(x) + int.Sign(x);
                public static int ViaDelegate(int x) => new System.Func<int, int>(System.Math.Sign)(x);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "ops/shared.js").Content;
        Assert.DoesNotContain("unused", js);
        Assert.DoesNotContain("System.Math::Sign(int16)", js);
        Assert.Contains("System.Math::Sign(int32)\n * Diff: `pointer`", js);
        Assert.Contains("System.Int32::Sign(int32)\n * Diff: `direct`", js);
        Assert.Single(js.Split("Diff: `direct`").Skip(1));
        Assert.Single(js.Split("export function Sign(").Skip(1));
    }

    [Theory]
    [InlineData("public static int Other(int value) => value;")]
    [InlineData("public static void Other() { }")]
    [InlineData("public static int Other<T>() => 0;")]
    [InlineData("public static int Other() => 1;")]
    public void InvalidOrDuplicateDefaultFactoryStopsEmission(string declaration)
    {
        var result = CompileWithProducer($$"""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("factories.js")]
            internal static class Factories
            {
                [Jazor(Op.Import, "ldsfld int32 Demo::Zero", DefaultValueFor = "Demo")]
                public static int Zero() => 0;

                [Jazor(Op.Import, "ldsfld int32 Demo::Other", DefaultValueFor = "Demo")]
                {{declaration}}
            }
            """, """
            [SharpJs.Web.ESModule("app.js")]
            public static class App { public static int Get() => 1; }
            """);
        Assert.False(result.Success);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("DefaultValueFor", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("adapters/alpha.js")]
    [InlineData("moved/integer.mjs")]
    public async Task ProducerOwnsPathExportPrivateCallsAndState(string path)
    {
        var result = CompileWithProducer($$"""
            using SharpJs.BCL.Contracts;
            using SharpJs.Web;
            [ESModule("{{path}}")]
            public static class First
            {
                private static int offset = 10;
                private static int Shift(int x) => x + offset++;
                [Jazor(Op.Import, "int32 System.Math::Abs(int32)", "pick")]
                public static int One(int x) => Shift(x);
                [Jazor(Op.Import, "int64 System.Math::Abs(int64)")]
                public static long Unused(long x) => x;
            }
            public static class Second
            {
                [Jazor(Op.Import, "int32 System.Math::Sign(int32)", "pick", "beta.js")]
                public static int Two(int x) => x * 3;
            }
            """, """
            [SharpJs.Web.ESModule("app/main.js")]
            public static class Main
            {
                public static int Run(int pick) => System.Math.Abs(pick) + System.Math.Sign(pick);
                public static int Indirect(int x) => new System.Func<int, int>(System.Math.Abs)(x);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Equal("app/main.js", Assert.Single(result.Reachability.Modules).OutputPath);
        Assert.Contains(new ModuleDependency("app/main.js", path), result.ModuleDependencies);
        Assert.Contains(new ModuleDependency("app/main.js", "beta.js"), result.ModuleDependencies);
        var producer = Assert.Single(result.Files, f => f.RelativePath == path).Content;
        Assert.Contains("export function pick(", producer);
        Assert.Contains("function Shift(", producer);
        Assert.DoesNotContain("export function Shift", producer);
        Assert.DoesNotContain("Unused", producer);
        Assert.DoesNotContain(result.Files, f => f.RelativePath == JsEmitter.DtsPathFor(path));
        Assert.Contains("pick as pick$", result.Files.Single(f => f.RelativePath == "app/main.js").Content);
        await Execute(result, """
            import assert from "node:assert/strict";
            import { Run, Indirect } from "./app/main.js";
            assert.equal(Run(2), 18);
            assert.equal(Indirect(3), 14);
            """);
    }

    [Fact]
    public async Task DirectCallsBetweenProducersUseDeclaredExportAndOneSharedInitializer()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("ops/first.js")]
            internal static class First
            {
                [Jazor(Op.Import, "int32 System.Math::Abs(int32)", "apply")]
                public static int Run(int value) => Second.AddOffset(value);
            }
            [SharpJs.Web.ESModule("shared/second.mjs")]
            internal static class Second
            {
                private static int offset = 10;
                [Jazor(Op.Import, "int32 System.Math::Sign(int32)", "apply")]
                public static int AddOffset(int value) => value + offset++;
            }
            """, """
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static int ThroughFirst(int x) => System.Math.Abs(x);
                public static int ThroughSecond(int x) => System.Math.Sign(x);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(new ModuleDependency("ops/first.js", "shared/second.mjs"), result.ModuleDependencies);
        Assert.Contains(new ModuleDependency("app.js", "shared/second.mjs"), result.ModuleDependencies);
        var first = Assert.Single(result.Files, f => f.RelativePath == "ops/first.js").Content;
        Assert.Contains("apply as apply$", first);
        Assert.DoesNotContain("AddOffset(", first);
        await Execute(result, """
            import assert from "node:assert/strict";
            import * as app from "./app.js";
            assert.equal(app.ThroughFirst(1), 11);
            assert.equal(app.ThroughSecond(3), 14);
            assert.equal(app.ThroughFirst(5), 17);
            """);
    }

    [Fact]
    public async Task SharedImplementationRetainsInitializationWhenTheCallLooksPure()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("ops/compare.js")]
            public static class Comparison
            {
                static Comparison() => throw new System.InvalidOperationException("producer initialized");
                [Jazor(Op.Import, "int32 System.Math::Max(int32, int32)", "select",
                    Optimize = "__arg1 >= __arg2 ? __arg1 : __arg2", DifferentialCase = "MathOps.MinMax")]
                [Jazor(Op.Import, "int32 System.Math::Min(int32, int32)", "select")]
                public static int Choose(int a, int b) => a >= b ? a : b;
            }
            """, """
            [SharpJs.Web.ESModule("app.js")]
            public static class App
            {
                public static int Max(int a, int b) => System.Math.Max(a, b);
                public static int Min(int a, int b) => System.Math.Min(a, b);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.MethodTranslations, m => m.CompletedStages.Contains("WhitelistOptimization"));
        Assert.Single(result.MethodTranslations, m => m.Assembly == ProducerFixture.AssemblyName && m.Method.Contains(" Choose("));
        var app = Assert.Single(result.Files, f => f.RelativePath == "app.js").Content;
        Assert.Equal(2, app.Split("select(").Length - 1);
        await Execute(result, """
            import assert from "node:assert/strict";
            await assert.rejects(import("./app.js"), e => e.message.includes("producer initialized"));
            """);
    }

    [Fact]
    public void DefaultFactoryScopeUsesAssemblyIdentityAndCaseSensitiveTypeNames()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("factories.js")]
            public static class Factories
            {
                [Jazor(Op.Import, "ldsfld int32 Demo::Zero", DefaultValueFor = "Demo", TargetAssembly = "Library")]
                public static int First() => 0;
                [Jazor(Op.Import, "ldsfld int32 Demo::Other", DefaultValueFor = "Demo", TargetAssembly = "library")]
                public static int Second() => 1;
                [Jazor(Op.Import, "ldsfld int32 demo::Third", DefaultValueFor = "demo", TargetAssembly = "Library")]
                public static int Third() => 2;
            }
            """, """
            [SharpJs.Web.ESModule("app.js")] public static class App { }
            """);
        Assert.Empty(result.Files);
        var error = Assert.Single(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi);
        Assert.Contains("DefaultValueFor", error.Message);
        Assert.Contains("Demo", error.Message);
    }

    [Theory]
    [InlineData("System.Private.CoreLib", true)]
    [InlineData("system.private.corelib", true)]
    [InlineData(null, true)]
    [InlineData("Other", false)]
    public void ImplicitFieldInitializationHonorsApplicableRestrictions(string? scope, bool rejected)
    {
        var target = scope == null ? "" : $", TargetAssembly = \"{scope}\"";
        var result = CompileWithProducer($$"""
            using SharpJs.BCL.Contracts;
            internal static class Restrictions
            {
                [Jazor(Op.Reject, "ldsfld System.Guid System.Guid::Empty", Note = "forbidden factory"{{target}})]
                public static extern string Empty();
            }
            """, """
            [SharpJs.Web.ESModule("app.js")] public static class App { public static System.Guid Id; }
            """);
        if (rejected)
        {
            Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains("forbidden factory"));
            Assert.Empty(result.Files);
        }
        else
        {
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Contains(result.Files, f => f.RelativePath == "bcl/GuidModule.js");
        }
    }

    [Fact]
    public async Task FieldDefaultIncludesPrivateMethodsOfTheDeclaringFactory()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("ops/defaults.js")]
            public static class Defaults
            {
                private static string Make() => "from the producer";
                [Jazor(Op.Import, "ldsfld System.Guid System.Guid::Empty", "zero", DefaultValueFor = "System.Guid")]
                public static string Create() => Make();
            }
            """, """
            [SharpJs.Web.ESModule("app.js")]
            public static class App { public static System.Guid Value; }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(new ModuleDependency("app.js", "ops/defaults.js"), result.ModuleDependencies);
        Assert.Contains(result.Reachability.Methods, m => m.Assembly.Name == ProducerFixture.AssemblyName && m.DisplayName.Contains("Make("));
        await Execute(result, """
            import assert from "node:assert/strict";
            import { Value } from "./app.js";
            assert.equal(Value, "from the producer");
            """);
    }

    [Fact]
    public void UnusedProducerDoesNotChangeAnInternalMethodParameter()
    {
        const string app = """
            static class Local { public static int Twice(int choice) => choice + choice; }
            [SharpJs.Web.ESModule("app.js")]
            public static class App { public static int Run(int x) => Local.Twice(x); }
            """;
        var original = Compile(app);
        var extended = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("unused.js")]
            public static class Unused
            {
                [Jazor(Op.Import, "int32 System.Math::Abs(int32)", "choice")]
                public static int Abs(int x) => x;
            }
            """, app);
        Assert.True(original.Success);
        Assert.True(extended.Success, string.Join("\n", extended.Diagnostics));
        Assert.Equal(original.Files.ToArray(), extended.Files.ToArray());
        Assert.Empty(extended.GeneratedModules.Paths);
    }

    [Fact]
    public async Task SharedClosedTypesHaveOneOwnerWithoutLoadingAnUnrelatedEntry()
    {
        var result = Compile("""
            static class Cache<T> { public static int Count = 7; }
            static class Middle { public static int Increment() => ++Cache<int>.Count; }
            [SharpJs.Web.ESModule("users/a.js")]
            public static class A
            {
                public static int Next() => Middle.Increment();
                public static int Local() => ++Cache<string>.Count;
            }
            [SharpJs.Web.ESModule("b.js")]
            public static class B { public static int Next() => ++Cache<int>.Count; }
            [SharpJs.Web.ESModule("other.js")]
            public static class Other { public static int Read() => 1; }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var shared = Assert.Single(result.GeneratedModules.Paths);
        Assert.Contains("class $Example_Cache_601__int32", result.Files.Single(f => f.RelativePath == shared).Content);
        var entry = result.Files.Single(f => f.RelativePath == "users/a.js").Content;
        Assert.Contains("class $Example_Cache_601__string", entry);
        Assert.DoesNotContain("export class", entry);
        Assert.Equal([new ModuleDependency("b.js", shared), new ModuleDependency("users/a.js", shared)],
            result.ModuleDependencies.ToArray());
        await Execute(result, """
            import assert from "node:assert/strict";
            import * as a from "./users/a.js";
            import * as b from "./b.js";
            assert.deepEqual([a.Next(), b.Next(), a.Local(), a.Next()], [8, 9, 8, 10]);
            """);
    }

    [Fact]
    public void ImportWithoutADeclaredPathFailsGeneration()
    {
        var result = CompileWithProducer("""
            using SharpJs.BCL.Contracts;
            internal static class Implementation
            {
                [Jazor(Op.Import, "int32 System.Math::Abs(int32)")]
                public static int Read(int x) => x;
            }
            """, """
            [SharpJs.Web.ESModule("app.js")]
            public static class App { public static int Read(int x) => System.Math.Abs(x); }
            """);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Message.Contains("Invalid Import module path", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("../escape.js")]
    [InlineData("app.js")]
    [InlineData("app.d.ts")]
    public void InvalidOrConflictingProducerPathBlocksOutput(string path)
    {
        var result = CompileWithProducer($$"""
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.ESModule("{{path}}")]
            public static class Implementation
            {
                [Jazor(Op.Import, "int32 System.Math::Abs(int32)")]
                public static int Read(int x) => x;
            }
            """, """
            [SharpJs.Web.ESModule("app.js")]
            public static class App { public static int Read(int x) => System.Math.Abs(x); }
            """);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Severity == DiagnosticSeverity.Error && d.Message.Contains(path));
    }
}
