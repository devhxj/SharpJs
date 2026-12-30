using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class RuntimeTests : TranslationTest
{
    [Fact]
    public void ApplicationStructWithAnInlineArrayPrefixKeepsItsOwnStorage()
    {
        var files = CompileAndEmitAll("""
            using SharpJs.Web;
            namespace System.Runtime.CompilerServices
            {
                internal struct InlineArrayRecord { public int Number; }
            }
            [Chunk("app.js")]
            public static class App
            {
                public static int Read()
                {
                    System.Runtime.CompilerServices.InlineArrayRecord value = default;
                    value.Number = 42;
                    return value.Number;
                }
            }
            """);
        Assert.Contains("InlineArrayRecord", files["app.js"]);
        Assert.DoesNotContain("CreateInlineArray", files["app.js"]);
    }

    [Fact]
    public void Int32ElementReadChecksBoundsAndCoercesTheResult()
    {
        var code = """
            using SharpJs.Web;

            [Chunk("array.js")]
            public static class Elements
            {
                public static int Read(int[] items, int index) => items[index];
            }
            """;

        AssertScriptEqual("""
            import { AdoptArray, CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";

            export function Read(items, index) {
              AdoptArray(items, "System.Int32[]", $array$int32);
              index = index | 0;
              return GetArrayElement(items, index, false) | 0;
            }

            function $array$int32($length) {
              return CreateArray(Int32Array, $length, "System.Int32", null);
            }

            """, CompileAndEmit(code, "array.js"));
    }

    [Fact]
    public void DelegateInvocationChecksTheReceiverBeforeCalling()
    {
        var code = """
            using SharpJs.Web;

            [Chunk("invoke.js")]
            public static class Callbacks
            {
                public static double Apply(System.Func<double, double> fn, double value) => fn(value);
            }
            """;

        AssertScriptEqual("""
            import { EnsureNotNull } from "./bcl/RuntimeModule.js";

            export function Apply(fn, value) {
              return EnsureNotNull(fn)(value);
            }

            """, CompileAndEmit(code, "invoke.js"));
    }

    [Fact]
    public void CompletedTaskUsesPromiseWithoutAnAsyncStateMachine()
    {
        var code = """
            using SharpJs.Web;
            using System.Threading.Tasks;

            [Chunk("async.js")]
            public static class AsyncApi
            {
                public static Task<string> Echo(string text) => Task.FromResult(text);
            }
            """;

        var files = CompileAndEmitAll(code);
        Assert.DoesNotContain("class ", files["async.js"]);
        AssertScriptEqual("""
            import { TagTask, TaskFromResult } from "./bcl/TaskModule.js";

            export function Echo(text) {
              return TagTask(TaskFromResult(text), "System.Threading.Tasks.Task<System.String>");
            }

            """, files["async.js"]);
        AssertScriptEqual("""
            export function Echo(text: string): Promise<string>;

            """, files["async.d.ts"]);
    }

    [Fact]
    public void ValueTaskBooleanResultIsConvertedBeforeResolvingThePromise()
    {
        var code = """
            using SharpJs.Web;
            using System.Threading.Tasks;

            [Chunk("async.js")]
            public static class AsyncApi
            {
                public static ValueTask<bool> Ready() => ValueTask.FromResult(true);
            }
            """;

        AssertScriptEqual("""
            import { TaskFromResult } from "./bcl/TaskModule.js";

            export function Ready() {
              return TaskFromResult(true);
            }

            """, CompileAndEmit(code, "async.js"));
    }

    [Theory]
    [InlineData("Task.CompletedTask")]
    [InlineData("Task.FromResult(1)")]
    public void ConfigureAwaitOptionsCannotUseTheBooleanBinding(string task)
    {
        var result = Compile($$"""
            using SharpJs.Web;
            using System.Threading.Tasks;

            [Chunk("async.js")]
            public static class AsyncApi
            {
                public static async Task Run() => await {{task}}.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
            }
            """);

        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == Diagnostics.DiagnosticIds.UnmappedApi &&
            d.Message.Contains("::ConfigureAwait(System.Threading.Tasks.ConfigureAwaitOptions)", StringComparison.Ordinal));
    }

    [Fact]
    public void ExplicitThrowKeepsExceptionTypeAndMessage()
    {
        var code = """
            using SharpJs.Web;

            [Chunk("errors.js")]
            public static class Errors
            {
                public static void Fail() => throw new System.InvalidOperationException("closed");
            }
            """;

        AssertScriptEqual("""
            import { CreateException } from "./bcl/ExceptionModule.js";

            export function Fail() {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "closed", null, null);
            }

            """, CompileAndEmit(code, "errors.js"));
    }

    [Fact]
    public void WhileLoopUsesTheUpdatedParameterOnEveryIteration()
    {
        var code = """
            using SharpJs.Web;

            [Chunk("loops.js")]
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
              while (n > 0) {
                n = n - 1 | 0;
              }
              return n;
            }

            """, CompileAndEmit(code, "loops.js"));
    }
}
