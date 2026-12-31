using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>弱存储必须使用宿主的弱引用能力。通过行为测试无法可靠推断一次 GC 何时发生。</summary>
public sealed class WeakStorageTests : TranslationTest
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ClosedFactoriesReachTheConstructorOnlyWhenRequired(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            const string tablePath = "bcl/ConditionalWeakTableT2Module.js";
            var keys = CompileCase(dir, "WeakKeys", maps, "audit/storage");
            var storage = Parse(keys, tablePath);
            var constructions = Nodes(storage).OfType<NewExpression>().ToArray();
            Assert.Equal(2, constructions.Length);
            Assert.All(constructions, n => Assert.Equal("WeakMap", Assert.IsType<Identifier>(n.Callee).Name));
            foreach (string operation in new[] { "get", "has", "set", "delete" })
                Assert.NotEmpty(MemberCalls(storage, operation));
            Assert.Empty(Calls(storage, "HostValue"));
            Assert.DoesNotContain(keys.Files, file => file.RelativePath == "bcl/ActivatorModule.js");

            var factories = CompileCase(dir, "WeakFactories", maps, "audit/storage");
            var module = Parse(factories, "probe.js");
            var create = ImportedName(module, "./" + tablePath, "GetOrCreateValue");
            var callbacks = Calls(module, create).Select(call => call.Arguments[2]).ToArray();
            Assert.Contains(callbacks, arg => arg is ArrowFunctionExpression { Body: NewExpression });
            Assert.Contains(callbacks, arg => arg is Literal { Value: null });
            var table = Parse(factories, tablePath);
            Assert.Single(Calls(table, ImportedName(table, "./ActivatorModule.js", "CreateInstance")));

            var targets = CompileCase(dir, "WeakTargets", maps, "audit/storage");
            var weak = Parse(targets, "bcl/WeakReferenceModule.js");
            var capture = Assert.Single(Nodes(weak).OfType<NewExpression>());
            Assert.Equal("WeakRef", Assert.IsType<Identifier>(capture.Callee).Name);
            Assert.Single(MemberCalls(weak, "deref"));
            Assert.Empty(Calls(weak, "HostValue"));
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task WeakKeysRequireObjectsButMayRetainPrimitiveValues()
    {
        var result = Compile("""
            using System;
            using System.Runtime.CompilerServices;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Entry
            {
                public static string Store(object key)
                {
                    var table = new ConditionalWeakTable<object, string>();
                    try
                    {
                        table.Add(key, "value");
                        return table.TryGetValue(key, out var value) ? value : "missing";
                    }
                    catch (NotSupportedException) { return "unsupported"; }
                }
                public static object Read(object key)
                {
                    var reference = new WeakReference<object>(key);
                    try
                    {
                        reference.SetTarget("text");
                        return null;
                    }
                    catch (NotSupportedException)
                    {
                        return reference.TryGetTarget(out var value) ? value : null;
                    }
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Store, Read } from "./probe.js";
                for (const key of [Object.freeze({}), () => {}, new String("text")]) {
                    assert.equal(Store(key), "value");
                    assert.equal(Read(key), key);
                }
                assert.equal(Store("text"), "unsupported");
                assert.throws(() => Store(null));
                """);
        }
        finally { dir.Delete(true); }
    }
}
