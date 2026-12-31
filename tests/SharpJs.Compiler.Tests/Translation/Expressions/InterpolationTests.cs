using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class InterpolationTests : TranslationTest
{
    [Fact]
    public async Task PrimitiveHolesAreFormattedOnceWithNoHandlerImports()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("inline.js")]
            public static class Inline
            {
                public static string Hex(int x) => $"{x:X4}";
                public static string Binary(int x) => $"{x:b5}";
                public static string Padded(int x) => $"[{x,6:x4}][{x,-4}]";
                public static string Natural(uint u, bool b, char c, string s) => $"{u}/{b}/{c}/[{s,-4}]";
                public static string Signed(int x) => $"{x}";
                private static int trace;
                private static int Read(int digit) => trace = trace * 10 + digit;
                public static string Ordered()
                {
                    trace = 0;
                    return $"{Read(1),3}/{Read(2):X2}/{Read(3)}";
                }
            }
            [SharpJs.Web.Chunk("handler.js")]
            public static class Handler
            {
                public static string Decimal(int x) => $"[{x:D4}]";
                public static string Custom(double x) => $"[{x:F2}]";
                public static string Mutate(int x) => $"{x++}:{x}";
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "inline.js");
        Assert.Empty(module.Body.OfType<ImportDeclaration>());
        var functions = Functions(module);
        Assert.Single(MemberCalls(functions["Hex"], "toUpperCase"));
        Assert.Empty(Nodes(functions["Hex"]).OfType<TemplateLiteral>());
        Assert.Equal(3, Calls(functions["Ordered"], "Read").Count());
        var fallback = Functions(Parse(result, "handler.js"));
        Assert.Empty(Calls(fallback["Decimal"], "AppendFormattedFormat"));
        Assert.Single(MemberCalls(fallback["Decimal"], "padStart"));
        Assert.Single(Calls(fallback["Custom"], "AppendFormattedFormat"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as i from "./inline.js";
                import * as h from "./handler.js";
                assert.equal(i.Hex(-1), "FFFFFFFF");
                assert.equal(i.Hex(10), "000A");
                assert.equal(i.Hex(-2147483648), "80000000");
                assert.equal(i.Binary(9), "01001");
                assert.equal(i.Binary(-1), "1".repeat(32));
                assert.equal(i.Padded(10), "[  000a][10  ]");
                assert.equal(i.Padded(-1), "[ffffffff][-1  ]");
                assert.equal(i.Natural(4294967295, true, "A", "🦊"), "4294967295/True/A/[🦊  ]");
                assert.equal(i.Natural(0, false, "猫", null), "0/False/猫/[    ]");
                assert.equal(i.Signed(-17), "-17");
                assert.equal(i.Ordered(), "  1/0C/123");
                assert.equal(h.Decimal(-23), "[-0023]");
                assert.equal(h.Custom(1.25), "[1.25]");
                assert.equal(h.Mutate(2147483647), "2147483647:-2147483648");
                """);
        }
        finally { dir.Delete(true); }
    }
}
