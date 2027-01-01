using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>核对托管枚举器、集合版本和宿主迭代协议在最终 JS 中的衔接。</summary>
public sealed class EnumeratorTests : TranslationTest
{
    [Fact]
    public Task LabeledBlocksReuseOnlyTheCurrentIterationBinding() => CompareExports("""
        using System.Collections.Generic;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Direct(int x)
            {
                int result = 0;
                foreach (int item in new[] { x, 1, 2 })
                {
                    switch (item)
                    {
                        case 1: result++; goto case 2;
                        case 2: result += 3; break;
                    }
                    result = result * 7 + item;
                }
                return result;
            }
            public static int Saved(int x)
            {
                int last = -1;
                foreach (int item in new List<int> { x, 1, 2 })
                {
                    last = item;
                    switch (last)
                    {
                        case 1: last++; goto case 2;
                        case 2: last += 3; break;
                    }
                    if (last > 2) break;
                }
                return last;
            }
        }
        """, [int.MinValue, -1, 0, 1, 2, 5, int.MaxValue], module =>
        {
            var method = Functions(module)["Direct"];
            var loop = Assert.Single(Nodes(method).OfType<ForOfStatement>());
            Assert.IsType<ArrayExpression>(loop.Right);
            Assert.Empty(Nodes(loop.Body).OfType<VariableDeclaration>());
            Assert.Equal(2, Nodes(method).OfType<VariableDeclarator>().Count());
        });

    [Fact]
    public Task SingleReadPreservesInitializerEffectsAndIntegerStorage() => CompareExports("""
        using System;
        using System.Collections.Generic;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int calls;
            static int Read(int x) { calls = calls * 7 + x; return x; }
            public static int Scalar(int x)
            {
                var items = new List<int> { x, 2, 3 };
                return items[0] + items.Count;
            }
            public static int Expression(int x)
            {
                List<int> items = [x, 2, 3];
                return items[0] + items.Count;
            }
            public static int Selected(int x)
            {
                var items = new List<int> { x, Read(x), x + 3 };
                return items[1];
            }
            public static int Effects(int x)
            {
                calls = 0;
                var items = new List<int> { Read(1), x, Read(3) };
                return items[1] + calls;
            }
            public static int Checked(int x)
            {
                try
                {
                    List<int> items = [1, x, 10 / x];
                    return items[0];
                }
                catch (DivideByZeroException) { return 9; }
            }
            public static int Snapshot(int x)
            {
                var items = new List<int> { x, 1 };
                x++;
                return items[0] + x;
            }
            public static int Numeric(int x)
            {
                var items = new List<int> { x == 1 ? 1 : 0, x + 1 };
                return items[0].ToString().Length;
            }
        }
        """, [int.MinValue, -1, 0, 1, int.MaxValue], module =>
        {
            var methods = Functions(module);
            foreach (var name in new[] { "Scalar", "Expression", "Selected", "Numeric" })
            {
                Assert.Empty(Nodes(methods[name]).OfType<ArrayExpression>());
                Assert.Empty(Nodes(methods[name]).OfType<NewExpression>());
                Assert.Empty(MemberCalls(methods[name], "of"));
                Assert.Empty(Calls(methods[name], "GetItem"));
            }
            Assert.Single(Calls(methods["Selected"], "Read"));
            Assert.Equal(2, Calls(methods["Effects"], "Read").Count());
        });

    [Fact]
    public Task SpreadSourcesAreEvaluatedOnceBeforeTheListElements() => CompareExports("""
        using System.Collections.Generic;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int order;
            static int Read(int x) { order = order * 11 + x; return x; }
            public static int Repeat(int x)
            {
                order = 0;
                int[] data = [Read(1), x + 1, Read(2)];
                List<int> items = [..data, Read(3), ..data];
                int sum = 0;
                foreach (int item in items) sum = sum * 7 + item;
                return sum + order;
            }
            public static int Prefix(int x)
            {
                order = 0;
                int[] data = [Read(1), x, Read(2)];
                List<int> items = [Read(3), ..data];
                int sum = 0;
                foreach (int item in items) sum = sum * 7 + item;
                return sum + order;
            }
            public static int Single(int x)
            {
                uint[] data = [(uint)x, uint.MaxValue, (uint)(x + 1)];
                List<uint> items = [..data, 3];
                int sum = x;
                foreach (uint item in items) sum = sum * 7 + ((int)item < 0 ? 1 : 0);
                return sum;
            }
            public static int Shared(int x)
            {
                int[] data = [x, 1, 2];
                List<int> items = [..data, 3, ..data];
                data[1] = x;
                int sum = data[1];
                foreach (int item in items) sum = sum * 7 + item;
                return sum;
            }
        }
        """, [int.MinValue, -1, 0, 1, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Equal(3, Calls(methods["Repeat"], "Read").Count());
            Assert.Equal(3, Calls(methods["Prefix"], "Read").Count());
            Assert.Equal(2, Nodes(methods["Repeat"]).OfType<SpreadElement>().Count());
            var single = Assert.Single(Nodes(methods["Single"]).OfType<ForOfStatement>());
            Assert.Equal(4, Assert.IsType<ArrayExpression>(single.Right).Elements.Count);
            Assert.Empty(Nodes(methods["Single"]).OfType<SpreadElement>());
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
        });

