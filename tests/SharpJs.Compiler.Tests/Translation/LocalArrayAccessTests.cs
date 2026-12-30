using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class LocalArrayAccessTests : TranslationTest
{
    [Fact]
    public async Task UnsignedGuardsApplyOnlyToTheCheckedArrayAndStableIndex()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("guard.js")]
            public static class Guarded
            {
                public static int Fetch(int i)
                {
                    var values = new int[] { 10, 11 };
                    return (uint)i < (uint)values.Length ? values[i] : -1;
                }
                public static int Replace(int i, int value)
                {
                    var values = new int[2];
                    if ((uint)i < (uint)values.Length)
                    {
                        values[i] = value;
                        return values[i];
                    }
                    return 0;
                }
            }
            [SharpJs.Web.Chunk("unsafe.js")]
            public static class Unproven
            {
                public static int Other(int i)
                {
                    var a = new int[2];
                    var b = new int[1];
                    return (uint)i < (uint)a.Length ? b[i] : a[i];
                }
                public static int Changed(int i)
                {
                    var a = new int[2];
                    return (uint)i < (uint)a.Length ? a[++i] : -1;
                }
                public static int Signed(int i)
                {
                    var a = new int[2];
                    return i < a.Length ? a[i] : -1;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "guard.js").Content;
        Assert.DoesNotContain("import ", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Fetch, Replace } from "./guard.js";
                import { Changed, Other, Signed } from "./unsafe.js";
                for (const i of [-1, 0, 1, 2, 2147483647]) {
                  const valid = i === 0 || i === 1;
                  assert.equal(Fetch(i), valid ? 10 + i : -1);
                  assert.equal(Replace(i, -10), valid ? -10 : 0);
                }
                for (const run of [() => Other(1), () => Other(2), () => Changed(1), () => Signed(-1)])
                  assert.throws(run, { name: "System.IndexOutOfRangeException" });
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task BoundedLoopsUseTypedArrayAccessThroughLocalAliases()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("arrays.js")]
            public static class Arrays
            {
                public static int Sum(int x)
                {
                    var a = new int[3];
                    var alias = a;
                    for (int i = 0; i < alias.Length; i++) a[i] = x + i;
                    int sum = 0;
                    foreach (int n in a) sum += n;
                    return sum;
                }
                public static int Sign()
                {
                    var values = new uint[2];
                    values[1] = uint.MaxValue;
                    return (int)values[1];
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "arrays.js").Content;
        Assert.DoesNotContain("import ", js);
        Assert.Contains("new Int32Array(3)", js);
        Assert.Contains("new Uint32Array(2)", js);
        Assert.Contains(".length", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Sum, Sign } from "./arrays.js";
                assert.equal(Sum(-2), -3);
                assert.equal(Sum(2147483647), -2147483648);
                assert.equal(Sign(), -1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task EscapedAliasesRetainIdentityAndInvalidStoresEvaluateBothOperands()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("arrays.js")]
            public static class Arrays
            {
                public static int Trace;
                private static int Mark(int digit, int value)
                {
                    Trace = Trace * 10 + digit;
                    return value;
                }
                private static object Publish(int[] values) => values;
                public static int Run(int i)
                {
                    Trace = 0;
                    var a = new int[2];
                    var b = a;
                    object result = Publish(b);
                    a[Mark(1, i)] = Mark(2, i + 3);
                    if (!(result is int[])) return -1;
                    return b[Mark(3, i)];
                }
                public static int WrongLimit()
                {
                    var shortArray = new int[1];
                    var longArray = new int[2];
                    for (int i = 0; i < longArray.Length; i++) shortArray[i] = i;
                    return shortArray[0];
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "arrays.js").Content;
        Assert.Contains("CreateArray(Int32Array", js);
        Assert.Contains("SetArrayElement(", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as a from "./arrays.js";
                assert.equal(a.Run(1), 4);
                assert.equal(a.Trace, 123);
                for (const i of [-1, 2]) {
                  assert.throws(() => a.Run(i), { name: "System.IndexOutOfRangeException" });
                  assert.equal(a.Trace, 12);
                }
                assert.throws(() => a.WrongLimit(), { name: "System.IndexOutOfRangeException" });
                """);
        }
        finally { dir.Delete(true); }
    }
}
