using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class NullableAdoptionTests : TranslationTest
{
    [Fact]
    public async Task UserOperatorsKeepNullPropagationAndOperandEvaluation()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            public readonly struct Meter
            {
                public readonly int Value;
                public Meter(int value) => Value=value;
                public static Meter operator +(Meter a, Meter b) => new Meter(a.Value+b.Value);
                public static Meter operator -(Meter a) => new Meter(-a.Value);
            }
            [Chunk("probe.js")]
            public static class Api
            {
                private static int order;
                private static Meter? Capture(int id, Meter? n) { order = order*10+id; return n; }
                public static int Add(Meter? a,Meter? b)
                {
                    order=0;
                    var sum = Capture(1, a) + Capture(2, b);
                    return (sum?.Value ?? -1)*100 + order;
                }
                public static int Negate(Meter? a) => (-a)?.Value ?? 99;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("op_Addition(", js);
        Assert.Contains("op_UnaryNegation(", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const e = Object.freeze({Value:3}), f = Object.freeze({Value:5});
                assert.equal(p.Add(e, f), 812);
                assert.equal(p.Add(null, f), -88);
                assert.equal(p.Add(e, null), -88);
                assert.equal(p.Add(null, null), -88);
                assert.equal(p.Negate(e), -3);
                assert.equal(p.Negate(null), 99);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task PrimitiveComparersRespectNaNNullFalseAndPrecision()
    {
        var output = await RunAsync("""
            using System;
            using SharpJs.Web;
            [Chunk("comparers.mjs")]
            public static class Comparers
            {
                private static bool? Flag(int i) => i < 0 ? null : i != 0;
                public static int Flags(int x, int y) =>
                    Nullable.Compare(Flag(x), Flag(y)) * 10 + (Nullable.Equals(Flag(x), Flag(y)) ? 1 : 0);
                public static int Float(double x, double y) =>
                    Nullable.Compare<double>(x, y) * 10 + (Nullable.Equals<double>(x, y) ? 1 : 0);
                public static int Long(long x, long y) => Nullable.Compare<long>(x, y);
                public static int Signed(Int128? x, Int128? y) =>
                    Nullable.Compare(x, y) * 10 + (Nullable.Equals(x, y) ? 1 : 0);
                public static int Unsigned(UInt128? x, UInt128? y) =>
                    Nullable.Compare(x, y) * 10 + (Nullable.Equals(x, y) ? 1 : 0);
            }
            """, """
            import { Flags, Float, Long, Signed, Unsigned } from "./comparers.mjs";
            const large = 1n << 100n;
            const high = 1n << 127n;
            process.stdout.write(JSON.stringify([
                Flags(-1,-1), Flags(0,-1), Flags(0,0), Flags(0,1), Flags(1,0),
                Float(NaN,NaN), Float(-Infinity,NaN), Float(NaN,Infinity), Float(0,-0),
                Long(2n ** 53n + 1n, 2n ** 53n), Long(2n ** 53n - 1n, 2n ** 53n),
                Signed(-large, -large + 1n), Signed(large, large), Signed(0n, null),
                Unsigned(high, high - 1n), Unsigned(high, high + 1n), Unsigned(null, null)
            ]));
            """);
        Assert.Equal("[1,10,1,-10,10,1,10,-10,1,1,-1,-10,1,10,10,-10,1]", output);
    }

    [Fact]
    public async Task CustomComparersCannotFallThroughToObjectIdentity()
    {
        var output = await RunAsync("""
            using System;
            using SharpJs.Web;
            struct Custom { }
            struct Pair { public int X; public string Name; }
            [Chunk("comparers.mjs")]
            public static class Comparers
            {
                public static bool Equal() => Nullable.Equals<Custom>(new Custom(), new Custom());
                public static bool Match(int x, string name) => Nullable.Equals<Pair>(
                    new Pair { X = 5, Name = "a" }, new Pair { X = x, Name = name });
            }
            """, """
            import { Equal, Match } from "./comparers.mjs";
            process.stdout.write(JSON.stringify([Equal(), Match(5, "a"), Match(6, "a"), Match(5, "b")]));
            """);
        Assert.Equal("[true,true,false,false]", output);
    }

    [Fact]
    public void UnknownStructOrderingStillRequiresAComparer()
    {
        var result = Compile("""
            using System;
            struct Custom { }
            [SharpJs.Web.Chunk("comparers.mjs")]
            public static class Comparers
            {
                public static int Order() => Nullable.Compare<Custom>(new Custom(), new Custom());
            }
            """);
        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, d => d.Message.Contains("Nullable", StringComparison.Ordinal));
    }

    private static async Task<string> RunAsync(string code, string script)
    {
        var result = Compile(code);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Runner", _ => { }))!;
        result.WriteTo(directory);
        var file = Path.Combine(directory, "run.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, script, token);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        return node.Stdout;
    }

    [Fact]
    public async Task IntAndBoolNullableValuesPreserveHasValueValueAndDefaults()
    {
        var output = await RunAsync("""
            using SharpJs.Web;
            public struct Marker
            {
                public int Value;
            }
            [Chunk("nullable.mjs")]
            public static class NullableCases
            {
                public static int IntHasValue(bool has, int value) => (has ? value : (int?)null).HasValue ? 1 : 0;
                public static int IntValue(bool has, int value) => (has ? value : (int?)null).Value;
                public static int IntDefault(bool has, int value) => (has ? value : (int?)null).GetValueOrDefault();
                public static int IntDefaultWithValue(bool has, int value, int fallback) => (has ? value : (int?)null).GetValueOrDefault(fallback);
                public static bool BoolHasValue(bool has, bool value) => (has ? value : (bool?)null).HasValue;
                public static bool BoolValue(bool has, bool value) => (has ? value : (bool?)null).Value;
                public static bool BoolDefault(bool has, bool value) => (has ? value : (bool?)null).GetValueOrDefault();
                public static int Defaults()
                {
                    int? number = default;
                    bool? flag = default;
                    Marker? marker = default;
                    return (number.HasValue ? 1 : 0)
                        + (number.GetValueOrDefault() == 0 ? 2 : 0)
                        + (flag.HasValue ? 4 : 0)
                        + (!flag.GetValueOrDefault() ? 8 : 0)
                        + (marker.HasValue ? 16 : 0);
                }
            }
            """, """
            import { IntHasValue, IntValue, IntDefault, IntDefaultWithValue, BoolHasValue, BoolValue, BoolDefault, Defaults } from "./nullable.mjs";
            function capture(fn) {
              try { return fn(); }
              catch (error) { return error.name; }
            }
            process.stdout.write(JSON.stringify([
              capture(() => IntHasValue(false, 7)),
              capture(() => IntDefault(false, 7)),
              capture(() => IntValue(false, 7)),
              capture(() => IntHasValue(true, 7)),
              capture(() => IntValue(true, 7)),
              capture(() => IntDefault(true, 7)),
              capture(() => IntDefaultWithValue(false, 7, 11)),
              capture(() => IntDefaultWithValue(true, 7, 11)),
              capture(() => BoolHasValue(false, true)),
              capture(() => BoolDefault(false, true)),
              capture(() => BoolValue(false, true)),
              capture(() => BoolHasValue(true, false)),
              capture(() => BoolValue(true, false)),
              capture(() => BoolDefault(true, false)),
              Defaults()
            ]));
            """);
        Assert.Equal(
            "[0,0,\"System.InvalidOperationException\",1,7,7,11,7,false,false,\"System.InvalidOperationException\",true,false,false,10]",
            output);
    }

    [Fact]
    public async Task ThreeValuedBooleanOperatorsMatchAllNineInputs()
    {
        var output = await RunAsync("""
            using SharpJs.Web;
            [Chunk("three-valued.mjs")]
            public static class ThreeValued
            {
                public static int And(bool aHas, bool aValue, bool bHas, bool bValue)
                {
                    bool? a = aHas ? aValue : (bool?)null;
                    bool? b = bHas ? bValue : (bool?)null;
                    bool? result = a & b;
                    return result.HasValue ? (result.Value ? 2 : 1) : 0;
                }
                public static int Or(bool aHas, bool aValue, bool bHas, bool bValue)
                {
                    bool? a = aHas ? aValue : (bool?)null;
                    bool? b = bHas ? bValue : (bool?)null;
                    bool? result = a | b;
                    return result.HasValue ? (result.Value ? 2 : 1) : 0;
                }
            }
            """, """
            import { And, Or } from "./three-valued.mjs";
            const values = [[false, false], [true, false], [true, true]];
            const and = [];
            const or = [];
            for (const [aHas, aValue] of values) {
              for (const [bHas, bValue] of values) {
                and.push(And(aHas, aValue, bHas, bValue));
                or.push(Or(aHas, aValue, bHas, bValue));
              }
            }
            process.stdout.write(JSON.stringify({ and, or }));
            """);
        Assert.Equal("""{"and":[0,1,0,1,1,1,0,1,2],"or":[0,0,2,0,1,2,2,2,2]}""", output);
    }

    [Fact]
    public async Task NullableArraysStoreNullsValuesAndDefaults()
    {
        var output = await RunAsync("""
            using SharpJs.Web;
            [Chunk("nullable-arrays.mjs")]
            public static class NullableArrays
            {
                public static int IntArray(bool has, int value, int index)
                {
                    int?[] items = new int?[3];
                    items[0] = has ? value : (int?)null;
                    items[1] = 42;
                    return items[index].GetValueOrDefault(-1);
                }
                public static int BoolArray(bool has, bool value, int index)
                {
                    bool?[] items = new bool?[2];
                    items[0] = has ? value : (bool?)null;
                    items[1] = true;
                    bool? selected = items[index];
                    return selected.HasValue ? (selected.Value ? 2 : 1) : 0;
                }
            }
            """, """
            import { IntArray, BoolArray } from "./nullable-arrays.mjs";
            process.stdout.write(JSON.stringify([
              IntArray(false, 5, 0),
              IntArray(true, 5, 0),
              IntArray(false, 5, 1),
              IntArray(false, 5, 2),
              BoolArray(false, true, 0),
              BoolArray(true, false, 0),
              BoolArray(true, true, 0),
              BoolArray(false, true, 1)
            ]));
            """);
        Assert.Equal("[-1,5,42,-1,0,1,2,2]", output);
    }

    [Fact]
    public async Task UnguardedValueThrowsAndPreservesEvaluationOrder()
    {
        var output = await RunAsync("""
            using SharpJs.Web;
            [Chunk("nullable-order.mjs")]
            public static class NullableOrder
            {
                private static int trace;
                private static int Record(int value)
                {
                    trace = trace * 10 + value;
                    return value;
                }
                public static int UnprotectedValue(bool has) => (has ? 7 : (int?)null).Value;
                public static int ValueThenEffect(bool has)
                {
                    trace = 0;
                    int? value = has ? 5 : (int?)null;
                    try { return value.Value + Record(3); }
                    catch (System.InvalidOperationException) { return trace; }
                }
                public static int EffectThenValue(bool has)
                {
                    trace = 0;
                    int? value = has ? 5 : (int?)null;
                    try { return Record(4) + value.Value; }
                    catch (System.InvalidOperationException) { return trace; }
                }
            }
            """, """
            import { UnprotectedValue, ValueThenEffect, EffectThenValue } from "./nullable-order.mjs";
            function capture(fn) {
              try { return fn(); }
              catch (error) { return error.name; }
            }
            process.stdout.write(JSON.stringify([
              capture(() => UnprotectedValue(true)),
              capture(() => UnprotectedValue(false)),
              ValueThenEffect(false),
              ValueThenEffect(true),
              EffectThenValue(false),
              EffectThenValue(true)
            ]));
            """);
        Assert.Equal("[7,\"System.InvalidOperationException\",0,8,4,9]", output);
    }

    [Fact]
    public async Task GetValueOrDefaultAndCoalescingEvaluateDefaultsAtTheCorrectTime()
    {
        var output = await RunAsync("""
            using SharpJs.Web;
            [Chunk("nullable-defaults.mjs")]
            public static class NullableDefaults
            {
                private static int trace;
                private static int Record(int value)
                {
                    trace = trace * 10 + value;
                    return value;
                }
                public static int GetDefault(bool has, int value)
                {
                    trace = 0;
                    int? number = has ? value : (int?)null;
                    int result = number.GetValueOrDefault(Record(7));
                    return result * 100 + trace;
                }
                public static int Coalesce(bool has, int value)
                {
                    trace = 0;
                    int? number = has ? value : (int?)null;
                    int result = number ?? Record(9);
                    return result * 100 + trace;
                }
            }
            """, """
            import { GetDefault, Coalesce } from "./nullable-defaults.mjs";
            process.stdout.write(JSON.stringify([
              GetDefault(true, 3),
              GetDefault(false, 3),
              Coalesce(true, 3),
              Coalesce(false, 3)
            ]));
            """);
        Assert.Equal("[307,707,300,909]", output);
    }

    [Fact]
    public async Task UserStructNullableOperatorsPreserveLiftingAndSideEffects()
    {
        var output = await RunAsync("""
            using SharpJs.Web;
            public struct Counter
            {
                public int Value;
                public Counter(int value) { Value = value; }
                public static int Calls;
                public static Counter operator +(Counter left, Counter right)
                {
                    Calls++;
                    return new Counter(left.Value + right.Value);
                }
                public static bool operator ==(Counter left, Counter right)
                {
                    Calls++;
                    return left.Value == right.Value;
                }
                public static bool operator !=(Counter left, Counter right) => !(left == right);
                public override bool Equals(object obj) => false;
                public override int GetHashCode() => 0;
            }
            [Chunk("nullable-operators.mjs")]
            public static class NullableOperators
            {
                public static int Add(bool leftHas, int left, bool rightHas, int right)
                {
                    Counter.Calls = 0;
                    Counter? a = leftHas ? new Counter(left) : (Counter?)null;
                    Counter? b = rightHas ? new Counter(right) : (Counter?)null;
                    Counter? sum = a + b;
                    return (sum.HasValue ? sum.Value.Value : -1) * 100 + Counter.Calls;
                }
                public static int Equal(bool leftHas, int left, bool rightHas, int right)
                {
                    Counter.Calls = 0;
                    Counter? a = leftHas ? new Counter(left) : (Counter?)null;
                    Counter? b = rightHas ? new Counter(right) : (Counter?)null;
                    bool equal = a == b;
                    return (equal ? 1 : 0) * 10 + Counter.Calls;
                }
            }
            """, """
            import { Add, Equal } from "./nullable-operators.mjs";
            process.stdout.write(JSON.stringify([
              Add(false, 2, false, 3),
              Add(false, 2, true, 3),
              Add(true, 2, false, 3),
              Add(true, 2, true, 3),
              Equal(false, 2, false, 3),
              Equal(false, 2, true, 3),
              Equal(true, 2, false, 3),
              Equal(true, 2, true, 2),
              Equal(true, 2, true, 3)
            ]));
            """);
        Assert.Equal("[-100,-100,-100,501,10,0,0,11,1]", output);
    }

    [Fact]
    public async Task NullablePatternsMatchNullAndUnderlyingValues()
    {
        var output = await RunAsync("""
            using SharpJs.Web;
            public struct Counter
            {
                public int Value;
                public Counter(int value) { Value = value; }
            }
            [Chunk("nullable-patterns.mjs")]
            public static class NullablePatterns
            {
                public static int IntSwitch(bool has, int value)
                {
                    int? number = has ? value : (int?)null;
                    return number switch { null => 7, 0 => 3, 1 => 4, 2 => 5, _ => 9 };
                }
                public static int BoolPattern(bool has, bool value)
                {
                    bool? flag = has ? value : (bool?)null;
                    if (flag is true) return 1;
                    if (flag is false) return 2;
                    return 0;
                }
                public static int StructPattern(bool has, int value)
                {
                    Counter? counter = has ? new Counter(value) : (Counter?)null;
                    if (counter is Counter present) return present.Value > 0 ? 1 : 3;
                    return 2;
                }
            }
            """, """
            import { IntSwitch, BoolPattern, StructPattern } from "./nullable-patterns.mjs";
            process.stdout.write(JSON.stringify([
              IntSwitch(false, 0),
              IntSwitch(true, 0),
              IntSwitch(true, 1),
              IntSwitch(true, 2),
              IntSwitch(true, 8),
              BoolPattern(false, true),
              BoolPattern(true, true),
              BoolPattern(true, false),
              StructPattern(false, 0),
              StructPattern(true, 5),
              StructPattern(true, 0)
            ]));
            """);
        Assert.Equal("[7,3,4,5,9,0,1,2,2,1,3]", output);
    }

    [Fact]
    public async Task NullableValuesCopyByValue()
    {
        var output = await RunAsync("""
            using SharpJs.Web;
            public struct Box
            {
                public int Value;
                public Box(int value) { Value = value; }
            }
            [Chunk("nullable-copy.mjs")]
            public static class NullableCopy
            {
                public static int IntCopy(bool has, int first, int second)
                {
                    int? source = has ? first : (int?)null;
                    int? copy = source;
                    source = second;
                    int left = copy.HasValue ? copy.Value : -1;
                    int right = source.HasValue ? source.Value : -1;
                    return (left + 1) * 100 + (right + 1);
                }
                public static int StructCopy(bool has, int first, int second)
                {
                    Box? source = has ? new Box(first) : (Box?)null;
                    Box? copy = source;
                    Box current = source.GetValueOrDefault();
                    current.Value = second;
                    source = current;
                    int left = copy.HasValue ? copy.Value.Value : -1;
                    int right = source.HasValue ? source.Value.Value : -1;
                    return (left + 1) * 100 + (right + 1);
                }
            }
            """, """
            import { IntCopy, StructCopy } from "./nullable-copy.mjs";
            process.stdout.write(JSON.stringify([
              IntCopy(true, 3, 8),
              IntCopy(false, 3, 8),
              StructCopy(true, 3, 8),
              StructCopy(false, 3, 8)
            ]));
            """);
        Assert.Equal("[409,9,409,9]", output);
    }
}