    [Fact]
    public Task ListWindowsKeepOrderSharedWritesAndHighBits() => CompareExports("""
        using System.Collections.Generic;
        using System.Runtime.InteropServices;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Spread(int x)
            {
                int[] data = [x, 2, x + 1];
                List<int> items = [x++, ..data, x++];
                int sum = x;
                foreach (int value in items) sum = sum * 7 + value;
                return sum;
            }
            public static int Double(int x)
            {
                var data = new List<int> { x, x + 1, 2 };
                List<int> items = [..data, 3, ..data];
                int sum = x;
                foreach (int value in items) sum = sum * 7 + value;
                return sum;
            }
            public static int High(int x)
            {
                List<uint> items = [uint.MaxValue, (uint)x];
                int sum = items[0] == uint.MaxValue ? 1 : 0;
                foreach (uint item in items) sum = 7 * sum + ((int)item < 0 ? 1 : 0);
                return sum;
            }
            public static int Wide(int x)
            {
                List<ulong> items = [ulong.MaxValue, (ulong)x];
                int sum = items[0] == ulong.MaxValue ? 1 : 0;
                foreach (ulong item in items) sum = 7 * sum + ((long)item < 0 ? 1 : 0);
                return sum;
            }
            public static int Write(int x)
            {
                var items = new List<int>(12);
                CollectionsMarshal.SetCount(items, 3);
                var window = CollectionsMarshal.AsSpan(items);
                window[1] = x;
                int sum = items[1] + items.Count;
                foreach (int item in items) sum = sum * 5 + item;
                return sum;
            }
        }
        """, [int.MinValue, -1, 0, 1, int.MaxValue], module =>
        {
            foreach (var method in Functions(module).Values)
                Assert.Single(Nodes(method).OfType<ForOfStatement>());
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
        });

    [Fact]
    public Task ListWindowsDoNotHideBoundsOrMutation() => CompareExports("""
        using System;
        using System.Collections.Generic;
        using System.Runtime.InteropServices;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static void Put(Span<int> items, int x) => items[0] = x;
            public static int Escaped(int x)
            {
                List<int> items = [1, 2];
                Put(CollectionsMarshal.AsSpan(items), x);
                return items[0];
            }
            public static int Grow(int x)
            {
                List<int> items = [1, 2];
                try
                {
                    foreach (int value in items)
                        if (value == 1) CollectionsMarshal.SetCount(items, 3);
                }
                catch (InvalidOperationException) { return x + items.Count; }
                return -1;
            }
            public static int Negative(int x)
            {
                var items = new List<int>(3);
                try { CollectionsMarshal.SetCount(items, -1); }
                catch (ArgumentOutOfRangeException) { return CollectionsMarshal.AsSpan(items).Length + x; }
                return -1;
            }
            public static int Unknown(int x)
            {
                List<int> items = [1, 2];
                try { return items[x]; }
                catch (ArgumentOutOfRangeException) { return -1; }
            }
        }
        """, [-1, 0, 1, 2], module =>
        {
            var methods = Functions(module);
            Assert.NotEmpty(Calls(methods["Escaped"], "AsSpan"));
            Assert.Single(Calls(methods["Grow"], "GetCollectionEnumerator"));
            Assert.Single(Calls(methods["Negative"], "SetCount"));
            Assert.Single(Calls(methods["Unknown"], "GetItem"));
        });

