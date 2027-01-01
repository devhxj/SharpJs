using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class VectorBoundsTests : TranslationTest
{
    [Fact]
    public async Task ValidatedViewsPreserveSignedReadsAndTheValueOfUpdates()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Guarded(int[] a, int i)
                {
                    if ((uint)i >= (uint)a.Length) return -1;
                    a[i]++;
                    return a[i];
                }
                public static int Old(int[] a, int i) => a[i]++;
                public static int Next(int[] a, int i) => ++a[i];
                public static int High(uint[] a, int i) => (int)a[i]++;
                public static long Signed(long[] a) => a.Length > 0 ? a[0] : 0L;
                public static long Unsigned(ulong[] a) => a.Length > 0 ? (long)a[0] : 0L;
                public static long Logical(ulong[] a, int i)
                {
                    if ((uint)i >= (uint)a.Length) return 0L;
                    a[i] >>= 1;
                    return (long)a[i];
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "probe.js"));
        Assert.IsType<MemberExpression>(Nodes(methods["Guarded"]).OfType<ReturnStatement>().Last().Argument);
        Assert.False(Assert.IsType<UpdateExpression>(
            Assert.Single(Nodes(methods["Old"]).OfType<ReturnStatement>()).Argument).Prefix);
        Assert.Empty(MemberCalls(methods["Signed"], "asIntN"));
        Assert.Single(MemberCalls(methods["Unsigned"], "asIntN"));
        Assert.Empty(MemberCalls(methods["Logical"], "asUintN"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                const a = Int32Array.of(2147483647, 2147483647, 2147483647);
                assert.equal(p.Guarded(a, 0), -2147483648);
                assert.equal(p.Old(a, 1), 2147483647);
                assert.equal(p.Next(a, 2), -2147483648);
                assert.deepEqual([...a], [-2147483648, -2147483648, -2147483648]);
                assert.equal(p.Guarded(a, -1), -1);
                assert.throws(() => p.Old(a, 3), { name: "System.IndexOutOfRangeException" });
                const u = Uint32Array.of(4294967295);
                assert.equal(p.High(u, 0), -1);
                assert.equal(u[0], 0);
                assert.throws(() => p.Guarded(u, 0), { name: "System.InvalidCastException" });
                const wide = BigUint64Array.of(0xffffffffffffffffn);
                assert.equal(p.Signed(BigInt64Array.of(-1n)), -1n);
                assert.equal(p.Unsigned(wide), -1n);
                assert.equal(p.Logical(wide, 0), 0x7fffffffffffffffn);
                assert.equal(wide[0], 0x7fffffffffffffffn);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ExactPatternUsesOnlyUnescapedAllocationLengths()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Probe
            {
                [Snippet("__arg1.buffer.transfer()")] static extern void Detach(int[] a);
                public static int Guard(int x)
                {
                    int[] a = [x, 2, x + 1];
                    if (a is [>= 0, 2, > 1]) return ++x;
                    return x - 1;
                }
                public static int Expression(int x)
                {
                    int[] a = [x, 2, x + 1];
                    return a is [>= 0, 2, > 1] ? x + 1 : -1;
                }
                public static int Short(int x)
                {
                    int[] a = [x, 2];
                    if (a is [>= 0, 2, _]) return ++x;
                    return x - 1;
                }
                public static int Escaped(int x)
                {
                    int[] a = [x, 2, x + 1];
                    Detach(a);
                    return a is [_, _, _] && x >= 0 ? 1 : 0;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "Guard", "Expression" })
        {
            Assert.DoesNotContain(Nodes(methods[name]), n => n is MemberExpression { Property: Identifier { Name: "length" } });
            Assert.Empty(Calls(methods[name], "GetArrayLength"));
        }
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                for (const x of [-1, 0, 1, 2, 2147483647]) {
                  const match = x >= 0 && (x + 1 | 0) > 1;
                  assert.equal(p.Guard(x), match ? x + 1 : x - 1);
                  assert.equal(p.Expression(x), match ? x + 1 : -1);
                  assert.equal(p.Short(x), x - 1);
                  assert.equal(p.Escaped(x), 0);
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task LengthGuardsProveOnlyPositionsInsideTheSameView()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int End(int[] a) => a.Length > 1 ? a[0] + a[^1] : -1;
                public static int Pair(int[] a) => a is [1, 2, ..] ? 1 : 0;
                public static int Last(int[] a) => a is { Length: > 1 } ? a[^2] : -1;
                public static int Mask(int[] a, int i) => a.Length >= 4 ? a[^(1 + (i & 3))] : -1;
                public static int Edge(int[] a, int i) => a.Length == 4 ? a[i & 3] : -1;
                public static int Write(int[] a, int i)
                {
                    if (a.Length < 2) return -1;
                    a[1] += i;
                    return a[1];
                }
                public static int Over(int[] a) => a.Length >= 2 ? a[2] : -1;
                public static int Zero(int[] a, int i) => a.Length >= 4 ? a[^(i & 3)] : -1;
                public static int Other(int[] a, int[] b) => a.Length >= 2 ? a[b.Length - 1] : -1;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "End", "Pair", "Last", "Mask", "Edge", "Write" })
        {
            var method = methods[name];
            Assert.Empty(Calls(method, "GetArrayElement"));
            Assert.Empty(Calls(method, "CheckArrayIndex"));
            Assert.Empty(Calls(method, "SetArrayElement"));
            Assert.Contains(Nodes(method), n => n is MemberExpression { Computed: true });
        }
        Assert.Single(Calls(methods["End"], "EnsureNotNull"));
        foreach (var name in new[] { "Over", "Zero", "Other" })
            Assert.Single(Calls(methods[name], "GetArrayElement"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                const a = Int32Array.of(1, 2, 3, 4);
                for (let n = 0; n <= 4; n++) {
                  const view = a.subarray(0, n);
                  assert.equal(p.End(view), n < 2 ? -1 : 1 + n);
                  assert.equal(p.Pair(view), n < 2 ? 0 : 1);
                  assert.equal(p.Last(view), n < 2 ? -1 : n - 1);
                  for (let i = -3; i <= 4; i++) {
                    assert.equal(p.Mask(view, i), n < 4 ? -1 : 4 - (i & 3));
                    assert.equal(p.Edge(view, i), n < 4 ? -1 : 1 + (i & 3));
                  }
                }
                assert.equal(p.Pair(null), 0);
                assert.equal(p.Last(null), -1);
                assert.throws(() => p.End(null), { name: "System.NullReferenceException" });
                const b = a.subarray(0, 2);
                for (const f of [() => p.Over(b), () => p.Zero(a, 0), () => p.Other(b, a)])
                  assert.throws(f, { name: "System.IndexOutOfRangeException" });
                assert.equal(p.Write(b, 2147483647), -2147483647);
                assert.equal(a[1], -2147483647);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task SuccessfulChecksDominateOnlyStraightLineUsesAndNeverCacheElementValues()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Probe
            {
                [Snippet("__arg1.buffer.transfer()")] static extern void Detach(int[] a);
                static int Change(int[] a) { Detach(a); return 42; }
                public static int Twice(int[] a, int i) => a[i] + a[i];
                public static int Read(int[] a, int i) { int n = a[i]; a[i]++; return n; }
                public static int Reread(int[] a, int i) { a[i]++; return a[i]; }
                public static int Pair(int[] a, int i) { a[i] = a[i] + a[i]; return a[i]; }
                public static int Repeat(int[] a, int i) { a[i] = 9; a[i] += 5; return a[i]; }
                public static int WithCall(int[] a, int i) { int n = a[i]; Detach(a); return n + a[i]; }
                public static int Store(int[] a, int i) { int n = a[i]; a[i] = Change(a); return n; }
                public static int EndCall(int[] a) { if (a.Length < 2) return -1; Detach(a); return a[^2]; }
                public static int Skip(int[] a, int i, bool flag) { int n = flag ? a[i] : 1; return a[i] + n; }
                public static int Next(int[] a, int i) { int n = a[i++]; return a[i] + n; }
                public static int Alter(int[] a, int[] b, int i) { int n = a[i]; a = b; return a[i] + n; }
                public static int Flag(int[] a, bool flag) { int i = flag ? 1 : 0; a[i]++; return a[i]; }
                public static int Old(int[] a, bool flag) { int i = flag ? 1 : 0; return a[i]++; }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "Twice", "Read", "Pair" })
        {
            Assert.Single(Calls(methods[name], "GetArrayElement"));
            Assert.Empty(Calls(methods[name], "CheckArrayIndex"));
            Assert.Empty(Calls(methods[name], "SetArrayElement"));
        }
        Assert.Single(Calls(methods["Reread"], "CheckArrayIndex"));
        Assert.Empty(Calls(methods["Reread"], "GetArrayElement"));
        Assert.Single(Calls(methods["Repeat"], "SetArrayElement"));
        Assert.Empty(Calls(methods["Repeat"], "CheckArrayIndex"));
        Assert.Empty(Calls(methods["Repeat"], "GetArrayElement"));
        Assert.Single(Calls(methods["Store"], "SetArrayElement"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                const a = Int32Array.of(7, 2147483647);
                assert.equal(p.Twice(a, 0), 14);
                assert.equal(p.Read(a, 0), 7);
                assert.equal(p.Reread(a, 1), -2147483648);
                assert.equal(p.Pair(a, 0), 16);
                assert.equal(p.Repeat(a, 1), 14);
                assert.equal(p.Flag(a, true), 15);
                assert.equal(p.Flag(a, false), 17);
                assert.equal(p.Old(a, true), 15);
                assert.equal(p.Old(a, false), 17);
                assert.deepEqual([...a], [18, 16]);
                assert.equal(p.Skip(a, 0, false), 19);
                assert.equal(p.Next(a, 0), 34);
                const empty = new Int32Array(0);
                for (const f of [() => p.WithCall(a.slice(), 1), () => p.Store(a.slice(), 1),
                    () => p.EndCall(a.slice()), () => p.Skip(empty, 0, false), () => p.Next(a, 1),
                    () => p.Alter(a, empty, 0), () => p.Repeat(a, -1), () => p.Reread(a, 2)])
                  assert.throws(f, { name: "System.IndexOutOfRangeException" });
                assert.throws(() => p.Pair(null, 0), { name: "System.NullReferenceException" });
                """);
        }
        finally { dir.Delete(true); }
    }
}
