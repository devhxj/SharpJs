using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>同名业务声明保留原拼写，宿主读取只在实际被遮蔽的位置写出全局对象。</summary>
public sealed class GlobalReferenceTests : TranslationTest
{
    [Fact]
    public void TypeDeclarationsProtectOnlyTheGlobalTypesTheyUse()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Shape] public class Array { public string[] Names { get; set; } }
            [Shape] public class Int32Array { public int[] Amounts { get; set; } }
            [Shape] public class Promise { public System.Threading.Tasks.Task Done { get; set; } }
            [Shape] public class Omit { public int Count { get; set; } }
            [Chunk("probe.js")] public static class Probe
            {
                public static Array Names(Array value) => value;
                public static Int32Array Amounts(Int32Array value) => value;
                public static Promise Done(Promise value) => value;
                public static Omit Count(Omit value) => value;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Matches(@"type Array\$[a-f0-9]+ = \{ Names: Array<string> \}", dts);
        Assert.Matches(@"type Int32Array\$[a-f0-9]+ = \{ Amounts: Int32Array \}", dts);
        Assert.Matches(@"type Promise\$[a-f0-9]+ = \{ Done: Promise<void> \}", dts);
        Assert.Contains("type Omit = { Count: number }", dts);
        Assert.Contains("export function Count(value: Omit): Omit;", dts);
    }

    [Fact]
    public async Task IntrinsicsAndLocalNamesRemainSeparateInSiblingFunctions()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")] public static class Probe
            {
                public static int Multiply(int Math, int amount) => Math * amount;
                public static int Square(int x) => x * x;
                public static char Letter(int String) => (char)(String + 1);
                public static ulong Bits(ulong BigInt) => BigInt + 1;
                public static int[] Vector(int Int32Array) => new int[Int32Array];
                public static double Limit(int Infinity) => Infinity == 0 ? double.PositiveInfinity : double.NaN;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var functions = Functions(Parse(result, "probe.js"));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("export function Multiply(Math: number, amount: number)", dts);
        Assert.Equal("Math", Assert.IsType<Identifier>(functions["Multiply"].Params[0]).Name);
        Assert.IsType<MemberExpression>(Assert.IsType<MemberExpression>(
            Assert.Single(MemberCalls(functions["Multiply"], "imul")).Callee).Object);
        Assert.Equal("Math", Assert.IsType<Identifier>(Assert.IsType<MemberExpression>(
            Assert.Single(MemberCalls(functions["Square"], "imul")).Callee).Object).Name);
        Assert.DoesNotContain(result.Files, f => f.RelativePath == "globalThis.js");
        await Run(result, """
            assert.equal(api.Multiply(7, -3), -21);
            assert.equal(api.Square(9), 81);
            assert.equal(api.Square(2147483647), 1);
            assert.equal(api.Letter(64), "A");
            assert.equal(api.Bits(18446744073709551615n), 0n);
            assert.equal(api.Vector(2).constructor, Int32Array);
            assert.equal(api.Limit(0), Infinity);
            assert.ok(Number.isNaN(api.Limit(1)));
            """);
    }

    [Fact]
    public async Task TemplateFreeReferencesDoNotCaptureParametersPropertiesOrTheReceiver()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("probe.js")] public static class Probe
            {
                public static int Math(int x) => x * 3;
                public static int check = 1;
                [Snippet("(({ Math }) => Math + ({ Math: __arg1 }).Math)({ Math: 5 }) + Math.abs(__arg1)")]
                private static extern int Template(int amount);
                [Snippet("({ Math }).Math.max(__arg1, 6)")] private static extern int Shorthand(int x);
                [Snippet("check(__arg1)")] private static extern int Invoke(int x);
                [Snippet("check" + "\u0060hello\u0060")] private static extern int Tag();
                public static int Total(int value) => Math(value) + Template(value) + Shorthand(value) + Invoke(value) + Tag();
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "probe.js");
        var methods = Functions(module);
        Assert.Single(Calls(methods["Total"], "Math"));
        Assert.Contains("export function Math(x: number): number;", Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content);
        await Run(result, """
            globalThis.check = function (input) {
                assert.equal(this, undefined);
                return input[0] === "hello" ? 20 : input + 1;
            };
            assert.equal(api.check, 1);
            assert.equal(api.Math(2), 6);
            assert.equal(api.Total(-2), -6 + 5 + 6 - 1 + 20);
            delete globalThis.check;
            """);
    }

    [Fact]
    public async Task ExplicitBigIntConversionInsideSnippetRunsBeforeWideArithmetic()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("probe.js")] public static class Probe
            {
                [Snippet("BigInt.asIntN(64, __arg1)")]
                private static extern long Read(string text);
                [Snippet("BigInt.asUintN(64, __arg1)")]
                private static extern ulong ReadUnsigned(string text);
                public static long Add(string text) => Read(text) + 1;
                public static ulong AddUnsigned(string text) => ReadUnsigned(text) + 1;
                public static long Chain(long a, long b) => (a + b) * 3 - b;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        await Run(result, """
            assert.equal(api.Add("3"), 4n);
            assert.equal(api.AddUnsigned("-1"), 0n);
            assert.throws(() => api.Add("3.5"), SyntaxError);
            assert.equal(api.Chain(0x7fffffffffffffffn, 1n), 0x7fffffffffffffffn);
            """);
        var methods = Functions(Parse(result, "probe.js"));
        Assert.Single(MemberCalls(methods["Chain"], "asIntN"));
    }

    [Fact]
    public async Task ShadowingGlobalThisUsesOneCollisionFreeLeafForTheWholeGraph()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("globalThis.js")] public static class Other
            {
                public static int Product(int Math, int globalThis) => Math * globalThis;
            }
            [Chunk("probe.js")] public static class Probe
            {
                public static int globalThis = 4;
                public static int globalObject = 3;
                [Snippet("globalThis.Math.floor(__arg1)")] private static extern int Truncate(double x);
                public static int Read(int Math) => Truncate(3.4) + globalObject + Other.Product(Math, globalThis) + Math * globalThis;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var leaf = Assert.Single(result.Files, f => f.RelativePath.StartsWith("globalThis$", StringComparison.Ordinal));
        Assert.Equal("globalThis$1.js", leaf.RelativePath);
        Assert.Equal("globalObject$1", ImportedName(Parse(result, "probe.js"), "./globalThis%241.js", "globalObject"));
        Assert.Equal("globalObject", ImportedName(Parse(result, "globalThis.js"), "./globalThis%241.js", "globalObject"));
        await Run(result, """
            assert.equal(api.globalThis, 4);
            assert.equal(api.globalObject, 3);
            assert.equal(api.Read(2), 22);
            """);
    }

    private static async Task Run(CompilationResult result, string assertions)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, $$"""
                import assert from "node:assert/strict";
                import * as api from "./probe.js";
                {{assertions}}
                """);
        }
        finally { directory.Delete(true); }
    }
}
