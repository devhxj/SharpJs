using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>从 JS 验证四字布局、原型和入站复制，CIL 内部仍只通过 decimal 运算观察数值。</summary>
public sealed class DecimalBoundaryTests : TranslationTest
{
    [Fact]
    public async Task CallbacksIteratorsAndAsyncExportsKeepTheDirectionOfDecimalConversion()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            using System.Threading.Tasks;
            using SharpJs.Web;
            [Shape]
            public class Price(decimal amount)
            {
                public decimal Amount { get; } = amount;
            }
            [Chunk("probe.js")]
            public static class Api
            {
                public static decimal Get(Price price) => price.Amount;
                public static decimal Apply(Func<decimal, decimal> change, decimal value) => change(value);
                public static Func<decimal, decimal> Adjust() => value => value + 0.01m;
                public static async Task<decimal> Later(decimal value)
                {
                    await Task.Yield();
                    return value;
                }
                public static IEnumerable<decimal> Prices(decimal value)
                {
                    yield return value;
                    yield return value + 1m;
                }
                public static decimal? Optional(decimal? value) => value;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        const string tuple = "readonly [lo: number, mid: number, hi: number, flags: number]";
        const string output = tuple + " & { equals(other: readonly number[]): boolean }";
        Assert.Contains($"Later(value: {tuple}): Promise<{output}>;", dts);
        Assert.Contains($"Prices(value: {tuple}): Iterable<{output}>;", dts);
        Assert.Contains($"Adjust(): ((arg: {tuple}) => {output});", dts);
        Assert.Contains($"Apply(change: ((arg: {output}) => {tuple}), value: {tuple}): {output};", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const amount = [120, 0, 0, 2 << 16];
                const get = p.Get({ Amount: amount });
                assert.ok(Object.isFrozen(get) && get.equals(amount));
                assert.equal(p.Adjust()(amount).toString(), "1.21");
                assert.equal(p.Apply(value => {
                    assert.ok(Object.isFrozen(value) && value.equals(amount));
                    return [12, 0, 0, 1 << 16];
                }, amount).toString(), "1.2");
                assert.throws(() => p.Apply(() => [0, 0, 0, 1], amount), { name: "System.ArgumentException" });
                const later = p.Later(amount);
                const prices = p.Prices(amount);
                amount[0] = 0;
                assert.equal((await later).toString(), "1.20");
                assert.deepEqual([...prices].map(v => v.toString()), ["1.20", "2.20"]);
                assert.equal(p.Optional(null), null);
                assert.equal(p.Optional(get), get);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task DecimalIsAnImmutableArrayWithAnIndependentGetBitsCopy()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static decimal Echo(decimal value) => value;
                public static decimal? Maybe(decimal? value) => value;
                public static decimal Create(int[] bits) => new decimal(bits);
                public static int[] Bits(decimal value) => decimal.GetBits(value);
                public static decimal Sum(decimal left, decimal right) => left + right;
                public static int Hash(decimal value) => value.GetHashCode();
                public static decimal Max() => decimal.MaxValue;
                public static decimal Min() => decimal.MinValue;
                public static decimal NegativeZero() => new decimal(0, 0, 0, true, 28);
                public static double AsDouble(decimal value) => (double)value;
                public static bool IsArray(object value) => value is Array;
                public static bool BoxIsArray(decimal value) => (object)value is Array;
                public static string Serialize(decimal value) => System.Text.Json.JsonSerializer.Serialize(value);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var library = Assert.Single(result.Files, f => f.RelativePath == "bcl/DecimalModule.js").Content;
        Assert.Contains("class Decimal extends Array", library);
        Assert.DoesNotContain("export class Decimal", library);
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        const string words = "readonly [lo: number, mid: number, hi: number, flags: number]";
        const string value = words + " & { equals(other: readonly number[]): boolean }";
        Assert.Contains($"function Echo(value: {words}): {value};", dts);
        Assert.Contains($"function Maybe(value: {words} | null): {value} | null;", dts);
        Assert.Contains($"function Bits(value: {words}): Int32Array;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const input = [120, 0, 0, 2 << 16];
                const value = p.Echo(input);
                assert.ok(Array.isArray(value) && value instanceof Array);
                assert.equal(Object.getPrototypeOf(value.constructor), Array);
                assert.equal(Object.getPrototypeOf(Object.getPrototypeOf(value)), Array.prototype);
                assert.equal(Object.getPrototypeOf(value), Object.getPrototypeOf(p.Max()));
                assert.equal(Object.isFrozen(value), true);
                assert.equal(Object.isFrozen(input), false);
                assert.equal(p.Echo(value), value);
                assert.equal(p.Maybe(null), null);
                assert.notEqual(p.Maybe(input), input);
                assert.equal(p.IsArray(value), false);
                assert.equal(p.BoxIsArray(value), false);
                assert.equal(p.IsArray(input), true);
                assert.deepEqual([...value], input);
                assert.equal(JSON.stringify(value), JSON.stringify(input));
                assert.equal(p.Serialize(value), "1.20");
                assert.equal(p.Echo(JSON.parse(JSON.stringify(value))).toString(), "1.20");
                assert.equal(value.equals([12, 0, 0, 1 << 16]), true);
                assert.equal(value.equals([121, 0, 0, 2 << 16]), false);
                assert.equal(value.equals(null), false);
                assert.equal(value.equals([1, 2, 3, 1]), false);
                assert.equal(p.Hash(value), p.Hash([12, 0, 0, 1 << 16]));
                assert.deepEqual(value.slice(1, 3), [0, 0]);
                assert.deepEqual(value.map(x => x), input);
                assert.throws(() => { value[0] = 0; }, TypeError);
                assert.throws(() => value.push(9), TypeError);
                input[0] = 0;
                assert.equal(value[0], 120);
                const bits = p.Bits(value);
                assert.deepEqual(bits, Int32Array.of(...value));
                const restored = p.Create(bits);
                bits[0] = 42;
                assert.equal(restored[0], 120);
                assert.equal(value[0], 120);
                assert.equal(p.Sum(value, [3, 0, 0, 2 << 16]).toString(), "1.23");
                assert.deepEqual([...p.Max()], [-1, -1, -1, 0]);
                assert.equal(p.Min().toString(), "-79228162514264337593543950335");
                const z = p.NegativeZero();
                assert.deepEqual([...z], [0, 0, 0, (28 << 16) | -2147483648]);
                assert.equal(p.AsDouble(z), -0);
                assert.equal(z.equals([0, 0, 0, 0]), true);
                assert.equal(p.Hash(z), 0);
                for (const invalid of [null, 1, {v:120n, s:2}, [1, 2, 3], [1, 2, 3, 0, 0],
                    [NaN, 0, 0, 0], [1, 0.1, 0, 0], [1, 0, 2147483648, 0], [0, 0, 0, 1],
                    [0, 0, 0, 29 << 16], [0, 0, 0, 1 << 24], [0, 0, 0, 2147483648], [1n, 0, 0, 0]])
                    assert.throws(() => p.Echo(invalid), {name:"System.ArgumentException"});
                assert.throws(() => p.Create(Int32Array.of(1)), {name:"System.ArgumentException"});
                assert.throws(() => p.Create(null), {name:"System.ArgumentNullException"});
                const accessed = [0, 0, 0, 0];
                for (let i = 0; i < 4; i++) Object.defineProperty(accessed, i, {
                    get() { Object.defineProperty(this, i, { get() { throw Error("read twice"); } }); return value[i]; }
                });
                assert.deepEqual([...p.Echo(accessed)], [...value]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ProjectedArraysPreserveNullableElementsAndNestedAliases()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static decimal[] Echo(decimal[] values) => values;
                public static decimal?[][] Nested(decimal?[][] values) => values;
                public static decimal[] Defaults() => new decimal[2];
                public static decimal First(decimal[] values) => values[0] + 1m;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const raw = [123, 0, 0, 2 << 16];
                const row = [raw, null];
                assert.equal(p.First([raw]).toString(), "2.23");
                assert.equal(p.Echo([raw])[0].toString(), "1.23");
                const rows = p.Nested([row, row]);
                assert.equal(rows[0], rows[1]);
                assert.equal(rows[0][1], null);
                assert.equal(rows[0][0].toString(), "1.23");
                assert.ok(Object.isFrozen(rows[0][0]));
                assert.equal(Object.isFrozen(raw), false);
                assert.deepEqual(p.Defaults().map(item => [...item]), [[0,0,0,0], [0,0,0,0]]);
                assert.throws(() => p.Nested([[[0, 0, 0, 5]]]), {name:"System.ArgumentException"});
                """);
        }
        finally { dir.Delete(true); }
    }
}
