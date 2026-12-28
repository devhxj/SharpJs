using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class InlineTests : TranslationTest
{
    [Fact]
    public void ConstructorReceivesExplicitArgumentsAndGetterReceivesTheCreatedObject()
    {
        var script = CompileAndEmit("""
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
                public static int Read(int value) => new Point(11, value).Y;
            }
            """, "point.js");
        Assert.Contains("x: 11", script);
        Assert.Contains("y: value", script);
        Assert.Contains(".y", script);
        Assert.DoesNotContain("import ", script);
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
