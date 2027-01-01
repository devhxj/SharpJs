using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>验证 CIL 栈、TypedArray 和 JS 调用方对同一位模式各自约定的表示。</summary>
public sealed class ScalarBoundaryTests : TranslationTest
{
    [Fact]
    public async Task FirstBitOperationConsumesTheIntegerInputOnce()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                static int count;
                static int Mark() => ++count;
                public static int Count() => count;
                public static int Low(int x) => x & 255;
                public static int Identity(int x) => x;
                public static int Signed(uint x) => unchecked((int)x);
                public static long SignedWide(ulong x) => unchecked((long)x);
                public static float Single(float x) => x;
                public static double Widen(float x) => x;
                public static byte Octet(int x) => (byte)x;
                public static uint Word(int x) => unchecked((uint)x);
                public static ulong Echo(ulong x) => x;
                public static int Narrow(ulong x) => unchecked((int)x);
                public static bool Test(ulong bits, int bit) => (bits & 1UL << bit) != 0;
                public static int Shift(int x, int n) => x >> n;
                public static int Limited(int x, int n) => x << (n & 7);
                public static int CharShift(char x, int n) => x << n;
                public static ulong Wide(ulong x) => x >> 1;
                public static int Invert(int x) => ~x;
                public static int Twice(int x) => (x & 3) + (x >> 4);
                public static int Earlier(int x) => Mark() + (x & 15);
                public static int Skipped(bool skip, int x) => skip ? 1 : x & 15;
                public static int Pair(int x, int y) => (x & 15) + (y & 31);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "Low", "Octet", "Word", "Echo", "Narrow", "Identity", "Signed",
            "SignedWide", "Single", "Widen" })
            Assert.IsType<ReturnStatement>(Assert.Single(methods[name].Body.Body));
        Assert.Single(MemberCalls(methods["Single"], "fround"));
        Assert.Single(MemberCalls(methods["Widen"], "fround"));
        Assert.Single(MemberCalls(methods["SignedWide"], "asIntN"));
        foreach (var name in new[] { "Shift", "Limited", "Test" })
            Assert.Single(Nodes(methods[name]).OfType<AssignmentExpression>());
        Assert.Single(MemberCalls(methods["Echo"], "asUintN"));
        Assert.Single(MemberCalls(methods["Narrow"], "asIntN"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                for (const x of [-2147483649, -1.75, -0, 1, 2147483648, 4294967297, NaN, Infinity, "31"]) {
                    assert.equal(p.Low(x), x & 255);
                    assert.equal(p.Identity(x), x | 0);
                    assert.equal(p.Signed(x), x | 0);
                    assert.equal(p.Single(x), Math.fround(x));
                    assert.equal(p.Widen(x), Math.fround(x));
                    assert.equal(p.Octet(x), x & 255);
                    assert.equal(p.Word(x), x >>> 0);
                    assert.equal(p.Test(1n << 63n, x), (x & 63) === 63);
                    assert.equal(p.Shift(-42, x), -42 >> x);
                    assert.equal(p.Limited(5, x), 5 << (x & 7));
                }
                for (const x of [-1n, 0n, 1n << 63n, (1n << 80n) + 7n]) {
                    assert.equal(p.Echo(x), BigInt.asUintN(64, x));
                    assert.equal(p.SignedWide(x), BigInt.asIntN(64, x));
                    assert.equal(p.Narrow(x), Number(BigInt.asIntN(32, x)));
                    assert.equal(p.Wide(x), BigInt.asUintN(64, x) >> 1n);
                }
                assert.throws(() => p.Low(1n), TypeError);
                assert.throws(() => p.SignedWide(1), TypeError);
                assert.throws(() => p.Identity(1n), TypeError);
                assert.throws(() => p.Single(1n), TypeError);
                assert.throws(() => p.Invert(1n), TypeError);
                assert.throws(() => p.Echo(1), TypeError);
                assert.throws(() => p.Narrow(1), TypeError);
                assert.throws(() => p.Shift(1n, 2n), TypeError);
                assert.throws(() => p.CharShift(1n, 2n), TypeError);
                assert.throws(() => p.Earlier(1n), TypeError);
                assert.equal(p.Count(), 0);
                assert.throws(() => p.Skipped(true, 1n), TypeError);
                const order = [];
                const input = n => ({ valueOf() { order.push(n); return n; } });
                assert.equal(p.Twice(input(34)), 4);
                assert.equal(p.Pair(input(17), input(34)), 3);
                assert.equal(p.Shift(input(9), input(2)), 2);
                assert.deepEqual(order, [34, 17, 34, 9, 2]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task Int32CopiesAreNumbersAndOnlyTheVectorSharesStorage()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static int Next(int value) => unchecked(value + 1);
                public static int[] Wrap(int value) => [value];
                public static int Prefix(int[] cells) => unchecked(++cells[0]);
                public static int Postfix(int[] cells) => unchecked(cells[0]++);
                public static int Checked(int[] cells) => checked(++cells[0]);
                public static int Increment(int[] cells)
                {
                    int saved = cells[0];
                    ref int first = ref cells[0];
                    first = unchecked(first + 1);
                    return saved;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("Next(value: number): number;", dts);
        Assert.Contains("Wrap(value: number): Int32Array;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Next, Wrap, Prefix, Postfix, Checked, Increment } from "./probe.js";
                const max = 2147483647;
                const cells = Wrap(max);
                assert.ok(cells instanceof Int32Array);
                const before = Increment(cells);
                assert.equal(typeof before, "number");
                assert.equal(before, max);
                assert.equal(cells[0], -2147483648);
                assert.equal(Next(before), cells[0]);
                assert.equal(Next(cells[0]), -2147483647);
                assert.equal(cells[0], -2147483648);

                // TypedArray 的子类可以作为共享的 int[] 槽。valueOf 只参与 JS 的数值转换，
                // 不能改变 + 的结果类型，也不能把对象赋值变成 C# 的值复制。
                class Cell extends Int32Array {
                    constructor(value) { super([value]); }
                    valueOf() { return this[0]; }
                }
                const cell = new Cell(max);
                const alias = cell;
                assert.equal(cell + 1, 2147483648);
                assert.notEqual(cell, new Cell(max));
                assert.equal(Increment(cell), max);
                assert.equal(alias[0], -2147483648);
                // JS 前缀表达式先产生未截断的 number，视图仅截断写入的副本。
                // C# 前缀返回的是已经回绕的 int，checked 失败时不能改写原槽。
                cell[0] = max;
                assert.equal(++cell[0], 2147483648);
                assert.equal(alias[0], -2147483648);
                cell[0] = max;
                assert.throws(() => Checked(cell), { name: "System.OverflowException" });
                assert.equal(alias[0], max);
                assert.equal(Prefix(cell), -2147483648);
                assert.equal(alias[0], -2147483648);
                cell[0] = max;
                assert.equal(Postfix(cell), max);
                assert.equal(alias[0], -2147483648);
                // 同宽的无符号视图不满足 int[] 的入站约定，即使外部重写了显示名称。
                class UnsignedCell extends Uint32Array {
                    get [Symbol.toStringTag]() { return "Int32Array"; }
                }
                const unsigned = new UnsignedCell([max]);
                assert.throws(() => Increment(unsigned), { name: "System.InvalidCastException" });
                assert.equal(unsigned[0], max);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task BigIntInstanceComparisonReadsAnAliasedReceiverAfterTheArgument()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                private static Int128 Increment(ref Int128 value) => ++value;
                public static bool Same(Int128 left, Int128 right) => left.Equals(right);
                public static bool Written(Int128 x) => x.Equals(Increment(ref x));
                public static bool WasDifferent(Int128 x) => x.Equals(x++);
                public static bool Unsigned(UInt128 x, UInt128 y) => x.Equals(y);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var script = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("return left === right;", script);
        Assert.Contains("return x === y;", script);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                for (const x of [0n, 1n << 53n, (1n << 127n) - 1n]) {
                    assert.equal(p.Same(x, x + 1n), false);
                    assert.equal(p.Unsigned(x, x + 1n), false);
                    assert.equal(p.Written(x), true);
                    assert.equal(p.WasDifferent(x), false);
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task NumericTextRejectsUnknownProvidersInsteadOfIgnoringThem()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static string Integer(IFormatProvider provider) => (-12).ToString(provider);
                public static string Amount(IFormatProvider provider) => 1.20m.ToString(provider);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Integer, Amount } from "./probe.js";
                assert.equal(Integer(null), "-12");
                assert.equal(Amount(null), "1.20");
                for (const text of [Integer, Amount])
                    assert.throws(() => text({}), { name: "System.NotSupportedException" });
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task IndexAndRangeCompareByValueAcrossObjectAndCollections()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static int DictionaryValue() => new Dictionary<Index, int> { [^1] = 42, [1] = 11 }[^1];
                public static string Boxed() => ((object)^1).ToString() + "|" + ((object)(1..^2)).ToString();
                public static bool Strong() => new Index(1,true).Equals(^1) && new Range(1,^1).Equals(1..^1);
                public static int Hash() => new Index(1,true).GetHashCode();
                public static bool HashRange() => new Range(1,^1).GetHashCode() == new Range(1,^1).GetHashCode();
                public static string Text() => new Index(3, true).ToString() + "|" + new Range(1, ^2).ToString();
                public static bool BoxEq() => ((object)^1).Equals(^1) && !((object)^1).Equals((Index)1);
                public static int Ranges() => new HashSet<Range> { 1..^1, 1..^1, ^1..1, 1..1 }.Count;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("DictionaryValue", js);
        Assert.DoesNotContain("$fromEnd", Assert.Single(result.Files, f => f.RelativePath == "bcl/IndexModule.js").Content);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.DictionaryValue(), 42);
                assert.equal(p.Boxed(), "^1|1..^2");
                assert.equal(p.Strong(), true);
                assert.equal(p.Hash(), -2);
                assert.equal(p.HashRange(), true);
                assert.equal(p.Text(), "^3|1..^2");
                assert.equal(p.BoxEq(), true);
                assert.equal(p.Ranges(), 3);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task DecimalSignAndDateTimeTicksFollowClrStorageRules()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static long Delta(double days)
                {
                    const long initial = 1_000_000_000_000_000_000L;
                    return new DateTime(initial).AddDays(days).Ticks - initial;
                }
                public static double DecimalZero() => (double)(-0.0m);
                public static double PartsZero(bool neg) => (double)new decimal(0,0,0,neg,2);
                public static double DecimalNegated(bool neg) => (double)(-new decimal(0,0,0,neg,2));
                public static string Text(bool neg) => new decimal(0,0,0,neg,2).ToString();
                public static int[] Bits() => decimal.GetBits(new decimal(-1, 123, -56, true, 21));
                public static int[] ZeroBits() => decimal.GetBits(-0.0m);
                public static int[] Signs(int a, int b, bool negA, bool negB, byte sa, byte sb)
                {
                    var x = new decimal(a,0,0,negA,sa);
                    var y = new decimal(b,0,0,negB,sb);
                    return new[] { decimal.GetBits(x+y)[3], decimal.GetBits(x-y)[3], decimal.GetBits(x*y)[3] };
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("DecimalConstant", js);
        Assert.Contains("GetBits", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.PartsZero(true), -0);
                assert.equal(p.PartsZero(false), 0);
                assert.equal(p.DecimalNegated(false), -0);
                assert.equal(p.DecimalNegated(true), 0);
                assert.equal(p.Text(true), "0.00");
                assert.deepEqual(p.ZeroBits(), new Int32Array([0, 0, 0, 0x80010000]));
                assert.deepEqual(p.Bits(), new Int32Array([-1, 123, -56, 0x80150000]));
                assert.deepEqual(p.Signs(0, 0, false, true, 0, 1), new Int32Array([0x80010000, 65536, 0x80010000]));
                assert.deepEqual(p.Signs(10, 1, false, true, 1, 0), new Int32Array([0x80010000, 65536, 0x80010000]));
                assert.equal(p.Delta(1.2), 1036799999999n);
                assert.equal(p.Delta(-1.2), -1036799999999n);
                assert.equal(p.Delta(999999.9999999999), 863999999999999899n);
                assert.equal(p.Delta(NaN), 0n);
                assert.throws(() => p.Delta(-Infinity), /range/i);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task GenericMathPreservesStorageWidthSignedZeroAndSingleRounding()
    {
        var result = Compile("""
            using System;
            using System.Numerics;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                static T Left<T>(T x, int n) where T : IShiftOperators<T, int, T> => x << n;
                static T Right<T>(T x, int n) where T : IShiftOperators<T, int, T> => x >> n;
                static T Unsigned<T>(T x, int n) where T : IShiftOperators<T, int, T> => x >>> n;
                static T Negate<T>(T x) where T : IUnaryNegationOperators<T, T> => checked(-x);
                static T Trunc<T, U>(U x) where T : INumberBase<T> where U : INumberBase<U> => T.CreateTruncating(x);
                public static int ByteL() => Left((byte)1, 8);
                public static int ByteR() => Right((byte)255, 8);
                public static int Signed() => Unsigned((sbyte)-2, 1);
                public static int ShortL() => Left((short)-2, -1);
                public static int ShortR() => Unsigned((short)-2, 17);
                public static int ByteTrunc() => Trunc<byte,double>(300);
                public static int ByteNegative() => Trunc<byte,double>(-42);
                public static int SbyteTrunc() => Trunc<sbyte,double>(256);
                public static double Sign() => 1.0 / Negate(0.0);
                public static double Positive() => 1.0 / Negate(-0.0);
                public static float AsSingle(ulong x) => (float)x;
                public static float AsDoubleFirst(ulong x) => (float)(double)x;
                public static float High() => AsSingle((1UL << 63) + (1UL << 39) + 1);
                public static float HighGeneric() => Trunc<float,ulong>((1UL << 63) + (1UL << 39) + 1);
                public static float Low() => AsSingle((1UL << 55) + (1UL << 31) + 1);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("Math.fround(", js);
        Assert.Contains("return -x;", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.deepEqual([p.ByteL(), p.ByteR(), p.Signed(), p.ShortL(), p.ShortR()], [1, 255, 127, 0, 32767]);
                assert.deepEqual([p.ByteTrunc(), p.ByteNegative(), p.SbyteTrunc()], [255, 0, 127]);
                assert.equal(p.Sign(), -Infinity);
                assert.equal(p.Positive(), Infinity);
                assert.equal(p.High(), 2 ** 63 + 2 ** 40);
                assert.equal(p.HighGeneric(), p.High());
                assert.equal(p.Low(), 2 ** 55 + 2 ** 32);
                // 直接舍入按中点两侧和偶数尾数判定。显式经过 double 时，中点两侧的低位可能先丢失。
                for (let bit = 53n; bit <= 63n; bit++) {
                  const base = 1n << bit;
                  const step = 1n << (bit - 23n);
                  for (const n of [0n, 1n, (1n << 23n) - 1n]) {
                    const a = base + step * n;
                    const mid = a + step / 2n;
                    for (const d of [-1n, 0n, 1n]) {
                      const sample = mid + d;
                      const up = d > 0n || (d === 0n && (n & 1n) === 1n);
                      assert.equal(p.AsSingle(sample), Number(up ? a + step : a));
                      assert.equal(p.AsDoubleFirst(sample), Math.fround(Number(sample)));
                    }
                  }
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task FormattingUsesTheDeclaredTypeForNumbersTextAndObjectCallbacks()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static string Format() => $"{'A',3}|{uint.MaxValue}|{DayOfWeek.Monday}|{42L:X4}|{(1, 2)}|{1e21:F2}";
                public static string Numbers() => $"{-42L:D5}|{ulong.MaxValue}|{uint.MaxValue:D12}|{(sbyte)-2:X}|{(short)-1:x}|{ulong.MaxValue:x}|{uint.MaxValue:F2}";
                public static string Other() => $"{true}|{(char?)65}|{(int?)null}|{12.50m}|{DayOfWeek.Friday:X}|{DayOfWeek.Friday:D}";
                public static string Custom() => $"{new C(),6}|{new S()}";
            }
            public class C { public override string ToString() => "name"; }
            public struct S { public override string ToString() => "data"; }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("BoxEnum(", js);
        Assert.Contains("\"System.UInt32\"", js);
        Assert.DoesNotContain("$type =", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Format(), "  A|4294967295|Monday|002A|(1, 2)|1000000000000000000000.00");
                assert.equal(p.Numbers(), "-00042|18446744073709551615|004294967295|FE|ffff|ffffffffffffffff|4294967295.00");
                assert.equal(p.Other(), "True|A||12.50|00000005|5");
                assert.equal(p.Custom(), "  name|data");
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task BooleanKeysNullableFallbackAndNestedHostArgumentsKeepTheirValueDomains()
    {
        var result = Compile("""
            #nullable enable
            using System;
            using System.Linq;
            using System.Collections.Generic;
            using S = SharpJs.Web;
            public class Flag { public bool State = true; public bool GetFlag()=>true; public string? Name; }
            [S.Shape] public class Payload(object data) { public object Data { get; } = data; }
            [S.Chunk("probe.js")]
            public static class Api
            {
                private static readonly Flag Item = new();
                public static int Keys()
                {
                    var d = new Dictionary<bool,int> { [Item.State]=10 };
                    d[true]=20;
                    var s = new HashSet<bool> { true, Item.State };
                    return d.Count*100 + s.Count*10 + new[]{Item.State,true}.Distinct().Count();
                }
                public static bool DefaultFlag(bool? flag, bool fallback) => flag.GetValueOrDefault(fallback);
                public static bool ConstantFlag(bool? flag) => flag.GetValueOrDefault(true);
                public static bool NullableFlag(bool flag)
                {
                    Flag? value = flag ? Item : null;
                    return Nullable.Equals(value?.GetFlag(), flag ? true : null);
                }
                public static bool Missing(bool flag)
                {
                    Flag? a = flag ? Item : null;
                    Flag? b = flag ? null : Item;
                    return EqualityComparer<string?>.Default.Equals(a?.Name ?? b?.Name, null);
                }
                public static bool BothMissing()
                {
                    Flag? a = Maybe(false), b = Maybe(false);
                    return EqualityComparer<string?>.Default.Equals(a?.Name ?? b?.Name, null);
                }
                private static Flag? Maybe(bool yes) => yes ? Item : null;
                private static int AsInt(int x) => x;
                public static string Local(int n) { int v = new List<int> {1}.Contains(n) ? 1 : 0; return v.ToString(); }
                public static bool Box(int n) => ((object)(new List<int> {1}.Contains(n) ? 1 : 0)).Equals(n);
                public static string Argument(int n) => AsInt(new List<int> {1}.Contains(n) ? 1 : 0).ToString();
                [S.Snippet("__arg1")] private static extern object ToHost(object value);
                [S.Snippet("__arg1")] private static extern object Packed(params object[] values);
                public static object Nested() { object[] values = [1, true, 'X', uint.MaxValue, ulong.MaxValue]; return ToHost(new Payload(new object[]{values,values})); }
                public static object Scalars() => Packed(true, 'X', uint.MaxValue, ulong.MaxValue);
                public static object Cycle() { object[] data = ['Y', null!]; data[1] = data; return ToHost(data); }
                public static object Pass(object data) => ToHost(data);
                public static object Invoke(object fn) => S.Reflect.Apply(fn, null, new object?[] { 'Q', true, uint.MaxValue })!;
                public static bool KeepBox() { object[] data = ['A']; var host = ToHost(data); return (char)data[0]=='A'; }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("HostValue(", js);
        Assert.Contains("Reflect.apply(", js);
        Assert.Contains("?? null", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Keys(), 111);
                for (const n of [0, 1]) {
                    assert.equal(p.NullableFlag(Boolean(n)), true);
                    assert.equal(p.DefaultFlag(null, Boolean(n)), Boolean(n));
                    assert.equal(p.DefaultFlag(Boolean(n), !n), Boolean(n));
                    assert.equal(p.ConstantFlag(Boolean(n)), Boolean(n));
                    assert.equal(p.ConstantFlag(null), true);
                    assert.equal(p.Missing(Boolean(n)), true);
                    assert.equal(p.Local(n), String(n));
                    assert.equal(p.Argument(n), String(n));
                    assert.equal(p.Box(n), true);
                }
                assert.equal(p.BothMissing(), true);
                assert.deepEqual(p.Scalars(), [true, "X", 4294967295, 18446744073709551615n]);
                const nested = p.Nested().Data;
                assert.equal(nested[0], nested[1]);
                assert.deepEqual(nested[0], [1, true, "X", 4294967295, 18446744073709551615n]);
                const cycle = p.Cycle();
                assert.equal(cycle[0], "Y");
                assert.equal(cycle[1], cycle);
                assert.equal(p.KeepBox(), true);
                assert.deepEqual(p.Invoke((...args) => args), ["Q", true, 4294967295]);
                const source = Object.defineProperty([], 0, {get(){throw new Error("observed foreign array");}});
                assert.equal(p.Pass(source), source);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task UnsignedStorageRestoresSignedStackValuesAtAllReadSites()
    {
        await CompareExports("""
            using System;
            using System.Collections.Generic;
            using System.Threading;
            public enum Direction : uint { West = uint.MaxValue }
            public enum Distance : ulong { Far = ulong.MaxValue }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Exchange(int x)
                {
                    uint[] data = { uint.MaxValue };
                    var old = Interlocked.CompareExchange(ref data[0], (uint)x, uint.MaxValue);
                    return (int)data[0] + (old == uint.MaxValue ? 10 : 0);
                }
                public static int SpanLookup(int x)
                {
                    uint[] data = { uint.MaxValue };
                    var values = new Dictionary<uint,int> { [uint.MaxValue] = x };
                    return values[((Span<uint>)data)[0]];
                }
                public static int Wide(int x)
                {
                    ulong[] data = { ulong.MaxValue };
                    ReadOnlySpan<ulong> span = data;
                    var values = new Dictionary<ulong,int> { [ulong.MaxValue] = x };
                    return values[span[0]];
                }
                public static int Rectangular(int x)
                {
                    var data = new uint[2,1];
                    var wide = new ulong[1,1];
                    data[1,0] = uint.MaxValue;
                    wide[0,0] = ulong.MaxValue;
                    return data[1,0] == uint.MaxValue && wide[0,0] == ulong.MaxValue ? x : 3;
                }
                private static T Read<T>(T[] data) => data[0];
                public static int NarrowEnum(int x) => Read(new [] { Direction.West }) == Direction.West ? x : 0;
                public static int WideEnum(int x) => Read(new [] { Distance.Far }) == Distance.Far ? x : 0;
                private static unsafe T Load<T>(T* p) where T : unmanaged => *p;
                private static unsafe void Write<T>(T* p, T value) where T : unmanaged => *p = value;
                public static unsafe int Pointer(int x)
                {
                    uint* pointer = stackalloc uint[1];
                    Write(pointer, uint.MaxValue);
                    ulong* wide = stackalloc ulong[1];
                    Write(wide, ulong.MaxValue);
                    return Load(pointer) == uint.MaxValue && Load(wide) == ulong.MaxValue && *pointer == uint.MaxValue ? x : 0;
                }
            }
            """, [-1, 0, 4, 17], module =>
        {
            var methods = Functions(module);
            Assert.Single(Calls(methods["Exchange"], "GetArrayElementReference"));
            Assert.Empty(Calls(methods["SpanLookup"], "GetSpanItemReference"));
            Assert.Empty(Calls(methods["Wide"], "GetSpanItemReference"));
            Assert.Contains(Nodes(methods["SpanLookup"]), n => n is Identifier { Name: "Uint32Array" });
            Assert.Contains(Nodes(methods["Wide"]), n => n is Identifier { Name: "BigUint64Array" });
            Assert.Equal(2, Calls(methods["Rectangular"], "RectangularGet").Count());
            Assert.Contains(Nodes(methods["NarrowEnum"]), n => n is Identifier { Name: "Uint32Array" });
            Assert.Contains(Nodes(methods["WideEnum"]), n => n is Identifier { Name: "BigUint64Array" });
            foreach (var (method, operation, accessor) in new[] { ("Load", "MemoryLoad", "get"), ("Write", "MemoryStore", "set") })
            {
                var instances = methods.Where(p => p.Key == method || p.Key.StartsWith(method + "$", StringComparison.Ordinal)).ToArray();
                Assert.Equal(2, instances.Length);
                Assert.Contains(method, methods.Keys);
                var formats = instances.Select(instance =>
                {
                    Assert.Single(Calls(methods["Pointer"], instance.Key));
                    Assert.Empty(MemberCalls(instance.Value, accessor));
                    var call = Assert.Single(Calls(instance.Value, operation));
                    return (Assert.IsType<NumericLiteral>(call.Arguments[^2]).Value, Assert.IsType<StringLiteral>(call.Arguments[^1]).Value);
                });
                Assert.Equal([(4d, "Int32"), (8d, "BigInt64")], formats.OrderBy(p => p.Item1));
            }
        });
    }

    [Fact]
    public async Task SharedFieldsMethodsAndDelegateTargetsCrossTheSameBoundary()
    {
        var result = Compile("""
            #nullable enable
            using System;
            using S = SharpJs.Web;
            using SharpJs.Web;
            [S.String] public enum Shade : uint { [S.Wire("blue")] Blue=1, [S.Wire("red")] Red=0x80000000u }
            [S.String] public enum Tone : ulong { [S.Wire("low")] Low=1, [S.Wire("high")] Top=ulong.MaxValue }
            [S.Chunk("values.js")] public static class Values
            {
                public const char Initial='A';
                public const uint Mask=uint.MaxValue;
                public const ulong Full=ulong.MaxValue;
                public static char First='A';
                public static uint Small=uint.MaxValue;
                public static ulong Big=ulong.MaxValue;
                public static Shade? ShadeValue=Shade.Blue;
                public static Tone? ToneValue=null;
                public static char? Letter = 'Q';
                public static char GetA() => First;
                public static uint GetSmall() => Small;
                public static ulong GetBig() => Big;
                public static Shade Blue() => Shade.Blue;
                public static bool Local() => First == 'A' && GetA() + 1 == 66 && (int)GetSmall() == -1 && (long)GetBig() == -1;
            }
            [S.Chunk("probe.js")] public static class Probe
            {
                public static bool Imported() => Values.GetA() == 'A' && Values.GetA() + 1 == 66 &&
                    ((int)Values.GetSmall() >> 1) == -1 && ((long)Values.GetBig() >> 1) == -1L &&
                    Values.ShadeValue == Shade.Blue && Values.Letter == 'Q';
                private static void Save<T>(ref T field, T value) => field = value;
                private static char Move(ref char c) => ++c;
                public static char Mutate()
                {
                    Save(ref Values.Big, 1UL << 63);
                    Save(ref Values.Small, 1U << 31);
                    Save(ref Values.ShadeValue, Shade.Red);
                    Save(ref Values.Letter, (char?)null);
                    Save(ref Values.ToneValue, Tone.Top);
                    return Move(ref Values.First);
                }
                public static Shade Color(int x) => x == 0 ? Shade.Blue : Shade.Red;
                public static Tone Depth(int x) => x == 0 ? Tone.Low : Tone.Top;
                public static bool DelegateColor() { Func<Shade> f = Values.Blue; return f() == Shade.Blue; }
                public static void Log() => Console.Log(uint.MaxValue, ulong.MaxValue, 'A', true, 2);
                public static void Later()
                {
                    object[] args = { uint.MaxValue, ulong.MaxValue, 'B', false, (nuint)33 };
                    Console.Log(args);
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "values.d.ts").Content;
        Assert.Contains("export const Initial: string;", dts);
        Assert.Contains("export const Mask: number;", dts);
        Assert.Contains("export const Full: bigint;", dts);
        Assert.Contains("export let Letter: string | null;", dts);
        Assert.Contains("export let ShadeValue: \"blue\" | \"red\" | null;", dts);
        Assert.Contains("export let ToneValue: \"low\" | \"high\" | null;", dts);
        var methods = Functions(Parse(result, "probe.js"));
        Assert.Equal(6, Calls(methods["Mutate"], "CreateReference").Count());
        Assert.Single(MemberCalls(methods["Mutate"], "asIntN"));
        Assert.NotEmpty(MemberCalls(methods["Imported"], "charCodeAt"));
        Assert.Single(MemberCalls(methods["Log"], "asUintN"));
        var create = Assert.Single(Calls(methods["DelegateColor"], "CreateDelegate"));
        Assert.Equal("Blue", Assert.IsType<Identifier>(create.Arguments[1]).Name);
        await Execute(result, """
            import assert from "node:assert/strict";
            import * as p from "./probe.js";
            import * as v from "./values.js";
            assert.equal(v.Local(), true);
            assert.equal(p.Imported(), true);
            assert.equal(p.DelegateColor(), true);
            for (const actual of [[v.Initial, v.Mask, v.Full], [v.First, v.Small, v.Big]])
                assert.deepEqual(actual, ["A", 4294967295, 18446744073709551615n]);
            assert.deepEqual([p.Color(0), p.Color(1), p.Depth(0), p.Depth(1)], ["blue", "red", "low", "high"]);
            const logs = [], log = console.log;
            try {
                console.log = (...args) => logs.push(args);
                p.Log();
                p.Later();
            } finally {
                console.log = log;
            }
            assert.deepEqual(logs, [
                [4294967295, 18446744073709551615n, "A", true, 2],
                [4294967295, 18446744073709551615n, "B", false, 33]
            ]);
            assert.equal(p.Mutate(), "B");
            assert.deepEqual([v.First, v.Small, v.Big], ["B", 2147483648, 1n << 63n]);
            assert.deepEqual([v.Letter, v.ShadeValue, v.ToneValue], [null, "red", "high"]);
            """);
    }

    [Fact]
    public async Task DelegateAdaptersKeepReceiversIdentityAndProjectedSignatures()
    {
        var result = Compile("""
            #nullable enable
            using S = SharpJs.Web;
            using System;
            [S.String] public enum Choice { [S.Wire("yes")] Yes=1, [S.Wire("no")] No=2 }
            public sealed class Cost(int offset)
            {
                public char Next(char c) => (char)(c + offset);
                public uint Add(uint n) => n + (uint)offset;
            }
            public static class Extension
            {
                public static char Shift(this Cost cost, char c) => cost.Next(c);
            }
            [S.Chunk("probe.js")] public static class Api
            {
                public static Func<char, char> Instance() => new Cost(1).Next;
                public static Func<char, char> ClosedStatic() => new Cost(2).Shift;
                public static Func<uint, uint> AddOne() => new Cost(1).Add;
                public static Func<ulong,ulong> Scale() => n => n * 2;
                private static Choice Reverse(Choice value) => value == Choice.Yes ? Choice.No : Choice.Yes;
                public static Func<Choice, Choice> Flip() => Reverse;
                public static char Next(char c) => (char)(c + 1);
                public static Func<char, char> Entry() => Next;
                public static char Invoke(Func<char,char> next) => next('A');
                public static char? Maybe(Func<char?, char?> next) => next(null);
                public static Choice Pick(Func<Choice, Choice> choose) => choose(Choice.Yes);
                public static void Visit(Action<bool, uint, ulong, char> sink) => sink(true, uint.MaxValue, ulong.MaxValue, 'P');
                public static bool Test(Func<bool, bool> check) => check(true);
                public static bool Identity()
                {
                    var c = new Cost(2);
                    Func<char,char> a = c.Next, b = c.Next;
                    Func<char,char> both = a + b;
                    return a == b && both('C') == 'E' && (both - b)!('D') == 'F';
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("export function Maybe(next: ((arg: string | null) => string | null)): string | null;", dts);
        Assert.Contains("export function Flip(): ((arg: \"yes\" | \"no\") => \"yes\" | \"no\");", dts);
        Assert.Contains("export function Visit(sink: ((arg1: boolean, arg2: number, arg3: bigint, arg4: string) => void)): void;", dts);
        var methods = Functions(Parse(result, "probe.js"));
        var entry = Assert.Single(Calls(methods["Entry"], "CreateDelegate"));
        Assert.Equal("Next", Assert.IsType<Identifier>(entry.Arguments[1]).Name);
        foreach (string name in new[] { "Instance", "ClosedStatic", "AddOne", "Scale", "Flip" })
            Assert.IsType<ArrowFunctionExpression>(Assert.Single(Calls(methods[name], "CreateDelegate")).Arguments[1]);
        await Execute(result, """
            import * as api from "./probe.js";
            import assert from "node:assert/strict";
            assert.equal(api.Instance()("A"), "B");
            assert.equal(api.ClosedStatic()("A"), "C");
            assert.equal(api.AddOne()(4294967295), 0);
            assert.equal(api.AddOne()(2147483647), 2147483648);
            assert.equal(api.Scale()(123456789n), 246913578n);
            assert.equal(api.Scale()(1n << 63n), 0n);
            assert.equal(api.Flip()("yes"), "no");
            assert.equal(api.Flip()("no"), "yes");
            assert.equal(api.Entry()("D"), "E");
            assert.equal(api.Invoke(c => c === "A" ? "X" : "Y"), "X");
            assert.equal(api.Maybe(c => c === null ? "O" : null), "O");
            assert.equal(api.Maybe(() => null), null);
            assert.equal(api.Pick(c => c === "yes" ? "no" : "yes"), "no");
            let values;
            api.Visit((...items) => values = items);
            assert.deepEqual(values, [true, 4294967295, 18446744073709551615n, "P"]);
            assert.equal(api.Test(b => b === true), true);
            assert.equal(api.Identity(), true);
            """);
    }

    private static async Task Execute(CompilationResult result, string code)
    {
        var dir = Directory.CreateTempSubdirectory();
        try { await TranslationTest.Execute(dir, result, code); }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task EarlierValuesAreFrozenButStructAddressesStayLiveUntilInvocation()
    {
        var result = Compile("""
            public struct Pair
            {
                public int X;
                public int Join(int n) => X * 10 + n;
            }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                private static int Replace(ref Pair pair) { pair = new Pair { X = 7 }; return 3; }
                private static int Mix(int x, int y, int z) => x * 100 + y * 10 + z;
                private static int Bump(ref int value) => ++value;
                public static int Local(int x)
                {
                    Pair pair = new() { X = x };
                    return pair.Join(Replace(ref pair));
                }
                private static int Parameter(Pair pair) => pair.Join(Replace(ref pair));
                public static int Copy(int x) => Parameter(new Pair { X = x });
                public static int Element(int x)
                {
                    var pairs = new Pair[] { new() { X = x } };
                    return pairs[0].Join(Replace(ref pairs[0]));
                }
                public static int Prefix(int x) => Mix(x, Bump(ref x), x = 9);
                public static int Consecutive(int x) => Mix(x, x = x + 1, x = 9);
                public static int Store(int x)
                {
                    var pair = new Pair { X = x };
                    pair.X = Replace(ref pair);
                    return pair.X;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("export function Prefix(", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                for (const x of [1, 4]) {
                    for (const invoke of [p.Local, p.Copy, p.Element]) assert.equal(invoke(x), 73);
                    assert.equal(p.Prefix(x), 100*x + 10*(x+1) + 9);
                    assert.equal(p.Consecutive(x), 100*x + 10*(x+1) + 9);
                    assert.equal(p.Store(x), 3);
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task NumericEnumsUseTheirUnderlyingWidthAtTheJavaScriptBoundary()
    {
        var result = Compile("""
            public enum Distance : ulong { Far = ulong.MaxValue }
            public enum Offset : long { Low = long.MinValue }
            public enum Id : uint { High = uint.MaxValue }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static Distance Far = Distance.Far;
                public static Offset Low = Offset.Low;
                public static Distance Echo(Distance x) => x;
                public static Offset? Maybe(Offset? x) => x;
                public static Id Name(Id x) => x;
                public static bool Inside() => Echo(Far) == Distance.Far && Maybe(Low) == Offset.Low && Name(Id.High) == Id.High;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("export let Far: bigint;", dts);
        Assert.Contains("export let Low: bigint;", dts);
        Assert.Contains("Echo(x: bigint): bigint;", dts);
        Assert.Contains("Maybe(x: bigint | null): bigint | null;", dts);
        Assert.Contains("Name(x: number): number;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Far, 18446744073709551615n);
                assert.equal(p.Low, -(1n << 63n));
                assert.equal(p.Echo(p.Far), p.Far);
                assert.equal(p.Maybe(p.Low), p.Low);
                assert.equal(p.Maybe(null), null);
                assert.equal(p.Name(4294967295), 4294967295);
                assert.equal(p.Inside(), true);
                """);
        }
        finally { dir.Delete(true); }
    }
}
