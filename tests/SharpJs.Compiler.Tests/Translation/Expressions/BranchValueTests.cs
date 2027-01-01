using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>合流处的别名与取址写入须保留各自的求值时机。只在所有到达路径都证明时消去检查。</summary>
public sealed class BranchValueTests : TranslationTest
{
    [Fact]
    public Task NullableIntegerProofRequiresEveryIncomingValue() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int calls;
            static int Read(int x) { calls++; return x; }
            public static int Local(int x)
            {
                int? value = x < 0 ? null : x;
                return value is > 0 && ++x > 1 ? x : x * 2;
            }
            public static int Guarded(int x)
            {
                int[]? values = x < 0 ? null : [x, x + 1];
                int next = 0;
                return (values?[next++] + values?[next++]) ?? next;
            }
            public static int Eager(int x)
            {
                calls = 0;
                int? n = x < 0 ? null : x;
                int sign = n.GetValueOrDefault(Read(x + 1)) < 0 ? 1 : 0;
                return sign * 10 + calls;
            }
        }
        """, [int.MinValue, -2, -1, 0, 1, 7, int.MaxValue], module =>
        {
            var methods = Functions(module);
            foreach (var name in new[] { "Guarded", "Local" })
                Assert.DoesNotContain(Nodes(methods[name]), n => n is LogicalExpression
                    { Operator: Acornima.Operator.NullishCoalescing, Right: NullLiteral });
            var condition = Nodes(methods["Local"]).OfType<IfStatement>().First().Test;
            Assert.DoesNotContain(Nodes(condition), n => n is BinaryExpression { Operator: Acornima.Operator.BitwiseOr });
            Assert.Single(Calls(methods["Eager"], "Read"));
        });

    [Fact]
    public async Task NullableHostInputCanStillBeUndefinedAfterAJoin()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Choice(int? x, bool known)
                {
                    int? n = known ? 17 : x;
                    return n.HasValue ? n.GetValueOrDefault() < 0 ? 3 : 5 : 2;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import { Choice } from "./probe.js";
                import assert from "node:assert/strict";
                assert.equal(Choice(undefined, false), 2);
                assert.equal(Choice(null, false), 2);
                assert.equal(Choice(undefined, true), 5);
                assert.equal(Choice(0, false), 5);
                assert.equal(Choice(-1, false), 3);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public Task ArrayInitializationAtAJoinEvaluatesEachElementOnItsOwnPath() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int[] saved;
            static int trace;
            static int Mark(int index, int fail)
            {
                trace = trace * 10 + index;
                if (fail == index) throw new InvalidOperationException();
                return trace;
            }
            public static int Ordered(int x)
            {
                trace = 0;
                int[] items = x < 0 ? [] : [Mark(1, 0), Mark(2, 0), Mark(3, 0)];
                saved = items;
                return trace * 100 + (saved.Length == 0 ? -1 : saved[1]);
            }
            public static int Throwing(int x)
            {
                trace = 0;
                int[] items = [7];
                try { items = x < 0 ? [] : [Mark(1, x), Mark(2, x), Mark(3, x)]; }
                catch (InvalidOperationException) { return trace * 100 + items[0]; }
                return trace * 100 + items.Length;
            }
        }
        """, [-1, 0, 1, 2, 3, 4], module =>
        {
            var method = Functions(module)["Ordered"];
            Assert.Empty(Calls(method, "SetArrayElement"));
            Assert.Equal(3, Calls(method, "Mark").Count());
            Assert.Contains(Nodes(method), node => node is ArrayExpression { Elements.Count: 3 });
        });

    [Fact]
    public Task PrivateInputsRequireAllCallSitesAndEveryWrite() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int Leaf(int x) => x < 0 ? 1 : x == 1 ? 2 : 3;
            static int Middle(int x) => Leaf(x);
            static int Hop(int x) => Middle(x);
            static int Mixed(int x) => x == 1 ? 4 : 5;
            static int Indirect(int x) => x == 1 ? 6 : 7;
            static void Change(ref int value) => value = 1;
            static int Address(int x)
            {
                if (x < 0) Change(ref x);
                return x == 1 ? 8 : 9;
            }
            static int Pair(int x, int y) => x == 1 && y == 1 ? 1 : 0;
            static int saved;
            static int Unknown(int x) { saved = x; return saved; }
            public static int Forward(int x) => Hop(x) + Leaf(x + 1);
            public static int Compare(int x) => Mixed(x) + Mixed(Unknown(x));
            public static int Two(int x) => Pair(x, Unknown(x));
            public static int Replace(int x) => Address(x);
            public static int ViaDelegate(int x)
            {
                Func<int,int> callback = Indirect;
                return Indirect(x) + callback(x);
            }
        }
        """, [int.MinValue, -1, 0, 1, 2, int.MaxValue], module =>
        {
            var methods = Functions(module);
            static IEnumerable<BinaryExpression> Conversions(FunctionDeclaration method) =>
                Nodes(method).OfType<BinaryExpression>().Where(b => b is
                    { Operator: Acornima.Operator.BitwiseOr, Right: NumericLiteral { Value: 0 } });
            Assert.Empty(Conversions(methods["Leaf"]));
            Assert.NotEmpty(Conversions(methods["Mixed"]));
            Assert.NotEmpty(Conversions(methods["Indirect"]));
            Assert.NotEmpty(Conversions(methods["Address"]));
            Assert.Equal("y", Assert.IsType<Identifier>(Assert.Single(Conversions(methods["Pair"])).Left).Name);
        });

    [Fact]
    public Task SignedResultsAndPrivateInputsShareAllTheirDependencies() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int trace, saved;
            static int Choose(int x)
            {
                trace++;
                if (x == 0) return -1;
                return x < 0 ? ~x : x + 1;
            }
            static int Hop(int x) => Choose(x);
            static int Forward(int x) => Hop(x);
            static int Mixed(int x) => x >= 0 ? saved : Choose(x);
            static int A(int x) => x <= 0 ? Choose(x) : B(x - 1);
            static int B(int x) => A(x);
            static int Identity(int x) => x;
            static int Compare(int x) => x < 0 ? 2 : 1;
            public static int Verify(int x)
            {
                trace = 0;
                int n = Forward(x) < 0 ? 4 : 3;
                return trace * 10 + n;
            }
            public static int Composite(int x) => Compare(Identity(Forward(x)));
            public static int Unknown(int x)
            {
                saved = x;
                return Mixed(x) < 0 ? 2 : 1;
            }
            public static int Cycle(int x) => B(x & 3) < 0 ? 2 : 1;
            public static int Public(int x) => x;
            public static int Boundary(int x) => Public(x) < 0 ? 2 : 1;
        }
        """, [int.MinValue, -1, 0, 1, 2, int.MaxValue], module =>
        {
            var methods = Functions(module);
            static bool CoercesResult(Node node) => node is BinaryExpression
                { Operator: Acornima.Operator.BitwiseOr, Left: CallExpression, Right: NumericLiteral { Value: 0 } };
            Assert.Single(Calls(methods["Verify"], "Forward"));
            Assert.DoesNotContain(Nodes(methods["Verify"]), CoercesResult);
            Assert.DoesNotContain(Nodes(methods["Compare"]), n => n is BinaryExpression
                { Operator: Acornima.Operator.BitwiseOr, Right: NumericLiteral { Value: 0 } });
            foreach (string name in new[] { "Unknown", "Cycle", "Boundary" })
                Assert.Contains(Nodes(methods[name]), CoercesResult);
        });

    [Fact]
    public Task ADirectCallRequiresProofAtEveryReturnAndStillExecutesOnce() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Row { public int Value; }
            static Row saved;
            static int trace;
            static Row Get(int x)
            {
                trace = trace * 10 + 1;
                if (x == 3) throw new InvalidOperationException();
                return new Row { Value = x };
            }
            static Row Choose(int x)
            {
                if (x < 0) return Get(x);
                if (saved is {} r) return r;
                return saved ??= Get(x + 1);
            }
            static Row Relay(int x) => Choose(x);
            static Row Maybe(int x) => x < 1 ? null : Get(0);
            static Row One(int x) => x <= 0 ? Get(x) : Two(x - 1);
            static Row Two(int x) => One(x - 1);
            static int[] Values(int x) => new int[x & 7];
            static string Letter(int x) => x == 0 ? "" : "abc";
            public static int Safe(int x)
            {
                trace = 0;
                saved = null;
                try { return Relay(x).Value + Relay(x + 1).Value + trace * 10; }
                catch (InvalidOperationException) { return -trace; }
            }
            public static int Unknown(int x)
            {
                try { return Maybe(x).Value; }
                catch (NullReferenceException) { return -1; }
            }
            public static int Cyclic(int x) => One(x).Value;
            public static int Count(int x) => Values(x).Length;
            public static int Text(int x) => Letter(x).Length;
        }
        """, [-2, -1, 0, 1, 2, 3, 4], module =>
        {
            var methods = Functions(module);
            foreach (var name in new[] { "Safe", "Count", "Text" })
                Assert.Empty(Calls(methods[name], "EnsureNotNull"));
            Assert.Equal(2, Calls(methods["Safe"], "Relay").Count());
            Assert.Single(Calls(methods["Text"], "Letter"));
            Assert.Single(Calls(methods["Unknown"], "EnsureNotNull"));
            Assert.Single(Calls(methods["Cyclic"], "EnsureNotNull"));
        });

    [Fact]
    public Task JoinedReferencesAndDominatingLiteralsKeepTheirOriginalLifetimes() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Row { public int Value; public string Text; public Row Child; }
            sealed class Other { public int Value; }
            static void Replace(ref Row row) => row = null;
            static void Increase(ref int n) => n++;
            public static int Cast(int x)
            {
                object o = x < 0 ? null : new Row { Value = x };
                return o is Row row ? row.Value : -1;
            }
            public static int Different(int x)
            {
                object o = x < 0 ? new Other { Value = x } : new Row { Value = x };
                return o is Row row ? row.Value : -1;
            }
            public static int Joined(int x)
            {
                var row = x < 0 ? null : new Row { Text = x > 0 ? "ab" : null, Value = x };
                return row?.Text?.Length ?? 0;
            }
            public static int Addressed(int x)
            {
                var row = x < 0 ? null : new Row { Value = x };
                var saved = row;
                if (x != 1) Replace(ref row);
                return (saved?.Value ?? -2) + (row?.Value ?? -1);
            }
            public static int Nested(int x)
            {
                var row = x < 0 ? null : new Row { Child = x == 0 ? null : new Row { Value = x } };
                return row?.Child?.Value ?? -1;
            }
            public static int Required(int x)
            {
                var row = x < 0 ? null : new Row { Child = x == 0 ? null : new Row { Value = x } };
                try { return row?.Child.Value ?? -1; }
                catch (NullReferenceException) { return -2; }
            }
            public static int DifferentDefaults(int x)
            {
                var row = x < 0 ? null : new Row { Child = x == 0 ? null : new Row { Value = x } };
                return row == null ? -1 : row.Child?.Value ?? -2;
            }
            public static int Loop(int x)
            {
                int total = 0;
                for (int i = 0; i < 4; i++)
                {
                    var row = (x + i & 1) == 0 ? new Row { Value = i } : null;
                    total = total * 10 + (row?.Value ?? 9);
                }
                return total;
            }
            public static int Literal(int x)
            {
                int offset = 0;
                try
                {
                    var v = checked(x + 2);
                    return v * 101 + v * 7 + offset * 17 + x;
                }
                catch (OverflowException) { return x + offset; }
            }
            public static int Mutable(int x)
            {
                int offset = 0;
                try
                {
                    if (x > 0) Increase(ref offset);
                    return checked(x + 2) + offset;
                }
                catch (OverflowException) { return x - offset; }
            }
        }
        """, [-4, -1, 0, 1, 2, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Empty(Calls(methods["Cast"], "IsInstance"));
            Assert.Empty(Calls(methods["Cast"], "EnsureNotNull"));
            Assert.Single(Calls(methods["Different"], "IsInstance"));
            Assert.Single(Nodes(methods["Joined"]).OfType<ChainExpression>());
            Assert.Empty(Calls(methods["Joined"], "EnsureNotNull"));
            Assert.Empty(Calls(methods["Nested"], "EnsureNotNull"));
            var chain = Assert.Single(Nodes(methods["Nested"]).OfType<ChainExpression>());
            Assert.Equal(2, Nodes(chain).OfType<MemberExpression>().Count(m => m.Optional));
            Assert.Single(Calls(methods["Required"], "EnsureNotNull"));
            Assert.DoesNotContain(Nodes(methods["Literal"]), n => n is VariableDeclarator
                { Init: NumericLiteral { Value: 0 } });
        });
}
