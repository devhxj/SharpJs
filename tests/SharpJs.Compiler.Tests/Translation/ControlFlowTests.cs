using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class ControlFlowTests : TranslationTest
{
    [Fact]
    public void ConditionalReturnsUseNativeIfElse()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("choice.js")]
            public static class Choice
            {
                public static string Pick(bool first, string a, string b)
                {
                    if (first) return a;
                    return b;
                }
            }
            """;

        AssertScriptEqual("""
            export function Pick(first, a, b) {
              let s0;
              s0 = first;
              if (s0) {
                return a;
              } else {
                return b;
              }
            }

            """, CompileAndEmit(code, "choice.js"));
    }

    [Fact]
    public void VoidMethodUsesExplicitReturn()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("empty.js")]
            public static class Entry
            {
                public static void Run() { }
            }
            """;

        AssertScriptEqual("""
            export function Run() {
              return;
            }

            """, CompileAndEmit(code, "empty.js"));
    }

    [Fact]
    public void SignedComparisonUsesBooleanReturn()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("compare.js")]
            public static class Compare
            {
                public static bool Greater(double a, double b) => a > b;
            }
            """;

        AssertScriptEqual("""
            export function Greater(a, b) {
              return a > b;
            }

            """, CompileAndEmit(code, "compare.js"));
    }

    [Fact]
    public void StringConcatCallsOneSelfHostedBinding()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("features/greetings.js")]
            public static class Greetings
            {
                public static string Create(string name) => "Hello, " + name;
            }
            """;

        var files = CompileAndEmitAll(code);
        Assert.DoesNotContain("runtime.mjs", files.Keys);
        AssertScriptEqual("""
            import { _ed4005d0c4e10889 as _ab191f65561df436 } from "../__bindings.js";

            export function Create(name) {
              return _ab191f65561df436("Hello, ", name);
            }

            """, files["features/greetings.js"]);
    }

    [Fact]
    public void LongConstantSignExtensionIsPreserved()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("numbers.js")]
            public static class Numbers
            {
                public static long MinusOne() => -1L;
                public static long UnsignedMax() => 4294967295L;
            }
            """;

        AssertScriptEqual("""
            export function MinusOne() {
              return -1n;
            }
            export function UnsignedMax() {
              return 4294967295n;
            }

            """, CompileAndEmit(code, "numbers.js"));
    }
}
