using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class TaskOrderTests : SyntaxTest
{
    [Fact]
    public Task All() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            var t = Task.WhenAll(a.Task, b.Task);
            complete();
            var pair = await t;
            return pair[0] * 10 + pair[1];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateInlineArray, GetInlineArrayElementReference, InlineArrayAsReadOnlySpan } from "./bcl/SpanModule.js";
        import { CreateTypedCompletionSource, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetResult, SourceTask, TagTask, WhenAllSpanResults } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          function complete() {
            if ((x | 0) < 0) {
              SetResult(b, 2);
              SetResult(a, x);
            } else {
              SetResult(a, x);
              SetResult(b, 2);
            }
          }
          const a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          const b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          const value = CreateInlineArray(2, null, false);
          const reference2 = GetInlineArrayElementReference(value, 0);
          const value4 = TagTask(SourceTask(a), "System.Threading.Tasks.Task<System.Int32>");
          reference2.set(value4);
          const reference = GetInlineArrayElementReference(value, 1);
          const value3 = TagTask(SourceTask(b), "System.Threading.Tasks.Task<System.Int32>");
          reference.set(value3);
          const value2 = TagTask(WhenAllSpanResults(InlineArrayAsReadOnlySpan(value, 2), "System.Int32[]", $array$int32), "System.Threading.Tasks.Task<System.Int32[]>");
          complete();
          const awaiter = GetAwaiter(value2);
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          const array = GetAwaiterResult(awaiter);
          return (GetArrayElement(array, 0, false) | 0) * 10 + (GetArrayElement(array, 1, false) | 0) | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Any() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            var t = Task.WhenAny(a.Task, b.Task);
            complete();
            var winner = await t;
            return winner == a.Task ? 1 : 2;
        }
        """,
        """
        import { CreateTypedCompletionSource, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetResult, SourceTask, TagTask, WhenAnyPair } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          function complete() {
            if ((x | 0) < 0) {
              SetResult(b, 2);
              SetResult(a, x);
            } else {
              SetResult(a, x);
              SetResult(b, 2);
            }
          }
          const a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          const b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          const value = TagTask(WhenAnyPair(TagTask(SourceTask(a), "System.Threading.Tasks.Task<System.Int32>"), TagTask(SourceTask(b), "System.Threading.Tasks.Task<System.Int32>")), "System.Threading.Tasks.Task<System.Threading.Tasks.Task<System.Int32>>");
          complete();
          const awaiter = GetAwaiter(value);
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return TagTask(GetAwaiterResult(awaiter), "System.Threading.Tasks.Task<System.Int32>") !== TagTask(SourceTask(a), "System.Threading.Tasks.Task<System.Int32>") ? 2 : 1;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CompletedAny() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            complete();
            var winner = await Task.WhenAny(a.Task, b.Task);
            return await winner;
        }
        """,
        """
        import { CreateTypedCompletionSource, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetResult, SourceTask, TagTask, WhenAnyPair } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          function complete() {
            if ((x | 0) < 0) {
              SetResult(b, 2);
              SetResult(a, x);
            } else {
              SetResult(a, x);
              SetResult(b, 2);
            }
          }
          const a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          const b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          complete();
          const awaiter2 = GetAwaiter(TagTask(WhenAnyPair(TagTask(SourceTask(a), "System.Threading.Tasks.Task<System.Int32>"), TagTask(SourceTask(b), "System.Threading.Tasks.Task<System.Int32>")), "System.Threading.Tasks.Task<System.Threading.Tasks.Task<System.Int32>>"));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const awaiter = GetAwaiter(TagTask(GetAwaiterResult(awaiter2), "System.Threading.Tasks.Task<System.Int32>"));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return GetAwaiterResult(awaiter);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Reverse() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            var t = Task.WhenAll(b.Task, a.Task);
            complete();
            var pair = await t;
            return pair[0] * 10 + pair[1];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateInlineArray, GetInlineArrayElementReference, InlineArrayAsReadOnlySpan } from "./bcl/SpanModule.js";
        import { CreateTypedCompletionSource, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetResult, SourceTask, TagTask, WhenAllSpanResults } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          function complete() {
            if ((x | 0) < 0) {
              SetResult(b, 2);
              SetResult(a, x);
            } else {
              SetResult(a, x);
              SetResult(b, 2);
            }
          }
          const a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          const b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          const value = CreateInlineArray(2, null, false);
          const reference2 = GetInlineArrayElementReference(value, 0);
          const value4 = TagTask(SourceTask(b), "System.Threading.Tasks.Task<System.Int32>");
          reference2.set(value4);
          const reference = GetInlineArrayElementReference(value, 1);
          const value3 = TagTask(SourceTask(a), "System.Threading.Tasks.Task<System.Int32>");
          reference.set(value3);
          const value2 = TagTask(WhenAllSpanResults(InlineArrayAsReadOnlySpan(value, 2), "System.Int32[]", $array$int32), "System.Threading.Tasks.Task<System.Int32[]>");
          complete();
          const awaiter = GetAwaiter(value2);
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          const array = GetAwaiterResult(awaiter);
          return (GetArrayElement(array, 0, false) | 0) * 10 + (GetArrayElement(array, 1, false) | 0) | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AwaitTwice() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            complete();
            return await a.Task + await a.Task + await b.Task;
        }
        """,
        """
        import { CreateTypedCompletionSource, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetResult, SourceTask, TagTask } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          function complete() {
            if ((x | 0) < 0) {
              SetResult(b, 2);
              SetResult(a, x);
            } else {
              SetResult(a, x);
              SetResult(b, 2);
            }
          }
          const a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          const b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          complete();
          const awaiter3 = GetAwaiter(TagTask(SourceTask(a), "System.Threading.Tasks.Task<System.Int32>"));
          if (!IsAwaiterCompleted(awaiter3)) {
            try {
              await awaiter3.$task;
            } catch { }
          }
          const value2 = GetAwaiterResult(awaiter3);
          const awaiter2 = GetAwaiter(TagTask(SourceTask(a), "System.Threading.Tasks.Task<System.Int32>"));
          if (!IsAwaiterCompleted(awaiter2)) {
            try {
              await awaiter2.$task;
            } catch { }
          }
          const value = value2 + GetAwaiterResult(awaiter2) | 0;
          const awaiter = GetAwaiter(TagTask(SourceTask(b), "System.Threading.Tasks.Task<System.Int32>"));
          if (!IsAwaiterCompleted(awaiter)) {
            try {
              await awaiter.$task;
            } catch { }
          }
          return value + GetAwaiterResult(awaiter) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FirstWins() => Check(
        """
        public static async Task<int> Run(int x)
        {
            var a = new TaskCompletionSource<int>();
            var b = new TaskCompletionSource<int>();
            void complete()
            {
                if (x < 0)
                {
                    b.SetResult(2);
                    a.SetResult(x);
                }
                else
                {
                    a.SetResult(x);
                    b.SetResult(2);
                }
            }

            complete();
            bool second = a.TrySetResult(11);
            return second ? 11 : await a.Task;
        }
        """,
        """
        import { CreateTypedCompletionSource, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetResult, SourceTask, TagTask, TrySetResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          function complete() {
            if ((x | 0) < 0) {
              SetResult(b, 2);
              SetResult(a, x);
            } else {
              SetResult(a, x);
              SetResult(b, 2);
            }
          }
          let result;
          const a = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          const b = CreateTypedCompletionSource("System.Threading.Tasks.TaskCompletionSource<System.Int32>", "System.Int32");
          complete();
          if (TrySetResult(a, 11)) {
            result = 11;
          } else {
            const awaiter = GetAwaiter(TagTask(SourceTask(a), "System.Threading.Tasks.Task<System.Int32>"));
            if (!IsAwaiterCompleted(awaiter)) {
              try {
                await awaiter.$task;
              } catch { }
            }
            result = GetAwaiterResult(awaiter);
          }
          return result;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
