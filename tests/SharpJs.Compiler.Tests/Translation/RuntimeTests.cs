using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class RuntimeTests : TranslationTest
{
    [Fact]
    public void Int32ElementReadChecksBoundsAndCoercesTheResult()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("array.js")]
            public static class Elements
            {
                public static int Read(int[] items, int index) => items[index];
            }
            """;

        AssertScriptEqual("""
            import { __sjs_arrGet } from "./runtime.mjs";

            export function Read(items, index) {
              index = index | 0;
              let s0;
              let s1;
              s0 = items;
              s1 = index;
              s0 = __sjs_arrGet(s0, s1, false) | 0;
              return s0;
            }

            """, CompileAndEmit(code, "array.js"));
    }

    [Fact]
    public void DelegateInvocationChecksTheReceiverBeforeCalling()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("invoke.js")]
            public static class Callbacks
            {
                public static double Apply(System.Func<double, double> fn, double value) => fn(value);
            }
            """;

        AssertScriptEqual("""
            import { __sjs_nullCheck } from "./runtime.mjs";

            export function Apply(fn, value) {
              let s0;
              let s1;
              s0 = fn;
              s1 = value;
              s0 = __sjs_nullCheck(s0)(s1);
              return s0;
            }

            """, CompileAndEmit(code, "invoke.js"));
    }

    [Fact]
    public void CompletedTaskUsesPromiseWithoutAnAsyncStateMachine()
    {
        var code = """
            using SharpJs.Web;
            using System.Threading.Tasks;

            [ESModule("async.js")]
            public static class AsyncApi
            {
                public static Task<string> Echo(string text) => Task.FromResult(text);
            }
            """;

        var files = CompileAndEmitAll(code);
        Assert.DoesNotContain("__types.js", files.Keys);
        AssertScriptEqual("""
            import { __sjs_taskFromResult } from "./runtime.mjs";

            export function Echo(text) {
              let s0;
              s0 = text;
              s0 = __sjs_taskFromResult(s0);
              return s0;
            }

            """, files["async.js"]);
        AssertScriptEqual("""
            export function Echo(text: string): Promise<string>;

            """, files["async.d.ts"]);
    }

    [Fact]
    public void ExplicitThrowKeepsExceptionTypeAndMessage()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("errors.js")]
            public static class Errors
            {
                public static void Fail() => throw new System.InvalidOperationException("closed");
            }
            """;

        AssertScriptEqual("""
            import { __sjs_newEx } from "./runtime.mjs";

            export function Fail() {
              let s0;
              s0 = "closed";
              s0 = __sjs_newEx("System.InvalidOperationException", s0, null);
              throw s0;
            }

            """, CompileAndEmit(code, "errors.js"));
    }

    [Fact]
    public void WhileLoopUsesTheUpdatedParameterOnEveryIteration()
    {
        var code = """
            using SharpJs.Web;

            [ESModule("loops.js")]
            public static class Loops
            {
                public static int Countdown(int n)
                {
                    while (n > 0) n--;
                    return n;
                }
            }
            """;

        AssertScriptEqual("""
            export function Countdown(n) {
              n = n | 0;
              let s0;
              let s1;
              while (true) {
                s0 = n;
                s1 = 0;
                if (!((s0 | 0) > (s1 | 0))) {
                  break;
                }
                s0 = n;
                s1 = 1;
                s0 = s0 - s1 | 0;
                n = s0;
              }
              return n;
            }

            """, CompileAndEmit(code, "loops.js"));
    }
}
