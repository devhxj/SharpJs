using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class InlineTests : TranslationTest
{
    [Fact]
    public async Task FirstUnconditionalInputIsReadOnceWithoutDeferringOtherInputs()
    {
        var result = Compile("""
            using SharpJs.Web;
            [ESModule("read.js")]
            public static class Entry
            {
                [ESInline("globalThis.sample")] private static extern object Read();
                [ESInline("(__arg1 ?? null) === null")] private static extern bool Missing(object input);
                [ESInline("globalThis.allow && __arg1")] private static extern object Guarded(object input);
                [ESInline("__arg1?.value")] private static extern object Optional(object input);
                [ESInline("__arg1()")] private static extern object Call(object input);
                [ESInline("__arg1 ?? __arg2")] private static extern object Choose(object left, object right);
                [ESInline("__arg1")] private static extern object First(object left, object right);
                public static bool Test() => Missing(Read());
                public static bool Condition() => Read() is null;
                public static object When() => Guarded(Read());
                public static object Member() => Optional(Read());
                public static object Fallback() => Choose(Read(), Read());
                public static object Skip() => First(Read(), Read());
                public static object Invoke() => Call(Read());
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "read.js"));
        foreach (var name in new[] { "Test", "Condition", "Member" })
        {
            var statement = Assert.IsType<ReturnStatement>(Assert.Single(methods[name].Body.Body));
            Assert.Empty(Nodes(statement).OfType<ArrowFunctionExpression>());
            Assert.Single(Nodes(statement).OfType<MemberExpression>(), m => m.Property is Identifier { Name: "sample" });
        }
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import * as p from "./read.js";
                import assert from "node:assert/strict";
                let reads = 0, next;
                Object.defineProperty(globalThis, "sample", { get() { reads++; return next(); } });
                for (const value of [0, "", false, null, undefined, { value: 0 }]) {
                  next = () => value;
                  reads = 0;
                  assert.equal(p.Test(), value === null || value === undefined);
                  assert.equal(p.Condition(), value === null || value === undefined);
                  assert.equal(p.Member(), value?.value);
                  assert.equal(reads, 3);
                }
                globalThis.allow = false;
                reads = 0;
                next = () => reads;
                assert.equal(p.When(), false);
                assert.equal(p.Fallback(), 2);
                assert.equal(p.Skip(), 4);
                assert.equal(reads, 5);
                next = () => function () { return this; };
                assert.equal(p.Invoke(), undefined);
                const failure = new Error("getter");
                next = () => { throw failure; };
                for (const method of [p.Test, p.Condition, p.Member, p.When, p.Fallback, p.Skip, p.Invoke]) {
                  reads = 0;
                  assert.throws(method, error => error === failure);
                  assert.equal(reads, 1);
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ConstructorReceivesExplicitArgumentsAndGetterReceivesTheCreatedObject()
    {
        var result = Compile("""
            using SharpJs.Web;
            public class Point
            {
                [ESInline("({ x: __arg1, y: __arg2 })")]
                public extern Point(int x, int y);
                public extern int Y { [ESInline("__arg1.y")] get; }
            }
            [ESModule("point.js")]
            public static class Entry
            {
                [ESInline("globalThis.mark(__arg1)")] private static extern int Mark(int x);
                [ESInline("globalThis.save(__arg1)")] private static extern void Save(Point point);
                public static int Read(int value) => new Point(11, value).Y;
                public static int WithEffects(int value) => new Point(Mark(11), Mark(value)).Y;
                public static int Store(int value)
                {
                    var point = new Point(11, value);
                    Save(point);
                    return point.Y;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "point.js");
        Assert.Empty(module.Body.OfType<ImportDeclaration>());
        var functions = Functions(module);
        Assert.Empty(Nodes(functions["Read"]).OfType<ObjectExpression>());
        Assert.Equal("value", Assert.IsType<Identifier>(
            Assert.Single(Nodes(functions["Read"]).OfType<ReturnStatement>()).Argument).Name);
        Assert.Single(Nodes(functions["Store"]).OfType<ObjectExpression>());
        Assert.Contains(Nodes(functions["Store"]).OfType<MemberExpression>(), m => m.Property is Identifier { Name: "y" });
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import { Read, WithEffects, Store } from "./point.js";
                import assert from "node:assert/strict";
                const events = [];
                globalThis.mark = x => { events.push(x); return x; };
                globalThis.save = point => { assert.deepEqual(point, { x: 11, y: 42 }); point.y++; };
                assert.equal(Read(42), 42);
                assert.equal(WithEffects(42), 42);
                assert.deepEqual(events, [11, 42]);
                assert.equal(Store(42), 43);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void InlineExpressionReordersParametersWithoutImportingAWrapper()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("area.js")]
            public static class Area
            {
                [ESInline("Math.max(__arg2, __arg1)")]
                private static extern double Max(double a, double b);
                public static double Longer(double width, double height) => Max(width, height);
            }
            """;

        AssertScriptEqual("""
            export function Longer(width, height) {
              return Math.max(height, width);
            }

            """, CompileAndEmit(code, "area.js"));
    }

    [Fact]
    public void PlaceholderInsideStringRemainsLiteral()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("format.js")]
            public static class Format
            {
                [ESInline("'__arg1:' + __arg1")]
                private static extern string Prefix(string text);
                public static string Display(string text) => Prefix(text);
            }
            """;

        AssertScriptEqual("""
            export function Display(text) {
              return '__arg1:' + text;
            }

            """, CompileAndEmit(code, "format.js"));
    }

    [Fact]
    public void GetterUsesReceiverAsFirstArgument()
    {
        var code = """
            using SharpJs.Web;

            public class Element
            {
                public extern double Width { [ESInline("__arg1.clientWidth")] get; }
            }

            [ESModule("layout.js")]
            public static class Layout
            {
                public static double Measure(Element element) => element.Width;
            }
            """;

        AssertScriptEqual("""
            export function Measure(element) {
              return element.clientWidth;
            }

            """, CompileAndEmit(code, "layout.js"));
    }

    [Fact]
    public void RepeatedOperandEvaluatesTheCallOnlyOnce()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("clock.js")]
            public static class Clock
            {
                [ESInline("Date.now()")] private static extern double Now();
                [ESInline("__arg1 + __arg1")] private static extern double Double(double x);
                public static double Sample() => Double(Now());
            }
            """;

        AssertScriptEqual("""
            export function Sample() {
              const value = Date.now();
              return value + value;
            }

            """, CompileAndEmit(code, "clock.js"));
    }
}
