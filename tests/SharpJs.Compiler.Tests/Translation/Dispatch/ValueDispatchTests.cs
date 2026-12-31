using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>同时检查 JS 的调用目标、求值顺序、运行时依赖和实际结果。错误分支在两端同时触发也应失败。</summary>
public sealed class ValueDispatchTests : TranslationTest
{
    [Fact]
    public async Task OrdinaryObjectsWithValueAndTypePropertiesKeepTheirIdentity()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var dynamicAdd = CompileCase(dir, "DynamicAdd", false, "audit/highlevel");
            var entry = Parse(dynamicAdd, "probe.js");
            Assert.Empty(Nodes(entry).OfType<ClassDeclaration>());
            Assert.Single(Calls(Functions(entry)["Run"], "DynamicBinary"));
            var runtime = Functions(Parse(dynamicAdd, "bcl/RuntimeModule.js"));
            Assert.Single(Calls(runtime["Payload"], "IsBox"));
            Assert.Empty(MemberCalls(runtime["Payload"], "hasOwn"));
            await Expect(dir, dynamicAdd, 1, """
                import { DynamicBinary } from "./bcl/DynamicModule.js";
                import { Box } from "./bcl/RuntimeModule.js";
                const first = Object.freeze({ $type: "System.Int32", value: 1 });
                const fake = { get $type() { assert.fail(); }, get value() { assert.fail(); } };
                const boxed = Box("System.Int32", 1, true);
                assert.equal(DynamicBinary(first, boxed, "Equal", 0), false);
                assert.equal(DynamicBinary(fake, fake, "Equal", 0), true);
                assert.equal(DynamicBinary(boxed, 1, "Equal", 0), true);
                """);
            var json = CompileCase(dir, "Json", false, "bcl");
            await Execute(dir, json, """
                import { SerializeJson } from "./bcl/JsonSerializerModule.js";
                import assert from "node:assert/strict";
                const original = Object.freeze({ $type: "System.Int32", value: 1 });
                assert.equal(SerializeJson(original, null), JSON.stringify(original));
                const hidden = Object.defineProperty({ value: 7 }, "$type", {get() { assert.fail(); }});
                assert.equal(SerializeJson(hidden, null), '{"value":7}');
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void ConstrainedIntegerHashNeedsNoRuntimeModule()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("hash.js")]
            public static class Entry
            {
                private static int Hash<T>(T value) => value!.GetHashCode();
                public static int Run(int x) => Hash(x);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Empty(result.GeneratedModules.Paths);
        var hash = Parse(result, "hash.js");
        Assert.Empty(hash.Body.OfType<ImportDeclaration>());
        Assert.Empty(Nodes(Functions(hash)["Hash"]).OfType<CallExpression>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ShapeProjectionKeepsLiteralsAndSkipsEqualityDependencies(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "ShapeProjection", maps, "records-tuples");
            var module = Parse(result, "probe.js");
            Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
            var literals = Nodes(Functions(module)["Run"]).OfType<ObjectExpression>().ToArray();
            Assert.Equal(2, literals.Length);
            Assert.All(literals, literal => Assert.True(literal.Properties is
                [ObjectProperty { Key: Identifier { Name: "A" }, Computed: false }]));
            var emitted = DependencyFunctions(result);
            Assert.DoesNotContain("ValueHash", emitted);
            Assert.DoesNotContain("FieldEquals", emitted);
            Assert.DoesNotContain("EqualityComparerDefault", emitted);
            await Expect(dir, result, 3, scale: 2);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ClosedReceiverReadsStayOnTheCorrectSideOfAnArgumentWrite(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "GenericReceivers", maps);
            var functions = Functions(Parse(result, "probe.js"));
            var integer = functions[ClosedName(result, "Updated", "int32")];
            var reference = functions[ClosedName(result, "Updated", "object")];
            Assert.Single(Calls(integer, "CreateReference"));
            Assert.Single(Calls(reference, "CreateReference"));
            Assert.Empty(MemberCalls(integer, "get"));
            Assert.Empty(MemberCalls(reference, "get"));
            var read = Assert.Single(Calls(integer, "ValueEqualsObject"));
            Assert.True(read.Arguments is [Identifier { Name: "current" }, Identifier, StringLiteral { Value: "System.Int32" }]);
            Assert.True(Assert.Single(Calls(integer, ClosedName(result, "Replace", "int32"))).End < read.Start);
            var snapshot = Assert.Single(Nodes(reference).OfType<VariableDeclarator>(),
                d => d.Init is Identifier { Name: "current" });
            var replace = Assert.Single(Calls(reference, ClosedName(result, "Replace", "object")));
            var guard = Assert.Single(Calls(reference, "EnsureNotNull"));
            Assert.True(snapshot.End < replace.Start && replace.End < guard.Start);
            Assert.Equal(Assert.IsType<Identifier>(snapshot.Id).Name, Assert.IsType<Identifier>(guard.Arguments[0]).Name);
            await Expect(dir, result, 8);

            var closed = CompileCase(dir, "ClosedComparers", maps, "generics");
            var classes = new[] { "probe.js", "Cell.js", "Child.js" }.SelectMany(p => Nodes(Parse(closed, p)))
                .OfType<ClassDeclaration>().ToArray();
            var unused = classes.Where(c => Calls(c, "RegisterType").Any(call =>
                Nodes(call).OfType<StringLiteral>().Any(s => s.Value is "Entry/Unused" or "Entry/Cell<Entry/Unused>" or "Entry/Child<Entry/Unused>"))).ToArray();
            Assert.Equal(3, unused.Length);
            Assert.DoesNotContain(unused.SelectMany(Nodes).OfType<MethodDefinition>(), m =>
                m.Key is Identifier { Name: "GetHashCode" or "$hashCode" });
            var bridge = Assert.Single(classes, c => Nodes(c).OfType<MethodDefinition>()
                .Any(m => m.Key is Identifier { Name: "$hashCode" }));
            Assert.Equal("Child", bridge.Id!.Name);
            Assert.Contains(Nodes(bridge), n => n is StringLiteral { Value: "Entry/Child<System.Int32>" });
            await Expect(dir, closed, 10);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ScalarsRequireRealBoxesAndKeepOnlyReferencesThatCanBeWritten(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var guid = CompileCase(dir, "GuidProbe", maps, "bcl");
            var module = Parse(guid, "probe.js");
            Assert.Empty(Parse(guid, "bcl/GuidModule.js").Body.OfType<VariableDeclaration>());
            var reference = Assert.Single(Calls(module, "CreateReference"));
            Assert.Same(reference, Assert.Single(Calls(module, "Replace")).Arguments[0]);
            await Expect(dir, guid, 36, """
                import { Empty, GuidEqualsObject } from "./bcl/GuidModule.js";
                import { Box } from "./bcl/RuntimeModule.js";
                const fake = { get $type() { assert.fail(); }, get value() { assert.fail(); } };
                assert.ok(!GuidEqualsObject(Empty(), fake));
                assert.ok(!GuidEqualsObject(Empty(), Empty()));
                assert.ok(GuidEqualsObject(Empty(), Box("System.Guid", Empty(), true)));
                """);
            var date = CompileCase(dir, "DateTimeProbe", maps, "bcl");
            await Expect(dir, date, 29, """
                import { MinValue, FromTicks, DateEqualsObject } from "./bcl/DateTimeModule.js";
                import { Box } from "./bcl/RuntimeModule.js";
                assert.equal(MinValue(), 0n);
                const fake = { get $type() { assert.fail(); }, get value() { assert.fail(); } };
                assert.ok(!DateEqualsObject(MinValue(), fake));
                assert.ok(!DateEqualsObject(MinValue(), Box("System.Int64", 0, true)));
                assert.ok(DateEqualsObject(MinValue(), Box("System.DateTime", FromTicks(0), true)));
                """);
            var formats = CompileCase(dir, "GuidFormats", maps, "bcl");
            var parsing = Parse(formats, "probe.js");
            // 每个方法只有一个 out 局部。不同格式和失败分支都必须写回本帧的同一位置。
            foreach (var (name, count) in new[] { ("RoundTrip", 3), ("Run", 6) })
            {
                var method = Functions(parsing)[name];
                var referenceCall = Assert.Single(Calls(method, "CreateReference"));
                var variable = Assert.Single(Nodes(method).OfType<VariableDeclarator>(), v => v.Init == referenceCall);
                var location = Assert.IsType<Identifier>(variable.Id).Name;
                var attempts = Calls(method, "TryParse").Concat(Calls(method, "TryParseExact")).ToArray();
                Assert.Equal(count, attempts.Length);
                Assert.All(attempts, call => Assert.Equal(location, Assert.IsType<Identifier>(call.Arguments[^1]).Name));
            }
            await Expect(dir, formats, 32);
            await Expect(dir, CompileCase(dir, "ScalarBoxes", maps), 62);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HashCodesAreNumbersAndFieldCallbacksFollowMetadataOrder(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var hashes = CompileCase(dir, "ValueHashes", maps, "bcl");
            var simple = Functions(Parse(hashes, "probe.js"))[ClosedName(hashes, "Hash", "int32")];
            Assert.Empty(Nodes(simple).OfType<CallExpression>());
            Assert.True(Assert.Single(Nodes(simple).OfType<ReturnStatement>()).Argument is
                BinaryExpression { Operator: Operator.BitwiseOr, Left: Identifier, Right: NumericLiteral { Value: 0 } });
            await Expect(dir, hashes, 50, """
                import { ValueHash } from "./bcl/HashCodeModule.js";
                import { Box } from "./bcl/RuntimeModule.js";
                for (const flag of [false, true]) {
                  assert.equal(ValueHash(flag, "System.Boolean"), Number(flag));
                  assert.equal(ValueHash(Box("System.Boolean", flag, true), "System.Object"), Number(flag));
                }
                assert.equal(ValueHash(NaN, "System.Single"), 0x7f800000);
                assert.equal(ValueHash(-0, "System.Double"), 0);
                """);
            var fields = CompileCase(dir, "FieldComparisons", maps);
            var row = Assert.Single(Nodes(Parse(fields, "probe.js")).OfType<ClassDeclaration>(),
                c => c.Id!.Name == "Row");
            var comparisons = Calls(row, "FieldEquals").Select(c =>
                Assert.IsType<Identifier>(Assert.IsType<MemberExpression>(c.Arguments[0]).Property).Name);
            Assert.Equal(["Z", "Middle", "A"], comparisons);
            await Expect(dir, fields, 34);
            await Expect(dir, CompileCase(dir, "TupleCallbacks", maps, "records-tuples"), 41);
            await Expect(dir, CompileCase(dir, "DefaultComparers", maps), 93);
            await Expect(dir, CompileCase(dir, "NullableCopies", maps, "nullable"), 31);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DelegateKeysKeepBoxIdentityAndIgnoreUnregisteredFunctions(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "DelegateKeys", maps, "collections");
            var runtime = Functions(Parse(result, "bcl/RuntimeModule.js"));
            var identity = runtime["IdentityHash"];
            Assert.Empty(Calls(identity, "HostValue"));
            Assert.Single(MemberCalls(identity, "set"));
            Assert.Empty(Calls(Functions(Parse(result, "bcl/DelegateModule.js"))["DelegateEqual"], "HostValue"));
            await Expect(dir, result, 23, """
                import { DelegateEqual } from "./bcl/DelegateModule.js";
                import { ObjectHash, ObjectEquals } from "./bcl/RuntimeModule.js";
                const a = () => 1, b = () => 1;
                for (const fn of [a, b]) {
                  Object.defineProperty(fn, "$invList", { get() { assert.fail(); } });
                  Object.defineProperty(fn, "$type", { get() { assert.fail(); } });
                  Object.freeze(fn);
                }
                assert.ok(DelegateEqual(a, a));
                assert.ok(!DelegateEqual(a, b));
                assert.ok(!ObjectEquals(a, b));
                assert.equal(ObjectHash(a), ObjectHash(a));
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DictionaryWritesOnceAfterLookupAndUserSlotsSeeOnlyOriginalOperands(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "DictionaryDefaults", maps, "collections");
            var lookup = Functions(Parse(result, "bcl/DictionaryT2Module.js"))["TryGetValue"];
            var search = Assert.Single(Calls(lookup, "FindDictionaryKey"));
            var write = Assert.Single(MemberCalls(lookup, "set"));
            Assert.True(search.End < write.Start);
            Assert.Empty(MemberCalls(lookup, "get"));
            var entry = Parse(result, "probe.js");
            var functions = Functions(entry);
            var adapter = functions[ClosedName(result, "Find", "[DictionaryDefaults]Entry/Cell")];
            Assert.Empty(Nodes(adapter).OfType<ConditionalExpression>());
            var bound = Assert.Single(Calls(adapter, ImportedName(entry, "./bcl/IDictionaryT2Module.js", "TryGetValue")));
            Assert.True(bound.Arguments is [Identifier, Identifier, Identifier, NewExpression, StringLiteral { Value: "System.Int32" }]);
            var callback = functions["ThroughDelegate"];
            Assert.Single(Calls(callback, "CreateDelegate"));
            Assert.Contains(Nodes(callback).OfType<BinaryExpression>(), b => b is
                { Operator: Operator.BitwiseOr, Left: CallExpression { Callee: Identifier { Name: "GuidEquals" } },
                    Right: NumericLiteral { Value: 0 } });
            await Expect(dir, result, 44);
            var interfaces = CompileCase(dir, "InterfaceCalls", maps, "collections");
            var reads = Functions(Parse(interfaces, "probe.js"));
            var mixed = reads[ClosedName(interfaces, "Read", "int32")];
            var key = Assert.Single(Calls(mixed, "Key"));
            var check = Assert.Single(Calls(mixed, "EnsureNotNull"));
            Assert.True(key.End < check.Start);
            var user = Assert.Single(Nodes(mixed).OfType<CallExpression>(), c => c.Callee is MemberExpression);
            Assert.Equal(2, user.Arguments.Count);
            Assert.Equal(5, Assert.Single(Calls(mixed, "TryGetValue")).Arguments.Count);
            var direct = reads[ClosedName(interfaces, "Read", "string")];
            Assert.Empty(Nodes(direct).OfType<ConditionalExpression>());
            Assert.True(Assert.Single(Calls(direct, "TryGetValue")).Arguments is
                [Identifier, CallExpression { Callee: Identifier { Name: "Key" } }, Identifier, NullLiteral, StringLiteral]);
            await Expect(dir, interfaces, 38);
            await Expect(dir, CompileCase(dir, "CollectionEquality", maps, "collections"), 28);
            await Expect(dir, CompileCase(dir, "CollisionKeys", maps, "collections"), 56);
            await Expect(dir, CompileCase(dir, "GroupedKeys", maps, "collections"), 21);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ReplacingAReceiverDuringArgumentEvaluationPreservesItsLocation()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "ArgumentStorage", maps: true, "audit/highlevel");
            var functions = Functions(Parse(result, "probe.js"));
            Assert.Equal(2, Calls(functions["Run"], "Replace").Count());
            Assert.Equal(2, Calls(functions["Parameter"], "Replace").Count());
            Assert.Equal(2, Calls(functions["Run"], "Change").Count());
            var type = System.Reflection.Assembly.Load(File.ReadAllBytes(Path.Combine(dir.FullName, "ArgumentStorage.dll")))
                .GetType("Entry", true)!;
            var run = type.GetMethod("Run")!.CreateDelegate<Func<int, int>>();
            int[] inputs = [int.MinValue, -1, 0, 19, int.MaxValue];
            await Execute(dir, result, $$"""
                import assert from "node:assert/strict";
                import { Run } from "./probe.js";
                assert.deepEqual({{System.Text.Json.JsonSerializer.Serialize(inputs)}}.map(Run),
                    {{System.Text.Json.JsonSerializer.Serialize(inputs.Select(run))}});
                """);
        }
        finally { dir.Delete(true); }
    }
}
