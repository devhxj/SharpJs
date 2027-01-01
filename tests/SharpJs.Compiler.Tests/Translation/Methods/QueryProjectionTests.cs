using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class QueryProjectionTests : TranslationTest
{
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
            public static int Escaped(int x)
            {
                Func<int, int> add = n => x += n;
                var query = new[] { x, 2 }.Select(n => x * n);
                int sum = add(3);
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
            Assert.NotEmpty(Calls(methods["Escaped"], "BindDelegate"));
            Assert.Empty(Calls(methods["OtherCacheUser"], "CreateDelegate"));
            Assert.Empty(Calls(methods["OtherCacheUser"], "BindDelegate"));
            Assert.NotEmpty(Nodes(module).OfType<ClassDeclaration>());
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
            foreach (var name in new[] { "Stop", "Divide", "Checked" })
                Assert.Single(Calls(methods[name], "CreateDelegate"));
            Assert.NotEmpty(Calls(module, "DivideInt32"));
        });
}
