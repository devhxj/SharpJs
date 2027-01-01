using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>对照可空链的两个消费位置。?? 的左侧允许 undefined，返回值和右侧必须交付 CLR null。</summary>
public sealed class OptionalAccessTests : TranslationTest
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LengthAndCarrierCallsPreserveMissingValuesAndRealFailures(bool maps)
    {
        const string source = """
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Len(string s) => s?.Length ?? -1;
                public static int? Raw(string s) => s?.Length;
                public static int LenOr(string s, string t) => s?.Length ?? t?.Length ?? 9;
                public static int? RawOr(string s, string t) => s?.Length ?? t?.Length;
                public static bool None(string s) => s?.Length == null;
                public static bool Present(string s) => s?.Length != null;
                public static bool Touch(string s, string t)
                {
                    if (s == null) return true;
                    _ = t.Length;
                    return false;
                }
                public static int Combined(string s, string t) => (s ?? t)?.Length ?? -1;
                public static int Vector(int[] values) => values?.Length ?? 42;
                public static int? RawVector(byte[] values) => values?.Length;
                public static int Alternate(string s, string t) => s == null ? -1 : t.Length;
                public static char? Code(string s, int i) => s?[i];
                public static char? Pick(string s, int i) => string.IsNullOrEmpty(s) ? null : s[i];
                public static char? Other(bool first, char? second) => first ? null : second;
                public static uint? Flags(bool keep, int value) => keep ? (uint)value : null;
                public static ulong? Wide(bool keep, long value) => keep ? (ulong)value : null;
                public static string Tail(string s, int i) => s?.Substring(i);
                public static string All(string s) => s?.Substring(0);
                public static int Trimmed(string s) => s?.Trim().Length ?? -1;
                public static bool? Contains(string s) => s?.Contains("a");
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileProgram(dir, source, false, maps);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Equal(maps, result.Files.Any(f => f.RelativePath == "probe.js.map"));
            Assert.Equal(result.Files.ToArray(), CompileProgram(dir, source, false, maps).Files.ToArray());
            var methods = Functions(Parse(result, "probe.js"));
            foreach (var method in methods.Values)
            {
                Assert.Empty(Calls(method, "NullableRead"));
                Assert.DoesNotContain(Nodes(method), n => n is TryStatement);
            }
            foreach (var name in new[] { "Len", "Raw", "Vector", "RawVector", "Combined" })
            {
                Assert.Single(Nodes(methods[name]).OfType<ChainExpression>());
                Assert.Empty(Calls(methods[name], "EnsureNotNull"));
                Assert.DoesNotContain(Nodes(methods[name]), n => n is VariableDeclaration or ConditionalExpression);
            }
            foreach (var name in new[] { "LenOr", "RawOr" })
            {
                Assert.Equal(2, Nodes(methods[name]).OfType<ChainExpression>().Count());
                Assert.DoesNotContain(Nodes(methods[name]), n => n is IfStatement or VariableDeclaration);
            }
            foreach (var name in new[] { "None", "Present" })
                Assert.DoesNotContain(Nodes(methods[name]), n => n is IfStatement or MemberExpression);
            Assert.Single(Calls(methods["Alternate"], "EnsureNotNull"));
            Assert.Single(Calls(methods["Touch"], "EnsureNotNull"));
            foreach (var name in new[] { "Code", "Pick", "Flags", "Wide" })
                Assert.DoesNotContain(Nodes(methods[name]), n => n is ArrowFunctionExpression);
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                for (const keep of [true, false]) {
                  for (const value of [-1, 0, 1]) {
                    assert.equal(p.Flags(keep, value), keep ? value >>> 0 : null);
                    assert.equal(p.Wide(keep, BigInt(value)), keep ? BigInt.asUintN(64, BigInt(value)) : null);
                  }
                  for (const ch of [undefined, null, "\0", "x", "\ud800"])
                    assert.equal(p.Other(keep, ch), keep ? null : ch ?? null);
                }
                const inputs = [undefined, null, "", "a", " ", "\0", "🧭", " a ", "\ud800"];
                for (const s of inputs) {
                  assert.equal(p.Len(s), s?.length ?? -1);
                  assert.equal(p.Raw(s), s?.length ?? null);
                  assert.equal(p.All(s), s ?? null);
                  assert.equal(p.None(s), s == null);
                  assert.equal(p.Present(s), s != null);
                  assert.equal(p.Trimmed(s), s?.trim().length ?? -1);
                  assert.equal(p.Contains(s), s?.includes("a") ?? null);
                  for (const t of inputs) {
                    assert.equal(p.LenOr(s,t), s?.length ?? t?.length ?? 9);
                    assert.equal(p.RawOr(s,t), s?.length ?? t?.length ?? null);
                    assert.equal(p.Combined(s,t), (s ?? t)?.length ?? -1);
                    if (s != null && t == null) {
                      assert.throws(() => p.Alternate(s,t), { name: "System.NullReferenceException" });
                      assert.throws(() => p.Touch(s,t), { name: "System.NullReferenceException" });
                    } else {
                      assert.equal(p.Alternate(s,t), s == null ? -1 : t.length);
                      assert.equal(p.Touch(s,t), s == null);
                    }
                  }
                  for (const i of [-1, 0, 1, 2, 3, 4]) {
                    if (s == null || i >= 0 && i < s.length) assert.equal(p.Code(s,i), s?.[i] ?? null);
                    else assert.throws(() => p.Code(s,i), { name: "System.IndexOutOfRangeException" });
                    if (!s || i >= 0 && i < s.length) assert.equal(p.Pick(s,i), s ? s[i] : null);
                    else assert.throws(() => p.Pick(s,i), { name: "System.IndexOutOfRangeException" });
                    if (s == null || i >= 0 && i <= s.length) assert.equal(p.Tail(s,i), s?.slice(i) ?? null);
                    else assert.throws(() => p.Tail(s,i), { name: "System.ArgumentOutOfRangeException" });
                  }
                }
                for (const a of [undefined, null, new Int32Array(), new Int32Array(3)])
                  assert.equal(p.Vector(a), a?.length ?? 42);
                for (const a of [undefined, null, new Uint8Array(), new Uint8Array(3)])
                  assert.equal(p.RawVector(a), a?.length ?? null);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public Task NestedReceiversKeepRequiredReadsAndDistinctFallbacks() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class Holder
            {
                public string Text;
                public Holder Other;
                public int[] Numbers;
                public string Read(int tag) { trace = trace * 10 + tag; return Text; }
            }
            static int trace;
            static Holder Make(int x)
            {
                trace = trace * 10 + 1;
                return x < 0 ? null : new Holder {
                    Text = x == 0 ? null : x == 1 ? "" : "🧭",
                    Numbers = x == 0 ? null : new int[x % 3],
                    Other = x < 1 ? null : new Holder { Text = x == 1 ? null : x == 2 ? "" : "abc" }
                };
            }
            public static int Deep(int x)
            {
                trace = 0;
                int n = Make(x)?.Other?.Text?.Length ?? -1;
                return trace * 10 + n;
            }
            public static int Count(int x) => Make(x)?.Numbers?.Length ?? -2;
            public static int Read(int x)
            {
                trace = 0;
                int n = Make(x)?.Read(++trace)?.Length ?? -3;
                return trace * 10 + n;
            }
            public static int Required(int x)
            {
                try { return Make(x)?.Text.Length ?? -4; }
                catch (NullReferenceException) { return -5; }
            }
            public static int Distinct(int x)
            {
                var a = Make(x);
                return a == null ? -6 : a.Text?.Length ?? -7;
            }
        }
        """, [-1, 0, 1, 2, 3, 4], module =>
        {
            var methods = Functions(module);
            foreach (var name in new[] { "Deep", "Read", "Count", "Required", "Distinct" })
                Assert.Single(Calls(methods[name], "Make"));
            foreach (var name in new[] { "Deep", "Count" })
            {
                Assert.Single(Nodes(methods[name]).OfType<ChainExpression>());
                Assert.DoesNotContain(Nodes(methods[name]), n => n is IfStatement or ConditionalExpression);
                Assert.Empty(Calls(methods[name], "EnsureNotNull"));
            }
            Assert.Single(Calls(methods["Required"], "EnsureNotNull"));
        });

    [Fact]
    public Task ConditionalOperandsAndFallbacksRunAtTheirOriginalSites() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int trace;
            static string Read(int x) { trace = trace * 10 + 1; return x < 0 ? null : x == 0 ? "" : "🧭ab"; }
            static int Mark(int x) { trace = trace * 10 + 2; return x; }
            static int Missing() { trace = trace * 10 + 3; return 9; }
            static string Fallback(int x)
            {
                trace = trace * 10 + 4;
                if (x == -3) throw new InvalidOperationException();
                return "fallback";
            }
            public static int Merged(int x)
            {
                trace = 0;
                try
                {
                    string value = x < 0 ? Read(x) : Read(x - 1);
                    int length = (value ?? Fallback(x)).Length;
                    return trace * 10 + length;
                }
                catch (InvalidOperationException) { return -trace; }
            }
            public static int Chain(int x)
            {
                trace = 0;
                string value = x < 0 ? null : x == 0 ? "" : "x";
                int length = (value ?? Read(x + 1) ?? Fallback(x + 1)).Length;
                return trace * 10 + length;
            }
            public static int Published(int x)
            {
                trace = 0;
                string value = x < 0 ? null : Read(x);
                try
                {
                    if (value == null)
                    {
                        value = "";
                        value = Fallback(x);
                    }
                    return trace * 10 + value.Length;
                }
                catch (InvalidOperationException) { return value == "" ? -trace : -1; }
            }
            public static int Leading(int x)
            {
                trace = 0;
                int n = Mark(x) + (Read(x)?.Length ?? Missing());
                return trace * 10 + n;
            }
            public static int Both(int x)
            {
                trace = 0;
                int n = Read(x)?.Length ?? Read(x + 1)?.Length ?? Missing();
                return trace * 10 + n;
            }
            public static int Delayed(int x)
            {
                trace = 0;
                int? n = Read(x)?.Length ?? Read(x + 1)?.Length;
                return trace * 10 + (n ?? Missing());
            }
            public static int Tail(int x)
            {
                trace = 0;
                try
                {
                    int n = Read(x)?.Substring(Mark(x)).Length ?? Missing();
                    return trace * 10 + n;
                }
                catch (ArgumentOutOfRangeException) { return -trace; }
            }
            public static int Mutable(int x)
            {
                trace = 0;
                var s = Read(x);
                int n = s?.Substring((s = "").Length).Length ?? Missing();
                return trace * 10 + n;
            }
            sealed class Row { public string Text; }
            public static int Nested(int x)
            {
                Row row = x == -2 ? null : new Row { Text = Read(x) };
                try { return row?.Text.Length ?? -5; }
                catch (NullReferenceException) { return -7; }
            }
        }
        """, [-3, -2, -1, 0, 1, 2, 3, 4, 5], module =>
        {
            var methods = Functions(module);
            Assert.Single(Calls(methods["Leading"], "Read"));
            Assert.Single(Calls(methods["Leading"], "Mark"));
            foreach (var name in new[] { "Merged", "Chain" })
            {
                Assert.Single(Calls(methods[name], "Fallback"));
                Assert.Contains(Nodes(methods[name]), node => node is LogicalExpression
                    { Operator: Acornima.Operator.NullishCoalescing });
            }
            foreach (var name in new[] { "Both", "Delayed" })
            {
                Assert.Equal(2, Calls(methods[name], "Read").Count());
                Assert.Equal(2, Nodes(methods[name]).OfType<ChainExpression>().Count());
                Assert.DoesNotContain(Nodes(methods[name]), n => n is IfStatement);
                Assert.NotNull(Assert.Single(Nodes(methods[name]).OfType<VariableDeclarator>()).Init);
            }
            Assert.Single(Calls(methods["Tail"], "Mark"));
            Assert.Single(Calls(methods["Mutable"], "Read"));
            foreach (var name in new[] { "Leading", "Both", "Tail", "Mutable", "Nested" })
            {
                Assert.Empty(Calls(methods[name], "NullableRead"));
                Assert.DoesNotContain(Nodes(methods[name]), node => node is ArrowFunctionExpression);
            }
        });
}