    [Fact]
    public Task PrivateListFillsAndLoopsNeedOnlyTheArray() => CompareExports("""
        using System.Collections.Generic;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int calls;
            static int Read(int x) { calls++; return x; }
            public static int Early(int x)
            {
                calls = 0;
                int sum = 0;
                foreach (int value in new List<int> { Read(x), Read(1), Read(3) })
                {
                    sum = sum * 7 + value;
                    if (value == x) break;
                }
                return sum + calls;
            }
            public static int Build(int x)
            {
                var items = new List<int>();
                for (int i = 0; i < (x & 7); i++) items.Add(i + x);
                int result = items.Count;
                foreach (var item in items) result = 3 * result + item;
                return result;
            }
            public static int Replay(int x)
            {
                var items = new List<uint>(3) { (uint)x, uint.MaxValue, 3 };
                int result = (int)items[1] + items.Count;
                foreach (uint item in items) result = 3 * result + (int)item;
                items.Add((uint)result);
                foreach (uint item in items) result = 5 * result + (int)item;
                return result;
            }
            public static int Snapshot(int x)
            {
                var items = new List<int> { x, 2 };
                x++;
                int total = 0;
                foreach (var item in items) total += item;
                return total + x;
            }
        }
        """, [int.MinValue, -3, 0, 1, 5, int.MaxValue], module =>
        {
            var methods = Functions(module);
            var early = Assert.Single(Nodes(methods["Early"]).OfType<ForOfStatement>());
            Assert.Equal(3, Calls(Assert.IsType<ArrayExpression>(early.Right), "Read").Count());
            Assert.Single(MemberCalls(methods["Build"], "push"));
            Assert.Equal(2, Nodes(methods["Replay"]).OfType<ForOfStatement>().Count());
            Assert.Single(Nodes(methods["Replay"]).OfType<ArrayExpression>());
            Assert.IsType<Identifier>(Assert.Single(Nodes(methods["Snapshot"]).OfType<ForOfStatement>()).Right);
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
        });

    [Fact]
    public Task EscapingOrUnprovenListsKeepTheManagedOperations() => CompareExports("""
        using System;
        using System.Collections.Generic;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static List<int> saved = null!;
            static void Save(List<int> list) => saved = list;
            public static int Escape(int x)
            {
                var items = new List<int> { x, 1 };
                Save(items);
                try
                {
                    foreach (int item in items)
                        if (item == x && saved.Count == 2) saved.Add(3);
                }
                catch (InvalidOperationException) { return saved.Count; }
                return -1;
            }
            public static int Guard(int x)
            {
                var items = new List<int> { 1, x };
                try { return items[x]; }
                catch (ArgumentOutOfRangeException) { return -1; }
            }
            public static int Capacity(int x)
            {
                try { return new List<int>(x) { 1, 2 }.Count; }
                catch (ArgumentOutOfRangeException) { return -1; }
            }
            public static int Manual(int x)
            {
                var items = new List<int> { 1, x };
                using var e = items.GetEnumerator();
                if (!e.MoveNext()) return -1;
                int total = e.Current;
                return e.MoveNext() ? total * 7 + e.Current : -1;
            }
        }
        """, [-1, 0, 1, 3], module =>
        {
            var methods = Functions(module);
            Assert.Single(Calls(methods["Escape"], "GetCollectionEnumerator"));
            Assert.Single(Calls(methods["Guard"], "GetItem"));
            Assert.Single(Calls(methods["Capacity"], "WithCapacity"));
            Assert.Single(Calls(methods["Manual"], "GetCollectionEnumerator"));
            Assert.Empty(Nodes(module).OfType<ForOfStatement>());
        });

