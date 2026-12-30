using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>按原始方法与 IL 范围恢复异常条款和标量操作，核对可观察的求值顺序。</summary>
public sealed class RecoveredRegionTests : TranslationTest
{
    [Fact]
    public async Task SuspendingTasksAndAsyncIteratorsDetachOnlyTheirOwnFilterFrames()
    {
        var result = Compile("""
            using System;
            using System.Threading.Tasks;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static int Trace;
                private static bool Test(int n) { Trace = Trace * 10 + n; return true; }
                public static void Fail()
                {
                    try { throw new InvalidOperationException(); }
                    finally { Trace = Trace * 10 + 9; }
                }
                public static async Task<int> Run(int n)
                {
                    try { await Task.Yield(); Fail(); return -1; }
                    catch (InvalidOperationException) when (Test(n)) { return n; }
                }
                public static async Task<int> Nested()
                {
                    try
                    {
                        try { await Task.Yield(); Fail(); return -1; }
                        catch (ArgumentException) { return -2; }
                    }
                    catch (InvalidOperationException) when (Test(4)) { return 4; }
                }
                public static async IAsyncEnumerable<int> Stream(int n)
                {
                    int result;
                    try { await Task.Yield(); Fail(); result = -1; }
                    catch (InvalidOperationException) when (Test(n)) { result = n; }
                    yield return result;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("export async function Run(", js);
        Assert.Contains("async *[Symbol.asyncIterator]", js);
        Assert.Contains("ResumeHandlers($frame, $frame1)", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const a = p.Run(1), b = p.Run(2);
                const it = p.Stream(3)[Symbol.asyncIterator]();
                const step = it.next();
                assert.equal(p.Trace, 0);
                assert.throws(() => p.Fail(), { name: "System.InvalidOperationException" });
                assert.equal(p.Trace, 9);
                assert.deepEqual(await Promise.all([a, b, step]), [1, 2, { value: 3, done: false }]);
                assert.equal(p.Trace, 9192939);
                assert.equal((await it.next()).done, true);
                assert.throws(() => p.Fail(), { name: "System.InvalidOperationException" });
                assert.equal(p.Trace, 91929399);
                p.__set_Trace(0);
                assert.equal(await p.Nested(), 4);
                assert.equal(p.Trace, 49);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task StringSwitchConsumesOnlyTheComparisonsItReplaces()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("probe.js")] public static class Api
            {
                public static int Range(uint x) => x switch
                {
                   >=0x7ffffff0u and <=0x80000010u => 1,
                   >=0x80000100u and <=0x80000300u => 2,
                   1 or 2 or 3 => 3, 4 or 5 or 6 => 4, 7 or 8 or 9 => 5, _ => 0
                };
                public static int Shifted(uint x)
                {
                    if (x - 0x7ffffff0u <= 0x20u) return 41;
                    if (x - 0x80000200u <= 100u) return 42;
                    return x switch { 50 or 51 or 52 => 1, 53 or 54 => 2, 55 => 3, _ => 0 };
                }
                public static int Text(string x) => x.Trim() switch { "abc"=>1, "def"=>2, "ghi"=>3, "jkl"=>4, "mno"=>5, "pqr"=>6, "stu"=>7, "vwx"=>8, _=>0 };
                public static int Other(string x) { var n = x.Trim().Length; return n + (x switch { "a"=>1, "b"=>2, "c"=>3, "d"=>4, "e"=>5, _=>0 }); }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("case \"abc\":", js);
        Assert.Contains("case \"e\":", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Text(" abc "), 1);
                assert.equal(p.Text("vwx"), 8);
                assert.equal(p.Other("c"), 4);
                assert.equal(p.Other(" c "), 1);
                for (const value of [0x7fffffef,0x7ffffff0,0x7fffffff,0x80000000,0x80000005,0x80000010,0x80000011]) {
                    const inside = value >= 0x7ffffff0 && value <= 0x80000010;
                    assert.equal(p.Range(value), inside ? 1 : 0);
                    assert.equal(p.Shifted(value), inside ? 41 : 0);
                }
                assert.equal(p.Shifted(0x80000202), 42);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task IteratorCatchMatchesItsOwnMoveNextHandler()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static IEnumerable<int> Run(int n)
                {
                    int value;
                    try {value = 10/n;}
                    catch(DivideByZeroException) {value=42;}
                    yield return value;
                    yield return value + n;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("catch (", js);
        Assert.Contains("System.DivideByZeroException", js);
        Assert.Contains("yield ", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.deepEqual([...p.Run(0)], [42, 42]);
                assert.deepEqual([...p.Run(2)], [5, 7]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task FiltersInRecoveredIteratorsRunBeforeTheInnerCleanup()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static int Hits;
                private static bool Filter(int n) { Hits = Hits * 10 + 1; return n == 0; }
                public static IEnumerable<int> Run(int n)
                {
                    Hits = 0;
                    int value = 3;
                    try
                    {
                        try { value = 10 / n; }
                        finally { Hits = Hits * 10 + 2; }
                    }
                    catch (DivideByZeroException) when (Filter(n)) { value = 42; }
                    catch (Exception) { value = 5; }
                    yield return value;
                    yield return Hits;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("BeforeUnwind(", js);
        Assert.Contains("EnterHandler(", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.deepEqual([...p.Run(0)], [42, 12]);
                assert.deepEqual([...p.Run(2)], [5, 2]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task NarrowingSurvivesSuspensionAndUnsignedRangesCrossTheSignBit()
    {
        var result = Compile("""
            using System;
            using System.Threading.Tasks;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static async Task<int> Increment() { byte b = 255; b++; await Task.Yield(); return b; }
                public static async Task<int> IncrementAfter(byte n) { await Task.Yield(); n++; return n; }
                public static async Task<int> Narrow(int n) { await Task.Yield(); return (short)n; }
                public static async Task<int> Truncate(int n) { await Task.Yield(); return (int)(long)(n + 4294967296L); }
                public static int Range(uint x) => x switch { >= 0x7FFF_FFF0u and <= 0x8000_0010u => 1, _=>0 };
                public static int Other(uint x) => x switch { >= 0xFFFF_FFF0u => 1, 3 or 4 or 6=>2, _=>0 };
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("export async function Increment()", js);
        Assert.Contains("export async function Narrow(", js);
        Assert.Contains("& 255", js);
        Assert.Contains(">>> 0", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(await p.Increment(), 0);
                assert.equal(await p.IncrementAfter(255), 0);
                assert.equal(await p.Narrow(32768), -32768);
                assert.equal(await p.Truncate(3), 3);
                for (const n of [0, 0x7fffffef, 0x7ffffff0, 0x7fffffff, 0x80000000, 0x80000005, 0x80000010, 0x80000011, 0xffffffff]) {
                    assert.equal(p.Range(n), +(n >= 0x7ffffff0 && n <= 0x80000010));
                    assert.equal(p.Other(n), +(n >= 0xfffffff0));
                }
                """);
        }
        finally { dir.Delete(true); }
    }
}
