using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class QueryProjectionTests : TranslationTest
{
    [Fact]
    public Task ChainedProjectionsRunOncePerAcceptedElementInSourceOrder() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int WithIndex(int x)
            {
                int sum = 0;
                var q = new[] { 2, x, -1, 3 }.Select((n, i) => n + i)
                    .Where((v, j) => v + j > 1).Where(v => v != x).Select(v => v * v);
                foreach (int n in q) sum = sum * 17 + n;
                return sum;
            }
            public static int Stop(int x)
            {
                var q = new[] { 1, 2, 3, -3 }.Where(n => n > x++)
                    .Select(v => 30 / v + x++).Where(t => t > x++);
                foreach (var value in q)
                    if (value > 10) return value * 10 + x;
                return x;
            }
            public static int Long(int x)
            {
                int sum = 0;
                foreach (var n in new[] { (long)x, long.MaxValue, -1L }.Select(t => t + 1).Where(t => t < 0))
                    sum += (int)(n >> 32);
                return sum;
            }
        }
        """, [-4, 0, 1, 2, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            foreach (var method in methods.Values)
            {
                Assert.Single(Nodes(method).OfType<ForOfStatement>());
                Assert.Empty(Nodes(method).OfType<ArrowFunctionExpression>());
                Assert.Empty(Calls(method, "CreateDelegate"));
            }
            Assert.Single(MemberCalls(methods["WithIndex"], "entries"));
            Assert.Single(Calls(methods["Stop"], "DivideInt32"));
        });

    [Fact]
    public Task ChainedProjectionBoundariesKeepFilteredPositionsAndDeferredEnumeration() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Numbered(int x)
            {
                int sum = 0;
                var q = new[] { -1, x, 3, -2, 1 }.Where(n => n > 0).Select((n, i) => n * 5 + i);
                foreach (var value in q) sum = sum * 13 + value;
                return sum;
            }
            public static int Again(int x)
            {
                var q = new[] { 1, x }.Select(n => n + x++).Where(n => n > 1);
                int sum = 0;
                foreach (var v in q) sum = sum * 3 + v;
                foreach (var v in q) sum = sum * 5 + v;
                return sum + x;
            }
            public static int Materialize(int x)
            {
                var a = new[] { 1, x, 2 }.Select(n => n + x++).Where(n => n > x++).ToArray();
                return a.Length == 0 ? x : a[0] + x;
            }
        }
        """, [-3, 0, 1, 2, 5, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Empty(MemberCalls(methods["Numbered"], "entries"));
            Assert.Single(Calls(methods["Again"], "Select"));
            Assert.Equal(2, Nodes(methods["Again"]).OfType<ForOfStatement>().Count());
            Assert.Single(Calls(methods["Materialize"], "ToArray"));
            Assert.Empty(MemberCalls(methods["Materialize"], "filter"));
        });

    [Fact]
    public Task NestedBindingsKeepUserNamesAndEachProjectedObject() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Nested(int x)
            {
                var q = from n in new[] { x, 1, -2 }
                        let i = n + 1
                        let row = i * n
                        where row > 1
                        select row + i - n;
                int sum = 0;
                foreach (int item in q) sum = sum * 7 + item;
                return sum;
            }
            public static int Identity(int x)
            {
                var q = new[] { x, 1 }.Select(n => new { row = n + 1, n });
                var a = q.First();
                var b = q.First();
                return object.ReferenceEquals(a, b) ? -1 : a.row + b.n;
            }
        }
        """, [int.MinValue, -3, 0, 1, 4, int.MaxValue], module =>
        {
            Assert.Empty(Calls(module, "CreateDelegate"));
            Assert.DoesNotContain(Nodes(module).OfType<Identifier>(), name =>
                name.Name.Contains("TransparentIdentifier", StringComparison.Ordinal));
            Assert.Empty(Nodes(Functions(module)["Nested"]).OfType<NewExpression>());
            Assert.Single(Nodes(Functions(module)["Nested"]).OfType<ForOfStatement>());
            Assert.Single(Calls(Functions(module)["Identity"], "Select"));
        });

    [Fact]
    public Task ReadOnlyProjectionsKeepArgumentOrderAndObservableConstructorAndReaderEffects() => CompareExports("""
        using System;
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int count;
            sealed class Pair
            {
                public readonly int Left;
                public int Right { get; }
                public Pair(int left, int right) { Left = left; Right = right; }
                public int Ratio => Left / Right;
            }
            sealed class Traced
            {
                public int Value { get; }
                public Traced(int value) { Value = value; count++; }
            }
            static int Next(int value) { count = count * 7 + value; return count; }
            public static int Ordered(int x)
            {
                count = 0;
                var p = new Pair(Next(x), Next(2));
                return p.Right + p.Left * 3 + p.Right;
            }
            public static int Unread(int x)
            {
                count = 0;
                var p = new Pair(Next(x), Next(3));
                return p.Left + p.Left + count;
            }
            public static int Lazy(int x)
            {
                count = 0;
                var q = new[] { 1, x }.Select(v => new Traced(v)).Select(p => p.Value * 2);
                int sum = 0;
                foreach (var item in q) sum += item;
                return sum + 10 * count;
            }
            public static int Throw(int x)
            {
                var p = new Pair(42, x);
                try { return p.Ratio + p.Left; }
                catch (DivideByZeroException) { return -17; }
            }
            public static int FirstOnly(int x)
            {
                count = 0;
                var q = new[] { x, 1 }.Select(n => new Traced(n)).Where(p => p.Value != 0);
                foreach (var value in q) return value.Value + 10 * count;
                return count;
            }
        }
        """, [-2, 0, 1, 4, int.MaxValue], module =>
        {
            var methods = Functions(module);
            foreach (string name in new[] { "Ordered", "Unread" })
            {
                Assert.Empty(Nodes(methods[name]).OfType<NewExpression>());
                Assert.Equal(2, Calls(methods[name], "Next").Count());
            }
            Assert.Single(Nodes(methods["Lazy"]).OfType<NewExpression>());
            Assert.Single(Nodes(methods["Throw"]).OfType<NewExpression>());
            Assert.Single(MemberCalls(methods["Throw"], "get_Ratio"));
        });

    [Fact]
    public Task ProjectedReferencesPreserveConstructionDispatchNullChecksAndLaziness() => CompareExports("""
        using System;
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int count;
            private class Item
            {
                public int Value;
                public Item(int n) { Value = n; count++; }
                public virtual int Read() => Value;
            }
            private sealed class Derived : Item
            {
                public Derived(int n) : base(n) { }
                public override int Read() => Value * 3;
            }
            public static int First(int x)
            {
                count = 0;
                var q = new[] { x, 1, 2 }.Select(n => n > 0 ? (Item)new Derived(n) : new Item(n))
                                          .Select(v => v.Read() + v.Value);
                return q.First() * 10 + count;
            }
            public static int Null(int x)
            {
                count = 0;
                try
                {
                    var q = new[] { x, 1 }.Select(n => n == 0 ? null : new Item(n))
                                          .Select(v => v!.Read());
                    int sum = 0;
                    foreach (var v in q) sum += v;
                    return sum * 10 + count;
                }
                catch (NullReferenceException) { return -100 - count; }
            }
        }
        """, [-2, 0, 1, 4], module =>
        {
            Assert.Empty(Calls(module, "CreateDelegate"));
            Assert.Single(MemberCalls(Functions(module)["First"], "Read"));
            Assert.Single(Calls(Functions(module)["Null"], "EnsureNotNull"));
        });

    [Fact]
    public Task UnsignedVectorsRestoreTheStackValueBeforeCallingPredicatesAndSelectors() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Filter(int x)
            {
                var a = new[] { ulong.MaxValue, (ulong)x, 1UL << 63 }.Where(v => (long)v < 0).ToArray();
                return a.Length;
            }
            public static int Select(int x)
            {
                int count = 0;
                foreach (var item in new[] { ulong.MaxValue, (ulong)x }.Select(v => v == ulong.MaxValue ? 1 : 2))
                    count = 10 * count + item;
                return count;
            }
            public static int Signed(int x)
            {
                var a = new[] { long.MaxValue, (long)x, long.MinValue }.Where(v => v < 0).ToArray();
                return a.Length;
            }
        }
        """, [int.MinValue, -1, 0, 1, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Single(MemberCalls(methods["Signed"], "filter"));
            Assert.Empty(MemberCalls(methods["Filter"], "filter"));
        });

    [Fact]
    public Task MaterializingPrivateTypedVectorsUsesFreshStorageAndInputIndices() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Map(int x)
            {
                var source = new[] { x, 1, 2, x + 1 };
                var result = source.Select((v, i) => v * x + i).ToArray();
                source[0] = 17;
                x++;
                if (result.Length == 0) return x;
                return result[0] * 11 + result[^1] + source[0] + x;
            }
            public static int Filter(int x)
            {
                var result = new[] { 1, x, -1, x + 1 }.Where((v, i) => v > x && i % 2 == 0).ToArray();
                if (result.Length == 0) return -1;
                result[0] += 2;
                return result[0] * 7 + result[^1];
            }
        }
        """, [int.MinValue, -3, -1, 0, 1, 4, int.MaxValue], module =>
        {
            var functions = Functions(module);
            Assert.Single(MemberCalls(functions["Map"], "map"));
            Assert.Single(MemberCalls(functions["Filter"], "filter"));
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
        });

    [Fact]
    public Task MaterializationGuardsStayWithTheTestedArrayAndActualElementType() => CompareExports("""
        using System;
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int Read(int[] values) => values.Length;
            public static int Escape(int x)
            {
                var result = new[] { 0, 1, 2 }.Select(v => v + x).ToArray();
                return (object)result is int[] ? Read(result) : -1;
            }
            public static int Widen(int x)
            {
                var result = new byte[] { 1, 2 }.Select(v => v + x).ToArray();
                return result.Length == 0 ? 0 : result[0] + result[^1];
            }
            public static int Unsigned(int x)
            {
                var result = new[] { uint.MaxValue, (uint)x }.Where(v => (int)v < 0).ToArray();
                return result.Length;
            }
            public static int Other(int x)
            {
                var left = new[] { 1, 2 }.Where(v => v > x).ToArray();
                var right = new[] { 1, 2 }.Where(v => v < x).ToArray();
                if (left.Length == 0) return 17;
                try { return right[0]; }
                catch (IndexOutOfRangeException) { return 23; }
            }
        }
        """, [-513, -1, 0, 1, 2, 3, 512], module =>
        {
            var methods = Functions(module);
            Assert.Empty(MemberCalls(methods["Escape"], "map"));
            Assert.Empty(MemberCalls(methods["Widen"], "map"));
            Assert.Empty(MemberCalls(methods["Unsigned"], "filter"));
            Assert.Single(Calls(methods["Widen"], "ToArray"));
            Assert.Single(Calls(methods["Unsigned"], "ToArray"));
        });

    [Fact]
    public Task OnePassVectorQueriesUseTheInputPositionAndNoAdapters() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Positions(int x)
            {
                int sum = 0;
                foreach (var item in new[] { x, 1, x + 2, 3 }.Where((n, i) => i % 2 == 0))
                {
                    if (item == 0) continue;
                    sum = sum * 11 + item;
                }
                return sum;
            }
            public static int Capture(int x)
            {
                var q = new[] { x, 2, x + 1 }.Select((n, i) => n * x + i);
                int sum = 0;
                foreach (var item in q) sum = sum * 3 + item;
                return sum;
            }
            public static int Threshold(int x)
            {
                int sum = 0;
                foreach (var item in new[] { 1, 2, x, x + 1 }.Where(n => n > x))
                    sum = sum * 7 + item;
                return sum;
            }
            public static int IgnoredIndex(int x)
            {
                int sum = 0;
                foreach (var item in new[] { x, 3, x + 1 }.Select((n, i) => n * 2)) sum += item;
                return sum;
            }
        }
        """, [int.MinValue, -3, 0, 1, 4, int.MaxValue], module =>
        {
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
            var methods = Functions(module);
            foreach (var method in methods.Values)
                Assert.Single(Nodes(method).OfType<ForOfStatement>());
            Assert.Single(MemberCalls(methods["Positions"], "entries"));
            Assert.Single(MemberCalls(methods["Capture"], "entries"));
            Assert.Empty(MemberCalls(methods["IgnoredIndex"], "entries"));
        });

    [Fact]
    public Task RepeatedEnumerationObservesTheSameCaptureAndFreshIndices() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Twice(int x)
            {
                var q = new[] { x, 2, x + 1 }.Select((v, i) => v * x + i);
                x++;
                int sum = 0;
                foreach (int item in q) { sum = item; break; }
                x += 7;
                foreach (int item in q) sum = sum * 3 + item;
                return sum;
            }
            public static int BeforeEnumeration(int x)
            {
                var q = new[] { x, 2, x + 1 }.Where(v => v > x);
                x = x * 2 + 1;
                int sum = 0;
                foreach (int item in q) sum += item;
                return sum;
            }
            public static int ReadAgain(int x)
            {
                var a = new[] { x, 2, 3 };
                var q = a.Select(v => v + 1);
                a[1] = x + 5;
                int sum = 0;
                foreach (int item in q) sum += item;
                return sum;
            }
        }
        """, [int.MinValue, -2, 0, 1, 5, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Empty(Calls(module, "CreateDelegate"));
            Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
            Assert.Single(Calls(methods["Twice"], "SelectIndexed"));
            Assert.Equal(2, Nodes(methods["Twice"]).OfType<ForOfStatement>().Count());
            Assert.Single(Calls(methods["BeforeEnumeration"], "Where"));
            Assert.Single(Calls(methods["ReadAgain"], "Select"));
        });

    [Fact]
    public Task JoinAndZipInlineIndependentCallbackScopes() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Joined(int x)
            {
                var q = new[] { x, 1, 2 }.Join(new[] { 1, 2, x }, a => a, b => b, (a, b) => a * 10 + b);
                int sum = 0;
                foreach (int item in q) sum = sum * 7 + item;
                return sum;
            }
            public static int Zipped(int x)
            {
                var q = new[] { 1, x }.Zip(new[] { 2, x }, (a, b) => a > b ? a : b);
                int sum = 0;
                foreach (int item in q) sum += item;
                return sum;
            }
            public static int ShortCircuit(int x) => new[] { x, 2, x + 1 }.Any(v => v < 0) ? 1 : 0;
        }
        """, [-3, 0, 1, 2, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Empty(Calls(module, "CreateDelegate"));
            Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
            Assert.Equal(3, Nodes(methods["Joined"]).OfType<ArrowFunctionExpression>().Count());
            Assert.Single(Nodes(methods["Zipped"]).OfType<ArrowFunctionExpression>());
            Assert.Single(Nodes(methods["ShortCircuit"]).OfType<ArrowFunctionExpression>());
        });

    [Fact]
    public Task ProjectedGroupingImportsItsOwnDependenciesWithoutShadowingUserNames() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Count(int x) => x * 17;
            public static int Group(int x)
            {
                int[] values = [x, 1, 2, x + 1];
                var groups = values.GroupBy(n => n & 1).Select(group => group.Key * 10 + group.Count());
                int total = Count(x);
                foreach (int value in groups) total = total * 5 + value;
                return total;
            }
        }
        """, [int.MinValue, -1, 0, 3, int.MaxValue], module =>
        {
            var method = Functions(module)["Group"];
            Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
            Assert.Empty(Calls(module, "CreateDelegate"));
            var imported = Assert.Single(Nodes(module).OfType<ImportSpecifier>(),
                s => s.Imported is Identifier { Name: "Count" });
            Assert.NotEqual("Count", imported.Local.Name);
            Assert.Single(Calls(method, "Count"));
            var selector = Assert.Single(Nodes(method).OfType<ArrowFunctionExpression>(),
                a => Calls(a, "GetGroupingKey").Any());
            Assert.Single(Calls(selector, imported.Local.Name));
        });

    [Fact]
    public Task DelegateDataAndOtherObserversPreserveIdentity() => CompareExports("""
        using System;
        using System.Linq;
        using System.Collections.Generic;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Data(int x)
            {
                Func<int, int> f = v => v + 1;
                var items = new List<Func<int, int>> { f };
                return ReferenceEquals(items[0], f) ? items[0](x) : -1;
            }
            public static int Local(int x)
            {
                Func<int, int> add = n => x += n;
                var query = new[] { x, 2 }.Select(n => x * n);
                int sum = add(3);
                foreach (var v in query) sum += v;
                return sum;
            }
            private static Func<int, int> saved;
            public static int Escaped(int x)
            {
                saved = n => x += n;
                var query = new[] { x, 2 }.Select(n => x * n);
                int sum = saved(3);
                foreach (var v in query) sum += v;
                return sum;
            }
            public static int OtherCacheUser(int x)
            {
                var query = new[] { 1, x }.Select(n => n + 3);
                int sum = 0;
                foreach (var v in query) sum += v;
                return sum;
            }
        }
        """, [int.MinValue, -1, 0, 1, 2, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Single(Calls(methods["Data"], "CreateDelegate"));
            Assert.Empty(Calls(methods["Local"], "BindDelegate"));
            Assert.Empty(Nodes(methods["Local"]).OfType<NewExpression>());
            Assert.NotEmpty(Calls(methods["Escaped"], "BindDelegate"));
            Assert.Empty(Calls(methods["OtherCacheUser"], "CreateDelegate"));
            Assert.Empty(Calls(methods["OtherCacheUser"], "BindDelegate"));
            Assert.NotEmpty(Nodes(module).OfType<ClassDeclaration>());
        });

    [Fact]
    public Task OnePassProjectionEvaluatesSnapshotsInsideEachIteration() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int TakeFirst(int x)
            {
                var query = new[] { x, 7, 11 }.Select(n => n + x++);
                int first = 0;
                foreach (int n in query) { first = n; break; }
                return first * 10 + x;
            }
            public static int Indexed(int x)
            {
                var query = new[] { x, 2, 7 }.Select((n, i) =>
                {
                    int factor = x + i;
                    return factor * factor + n;
                });
                int sum = 0;
                foreach (int n in query) sum = sum * 5 + n;
                return sum;
            }
            public static int Keep(int x)
            {
                var query = new[] { 1, 0, 3, -1 }.Where(n => n > (x++ & 1));
                int sum = 0;
                foreach (int n in query)
                {
                    sum += n;
                    if (sum > 1) break;
                }
                return sum * 10 + x;
            }
        }
        """, [int.MinValue, -2, -1, 0, 1, 3, int.MaxValue], module =>
        {
            Assert.Empty(module.Body.OfType<ImportDeclaration>());
            foreach (var (name, method) in Functions(module))
            {
                Assert.Empty(Nodes(method).OfType<ArrowFunctionExpression>());
                var loop = Assert.Single(Nodes(method).OfType<ForOfStatement>());
                Assert.Contains(Nodes(loop.Body), n => n is VariableDeclaration);
                if (name == "Indexed")
                {
                    var entries = Assert.Single(MemberCalls(loop, "entries"));
                    Assert.Same(loop.Right, entries);
                    Assert.IsType<ArrayExpression>(Assert.IsType<MemberExpression>(entries.Callee, exactMatch: false).Object);
                }
                else Assert.IsType<ArrayExpression>(loop.Right);
            }
        });

    [Fact]
    public Task ProjectedNarrowAndFloatingElementsRetainTheirStorageConversions() => CompareExports("""
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Narrow(int x)
            {
                int total = 0;
                foreach (var n in new byte[] { (byte)x, 1, 4 }.Select(n => n + 1)) total += n;
                return total;
            }
            public static int Rounded(int x)
            {
                int total = 0;
                foreach (var n in new float[] { x, 1, 4 }.Select(n => n + 1)) total += (int)n;
                return total;
            }
        }
        """, [-1, 0, 255, 256, 16777217, -16777217], module =>
        {
            var methods = Functions(module);
            foreach (var (name, view) in new[] { ("Narrow", "Uint8Array"), ("Rounded", "Float32Array") })
            {
                var loop = Assert.Single(Nodes(methods[name]).OfType<ForOfStatement>());
                Assert.Contains(Nodes(loop.Right), n => n is Identifier id && id.Name == view);
            }
        });

    [Fact]
    public Task ThrowingLoopKeepsUserCleanupAndTheWinningException() => CompareExports("""
        using System;
        using System.Collections.Generic;
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static IEnumerable<int> Source(int x)
            {
                try { yield return x; }
                finally { if (x == 0) throw new InvalidOperationException(); }
            }
            public static int UserSource(int x)
            {
                int total = 0;
                try
                {
                    foreach (var n in Source(x).Select(v => v * 2))
                        total += 10 / n;
                }
                catch (InvalidOperationException) { return 21; }
                catch (DivideByZeroException) { return 22; }
                return total;
            }
            public static int Vector(int x)
            {
                int total = 0;
                try
                {
                    foreach (var n in new[] { x, 1 }.Select(v => v * 2))
                        total += 10 / n;
                }
                catch (DivideByZeroException) { return 22; }
                return total;
            }
        }
        """, [-2, 0, 1, 2, int.MinValue], module =>
        {
            var methods = Functions(module);
            Assert.Single(Nodes(methods["Vector"]).OfType<ForOfStatement>());
            Assert.Empty(Calls(methods["Vector"], "DisposeCollectionEnumerator"));
            Assert.Single(Calls(methods["UserSource"], "DisposeCollectionEnumerator"));
        });

    [Fact]
    public Task WritableCallbacksKeepPerInvocationAndPerEnumerationStorage() => CompareExports("""
        using System.Collections.Generic;
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Twice(int x)
            {
                var query = new[] { 2, 3, -1 }.Select(n => x++ + n);
                int total = 0;
                foreach (var n in query) { total = n; break; }
                x *= 2;
                foreach (var n in query) total = total * 7 + n;
                return total + x;
            }
            public static int Materialize(int x)
            {
                var result = new[] { 4, 1, 3 }.Select(n => x++ * 3 + n).ToArray();
                return result.Length == 0 ? x : result[0] + result[^1] * 7 + x;
            }
            public static int Filter(int x)
            {
                var result = new[] { 2, 3, -1 }.Where(n => (x++ & 3) == n).ToArray();
                return 11 * result.Length + x;
            }
            private static IEnumerable<int> Generate(int x)
            {
                System.Func<int, int> step = n => x += n;
                yield return step(2);
                yield return step(1);
            }
            public static int Reopen(int x)
            {
                var query = Generate(x);
                int total = 0;
                foreach (var n in query) total = total * 7 + n;
                foreach (var n in query) total = total * 7 + n;
                return total;
            }
        }
        """, [int.MinValue, -3, 0, 2, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Single(MemberCalls(methods["Materialize"], "map"));
            Assert.Single(MemberCalls(methods["Filter"], "filter"));
            Assert.Single(Nodes(methods["Twice"]).OfType<ArrowFunctionExpression>());
        });

    [Fact]
    public Task ExceptionsAndEffectsRemainLazyAndShortCircuit() => CompareExports("""
        using System;
        using System.Linq;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int count;
            public static int Stop(int x)
            {
                count = 0;
                var q = new[] { x, 0, 1 }.Select(v => { count++; return 12 / v; });
                try
                {
                    foreach (var v in q) return v + count;
                }
                catch (DivideByZeroException) { return -count; }
                return 0;
            }
            public static int Divide(int x)
            {
                var q = new[] { x, 0, 1 }.Select(v => 100 / v);
                try { return q.First(); }
                catch (DivideByZeroException) { return -1; }
            }
            public static int Checked(int x)
            {
                var q = new[] { x, 1 }.Select(v => checked(v + 1));
                try { return q.First(); }
                catch (OverflowException) { return -1; }
            }
        }
        """, [int.MinValue, -1, 0, 1, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Single(Calls(methods["Stop"], "CreateDelegate"));
            // 三个 lambda 共用一个单例。只有 Stop 的静态写入仍需原方法和对应缓存。
            var singleton = Assert.Single(Nodes(module).OfType<ClassDeclaration>());
            Assert.Equal(2, singleton.Body.Body.OfType<PropertyDefinition>().Count());
            var kept = Assert.Single(singleton.Body.Body.OfType<MethodDefinition>(),
                m => m.Key is Identifier { Name: not "constructor" });
            Assert.Single(Calls(kept, "DivideInt32"));
            foreach (var (name, operation) in new[] { ("Divide", "DivideInt32"), ("Checked", "AddCheckedInt32") })
            {
                var method = methods[name];
                Assert.Empty(Calls(method, "CreateDelegate"));
                var callback = Assert.Single(Nodes(method).OfType<ArrowFunctionExpression>());
                Assert.Single(Calls(callback, operation));
                Assert.Single(Calls(method, operation));
            }
        });
}
