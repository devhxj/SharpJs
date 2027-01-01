using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class VectorAddressTests : TranslationTest
{
    [Fact]
    public async Task OnlyValidGuardsRemoveChecksAndTheLoopStillReadsTheCurrentLength()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Probe
            {
                [Snippet("__arg1.buffer.transfer()")] static extern void Detach(int[] values);
                static bool Transfer(int[] values) { Detach(values); return true; }
                public static int Sum(int[] values)
                {
                    int total = 0;
                    for (int i = 0; i < values.Length; i++) total += values[i];
                    return total;
                }
                public static void Update(int[] values)
                {
                    for (int i = 0; i < values.Length; i++) values[i] += i;
                }
                public static void Fill(byte[] values)
                {
                    for (int i = 0; i < values.Length; i++) values[i] = (byte)(i + 255);
                }
                public static int Pick(int[] a, int i)
                {
                    if ((uint)i >= (uint)a.Length) return -100;
                    return ++a[i];
                }
                public static int Reversed(int[] a, int i) => (uint)a.Length > (uint)i ? a[i] : -100;
                public static int Both(int[] a, int i) => i >= 0 && i < a.Length ? a[i] : -100;
                public static int UpperFirst(int[] a, int i) => i >= a.Length || i < 0 ? -100 : a[i];
                public static int OtherIndex(int[] a, int i, int j) => j >= 0 && i < a.Length ? a[i] : -100;
                public static int Inclusive(int[] a, int i) => (uint)i <= (uint)a.Length ? a[i] : -100;
                public static int Signed(int[] a, int i) => i < a.Length ? a[i] : -100;
                public static int Other(int[] a, int[] b, int i) => (uint)i < (uint)a.Length ? b[i] : -100;
                public static int Offset(int[] a, int i) => (uint)i < (uint)a.Length ? a[i + 1] : -100;
                public static int Changed(int[] a, int[] b, int i)
                {
                    if ((uint)i >= (uint)a.Length) return -100;
                    a = b;
                    return a[i];
                }
                public static int Reassigned(int[] a, int i)
                {
                    if ((uint)i >= (uint)a.Length) return -100;
                    i++;
                    return a[i];
                }
                public static int Test(int[] a, int i) =>
                    (uint)i < (uint)a.Length && Transfer(a) ? a[i] : -100;
                public static int Body(int[] a, int i)
                {
                    if ((uint)i >= (uint)a.Length) return -100;
                    Detach(a);
                    return ++a[i];
                }
                public static int Loop(int[] values)
                {
                    int total = 0;
                    for (int i = 0; i < values.Length; i++)
                    {
                        total += values[i];
                        Detach(values);
                    }
                    return total;
                }
                public static int WrongStart(int[] values)
                {
                    int total = 0;
                    for (int i = -1; i < values.Length; i++) total += values[i];
                    return total;
                }
                public static int WrongStep(int[] values)
                {
                    int total = 0;
                    for (int i = 0; i < values.Length; i--) total += values[i];
                    return total;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "Update", "Sum", "Fill" })
        {
            var method = methods[name];
            var loop = Assert.Single(Nodes(method).OfType<ForStatement>());
            Assert.Single(Calls(method, "EnsureNotNull"));
            Assert.Empty(Nodes(loop).OfType<CallExpression>());
            Assert.Contains(Nodes(loop), n => n is MemberExpression { Computed: true });
        }
        Assert.Empty(Calls(methods["Pick"], "CheckArrayIndex"));
        foreach (var name in new[] { "Reversed", "Both", "UpperFirst" })
            Assert.Empty(Calls(methods[name], "GetArrayElement"));
        foreach (var name in new[] { "Signed", "OtherIndex", "Inclusive", "Other", "Offset", "Changed",
            "Reassigned", "Test", "WrongStart", "WrongStep" })
            Assert.Single(Calls(methods[name], "GetArrayElement"));
        Assert.Single(Calls(methods["Body"], "CheckArrayIndex"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                const a = Int32Array.of(7, -1, 2147483647);
                const empty = new Int32Array(0);
                a[Symbol.iterator] = () => { throw Error("must index the view"); };
                assert.equal(p.Sum(a), -2147483643);
                assert.equal(p.Sum(empty), 0);
                assert.throws(() => p.Sum(null), { name: "System.NullReferenceException" });
                assert.equal(p.Pick(a, -1), -100);
                assert.equal(p.Pick(a, 2), -2147483648);
                assert.equal(p.Reversed(a, 2), -2147483648);
                assert.equal(p.Reversed(a, 3), -100);
                for (const read of [p.Both, p.UpperFirst]) {
                  for (let i = -1; i <= a.length; i++) assert.equal(read(a, i), a[i] ?? -100);
                }
                assert.equal(p.Both(null, -1), -100);
                assert.throws(() => p.UpperFirst(null, -1), { name: "System.NullReferenceException" });
                p.Update(a);
                assert.deepEqual([a[0], a[1], a[2]], [7, 0, -2147483646]);
                const bytes = new Uint8Array(3);
                p.Fill(bytes);
                assert.deepEqual([...bytes], [255, 0, 1]);
                for (const fn of [() => p.Signed(a, -1), () => p.OtherIndex(a, -1, 0), () => p.Inclusive(a, 3),
                    () => p.Other(a, empty, 0), () => p.Offset(a, 2),
                    () => p.Changed(a, empty, 0), () => p.Reassigned(a, 2), () => p.Test(Int32Array.of(4), 0),
                    () => p.Body(Int32Array.of(4), 0), () => p.WrongStart(a), () => p.WrongStep(a)])
                    assert.throws(fn, { name: "System.IndexOutOfRangeException" });
                assert.equal(p.Loop(Int32Array.of(9, 10)), 9);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public Task TakeTheAddressOnceBeforeTheRightOperandAndReadTheLiveElement() => CompareExports("""
        using System;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int trace;
            static int Mark(int digit, int value) { trace = trace * 10 + digit; return value; }
            static int[] Choose(int[] a) { Mark(1, 0); return a; }
            static int Change(ref int[] a, int x) { a = [7]; return x; }
            public static int Order(int x)
            {
                trace = 0;
                int[] a = [10, 20];
                try { Choose(a)[Mark(2, x)] += Mark(3, x); }
                catch (IndexOutOfRangeException) { return trace; }
                return trace * 100 + a[x];
            }
            public static int Null(int x)
            {
                trace = 0;
                try { Choose(null!)[Mark(2, x)] += Mark(3, x); }
                catch (NullReferenceException) { return trace; }
                return -1;
            }
            public static int Receiver(int x)
            {
                int[] a = [x];
                var original = a;
                a[0] += Change(ref a, x);
                return original[0] * 10 + a[0];
            }
            public static int Index(int x)
            {
                var a = new[] { x, x + 1 };
                int i = x & 1;
                ref int cell = ref a[i];
                i ^= 1;
                cell += a[i];
                return a[0] * 10 + a[1];
            }
            public static int Alias(int x)
            {
                int[] a = [x, x + 1];
                ref int cell = ref a[x & 1];
                cell++;
                a[1] *= 2;
                cell += a[0]++;
                return cell * 11 + a[0];
            }
            public static int Bounds(int x)
            {
                trace = 0;
                int[] a = [21, 42];
                try
                {
                    ref int cell = ref a[x];
                    cell = Mark(3, x);
                    return trace + cell;
                }
                catch (IndexOutOfRangeException) { return trace + 7; }
            }
        }
        """, [int.MinValue, -1, 0, 1, 2, 3, int.MaxValue], module =>
        {
            var methods = Functions(module);
            foreach (var name in new[] { "Order", "Null" })
            {
                var method = methods[name];
                Assert.Single(Calls(method, "Choose"));
                Assert.Equal(2, Calls(method, "Mark").Count());
                Assert.Single(Calls(method, "CheckArrayIndex"));
                Assert.Empty(Calls(method, "GetArrayElementReference"));
            }
            Assert.Empty(Calls(methods["Alias"], "GetArrayElementReference"));
        });

    [Fact]
    public async Task UpdatesPreserveTheStackValueAndActualTypedArrayWrite()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Next(int[] a, int i) => ++a[i];
                public static int Prev(int[] a, int i) => a[i]--;
                public static int Checked(int[] a, int i) => checked(++a[i]);
                public static int Small(byte[] a, int i) => ++a[i];
                public static int Before(short[] a, int i) => a[i]++;
                public static float Single(float[] a, int i) => a[i]++;
                public static double Double(double[] a, int i) => a[i]--;
                public static uint Multiply(uint[] a, int i, uint n) => a[i] *= n;
                public static long Wide(long[] a, int i) => ++a[i];
                public static ulong High(ulong[] a, int i) => a[i]++;
                public static ulong Shift(ulong[] a, int i) => a[i] >>= 1;
                public static ulong Mask(ulong[] a, int i, int bit) => a[i] |= 1UL << bit;
                public static int Twice(int[] a, int i) => a[i]++ + a[i]++;
                public static int ReadThenUpdate(int[] a, int i)
                {
                    int saved = a[i];
                    a[i]++;
                    return saved;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "Next", "Prev", "Checked", "Wide", "High", "Mask" })
        {
            Assert.Empty(Calls(methods[name], "GetArrayElementReference"));
            Assert.Single(Calls(methods[name], "CheckArrayIndex"));
            Assert.Empty(Nodes(methods[name]).OfType<VariableDeclarator>());
        }
        var prefix = Assert.Single(Nodes(methods["Next"]).OfType<UpdateExpression>());
        Assert.True(prefix.Prefix);
        var suffix = Assert.Single(Nodes(methods["Prev"]).OfType<UpdateExpression>());
        Assert.False(suffix.Prefix);
        Assert.Equal(Operator.Decrement, suffix.Operator);
        Assert.Single(Calls(methods["Checked"], "AddCheckedInt32"));
        Assert.Empty(Nodes(methods["Checked"]).OfType<UpdateExpression>());
        Assert.Equal(2, Nodes(methods["Twice"]).OfType<UpdateExpression>().Count());
        Assert.Single(Calls(methods["ReadThenUpdate"], "GetArrayElement"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                import { runInNewContext } from "node:vm";
                const a = new Int32Array(new SharedArrayBuffer(16), 4, 2);
                a.set([2147483647, 41]);
                assert.equal(p.Next(a, 0), -2147483648);
                assert.equal(a[0], -2147483648);
                assert.equal(p.Prev(a, 0), -2147483648);
                assert.equal(a[0], 2147483647);
                assert.throws(() => p.Checked(a, 0), { name: "System.OverflowException" });
                assert.deepEqual([...a], [2147483647, 41]);
                assert.throws(() => p.Next(a, -1), { name: "System.IndexOutOfRangeException" });
                assert.throws(() => p.Prev(a, 2), { name: "System.IndexOutOfRangeException" });
                assert.throws(() => p.Next(null, 0), { name: "System.NullReferenceException" });
                assert.equal(p.Twice(a, 1), 83);
                assert.equal(p.ReadThenUpdate(a, 1), 43);
                assert.equal(a[1], 44);
                const bytes = runInNewContext("Uint8Array.of(255)");
                assert.equal(p.Small(bytes, 0), 0);
                assert.equal(bytes[0], 0);
                const shorts = Int16Array.of(32767);
                assert.equal(p.Before(shorts, 0), 32767);
                assert.equal(shorts[0], -32768);
                const single = Float32Array.of(16777216);
                assert.equal(p.Single(single, 0), 16777216);
                assert.equal(single[0], 16777216);
                const doubles = Float64Array.of(-0);
                assert.equal(p.Double(doubles, 0), -0);
                assert.equal(doubles[0], -1);
                const words = Uint32Array.of(0xffffffff);
                assert.equal(p.Multiply(words, 0, 0xffffffff), 1);
                assert.equal(words[0], 1);
                const big = BigInt64Array.of(0x7fffffffffffffffn);
                assert.equal(p.Wide(big, 0), -0x8000000000000000n);
                assert.equal(big[0], -0x8000000000000000n);
                const bits = BigUint64Array.of(0xffffffffffffffffn);
                assert.equal(p.High(bits, 0), 0xffffffffffffffffn);
                assert.equal(bits[0], 0n);
                assert.equal(p.Mask(bits, 0, -1), 1n << 63n);
                assert.equal(p.Shift(bits, 0), 1n << 62n);
                assert.equal(bits[0], 1n << 62n);
                """);
        }
        finally { dir.Delete(true); }
    }
}
