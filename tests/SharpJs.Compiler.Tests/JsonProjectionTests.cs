using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>只以实际容器作为序列化根，避免其他调用掩盖 getter 可达性遗漏。</summary>
public sealed class JsonProjectionTests : TranslationTest
{
    [Fact]
    public async Task NestedCollectionRootsProjectPublicValues()
    {
        var result = Compile("""
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            public class Dto
            {
                private int secret;
                public Dto(int n) { secret = n; }
                public bool Active => secret > 0;
                public int Value => secret + 3;
                public uint Bits => (uint)secret;
                public char Tag => 'A';
                public object Box => (uint)secret;
            }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static string List() => JsonSerializer.Serialize(new List<Dto> { new(-1), new(4) });
                public static string Nested() => JsonSerializer.Serialize(new Dictionary<string,List<Dto>> { ["items"] = new() {new(-1)} });
                public static string Vectors() => JsonSerializer.Serialize(new List<Dto[]> { new Dto[]{ new(3) } });
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("toJSON()", js);
        Assert.Contains("String.fromCharCode(this.get_Tag())", js);
        Assert.Contains("this.get_Bits() >>> 0", js);
        Assert.Contains("export function Nested(): string;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const a = { Active: false, Value: 2, Bits: 4294967295, Tag: "A", Box: 4294967295 };
                const b = { Active: true, Value: 7, Bits: 4, Tag: "A", Box: 4 };
                assert.deepEqual(JSON.parse(p.List()), [a, b]);
                assert.deepEqual(JSON.parse(p.Nested()), {items: [a]});
                assert.deepEqual(JSON.parse(p.Vectors()), [[{ ...b, Value: 6, Bits: 3, Box: 3 }]]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task DictionaryAloneRetainsDerivedGettersAndArrayElementRepresentations()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            using System.Text.Json;
            public class Base
            {
                public int X => 8;
                public int Y => 4;
            }
            public class Data : Base
            {
                private int reads;
                public new int X => ++reads;
                public Data? Next { get; set; }
                public int this[int index] => index;
            }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static string Dictionary()
                {
                    var table = new Dictionary<string, Data>();
                    table["__proto__"] = new Data { Next = new Data() };
                    table["gone"] = new Data();
                    table["tail"] = new Data();
                    table.Remove("gone");
                    return JsonSerializer.Serialize(table);
                }
                public static string Unique() => JsonSerializer.Serialize(new HashSet<int> { 1, 1, 3 });
                public static string Queue()
                {
                    var queue = new Queue<int>();
                    queue.Enqueue(1);
                    queue.Enqueue(2);
                    queue.Enqueue(3);
                    return JsonSerializer.Serialize(queue);
                }
                public static string Vector() => JsonSerializer.Serialize(new uint[] { uint.MaxValue, 7 });
                public static string Wide() => JsonSerializer.Serialize(new ulong[] { ulong.MaxValue, 7 });
                public static string Bits() => JsonSerializer.Serialize(new object[] { ulong.MaxValue, long.MinValue, new long[] { -1, 7 }, new double[] { -1, 2.5 } });
                public static string WideScalar() => JsonSerializer.Serialize(ulong.MaxValue);
                public static string Letter() => JsonSerializer.Serialize(new char[] { 'x', 'a' });
                public static string Scalar() => JsonSerializer.Serialize(uint.MaxValue);
                public static string Signed() => JsonSerializer.Serialize(new sbyte[] { -1, 0, 1 });
                public static string Payloads() => JsonSerializer.Serialize(new byte[][] { [], [1], [1, 2], [1, 2, 3, 4] });
                public static string Bytes() => JsonSerializer.Serialize(new byte[] { 0, 255, 1 });
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("toJSON()", js);
        Assert.DoesNotContain("get_Item(", js);
        Assert.Contains("export function Wide(): string;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Dictionary(), '{"__proto__":{"X":1,"Next":{"X":1,"Next":null,"Y":4},"Y":4},"tail":{"X":1,"Next":null,"Y":4}}');
                assert.equal(p.Unique(), '[1,3]');
                assert.equal(p.Queue(), '[1,2,3]');
                assert.equal(p.Vector(), '[4294967295,7]');
                assert.equal(p.Wide(), '[18446744073709551615,7]');
                assert.equal(p.Bits(), '[18446744073709551615,-9223372036854775808,[-1,7],[-1,2.5]]');
                assert.equal(p.WideScalar(), '18446744073709551615');
                assert.equal(p.Letter(), '["x","a"]');
                assert.equal(p.Scalar(), '4294967295');
                assert.equal(p.Signed(), '[-1,0,1]');
                assert.equal(p.Payloads(), '["","AQ==","AQI=","AQIDBA=="]');
                assert.equal(p.Bytes(), '"AP8B"');
                """);
        }
        finally { dir.Delete(true); }
    }
}
