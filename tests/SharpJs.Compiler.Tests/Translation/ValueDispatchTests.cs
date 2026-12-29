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
            var dynamicAdd = CompileCase(dir, "DynamicAdd", true, false, "audit/highlevel");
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
            var json = CompileCase(dir, "Json", true, false, "bcl");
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
            [SharpJs.Web.ESModule("hash.js")]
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
        Assert.Empty(Nodes(Functions(hash)["Hash__G_int32"]).OfType<CallExpression>());
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task ReadOnlyRecordProjectionKeepsLiteralsAndSkipsEqualityDependencies(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "RecordProjection", optimize, maps, "records-tuples");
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
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task ClosedReceiverReadsStayOnTheCorrectSideOfAnArgumentWrite(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "GenericReceivers", optimize, maps);
            var functions = Functions(Parse(result, "probe.js"));
            var integer = functions["Updated__G_int32"];
            var reference = functions["Updated__G_object"];
            Assert.Single(Calls(integer, "CreateReference"));
            Assert.Single(Calls(reference, "CreateReference"));
            Assert.Empty(MemberCalls(integer, "get"));
            Assert.Empty(MemberCalls(reference, "get"));
            var read = Assert.Single(Calls(integer, "ValueEqualsObject"));
            Assert.True(read.Arguments is [Identifier { Name: "current" }, Identifier, StringLiteral { Value: "System.Int32" }]);
            Assert.True(Assert.Single(Calls(integer, "Replace__G_int32")).End < read.Start);
            var snapshot = Assert.Single(Nodes(reference).OfType<VariableDeclarator>(),
                d => d.Init is Identifier { Name: "current" });
            var replace = Assert.Single(Calls(reference, "Replace__G_object"));
            var guard = Assert.Single(Calls(reference, "EnsureNotNull"));
            Assert.True(snapshot.End < replace.Start && replace.End < guard.Start);
            Assert.Equal(Assert.IsType<Identifier>(snapshot.Id).Name, Assert.IsType<Identifier>(guard.Arguments[0]).Name);
            await Expect(dir, result, 8);

            var closed = CompileCase(dir, "ClosedComparers", optimize, maps, "generics");
            var classes = Nodes(Parse(closed, "probe.js")).OfType<ClassDeclaration>().ToArray();
            var unused = classes.Where(c => c.Id!.Name.EndsWith("Unused", StringComparison.Ordinal)).ToArray();
            Assert.Equal(3, unused.Length);
            Assert.DoesNotContain(unused.SelectMany(Nodes).OfType<MethodDefinition>(), m =>
                m.Key is Identifier { Name: "GetHashCode__" or "$hashCode" });
            var bridge = Assert.Single(classes, c => Nodes(c).OfType<MethodDefinition>()
                .Any(m => m.Key is Identifier { Name: "$hashCode" }));
            Assert.EndsWith("Child_601__int32", bridge.Id!.Name);
            await Expect(dir, closed, 10);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task ScalarsRequireRealBoxesAndKeepOnlyReferencesThatCanBeWritten(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var guid = CompileCase(dir, "GuidProbe", optimize, maps, "bcl");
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
            var date = CompileCase(dir, "DateTimeProbe", optimize, maps, "bcl");
            await Expect(dir, date, 29, """
                import { MinValue, FromTicks, DateEqualsObject } from "./bcl/DateTimeModule.js";
                import { Box } from "./bcl/RuntimeModule.js";
                assert.equal(MinValue(), 0n);
                const fake = { get $type() { assert.fail(); }, get value() { assert.fail(); } };
                assert.ok(!DateEqualsObject(MinValue(), fake));
                assert.ok(!DateEqualsObject(MinValue(), Box("System.Int64", 0n, true)));
                assert.ok(DateEqualsObject(MinValue(), Box("System.DateTime", FromTicks(0n), true)));
                """);
            var formats = CompileCase(dir, "GuidFormats", optimize, maps, "bcl");
            var parsing = Parse(formats, "probe.js");
            var attempts = Calls(parsing, "TryParse").Concat(Calls(parsing, "TryParseExact")).ToArray();
            Assert.NotEmpty(attempts);
            Assert.All(attempts, call => Assert.Single(Calls(call.Arguments[^1], "CreateReference")));
            await Expect(dir, formats, 32);
            await Expect(dir, CompileCase(dir, "ScalarBoxes", optimize, maps), 62);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task HashCodesAreNumbersAndFieldCallbacksFollowMetadataOrder(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var hashes = CompileCase(dir, "ValueHashes", optimize, maps, "bcl");
            var simple = Functions(Parse(hashes, "probe.js"))["Hash__G_int32"];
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
            var fields = CompileCase(dir, "FieldComparisons", optimize, maps);
            var row = Assert.Single(Nodes(Parse(fields, "probe.js")).OfType<ClassDeclaration>(),
                c => c.Id!.Name.EndsWith("_2FRow", StringComparison.Ordinal));
            var comparisons = Calls(row, "FieldEquals").Select(c =>
                Assert.IsType<Identifier>(Assert.IsType<MemberExpression>(c.Arguments[0]).Property).Name);
            Assert.Equal(["Z", "Middle", "A"], comparisons);
            await Expect(dir, fields, 34);
            await Expect(dir, CompileCase(dir, "TupleCallbacks", optimize, maps, "records-tuples"), 41);
            await Expect(dir, CompileCase(dir, "DefaultComparers", optimize, maps), 93);
            await Expect(dir, CompileCase(dir, "NullableCopies", optimize, maps, "nullable"), 31);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task DelegateKeysKeepBoxIdentityAndIgnoreUnregisteredFunctions(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "DelegateKeys", optimize, maps, "collections");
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
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task DictionaryWritesOnceAfterLookupAndUserSlotsSeeOnlyOriginalOperands(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "DictionaryDefaults", optimize, maps, "collections");
            var lookup = Functions(Parse(result, "bcl/DictionaryT2Module.js"))["TryGetValue"];
            var search = Assert.Single(Calls(lookup, "FindDictionaryKey"));
            var write = Assert.Single(MemberCalls(lookup, "set"));
            Assert.True(search.End < write.Start);
            Assert.Empty(MemberCalls(lookup, "get"));
            var entry = Parse(result, "probe.js");
            var functions = Functions(entry);
            var adapter = functions["Find__G_Entry_2FCell"];
            Assert.Empty(Nodes(adapter).OfType<ConditionalExpression>());
            var bound = Assert.Single(Calls(adapter, ImportedName(entry, "./bcl/IDictionaryT2Module.js", "TryGetValue")));
            Assert.True(bound.Arguments is [Identifier, Identifier, Identifier, NewExpression, StringLiteral { Value: "System.Int32" }]);
            var callback = functions["ThroughDelegate"];
            Assert.Single(Calls(callback, "CreateDelegate"));
            Assert.Contains(Nodes(callback).OfType<BinaryExpression>(), b => b is
                { Operator: Operator.BitwiseOr, Left: CallExpression { Callee: Identifier { Name: "GuidEquals" } },
                    Right: NumericLiteral { Value: 0 } });
            await Expect(dir, result, 44);
            var interfaces = CompileCase(dir, "InterfaceCalls", optimize, maps, "collections");
            var reads = Functions(Parse(interfaces, "probe.js"));
            var mixed = reads["Read__G_int32"];
            var key = Assert.Single(Calls(mixed, "Key"));
            var check = Assert.Single(Calls(mixed, "EnsureNotNull"));
            Assert.True(key.End < check.Start);
            var user = Assert.Single(Nodes(mixed).OfType<CallExpression>(), c => c.Callee is MemberExpression);
            Assert.Equal(2, user.Arguments.Count);
            Assert.Equal(5, Assert.Single(Calls(mixed, "TryGetValue")).Arguments.Count);
            var direct = reads["Read__G_string"];
            Assert.Empty(Nodes(direct).OfType<ConditionalExpression>());
            Assert.True(Assert.Single(Calls(direct, "TryGetValue")).Arguments is
                [Identifier, CallExpression { Callee: Identifier { Name: "Key" } }, Identifier, NullLiteral, StringLiteral]);
            await Expect(dir, interfaces, 38);
            await Expect(dir, CompileCase(dir, "CollectionEquality", optimize, maps, "collections"), 28);
            await Expect(dir, CompileCase(dir, "CollisionKeys", optimize, maps, "collections"), 56);
            await Expect(dir, CompileCase(dir, "GroupedKeys", optimize, maps, "collections"), 21);
        }
        finally { dir.Delete(true); }
    }
}
