using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class EvaluationOrderTests : TranslationTest
{
    [Fact]
    public Task SparseInitializersPreserveExplicitValuesAndElementAddresses() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static int events;
            private static int Step(int x) { events++; return x; }
            private static string? Text(int x) { events++; return x == 0 ? null : "x"; }
            private struct Cell { public int N; }
            public static int Numeric(int x)
            {
                events = 0;
                var big = new long[4];
                big[1] = Step(x);
                big[3] = Step(0);
                var single = new float[4];
                single[0] = Step(x);
                single[2] = Step(0);
                var wide = new double[4];
                wide[1] = Step(x);
                wide[2] = Step(0);
                return events * 100 + (int)(big[1] + big[2] + single[0] + single[3] + wide[0] + wide[1]);
            }
            public static int References(int x)
            {
                events = 0;
                var items = new string?[4];
                items[1] = Text(x);
                items[3] = Text(0);
                var pair = new Cell[3];
                pair[1] = new Cell { N = Step(x) };
                pair[2] = new Cell { N = Step(0) };
                return events * 100 + (items[1] == null ? 0 : 10) + (items[0] == items[3] ? 1 : 0) + pair[1].N;
            }
            public static int Address(int x)
            {
                events = 0;
                var data = new int[3];
                data[0] = Step(x);
                ref int item = ref data[1];
                item = Step(x + 1);
                item += data[0];
                return events * 100 + data[1];
            }
        }
        """, [-1, 0, 1, 37], module =>
    {
        var methods = Functions(module);
        Assert.Equal(6, Calls(methods["Numeric"], "Step").Count());
        Assert.Equal(2, Calls(methods["References"], "Text").Count());
        Assert.Equal(2, Calls(methods["References"], "Step").Count());
        Assert.Equal(2, Calls(methods["Address"], "Step").Count());
    });

    [Fact]
    public Task FoldedExpressionsAndHandlersEvaluateEachEffectOnlyOnItsOwnPath() => CompareExports("""
        using System;
        public sealed class Flag
        {
            public int Bits;
            public static bool operator true(Flag item) => item.Bits > 0;
            public static bool operator false(Flag item) => item.Bits <= 0;
            public static Flag operator &(Flag a, Flag b) => new Flag { Bits = a.Bits & b.Bits };
            public static Flag operator |(Flag a, Flag b) => new Flag { Bits = a.Bits | b.Bits };
        }
        public sealed class Point
        {
            public int X, Y;
            public void Deconstruct(out int a, out int b) { a = X; b = Y; }
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int hits;
            static Flag Mark() { hits++; return new Flag { Bits = 7 }; }
            public static int Logic(int x)
            {
                hits = 0;
                var left = new Flag { Bits = x };
                var first = left && Mark();
                var second = left || Mark();
                return first.Bits * 100 + second.Bits * 10 + hits;
            }
            static Point Get(int x) { hits++; return new Point { X = x, Y = x + 3 }; }
            public static int Deconstruct(int x)
            {
                hits = 0;
                (long a, double b) = Get(x);
                return (int)a * 100 + (int)b * 10 + hits;
            }
            static int Update(ref Exception e) { e = null; return 3; }
            public static int Catch(int x)
            {
                try { throw new Exception(); }
                catch (Exception e) { int value = Update(ref e); return e == null ? x + value : -1; }
            }
            public static int Filter(int x)
            {
                try { throw new Exception(); }
                catch (Exception e) when (Update(ref e) == 3) { return e == null ? x : -1; }
            }
        }
        """, [-2, 0, 1, 12], module =>
    {
        var entry = Functions(module);
        var branches = Nodes(entry["Logic"]).OfType<ConditionalExpression>().ToArray();
        Assert.Equal(2, branches.Length);
        Assert.All(branches, branch => Assert.Single(Calls(branch.Alternate, "Mark")));
        Assert.Equal(2, Calls(entry["Logic"], "Mark").Count());
        Assert.Single(Calls(entry["Deconstruct"], "Get"));
        Assert.Single(MemberCalls(entry["Deconstruct"], "Deconstruct"));
        foreach (var name in new[] { "Catch", "Filter" })
        {
            var update = Assert.Single(Calls(entry[name], "Update"));
            Assert.Single(Calls(update, "CreateReference"));
        }
    });
}
