using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>用相同的语言样本检查查询的 JS 结构，并在真正的宿主迭代器上验证打开、推进与清理。</summary>
public sealed class QueryTests : TranslationTest
{
    private const string Enumerable = "./bcl/EnumerableModule.js";

    private static CallExpression[] CheckCalls(Module module, string name, int count, string path = Enumerable)
    {
        var matches = Calls(module, ImportedName(module, path, name)).ToArray();
        Assert.NotEmpty(matches);
        Assert.All(matches, call => Assert.Equal(count, call.Arguments.Count));
        return matches;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SingleStopsAtTheSecondMatchAndAlwaysReleasesTheCursor(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "QuerySingle", maps, "linq");
            var module = Parse(result, "probe.js");
            CheckCalls(module, "Single", 1);
            CheckCalls(module, "SinglePredicate", 2);
            CheckCalls(module, "SingleOrDefault", 3);
            CheckCalls(module, "SingleOrFallback", 2);
            CheckCalls(module, "SingleOrDefaultPredicate", 4);
            CheckCalls(module, "SingleOrFallbackPredicate", 3);
            var body = Functions(Parse(result, "bcl/EnumerableModule.js"))["ReadSingle"];
            Assert.Single(Calls(body, "GetIterator"));
            Assert.Single(MemberCalls(body, "next"));
            var cleanup = Assert.Single(Nodes(body).OfType<TryStatement>()).Finalizer;
            Assert.NotNull(cleanup);
            Assert.Single(MemberCalls(cleanup, "return"));
            await Expect(dir, result, 110, """
                import { Single, SinglePredicate, SingleOrFallback } from "./bcl/EnumerableModule.js";
                const events = [];
                function rows() {
                  let item = 0;
                  return {
                    [Symbol.iterator]() { events.push("open"); return this; },
                    next() {
                      const index = ++item;
                      events.push(index);
                      return { get value() { events.push("read" + index); return index; }, done: index > 4 };
                    },
                    return() { events.push("close"); return {done: true}; }
                  };
                }
                assert.throws(() => Single(rows()), /more than one element/);
                assert.deepEqual(events.splice(0), ["open", 1, "read1", 2, "close"]);
                assert.throws(() => SinglePredicate(rows(), i => i % 2 === 1), /more than one matching element/);
                assert.deepEqual(events.splice(0), ["open", 1, "read1", 2, "read2", 3, "read3", "close"]);
                const fault = new Error("predicate");
                assert.throws(() => SinglePredicate(rows(), () => { throw fault; }), e => e === fault);
                assert.deepEqual(events.splice(0), ["open", 1, "read1", "close"]);
                assert.equal(SingleOrFallback([null], "fallback"), null);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TakeOnlyOpensTheSourceOnDemandAndRethrowsTheOriginalValue(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "LINQTake", maps, "linq");
            var module = Parse(result, "probe.js");
            var sum = Assert.Single(Calls(Functions(module)["Run"], ImportedName(module, Enumerable, "Sum")));
            Assert.Single(Calls(sum, ImportedName(module, Enumerable, "Take")));
            var functions = Functions(Parse(result, "bcl/EnumerableModule.js"));
            var create = Assert.Single(Calls(functions["Take"], "CreateQuery"));
            Assert.Equal("NextTake", Assert.IsType<Identifier>(create.Arguments[1]).Name);
            Assert.Equal(["AdvanceQueryCursor", "CloseQueryCursor"],
                MemberCalls(functions["OpenQueryCursor"], "bind")
                    .Select(c => Assert.IsType<Identifier>(Assert.IsAssignableFrom<MemberExpression>(c.Callee).Object).Name));
            Assert.Empty(Calls(functions["OpenQueryCursor"], "GetIterator"));
            Assert.Single(Calls(functions["NextTake"], "QuerySource"));
            var handler = Assert.Single(Nodes(functions["AdvanceQueryCursor"]).OfType<CatchClause>());
            Assert.Collection(handler.Body.Body,
                cleanup => Assert.Single(Calls(cleanup, "CloseQueryCursor")),
                rethrow => Assert.Equal(Assert.IsType<Identifier>(handler.Param).Name,
                    Assert.IsType<Identifier>(Assert.IsType<ThrowStatement>(rethrow).Argument).Name));
            foreach (var unused in new[] { "ReadGroups", "OrderedValues", "NextMany", "KeySlot", "ValueHash",
                         "CreateDelegate", "DecorateDelegate", "InvokeMulticast" })
                Assert.DoesNotContain(unused, functions.Keys);
            await Expect(dir, result, 0, """
                import { Take, Sum } from "./bcl/EnumerableModule.js";
                const events = [];
                const source = {
                  [Symbol.iterator]() {
                    events.push("open");
                    return {
                      next() { events.push("next"); return { value: 6, done: false }; },
                      return() { events.push("close"); return { done: true }; }
                    };
                  }
                };
                const query = Take(source, 2);
                const unused = query[Symbol.iterator]();
                unused.return();
                assert.equal(unused.next().done, true);
                assert.equal(Sum(Take(source, 0)), 0);
                assert.deepEqual(events, []);
                for (const item of query) { assert.equal(item, 6); break; }
                assert.deepEqual(events.splice(0), ["open", "next", "close"]);
                assert.equal(Sum(query), 12);
                assert.deepEqual(events.splice(0), ["open", "next", "next", "close"]);
                for (const thrown of [null, undefined, Object.freeze({}), 0]) {
                  for (const replace of [true, false]) {
                    const replacement = {};
                    const cursor = Take({
                      next() { throw thrown; },
                      return() { events.push("close"); if (replace) throw replacement; }
                    }, 1)[Symbol.iterator]();
                    let caught = false;
                    try { cursor.next(); }
                    catch (error) { caught = true; assert.equal(error, replace ? replacement : thrown); }
                    assert.equal(caught, true);
                    assert.equal(cursor.next().done, true);
                    cursor.return();
                    assert.deepEqual(events.splice(0), ["close"]);
                  }
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task NestedDisposalResumesOnlyUnfinishedCleanup(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "QueryLifetime", maps, "linq");
            Assert.NotEmpty(Calls(Parse(result, "probe.js"), "CreateDelegate"));
            var functions = Functions(Parse(result, "bcl/EnumerableModule.js"));
            // 单选择器可在子游标释放失败后重试。双选择器和 Zip 用 finally 同步释放两个游标。
            var close = functions["CloseQueryCursor"];
            Assert.Single(Calls(close, "CanResumeDispose"));
            var cleanup = Assert.Single(Nodes(close).OfType<TryStatement>());
            Assert.Single(MemberCalls(cleanup.Block, "return"));
            Assert.NotNull(cleanup.Finalizer);
            Assert.Single(MemberCalls(cleanup.Finalizer, "return"));
            Assert.Equal(3, MemberCalls(close, "return").Count());
            Assert.Single(MemberCalls(Functions(Parse(result, "bcl/CollectionModule.js"))["DisposeCollectionEnumerator"], "return"));
            await Expect(dir, result, 93, """
                import { SelectMany } from "./bcl/EnumerableModule.js";
                import { GetCollectionEnumerator as open, DisposeCollectionEnumerator as close, MoveNextCollectionEnumerator as advance } from "./bcl/CollectionModule.js";
                const events = [], failure = new Error("close");
                const host = open({
                  get inner() { assert.fail("host iterators own their state"); },
                  next() { return { done: false, value: 1 }; },
                  return() { events.push("host"); close(host); throw failure; }
                });
                assert.throws(() => close(host), error => error === failure);
                close(host);
                assert.deepEqual(events.splice(0), ["host"]);
                const stream = (name, fail) => ({
                  next() { return { done: false, value: 1 }; },
                  return() { events.push(name); if (fail) throw failure; }
                });
                const pair = open(SelectMany(stream("outer", false), () => stream("inner", true)));
                assert.ok(advance(pair));
                assert.throws(() => close(pair), error => error === failure);
                assert.deepEqual(events.splice(0), ["inner"]);
                close(pair);
                close(pair);
                assert.deepEqual(events, ["outer"]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ComparerSlotsFollowTheOperationAndEveryCursorOwnsItsIndex(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "QueryComparers", maps, "linq");
            var module = Parse(result, "probe.js");
            var contains = CheckCalls(module, "ContainsWithComparer", 5)
                .Concat(CheckCalls(module, "ContainsWithComparer", 5, "./bcl/MemoryExtensionsModule.js"));
            var slots = Nodes(module).OfType<MethodDefinition>().Select(m => m.Key).OfType<Identifier>()
                .Select(i => i.Name).ToHashSet();
            Assert.All(contains, call => Assert.Contains(Assert.IsType<StringLiteral>(call.Arguments[^1]).Value, slots));
            var hashed = CheckCalls(module, "DistinctWithComparer", 5)
                .Concat(CheckCalls(module, "GroupByWithComparer", 6))
                .Concat(CheckCalls(module, "GroupByProjectedWithComparer", 7));
            foreach (var call in hashed)
            {
                var equals = Assert.IsType<StringLiteral>(call.Arguments[^2]).Value;
                var hash = Assert.IsType<StringLiteral>(call.Arguments[^1]).Value;
                Assert.NotEqual(equals, hash);
                Assert.Contains(equals, slots);
                Assert.Contains(hash, slots);
            }
            var functions = Functions(Parse(result, "bcl/EnumerableModule.js"));
            Assert.Single(Calls(functions["NextDistinct"], "QueryIndex"));
            Assert.Single(Calls(functions["ReadGroups"], "QueryIndex"));
            Assert.Empty(Calls(functions["CreateDistinctQuery"], "QueryIndex"));
            await Expect(dir, result, 83, """
                import { DistinctWithComparer, ContainsWithComparer } from "./bcl/EnumerableModule.js";
                const expected = new Error("callback failed");
                const parity = {
                  hashes: 0,
                  hash(x) { ++this.hashes; if (x === 7) throw expected; return x & 1; },
                  equals(a, b) { return (a & 1) === (b & 1); }
                };
                const distinct = source => DistinctWithComparer(source, parity, "System.Int32", "equals", "hash");
                const rows = distinct([3, 5, 2, 4]);
                const first = rows[Symbol.iterator](), second = rows[Symbol.iterator]();
                assert.equal(parity.hashes, 0);
                assert.equal(first.next().value, 3);
                assert.equal(second.next().value, 3);
                assert.equal(second.next().value, 2);
                assert.equal(first.next().value, 2);
                assert.equal(first.next().done, true);
                assert.equal(second.next().done, true);
                assert.equal(parity.hashes, 8);
                assert.ok(ContainsWithComparer([3], 5, parity, "System.Int32", "equals"));
                assert.equal(parity.hashes, 8);
                let closes = 0;
                function* fail() { try { yield 7; } finally { ++closes; } }
                assert.throws(() => [...distinct(fail())], error => error === expected);
                assert.equal(closes, 1);
                """);
            var materialized = CompileCase(dir, "QueryMaterialization", maps, "linq");
            module = Parse(materialized, "probe.js");
            CheckCalls(module, "ToDictionaryByKey", 5);
            CheckCalls(module, "ToDictionaryByKeyWithComparer", 8);
            CheckCalls(module, "ToDictionaryWithComparer", 9);
            Assert.All(CheckCalls(module, "ToHashSetWithComparer", 8), call =>
                Assert.StartsWith("System.Collections.Generic.EqualityComparer<",
                    Assert.IsType<StringLiteral>(call.Arguments[^1]).Value));
            await Expect(dir, materialized, 87);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ValueCallbacksAndIndexingUseSinglePasses(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "QueryValues", maps, "linq");
            var functions = Functions(Parse(result, "bcl/EnumerableModule.js"));
            var aggregate = functions["Aggregate"];
            var combine = Assert.Single(Calls(aggregate, "combine"));
            Assert.Equal(2, combine.Arguments.Count);
            Assert.Equal(2, Calls(aggregate, "ValueArgument").Count());
            Assert.Empty(MemberCalls(aggregate, "apply"));
            Assert.Empty(Nodes(aggregate).OfType<NewExpression>());
            Assert.Single(Calls(functions["NextProjection"], "QuerySource"));
            await Expect(dir, result, 91);

            var position = CompileCase(dir, "QueryPosition", maps, "linq");
            var module = Parse(position, "probe.js");
            CheckCalls(module, "ElementAt", 2);
            CheckCalls(module, "ElementAtIndex", 2);
            CheckCalls(module, "ElementAtOrDefault", 4);
            CheckCalls(module, "ElementAtIndexOrDefault", 4);
            functions = Functions(Parse(position, "bcl/EnumerableModule.js"));
            // 未知长度的倒数索引与 Take(Range) 共用有界尾部缓冲区。两条路径都只打开一次迭代器。
            Assert.Single(Calls(functions["ElementAtOffset"], "ReadTail"));
            foreach (var name in new[] { "ElementAtPosition", "ReadTail" })
            {
                var body = functions[name];
                Assert.Single(Calls(body, "GetIterator"));
                Assert.Single(MemberCalls(body, "return"));
                Assert.Empty(MemberCalls(body, "shift"));
                Assert.Empty(MemberCalls(body, "reverse"));
            }
            await Expect(dir, position, 99, """
                import { ElementAt, ElementAtIndex, ElementAtOrDefault } from "./bcl/EnumerableModule.js";
                import { Create } from "./bcl/IndexModule.js";
                let opens = 0, advances = 0, closes = 0;
                const stream = {
                  *[Symbol.iterator]() {
                    ++opens;
                    try { for (let i = 0; i < 101; i++) { ++advances; yield i; } }
                    finally { ++closes; }
                  }
                };
                assert.equal(ElementAtOrDefault(stream, -1, -42, false), -42);
                assert.deepEqual([opens, advances, closes], [0, 0, 0]);
                assert.equal(ElementAt(stream, 2), 2);
                assert.deepEqual([opens, advances, closes], [1, 3, 1]);
                assert.equal(ElementAtIndex(stream, Create(3, true)), 98);
                assert.deepEqual([opens, advances, closes], [2, 104, 2]);
                """);
        }
        finally { dir.Delete(true); }
    }
}
