using Acornima.Ast;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>同时核对已验证的 UTF-16 读取、原生表达式和必须保留托管异常的相邻路径。</summary>
public sealed class VerifiedTextAccessTests : TranslationTest
{
    [Fact]
    public async Task GuardedReadsUseOneCheckAndIndexCodeUnits()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Count(string s)
                {
                    int total = 0;
                    for (int i = 0; i < s.Length; i++) total += s[i];
                    return total;
                }
                public static int Each(string s)
                {
                    int total = 0;
                    foreach (char c in s) total = total * 31 + c;
                    return total;
                }
                public static int Pick(string s, int i)
                {
                    if ((uint)i >= (uint)s.Length) return -1;
                    return s[i];
                }
                public static int Reverse(string s, int i) => (uint)s.Length > (uint)i ? s[i] : -1;
                public static int LowerFirst(string s, int i) => i >= 0 && i < s.Length ? s[i] : -1;
                public static int UpperFirst(string s, int i) => i < s.Length && i >= 0 ? s[i] : -1;
                public static int Inverted(string s, int i) => s.Length <= i || i < 0 ? -1 : s[i];
                public static int Peek(string s) => string.IsNullOrEmpty(s) ? -1 : s[0];
                public static int Ends(string s) => s.Length > 0 ? s[0] + s[^1] : -1;
                public static int Pair(string s)
                {
                    if (s.Length < 2) return -1;
                    return s[1] + s[^2];
                }
                public static int Twice(string s) => s.Length + s.Length;
                public static int Maybe(string s) => s != null && s.Length > 0 ? s[0] : -1;
                public static int Match(object value) => value is string text && text.Length > 0 ? text[0] : -1;
                public static int Literal(int i) => "ABCD"[i & 3];
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.Files, file => file.RelativePath == "bcl/StringModule.js");
        Assert.Contains(result.MethodTranslations.SelectMany(t => t.Decisions),
            d => d == "ILAst whitelist: instance char System.String::get_Chars(int32)");
        var methods = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "Count", "Each" })
        {
            var loop = Assert.Single(Nodes(methods[name]).OfType<ForStatement>());
            Assert.Single(Calls(methods[name], "EnsureNotNull"));
            Assert.Single(MemberCalls(loop, "charCodeAt"));
            Assert.Single(Nodes(loop).OfType<CallExpression>());
        }
        Assert.Single(Calls(methods["Twice"], "EnsureNotNull"));
        Assert.DoesNotContain(Nodes(methods["Match"]), n => n is SequenceExpression or AssignmentExpression);
        foreach (var name in new[] { "Maybe", "Match", "Literal", "Peek" })
            Assert.Empty(Calls(methods[name], "EnsureNotNull"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                for (const s of ["", "x", "\0abc", "\ud800", "\udfff", "🌊", "A🌊B", "abcdefghi"]) {
                  let sum = 0, hash = 0;
                  for (let i = 0; i < s.length; i++) {
                    sum += s.charCodeAt(i);
                    hash = hash * 31 + s.charCodeAt(i) | 0;
                  }
                  assert.equal(p.Each(s), hash);
                  assert.equal(p.Count(s), sum);
                  assert.equal(p.Twice(s), s.length * 2);
                  assert.equal(p.Ends(s), s.length ? s.charCodeAt(0) + s.charCodeAt(s.length - 1) : -1);
                  assert.equal(p.Pair(s), s.length < 2 ? -1 : s.charCodeAt(1) + s.charCodeAt(s.length - 2));
                  assert.equal(p.Maybe(s), s.length ? s.charCodeAt(0) : -1);
                  assert.equal(p.Match(s), p.Maybe(s));
                  assert.equal(p.Peek(s), p.Maybe(s));
                  for (let i = -1; i <= s.length; i++) {
                    const expected = i >= 0 && i < s.length ? s.charCodeAt(i) : -1;
                    for (const read of [p.Pick, p.Reverse, p.LowerFirst, p.UpperFirst, p.Inverted])
                      assert.equal(read(s, i), expected);
                    assert.equal(p.Literal(i), 65 + (i & 3));
                  }
                }
                for (const s of [null, undefined]) {
                  for (const read of [p.Count, p.Each, p.Twice, p.Ends, p.Pair, p.Pick, p.Reverse])
                    assert.throws(() => read(s, 0), { name: "System.NullReferenceException" });
                  assert.equal(p.Maybe(s), -1);
                  assert.equal(p.Match(s), -1);
                  assert.equal(p.Peek(s), -1);
                  assert.equal(p.LowerFirst(s, -1), -1);
                  assert.throws(() => p.UpperFirst(s, -1), { name: "System.NullReferenceException" });
                }
                assert.equal(p.Match({ length: 1 }), -1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task UnprovenReadsStillThrowAndDoNotShareBoundsAcrossBindings()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Signed(string s, int i) => i < s.Length ? s[i] : -1;
                public static int Different(string s, int i, int j) => j >= 0 && i < s.Length ? s[i] : -1;
                public static int Inclusive(string s, int i) => (uint)i <= (uint)s.Length ? s[i] : -1;
                public static int Weak(string s, int i) => i >= -1 && i < s.Length ? s[i] : -1;
                public static int Other(string s, string t, int i) => (uint)i < (uint)s.Length ? t[i] : -1;
                public static int Past(string s) => s.Length > 0 ? s[^0] : -1;
                public static int Far(string s) => s.Length > 0 ? s[^2] : -1;
                public static int WrongEnd(string s, string t) => s.Length > 0 ? s[t.Length - 1] : -1;
                public static int WrongBranch(string s) => s.Length > 0 ? -1 : s[0];
                public static int Changed(string s, string t, int i)
                {
                    if ((uint)i >= (uint)s.Length) return -1;
                    s = t;
                    return s[i];
                }
                public static int Offset(string s, int i)
                {
                    if ((uint)i >= (uint)s.Length) return -1;
                    i++;
                    return s[i];
                }
                public static int WrongStep(string s)
                {
                    int sum = 0;
                    for (int i = 0; i < s.Length; i--) sum += s[i];
                    return sum;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "probe.js");
        var read = ImportedName(module, "./bcl/StringModule.js",
            JsNaming.HashName("instance char System.String::get_Chars(int32)"));
        foreach (var method in Functions(module).Values)
            Assert.Single(Calls(method, read));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                for (const read of [() => p.Signed("x", -1), () => p.Other("x", "", 0), () => p.Past("x"),
                    () => p.Different("x", -1, 0), () => p.Inclusive("x", 1), () => p.Weak("x", -1),
                    () => p.Far("x"), () => p.WrongEnd("x", "abc"), () => p.WrongBranch(""),
                    () => p.Changed("x", "", 0), () => p.Offset("x", 0), () => p.WrongStep("x")])
                  assert.throws(read, { name: "System.IndexOutOfRangeException" });
                assert.throws(() => p.Other("x", null, 0), { name: "System.NullReferenceException" });
                assert.equal(p.Other("", null, 0), -1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ProvenSlicesUseHalfOpenIntervalsAndKeepNullChecks(bool maps)
    {
        const string source = """
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static bool Empty(string s) => string.IsNullOrEmpty(s);
                public static bool Different(string a, string b) => a != b;
                public static string Full(string s) => s[..s.Length];
                public static string Suffix(string s) => s.Substring(0);
                public static string End(string s) => s[s.Length..];
                public static string Last(string s) => s.Length > 0 ? s[^1..] : null;
                public static string Skip(string s) => string.IsNullOrEmpty(s) ? "" : s[1..];
                public static string Middle(string s) => s.Length >= 3 ? s.Substring(1, 2) : "";
                public static string At(string s, int i) => (uint)i <= (uint)s.Length ? s[i..] : null;
                public static string After(string s, int i) => i >= 0 && s.Length >= i ? s[i..] : null;
                public static string Prefix(string s, int i) => s.Length >= 3 ? s[..(i & 3)] : null;
                public static int Size(string s, int i) => s.Length >= 4 ? s.Substring(1, i & 3).Length : -1;
                public static int Tail(int i) => "abcde"[(i & 3)..].Length;
                public static int LastSize(string s) => s.Length > 0 ? s[^1..].Length : -1;
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileProgram(dir, source, false, maps);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Equal(result.Files.ToArray(), CompileProgram(dir, source, false, maps).Files.ToArray());
            Assert.Equal(maps, result.Files.Any(file => file.RelativePath == "probe.js.map"));
            Assert.DoesNotContain(result.Files, file => file.RelativePath == "bcl/StringModule.js");
            var decisions = result.MethodTranslations.SelectMany(t => t.Decisions).ToHashSet();
            foreach (var signature in new[] { "instance string System.String::Substring(int32)",
                "instance string System.String::Substring(int32, int32)", "bool System.String::IsNullOrEmpty(string)",
                "bool System.String::op_Inequality(string, string)" })
                Assert.Contains("ILAst whitelist: " + signature, decisions);
            var methods = Functions(Parse(result, "probe.js"));
            foreach (var name in new[] { "Full", "Suffix", "End", "Size", "Tail", "LastSize" })
                Assert.Empty(MemberCalls(methods[name], "slice"));
            foreach (var name in new[] { "Last", "Skip", "Middle", "At", "After", "Prefix" })
                Assert.Single(MemberCalls(methods[name], "slice"));
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                const inputs = [null, undefined, "", "0", "\0", "a\ud800", "🌊a", "A🌊B", "abcdef"];
                for (const s of inputs) {
                  for (const t of inputs) assert.equal(p.Different(s,t), (s ?? null) !== (t ?? null));
                  assert.equal(p.Empty(s), !s);
                  assert.equal(p.Skip(s), s ? s.slice(1) : "");
                  if (s == null) {
                    for (const read of [p.Full, p.Suffix, p.End, p.Last, p.Middle, p.At, p.LastSize])
                      assert.throws(() => read(s, 0), { name: "System.NullReferenceException" });
                    assert.equal(p.After(s, -1), null);
                    continue;
                  }
                  assert.equal(p.Full(s), s);
                  assert.equal(p.Suffix(s), s);
                  assert.equal(p.End(s), "");
                  assert.equal(p.Last(s), s ? s.slice(-1) : null);
                  assert.equal(p.LastSize(s), s ? 1 : -1);
                  assert.equal(p.Middle(s), s.length >= 3 ? s.slice(1, 3) : "");
                  for (let i = -1; i <= s.length + 1; i++) {
                    const suffix = i >= 0 && i <= s.length ? s.slice(i) : null;
                    assert.equal(p.At(s, i), suffix);
                    assert.equal(p.After(s, i), suffix);
                    assert.equal(p.Prefix(s, i), s.length >= 3 ? s.slice(0, i & 3) : null);
                    assert.equal(p.Size(s, i), s.length >= 4 ? i & 3 : -1);
                    assert.equal(p.Tail(i), 5 - (i & 3));
                  }
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task TestForTextRequiresTheSameBindingAndPreservesBooleanResults()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static bool HasText(string s) => s != null && s.Length != 0;
                public static bool HasNone(string s) => s == null || s.Length == 0;
                public static bool Positive(string s) => s is { Length: > 0 };
                public static int Code(string s) => s != null && s.Length >= 1 ? 1 : 0;
                public static int Pattern(string s) => s is ['a', ..] ? s[^1] : -1;
                public static bool Single(string s) => s is { Length: 1 };
                public static bool Empty(string s) => s != null && s.Length == 0;
                public static bool Other(string s, string t) => s != null && t.Length > 0;
                public static bool Long(string s) => s != null && s.Length >= 2;
                public static int Matched(object value) => value is string { Length: >= 1 } text ? text[0] : -1;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "HasText", "HasNone", "Positive", "Code", "Matched" })
            Assert.DoesNotContain(Nodes(methods[name]), n => n is MemberExpression { Property: Identifier { Name: "length" } });
        Assert.Single(Calls(methods["Matched"], "IsInstance"));
        Assert.Single(Calls(methods["Other"], "EnsureNotNull"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                for (const s of [null, undefined, "", "0", "\0", "a", "ab", "b", "\ud800", "a🌊"]) {
                  for (const f of [p.HasText, p.Positive]) assert.equal(f(s), Boolean(s));
                  assert.equal(p.HasNone(s), !s);
                  assert.equal(p.Code(s), s ? 1 : 0);
                  assert.equal(p.Pattern(s), s?.[0] === "a" ? s.charCodeAt(s.length - 1) : -1);
                  assert.equal(p.Empty(s), s === "");
                  assert.equal(p.Single(s), s?.length === 1);
                  assert.equal(p.Long(s), s?.length >= 2);
                  assert.equal(p.Other(s, "y"), s != null);
                  assert.equal(p.Matched(s), s ? s.charCodeAt(0) : -1);
                }
                assert.throws(() => p.Other("", null), { name: "System.NullReferenceException" });
                assert.equal(p.Other(null, null), false);
                for (const v of [true, 1, ["abc"], { length: 3 }, new String("abc")])
                  assert.equal(p.Matched(v), -1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public Task TypeTestsAcrossConditionalInputsKeepUnknownArmsAndEvaluateOnce() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            sealed class First { public int X; }
            sealed class Second { }
            static int calls;
            static bool Choose(int x) { calls++; return x >= 0; }
            public static int Known(int x)
            {
                calls = 0;
                object value = Choose(x) ? (x == 0 ? "" : "aa") : null;
                return (value is string s && s.Length > 0 ? s[0] : -1) + calls;
            }
            public static int Unknown(int x)
            {
                object value = x < 0 ? null : x == 0 ? new Second() : "ab";
                return value is string s && s.Length > 0 ? s[0] : -1;
            }
            public static int Named(int x)
            {
                object value = x < 0 ? null : new First { X = x };
                return value is First item ? item.X : -1;
            }
            public static int Other(int x)
            {
                object value = x < 0 ? new Second() : new First { X = x };
                return value is First item ? item.X : -1;
            }
        }
        """, [-2, -1, 0, 1, 2], module =>
        {
            var methods = Functions(module);
            Assert.Single(Calls(methods["Known"], "Choose"));
            foreach (var name in new[] { "Known", "Named" })
                Assert.Empty(Calls(methods[name], "IsInstance"));
            foreach (var name in new[] { "Unknown", "Other" })
                Assert.Single(Calls(methods[name], "IsInstance"));
        });

    [Fact]
    public Task SliceArgumentsRunOnceInOrderIncludingThrowingPaths() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int trace;
            static string Read(int x) { trace = trace * 10 + 1; return x < 0 ? null : "🌊ab"; }
            static int Mark(int n, int x) { trace = trace * 10 + n; return x; }
            public static int Order(int x)
            {
                trace = 0;
                try { int size = Read(x).Substring(Mark(2, x), Mark(3, 2)).Length; return trace * 10 + size; }
                catch (NullReferenceException) { return -trace; }
                catch (ArgumentOutOfRangeException) { return -trace - 1000; }
            }
            public static int Count(int x)
            {
                trace = 0;
                int n = "abcde".Substring(1, Mark(3, x) & 3).Length;
                return trace * 10 + n;
            }
            public static int Start(int x)
            {
                trace = 0;
                int n = "abcde"[(Mark(2, x) & 3)..].Length;
                return trace * 10 + n;
            }
            public static int UncheckedReceiver(int x)
            {
                trace = 0;
                try { int n = Read(x).Substring(0).Length; return trace * 10 + n; }
                catch (NullReferenceException) { return -trace; }
            }
            public static int Changed(int x)
            {
                var s = "abcd";
                if ((uint)x > (uint)s.Length) return -1;
                s = "";
                try { return s[x..].Length; } catch (ArgumentOutOfRangeException) { return -2; }
            }
            public static int TooLong(int x)
            {
                try { return "AB".Substring(0, x & 3).Length; }
                catch (ArgumentOutOfRangeException) { return -3; }
            }
        }
        """, [int.MinValue, -1, 0, 1, 2, 3, 4, 5, int.MaxValue], module =>
        {
            var methods = Functions(module);
            Assert.Equal(2, Calls(methods["Order"], "Mark").Count());
            Assert.Single(Calls(methods["Order"], "Read"));
            Assert.Single(Calls(methods["UncheckedReceiver"], "Read"));
            foreach (var name in new[] { "Start", "Count" })
            {
                Assert.Single(Calls(methods[name], "Mark"));
                Assert.Empty(MemberCalls(methods[name], "slice"));
            }
        });

    [Fact]
    public Task ShortCircuitFailuresAndReceiverOrderMatchCoreClr() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int trace;
            static string Read(int x) { trace = trace * 10 + 1; return x < 0 ? null : x == 0 ? "" : "🌊a"; }
            static int Mark(int x) { trace = trace * 10 + 2; return x; }
            public static int Ordered(int x)
            {
                trace = 0;
                try { int code = Read(x)[Mark(x - 1)]; return trace * 100000 + code; }
                catch (NullReferenceException) { return -trace; }
                catch (IndexOutOfRangeException) { return -trace - 100; }
            }
            public static int Short(int x)
            {
                trace = 0;
                var s = Read(x);
                if (x >= 0 && s.Length > 1) return s[^1];
                try { return s.Length; } catch (NullReferenceException) { return 42; }
            }
            public static int Retry(int x)
            {
                trace = 0;
                var s = Read(x);
                try { return s[0] + s.Length; }
                catch (IndexOutOfRangeException) { return 9; }
                catch (NullReferenceException)
                {
                    try { return s.Length; } catch (NullReferenceException) { return 17; }
                }
            }
            public static int Pattern(int x)
            {
                trace = 0;
                object input = Read(x);
                int code = input is string text && text.Length >= 2 ? text[1] : -1;
                return code + trace;
            }
        }
        """, [-2, -1, 0, 1, 2, 3, 4], module =>
        {
            var methods = Functions(module);
            Assert.Single(Calls(methods["Ordered"], "Read"));
            Assert.Single(Calls(methods["Ordered"], "Mark"));
            Assert.Single(MemberCalls(methods["Pattern"], "charCodeAt"));
            Assert.Single(Calls(methods["Pattern"], "Read"));
        });
}
