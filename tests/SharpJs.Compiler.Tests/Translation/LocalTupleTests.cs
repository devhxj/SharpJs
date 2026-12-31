using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class LocalTupleTests : TranslationTest
{
    [Fact]
    public Task NestedReadsShareOnlyImmutableComponentsAndRetainEvaluationOrder() => CompareExports("""
        using System.Threading.Tasks;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int trace;
            static int Record(int value) { trace = trace * 13 + value; return value; }
            public static async Task<int> Snapshot(int x)
            {
                trace = 0;
                var tuple = (Record(1), (Record(x++), Record(3)), Record(4));
                await Task.Yield();
                return tuple is (_, (var a, 3), _) ? a * 11 + trace + x : -1;
            }
            public static async Task<int> Deep(int x)
            {
                var tuple = (x, (2, (x - 1, x + 3)));
                x++;
                await Task.Yield();
                return tuple is (_, (2, (> 0, var b))) ? b + x : -1;
            }
            public static int Throws(int x)
            {
                try
                {
                    var tuple = (x, (x - 1, 17 / x));
                    return tuple.Item2.Item1 + tuple.Item1;
                }
                catch (System.DivideByZeroException) { return -37; }
            }
        }
        """, [int.MinValue, -1, 0, 1, 3, int.MaxValue], module =>
        {
            Assert.Empty(Calls(module, "TupleCreate"));
            Assert.Empty(Calls(module, "TupleGet"));
            Assert.Empty(Calls(module, "Clone"));
            Assert.Equal(4, Calls(Functions(module)["Snapshot"], "Record").Count());
        });

    [Fact]
    public Task MutableNestedCopiesAndEscapingAddressesRemainIndependent() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static void Change(ref int value) => value += 11;
            static int Inspect((int, int) pair) => pair.Item1 * 5 - pair.Item2;
            public static int Copy(int x)
            {
                var tuple = (x, (x + 1, x + 3));
                var copy = tuple.Item2;
                Change(ref copy.Item1);
                return tuple.Item2.Item1 + Inspect(copy);
            }
            public static int Alias(int x)
            {
                var tuple = (x, (x + 1, x + 3));
                var copy = tuple.Item2;
                Change(ref tuple.Item2.Item2);
                return tuple.Item2.Item2 * 11 + Inspect(copy);
            }
        }
        """, [int.MinValue, -1, 0, 1, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.NotEmpty(Calls(methods["Alias"], "TupleAddress"));
            Assert.NotEmpty(Calls(methods["Copy"], "TupleCreate"));
        });

    [Fact]
    public Task DestructuringEvaluatesAllRowsBeforeBreakAndPreservesCleanup() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int trace;
            static int Record(int n) { trace = trace * 10 + n; return n; }
            public static int Run(int x)
            {
                trace = 0;
                int sum = 0;
                foreach (var (first, second, third) in new[] {
                    (Record(1), x, Record(2)), (Record(3), Record(4), x) })
                {
                    try
                    {
                        sum += first * 5 + second - third;
                        if (second < 0) break;
                    }
                    finally { trace += first; }
                }
                return trace * 11 + sum;
            }
            public static int Mixed(int x)
            {
                int count = 0;
                foreach (var (enabled, value) in new[] { (x < 0, x), (true, x + 2) })
                    if (enabled) count += value;
                return count;
            }
        }
        """, [int.MinValue, -3, 0, 1, int.MaxValue], module =>
        {
            var functions = Functions(module);
            Assert.Equal(4, Calls(functions["Run"], "Record").Count());
            foreach (var name in new[] { "Run", "Mixed" })
            {
                Assert.Single(Nodes(functions[name]).OfType<ArrayPattern>());
                Assert.Empty(Calls(functions[name], "TupleCreate"));
                Assert.Empty(Calls(functions[name], "CreateArray"));
            }
        });

    [Fact]
    public Task WholeTupleReadsSecondPassAndMutablePayloadsPreserveManagedStorage() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            struct Cell { public int X; }
            static int Read((int, int) pair) => pair.Item1 * 11 - pair.Item2;
            public static int Whole(int x)
            {
                int n = 0;
                foreach (var pair in new[] { (x, 1), (2, x) }) n += Read(pair);
                return n;
            }
            public static int Again(int x)
            {
                var pairs = new[] { (x, 1), (2, x) };
                int n = 0;
                foreach (var (a, b) in pairs) n += a * b;
                return n + pairs[0].Item1;
            }
            public static int Copy(int x)
            {
                var original = new Cell { X = x };
                int n = 0;
                foreach (var (a, b) in new[] { (original, 1), (original, 3) })
                {
                    var copy = a;
                    copy.X += b;
                    n += copy.X;
                }
                return n + original.X;
            }
        }
        """, [int.MinValue, -1, 0, 5, int.MaxValue], module =>
        {
            var functions = Functions(module);
            foreach (var name in new[] { "Whole", "Again", "Copy" })
            {
                Assert.Empty(Nodes(functions[name]).OfType<ArrayPattern>());
                Assert.NotEmpty(Calls(functions[name], "TupleCreate"));
            }
        });

    [Fact]
    public Task LocalProjectionsKeepOrderSingleEvaluationAndUnusedExceptions() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int trace;
            static int Record(int n)
            {
                trace = trace * 10 + n;
                return n;
            }
            public static int Reordered(int x)
            {
                trace = 0;
                var t = (Record(x), Record(2), Record(3));
                return t.Item3 + t.Item1 * t.Item1 + trace;
            }
            public static int Snapshot(int x)
            {
                var pair = (x, x++);
                return pair.Item1 + pair.Item2 * 3 - x;
            }
            public static int Exception(int x)
            {
                try
                {
                    var t = (x, 12 / x, 4);
                    return t.Item1 + t.Item3;
                }
                catch (System.DivideByZeroException) { return -7; }
            }
            public static int Nullable(int x)
            {
                var pair = ((int?)(x >= 0 ? x : null), (int?)(x < 0 ? x : null));
                return pair.Item1 ?? pair.Item2 ?? 1;
            }
            public static int Sequence(int x)
            {
                var pair = (x, x + 1);
                var next = (pair.Item2, pair.Item1 * 3);
                return next.Item2 - next.Item1;
            }
            public static int Nested(int x)
            {
                trace = 0;
                var pair = (Record(x), Record(2));
                var next = ((pair.Item2, 0).Item1, pair.Item1 + Record(3));
                return next.Item1 * 7 - next.Item2 + trace;
            }
        }
        """, [int.MinValue, -7, 0, 1, 8, int.MaxValue], module =>
        {
            Assert.DoesNotContain(module.Body.OfType<ImportDeclaration>(),
                d => d.Source.Value.EndsWith("/ValueTupleModule.js", StringComparison.Ordinal));
            Assert.Equal(3, Calls(Functions(module)["Reordered"], "Record").Count());
            Assert.Equal(3, Calls(Functions(module)["Nested"], "Record").Count());
        });

    [Fact]
    public Task AliasesCopiesAndEscapesStillObserveTupleStorage() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private struct Box { public int Field; }
            private static int Read((int x, int y) t) => t.x * 3 + t.y;
            private static void Write(ref int x) => x += 5;
            public static int Escaped(int x)
            {
                var t = (x, x + 3);
                return t.Item1 + Read(t);
            }
            public static int Address(int x)
            {
                var t = (x, x + 3);
                Write(ref t.Item2);
                return t.Item1 + t.Item2;
            }
            public static int StructCopy(int x)
            {
                var t = (new Box { Field = x }, 4);
                var copy = t.Item1;
                copy.Field++;
                return t.Item1.Field + copy.Field * 3;
            }
        }
        """, [-1, 0, 1, 7, int.MaxValue], module =>
        {
            var functions = Functions(module);
            Assert.Single(Calls(functions["Escaped"], "TupleCreate"));
            Assert.Single(Calls(functions["Address"], "TupleAddress"));
            Assert.Single(Calls(functions["StructCopy"], "TupleCreate"));
        });
}