    [Fact]
    public Task FreshCollectionCursorsKeepTheirVersionWithoutAnExtraCopy() => CompareExports("""
        using System;
        using System.Collections.Generic;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Mutate(int x)
            {
                var values = new List<int> { x, 1 };
                try
                {
                    foreach (int item in values)
                        if (item == x && values.Count == 2) values.Add(item);
                }
                catch (InvalidOperationException) { return values.Count; }
                return -1;
            }
            public static int Buffer(int x)
            {
                var values = new Stack<int>();
                values.Push(x);
                values.Push(2);
                int result = 0;
                foreach (int item in values) result = 7 * result + item;
                return result;
            }
            struct Cursor
            {
                public int Position;
                public bool MoveNext() => ++Position < 3;
            }
            static Cursor saved;
            static Cursor GetEnumerator() => saved;
            public static int User(int x)
            {
                saved.Position = x;
                var cursor = GetEnumerator();
                cursor.MoveNext();
                return saved.Position * 7 + cursor.Position;
            }
        }
        """, [-1, 0, 1, 3], module =>
        {
            var methods = Functions(module);
            foreach (var (name, factory) in new[] { ("Mutate", "GetCollectionEnumerator"), ("Buffer", "GetBufferEnumerator") })
            {
                var method = methods[name];
                Assert.Single(Calls(method, factory));
                Assert.Empty(Calls(method, "Clone"));
                Assert.Single(Calls(method, "MoveNextCollectionEnumerator"));
                Assert.Single(Calls(method, "DisposeCollectionEnumerator"));
            }
            Assert.Single(Calls(methods["GetEnumerator"], "Clone"));
        });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ResetUsesTheInterfaceSlotOrTheVersionedCollection(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "EnumeratorReset", maps, "collections");
            var module = Parse(result, "probe.js");
            var reset = ImportedName(module, "./bcl/CollectionModule.js", "ResetCollectionEnumerator");
            var dispatch = Assert.Single(Nodes(Functions(module)["Reset"]).OfType<ConditionalExpression>());
            Assert.Single(Calls(dispatch.Alternate, reset));
            var slot = Assert.IsAssignableFrom<MemberExpression>(Assert.IsType<CallExpression>(dispatch.Consequent).Callee);
            var name = Assert.IsType<Identifier>(slot.Property).Name;
            var bridge = Assert.Single(Nodes(module).OfType<MethodDefinition>(),
                m => m.Key is Identifier id && id.Name == name);
            Assert.Single(MemberCalls(bridge, "Reset"));

            var runtime = Functions(Parse(result, "bcl/CollectionModule.js"));
            Assert.Single(Calls(runtime["ResetCollectionEnumerator"], "CheckedSource"));
            Assert.Single(Calls(runtime["MoveNextCollectionEnumerator"], "CheckedSource"));
            Assert.Single(Calls(runtime["CheckedSource"], "CheckVersion"));
            Assert.Single(Calls(runtime["ResetCollectionEnumerator"], "GetIterator"));
            Assert.Single(Calls(runtime["GetCollectionEnumerator"], "OpenCollectionEnumerator"));
            Assert.Single(Calls(runtime["OpenCollectionEnumerator"], "UnwrapView"));
            Assert.Single(Nodes(runtime["GetIterator"]).OfType<MemberExpression>(),
                m => m is { Object: Identifier { Name: "Symbol" }, Property: Identifier { Name: "iterator" } });
            CheckListFactory("ListT1Module", "FromSource", "collection");
            CheckListFactory("EnumerableModule", "ToList", "source");

            void CheckListFactory(string owner, string method, string parameter)
            {
                var file = Parse(result, $"bcl/{owner}.js");
                var factory = ImportedName(file, "./CollectionModule.js", "MaterializeList");
                var call = Assert.Single(Calls(Functions(file)[method], factory));
                Assert.Equal(parameter, Assert.IsType<StringLiteral>(call.Arguments[^1]).Value);
            }

            await Expect(dir, result, 109, """
                import { GetCollectionEnumerator as open, GetCollectionEnumeratorCurrentObject as current, MoveNextCollectionEnumerator as move, ResetCollectionEnumerator as reset } from "./bcl/CollectionModule.js";
                const events = [];
                const host = {
                  get [Symbol.iterator]() {
                    events.push("get");
                    return function () {
                      assert.strictEqual(this, host);
                      events.push("open");
                      return [null, "ok"].values();
                    };
                  }
                };
                for (const source of [host, [null, "ok"]]) {
                  for (const key of ["$version", "$elementBox", "$open", "$available", "$items"])
                    Object.defineProperty(source, key, { get() { assert.fail(key); } });
                  const cursor = open(source);
                  assert.ok(move(cursor));
                  assert.equal(current(cursor), null);
                  if (source === host) assert.throws(() => reset(cursor), e => e.name === "System.NotSupportedException");
                  assert.ok(move(cursor));
                  assert.equal(current(cursor), "ok");
                  assert.ok(!move(cursor));
                }
                assert.deepEqual(events, ["get", "open"]);
                """);
        }
        finally { dir.Delete(true); }
    }
}
