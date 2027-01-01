using Microsoft.CodeAnalysis;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>模块构造器来自元数据的全局类型。多个 ESM 共享同一任务和失败结果。</summary>
public sealed class ModuleConstructorTests : TranslationTest
{
    [Fact]
    public async Task StaticFieldUseRunsTheReferencedModuleOnceWithoutCallingAHelper()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            string other = Path.Join(dir.FullName, "Library.dll");
            string entry = Path.Join(dir.FullName, "Entry.dll");
            EmitAssembly(other, """
                using System.Runtime.CompilerServices;
                public static class Store
                {
                    public static int Count;
                    [ModuleInitializer] public static void Register() => Count += 17;
                }
                """);
            EmitAssembly(entry, false, [MetadataReference.CreateFromFile(other)], """
                [SharpJs.Web.Chunk("reader.js")]
                public static class Reader { public static int Read() => Store.Count; }
                [SharpJs.Web.Chunk("writer.js")]
                public static class Writer { public static void Change() => Store.Count++; }
                """);
            using var set = AssemblySet.Open(entry, [dir.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var initializer = Assert.Single(result.Reachability.Methods, m => m.DisplayName.Contains("<Module>::void .cctor()"));
            Assert.Equal("Library", initializer.Assembly.Name);
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                const { Read } = await import("./reader.js");
                assert.equal(Read(), 17);
                const { Change } = await import("./writer.js");
                Change();
                assert.equal(Read(), 18);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task SharedInitializerPrecedesEachEntryAndKeepsItsCilOrder()
    {
        var result = Compile("""
            using System.Runtime.CompilerServices;
            using SharpJs.Web;
            internal static class Registration
            {
                internal static int Value;
                [ModuleInitializer] internal static void First() => Value = Value * 10 + 1;
                [ModuleInitializer] internal static void Second() => Value = Value * 10 + 2;
            }
            [Chunk("a.js")]
            public static class A { public static int Initial = Registration.Value; }
            [Chunk("b.js")]
            public static class B { public static int Read() => Registration.Value; }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Single(result.Reachability.Methods, method => method.DisplayName.Contains("<Module>::void .cctor()"));
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            foreach (var first in new[] { "a.js", "b.js" })
                await Execute(directory, result, $$"""
                    import assert from "node:assert/strict";
                    await import("./{{first}}");
                    const a = await import("./a.js");
                    const b = await import("./b.js");
                    assert.equal(a.Initial, 12);
                    assert.equal(b.Read(), 12);
                    """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task ModuleFailureIsSharedByAllEntrypoints()
    {
        var result = Compile("""
            using System.Runtime.CompilerServices;
            using SharpJs.Web;
            internal static class Registration
            {
                [ModuleInitializer] internal static void Fail() => throw new System.InvalidOperationException("registration");
            }
            [Chunk("a.js")] public static class A { public static int Read() => 1; }
            [Chunk("b.js")] public static class B { public static int Read() => 2; }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                let error;
                await assert.rejects(import("./a.js"), e => {
                    error = e;
                    return e.cause?.message === "registration";
                });
                await assert.rejects(import("./b.js"), e => e === error);
                """);
        }
        finally { directory.Delete(true); }
    }
}
