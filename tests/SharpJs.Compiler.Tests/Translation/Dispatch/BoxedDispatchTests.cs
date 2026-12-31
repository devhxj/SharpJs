using Acornima.Ast;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>对照最终 JS 和实际调用，区分箱、结构体存储和经别名改写的对象。</summary>
public sealed class BoxedDispatchTests : TranslationTest
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExactBoxesCallTheOverrideAndKeepTheNullCheckAfterArguments(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var file = Path.Combine(dir.FullName, "Example.dll");
            EmitAssembly(file, true, """
                using SharpJs.Web;
                public struct Counter(int n)
                {
                    public int Value = n;
                    public override int GetHashCode() => ++Value;
                    public override bool Equals(object other) => other is Counter c && Value == c.Value;
                }
                [Chunk("box.mjs")]
                public static class Entry
                {
                    public static int Calls;
                    private static object Next(int n) { Calls++; return new Counter(n); }
                    public static int Direct(int n)
                    {
                        var counter = new Counter(n);
                        return ((object)counter).GetHashCode() + counter.Value;
                    }
                    public static bool Compare(int n) => ((object)new Counter(n)).Equals(Next(n));
                    public static bool Nullable(bool present)
                    {
                        Counter? value = present ? new Counter(2) : null;
                        return ((object)value).Equals(Next(2));
                    }
                    public static int Branch(bool present)
                    {
                        object value = present ? new Counter(3) : null;
                        return value.GetHashCode();
                    }
                }
                """);
            using var set = AssemblySet.Open(file, [dir.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set, sourceMap: maps);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var js = Assert.Single(result.Files, f => f.RelativePath == "box.mjs").Content;
            var functions = Functions(new Acornima.Parser().ParseModule(js));
            Assert.DoesNotContain("$v$", js);
            Assert.DoesNotContain("CreateReference", js);
            Assert.Empty(Calls(functions["Direct"], "EnsureNotNull"));
            Assert.Empty(Calls(functions["Direct"], "Clone"));
            Assert.Single(MemberCalls(functions["Direct"], "GetHashCode"));
            var comparison = Assert.Single(MemberCalls(functions["Compare"], "Equals"));
            Assert.Single(Calls(Assert.Single(comparison.Arguments), "Next"));
            Assert.Single(Calls(functions["Nullable"], "EnsureNotNull"));
            Assert.Single(Calls(functions["Branch"], "EnsureNotNull"));
            foreach (var module in result.Files.Where(f => f.RelativePath.EndsWith(".mjs", StringComparison.Ordinal)))
            {
                Assert.DoesNotContain("ObjectHash", module.Content);
                Assert.DoesNotContain("ObjectEquals", module.Content);
            }
            Assert.Equal(maps, result.Files.Any(f => f.RelativePath == "box.mjs.map"));
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./box.mjs";
                const isNull = e => e.name === "System.NullReferenceException";
                assert.equal(p.Direct(5), 11);
                assert.equal(p.Compare(-4), true);
                assert.equal(p.Calls, 1);
                assert.throws(() => p.Nullable(false), isNull);
                assert.equal(p.Calls, 2);
                assert.equal(p.Nullable(true), true);
                assert.equal(p.Calls, 3);
                assert.throws(() => p.Branch(false), isNull);
                assert.equal(p.Branch(true), 4);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ClosedReceiversUseTheCallersArgumentsWithoutFixingReferenceBoxes(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "ClosedDispatch", maps);
            var functions = Functions(Parse(result, "probe.js"));
            var direct = new[] { "Exact", "Class", "Same", "Maybe", ClosedName(result, "Make", "int32"), ClosedName(result, "Make", "string"),
                ClosedName(result, "Box", "[ClosedDispatch]Cell`1<int32>"), ClosedName(result, "Box", "[ClosedDispatch]Cell`1<string>") };
            foreach (var name in direct)
            {
                Assert.Single(MemberCalls(functions[name], "GetHashCode"));
                Assert.Empty(Calls(functions[name], "ObjectHash"));
                Assert.Empty(Calls(functions[name], "EnsureNotNull"));
            }
            Assert.Single(Nodes(functions["Maybe"]).OfType<ChainExpression>());
            foreach (var name in new[] { "Mixed",
                ClosedName(result, "Select", "[ClosedDispatch]Cell`1<string>"), ClosedName(result, "Box", "[ClosedDispatch]Holder`1<string>") })
            {
                Assert.Single(Calls(functions[name], "ObjectHash"));
                Assert.Contains(Nodes(functions[name]), n => n is Identifier id && id.Name.StartsWith("$v$", StringComparison.Ordinal));
            }
            Assert.Single(Calls(functions[ClosedName(result, "Capture", "[ClosedDispatch]Holder`1<string>")], "CreateDelegate"));
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./probe.js";
                assert.deepEqual([-1, 0, 3].map(Run), [32, 20, 47]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task MergedReceiversKeepDynamicDispatchAndOnlyProvenGuardsRemoveChecks()
    {
        var result = Compile("""
            using SharpJs.Web;
            public struct Cell(int n)
            {
                public override int GetHashCode() => n + 10;
            }
            [Chunk("mixed.mjs")]
            public static class Entry
            {
                public static int Mixed(bool cell)
                {
                    object value = cell ? new Cell(1) : 1;
                    return value.GetHashCode();
                }
                private static void Replace(ref object value) => value = 7;
                public static int ByRef()
                {
                    object value = new Cell(5);
                    Replace(ref value);
                    return value.GetHashCode();
                }
                public static int Both(object a, object b) =>
                    a == null || b == null ? 0 : a.GetHashCode() + b.GetHashCode();
                public static int Either(object a, object b) =>
                    a != null || b != null ? a.GetHashCode() : 0;
                public static int Test(bool first, bool second)
                {
                    object a = first ? new Cell(1) : null;
                    object b = second ? 2 : null;
                    return Both(a, b) + Either(a, b);
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "mixed.mjs").Content;
        var functions = Functions(new Acornima.Parser().ParseModule(js));
        foreach (var name in new[] { "Mixed", "ByRef" })
        {
            Assert.Contains(Nodes(functions[name]), n => n is Identifier id && id.Name.StartsWith("$v$", StringComparison.Ordinal));
            Assert.Single(Calls(functions[name], "ObjectHash"));
        }
        Assert.Single(Calls(functions["ByRef"], "CreateReference"));
        Assert.Empty(Calls(functions["Both"], "EnsureNotNull"));
        Assert.Single(Calls(functions["Either"], "EnsureNotNull"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./mixed.mjs";
                assert.equal(p.Mixed(true), 11);
                assert.equal(p.Mixed(false), 1);
                assert.equal(p.ByRef(), 7);
                assert.equal(p.Test(true, true), 24);
                assert.equal(p.Test(true, false), 11);
                assert.equal(p.Test(false, false), 0);
                assert.throws(() => p.Test(false, true), e => e.name === "System.NullReferenceException");
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ManagedStoragePreservesAliasesAndOnlyEscapingAddressesNeedCells(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "BoxedDispatch", maps);
            var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
            var module = new Acornima.Parser().ParseModule(js);
            var functions = Functions(module);
            var methods = Nodes(module).OfType<MethodDefinition>().ToArray();
            MethodDefinition Method(string name) =>
                Assert.Single(methods, m => m.Key is Identifier id && id.Name == name);

            Assert.DoesNotContain("UnboxReference", js);
            Assert.DoesNotContain(".prototype.", js);
            Assert.NotEmpty(Calls(functions["Run"], "UnboxValue"));
            Assert.NotEmpty(Calls(functions["Run"], "UnboxAny"));
            Assert.Empty(Calls(Method("Advance"), "CreateReference"));
            Assert.Empty(Calls(Method("ReplaceAndRead"), "CreateReference"));
            Assert.Single(Calls(Method("Replace"), "CreateReference"));
            foreach (var name in new[] { "Assign", "Clear" })
            {
                var method = Method(name);
                Assert.Empty(Calls(method, "CreateReference"));
                Assert.True(Assert.Single(Calls(method, "Clone")).Arguments is [_, ThisExpression]);
            }
            var copies = functions["CheckCopies"];
            Assert.Empty(Calls(copies, "GetArrayElementReference"));
            Assert.Contains(MemberCalls(copies, "Advance"), call => call.Callee is MemberExpression
            {
                Object: MemberExpression { Object: CallExpression { Callee: Identifier { Name: "GetArrayElement" } },
                    Property: Identifier { Name: "Inner" } }
            });
            // 先检查元素地址，再执行第二个 Mark。无论检查是否失败，索引只求值一次。
            var update = functions["Update"];
            var address = Assert.Single(Calls(update, "GetArrayElement"));
            Assert.Empty(Calls(update, "GetArrayElementReference"));
            Assert.Empty(Calls(update, "CreateReference"));
            Assert.Single(MemberCalls(update, "Add"));
            var effects = Calls(update, "Mark").ToArray();
            Assert.Equal(2, effects.Length);
            Assert.True(address.Start < effects[0].Start && effects[0].End < address.End && address.End < effects[1].Start);
            Assert.Equal(maps, result.Files.Any(f => f.RelativePath == "probe.js.map"));
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./probe.js";
                assert.deepEqual([-1, 0, 3].map(Run), [4, 6, 12]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ModuleSettersAndElementReferencesWriteIntoTheOriginalStorage(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "StructStorage", maps);
            var state = Parse(result, "state.js");
            var setter = Functions(state)["__set_Current"];
            Assert.True(Assert.Single(Calls(setter, "Clone")).Arguments is
                [Identifier { Name: "$v" }, Identifier { Name: "Current" }]);
            var module = Parse(result, "probe.js");
            Assert.Single(Calls(module, "Get"));
            Assert.Equal(2, Calls(module, "__set_Current").Count());
            Assert.Contains(Calls(module, "StoreStructField"), call => call.Arguments is
                [CallExpression { Callee: Identifier { Name: "EnsureNotNull" } }, StringLiteral { Value: "Item" }, _]);
            var write = Functions(module)["WriteAndObserve"];
            var assign = Assert.Single(MemberCalls(write, "set"), call =>
                call.Callee is MemberExpression { Object: Identifier { Name: "target" } });
            Assert.Single(MemberCalls(assign, "get"));
            Assert.Empty(Calls(write, "Clone"));
            Assert.Empty(Calls(write, "CreateReference"));
            var aliases = Functions(module)["CheckAliases"];
            var escaped = Assert.Single(Calls(aliases, "CreateReference"));
            Assert.Empty(MemberCalls(escaped, "get"));
            Assert.Empty(Calls(aliases, "GetArrayElementReference"));
            Assert.Single(Calls(aliases, "Increment"));
            Assert.Empty(Calls(Functions(module)["CheckWindows"], "GetArrayElementReference"));
            // state.js 只有字段与合成 setter，没有来自 PDB 的序列点。
            Assert.DoesNotContain(result.Files, f => f.RelativePath == "state.js.map");
            Assert.DoesNotContain(MemberCalls(module, "get"), call => call.Callee is MemberExpression
                { Object: CallExpression { Callee: Identifier { Name: "CreateReference" } } });
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./probe.js";
                import { Current } from "./state.js";
                const original = Current;
                const nested = Current.Counter;
                assert.deepEqual([-1, 0, 3].map(Run), [60, 61, 64]);
                assert.strictEqual(Current, original);
                assert.strictEqual(Current.Counter, nested);
                assert.equal(nested.Value, 11);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InlineArraysKeepExistingViewsAndCopyOnlyValueElements(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "InlineStorage", maps);
            var module = Parse(result, "probe.js");
            var run = Functions(module)["Run"];
            var window = Functions(module)["CheckWindow"];
            var shifted = Nodes(window).OfType<VariableDeclarator>()
                .Where(v => v.Init is CallExpression { Callee: Identifier { Name: "Shift" } }).ToArray();
            var lookups = Calls(window, "GetSpanItemReference").ToArray();
            Assert.Equal(2, shifted.Length);
            Assert.Equal(2, lookups.Length);
            var cell = Assert.Single(Calls(window, "CreateReference"));
            var binding = Assert.Single(Nodes(window).OfType<VariableDeclarator>(), v => v.Init == cell);
            var address = Assert.IsType<Identifier>(binding.Id).Name;
            var read = Assert.IsType<ArrowFunctionExpression>(cell.Arguments[0]);
            for (int i = 0; i < shifted.Length; i++)
            {
                // Shift 先用唯一的 ref 替换整个 Span。随后用更新过的窗口和保存的下标取元素。
                var call = Assert.IsType<CallExpression>(shifted[i].Init);
                Assert.Equal(address, Assert.IsType<Identifier>(Assert.Single(call.Arguments)).Name);
                var lookup = lookups[i];
                Assert.True(call.End <= lookup.Start);
                Assert.Equal(Assert.IsType<Identifier>(read.Body).Name, Assert.IsType<Identifier>(lookup.Arguments[0]).Name);
                Assert.Equal(Assert.IsType<Identifier>(shifted[i].Id).Name, Assert.IsType<Identifier>(lookup.Arguments[1]).Name);
            }
            Assert.True(Assert.Single(Calls(window, "GetSpanLength")).Arguments is [Identifier]);
            Assert.Contains(Calls(run, "GetSpanItemReference"), call => call.Arguments is [Identifier, NumericLiteral]);
            Assert.Contains(Calls(run, "GetInlineArrayFirstElementReference"), call => call.Arguments is [Identifier]);
            Assert.Contains(Calls(run, "GetInlineArrayElementReference"), call =>
                call.Arguments is [MemberExpression { Property: Identifier { Name: "Cells" } }, NumericLiteral]);
            Assert.Empty(Calls(Functions(module)["EditCopy"], "CreateReference"));
            var array = Assert.Single(Calls(run, "CreateArray"), call =>
                call.Arguments is [NullLiteral, _, StringLiteral { Value: "Buffer<Cell>" }, ArrowFunctionExpression]);
            Assert.Single(Calls(array.Arguments[3], "CreateInlineArray"));
            var initializers = Nodes(module).OfType<PropertyDefinition>()
                .Where(p => p.Key is Identifier { Name: "Cells" or "Links" })
                .ToDictionary(p => ((Identifier)p.Key).Name, p => Assert.Single(Calls(p, "CreateInlineArray")));
            Assert.True(initializers["Cells"].Arguments is [_, NewExpression, BooleanLiteral { Value: true }]);
            Assert.True(initializers["Links"].Arguments is [_, NullLiteral, BooleanLiteral { Value: false }]);
            Assert.Single(Calls(Assert.Single(Calls(run, "EditCopy")), "Clone"));
            Assert.Contains(Calls(run, "Clone"), c => c.Arguments is [Identifier, Identifier]);
            Assert.DoesNotContain(Calls(module, "Clone"), c =>
                c.Arguments is [CallExpression { Callee: Identifier { Name: "Clone" } }]);
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./probe.js";
                assert.deepEqual([-1, 0, 3].map(Run), [34, 36, 42]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AggregateDefaultsRetainOnlyTheConstructedLayouts(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "AggregateDefaults", maps);
            var module = Parse(result, "probe.js");
            var types = module.Body.OfType<ClassDeclaration>().ToDictionary(c => c.Id!.Name);
            foreach (var leaf in new[] { "BufferValue", "FieldValue", "PairValue", "TaskValue" })
                Assert.Contains(leaf, types.Keys);
            Assert.DoesNotContain(types.Keys, t => t.Contains("Absent") || t == "Row");
            Assert.DoesNotContain(Nodes(types["BufferValue"]).OfType<MethodDefinition>(),
                method => method.Key is Identifier id && id.Name.StartsWith("$ctor", StringComparison.Ordinal));

            var arrays = Calls(Functions(module)["Run"], "RectangularArray").ToArray();
            Assert.Equal(2, arrays.Length);
            var factories = arrays.Select(a => Assert.IsType<ArrowFunctionExpression>(a.Arguments[3])).ToArray();
            Assert.Single(Calls(factories[0], "CreateInlineArray"));
            Assert.Single(Calls(factories[1], "TupleCreate"));
            var run = Functions(module)["Run"];
            Assert.Empty(Calls(run, "TupleAddress"));
            Assert.Empty(Calls(run, "RectangularAddress"));
            Assert.Contains(Calls(run, "TupleGet"), call => call.Arguments is
                [CallExpression { Callee: Identifier { Name: "RectangularGet" } }, NumericLiteral]);
            Assert.Equal(2, Calls(run, "RectangularSet").Count());
            Assert.All(Calls(run, "RectangularSet"), call => Assert.True(call.Arguments is
                [_, _, CallExpression { Callee: Identifier { Name: "RectangularGet" } }]));
            var defaults = Functions(module)["CheckDefaults"];
            Assert.Empty(Calls(defaults, "CreateReference"));
            Assert.Contains(Calls(defaults, "Value"), call => call.Arguments is
                [CallExpression { Callee: Identifier { Name: "GetArrayElement" } }]);
            Assert.True(Assert.Single(Calls(defaults, "GetAwaiter")).Arguments is
                [CallExpression { Callee: Identifier { Name: "GetArrayElement" } }]);
            var runtime = Functions(Parse(result, "bcl/ArrayModule.js"));
            var emitted = DependencyFunctions(result);
            Assert.Empty(Calls(runtime["RectangularGet"], "Clone"));
            foreach (var helper in new[] { "TupleAddress", "RectangularAddress", "GetArrayElementReference" })
            {
                Assert.Empty(Calls(module, helper));
                Assert.DoesNotContain(helper, emitted);
            }
            Assert.Single(MemberCalls(types["Initial"], "Read"));
            Assert.Single(Calls(types["Origin"], "CreateTypeInitializationError"));
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./probe.js";
                assert.deepEqual([-1, 0, 3].map(Run), [17, 19, 25]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TupleCopiesUseTheDeclaredFieldTypesIncludingNestedRest(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "TupleStorage", maps, "records-tuples");
            var module = Parse(result, "probe.js");
            var constructors = Calls(module, "TupleCreate").ToArray();
            Assert.All(constructors, call => Assert.True(call.Arguments is [StringLiteral, NumericLiteral, ArrayExpression]));
            var masks = constructors.Select(c => ((NumericLiteral)c.Arguments[1]).Value).Distinct().Order();
            // 低字节标记复制，高字节标记可空字段。混合元组中的 object 箱和数组保留身份。
            Assert.Equal(new double[] { 1, 128, 0x0101, 0x080a }, masks);
            var nested = Assert.Single(Calls(Functions(module)["CheckRest"], "Clone"),
                call => call.Arguments is [CallExpression { Callee: Identifier { Name: "TupleCreate" } }, Identifier]);
            Assert.Equal(2, Calls(nested, "TupleCreate").Count());
            Assert.Empty(Calls(module, "TupleAddress"));
            Assert.DoesNotContain("TupleAddress", DependencyFunctions(result));
            Assert.DoesNotContain(Calls(module, "TupleGet"), call =>
                call.Arguments[0] is CallExpression { Callee: Identifier { Name: "Clone" } });
            Assert.DoesNotContain(Calls(module, "Clone"), call => call.Arguments is
                [CallExpression { Callee: MemberExpression { Property: Identifier { Name: "$new" } } }]);
            // 唯一传出的是 Assign 的目标，使用点可证明的 getter/setter 共用原字段。
            var reference = Assert.Single(Calls(module, "CreateReference"));
            Assert.Same(reference, Assert.Single(Calls(module, "Assign")).Arguments[0]);
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./probe.js";
                assert.deepEqual([-1, 0, 3].map(Run), [19, 20, 23]);
                """);
        }
        finally { dir.Delete(true); }
    }
}
