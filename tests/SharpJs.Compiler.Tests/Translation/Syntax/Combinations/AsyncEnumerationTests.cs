using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class AsyncEnumerationTests : SyntaxTest
{
    [Fact]
    public Task LoopAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              await 0;
              yield i;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                await Task.Yield();
                yield return i + 1;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              await 0;
              yield i + 1 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              await 0;
              yield i;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              await 0;
              yield i;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              await 0;
              yield i;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                await Task.Yield();
                yield return i + 1;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              await 0;
              yield i + 1 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 3)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace = trace * 5 + 1;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 3) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 + 1 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              await 0;
              yield i;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              await 0;
              yield i;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              return;
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              return;
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              return;
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              return;
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              return;
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              return;
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              return;
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              return;
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                await Task.Yield();
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            try {
              await 0;
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                await Task.Yield();
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            try {
              await 0;
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallySkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                await Task.Yield();
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            try {
              await 0;
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                await Task.Yield();
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value2 = Values(x);
          try {
            const value3 = GetNone();
            const value = EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value3);
            try {
              const awaiter2 = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
              if (!IsAwaiterCompleted(awaiter2)) {
                try {
                  await awaiter2.$task;
                } catch { }
              }
              if (GetAwaiterResult(awaiter2)) {
                sum = EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value ?? null) !== null) {
                const awaiter = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            try {
              await 0;
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                await Task.Yield();
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            try {
              await 0;
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                await Task.Yield();
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            const value2 = GetNone();
            const value = EnsureNotNull(values).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value2);
            try {
              while (true) {
                const awaiter2 = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
                if (!IsAwaiterCompleted(awaiter2)) {
                  try {
                    await awaiter2.$task;
                  } catch { }
                }
                if (!GetAwaiterResult(awaiter2)) {
                  break;
                }
                const first = EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                for await (const item of values) {
                  sum = sum + Math.imul(first, item) | 0;
                  break;
                }
              }
            } finally {
              if ((value ?? null) !== null) {
                const awaiter = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            try {
              await 0;
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                await Task.Yield();
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            try {
              await 0;
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                await Task.Yield();
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value3 = Values(x);
          try {
            const value4 = GetNone();
            const value2 = EnsureNotNull(value3).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value4);
            try {
              while (true) {
                const awaiter2 = GetAwaiter(EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
                if (!IsAwaiterCompleted(awaiter2)) {
                  try {
                    await awaiter2.$task;
                  } catch { }
                }
                if (GetAwaiterResult(awaiter2)) {
                  const value = EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                  trace = trace + value | 0;
                  sum = sum + trace | 0;
                  continue;
                }
                break;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                const awaiter = GetAwaiter(EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            try {
              await 0;
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    await Task.Yield();
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            try {
              try {
                await 0;
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = trace * 10 + 3 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    await Task.Yield();
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            try {
              try {
                await 0;
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = trace * 10 + 3 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    await Task.Yield();
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            try {
              try {
                await 0;
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = trace * 10 + 3 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    await Task.Yield();
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value2 = Values(x);
          try {
            const value3 = GetNone();
            const value = EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value3);
            try {
              const awaiter2 = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
              if (!IsAwaiterCompleted(awaiter2)) {
                try {
                  await awaiter2.$task;
                } catch { }
              }
              if (GetAwaiterResult(awaiter2)) {
                sum = EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value ?? null) !== null) {
                const awaiter = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            try {
              try {
                await 0;
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = trace * 10 + 3 | 0;
            }
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    await Task.Yield();
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            try {
              try {
                await 0;
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = trace * 10 + 3 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    await Task.Yield();
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            const value2 = GetNone();
            const value = EnsureNotNull(values).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value2);
            try {
              while (true) {
                const awaiter2 = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
                if (!IsAwaiterCompleted(awaiter2)) {
                  try {
                    await awaiter2.$task;
                  } catch { }
                }
                if (!GetAwaiterResult(awaiter2)) {
                  break;
                }
                const first = EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                for await (const item of values) {
                  sum = sum + Math.imul(first, item) | 0;
                  break;
                }
              }
            } finally {
              if ((value ?? null) !== null) {
                const awaiter = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            try {
              try {
                await 0;
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = trace * 10 + 3 | 0;
            }
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    await Task.Yield();
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            try {
              try {
                await 0;
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = trace * 10 + 3 | 0;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    await Task.Yield();
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value3 = Values(x);
          try {
            const value4 = GetNone();
            const value2 = EnsureNotNull(value3).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value4);
            try {
              while (true) {
                const awaiter2 = GetAwaiter(EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
                if (!IsAwaiterCompleted(awaiter2)) {
                  try {
                    await awaiter2.$task;
                  } catch { }
                }
                if (GetAwaiterResult(awaiter2)) {
                  const value = EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                  trace = trace + value | 0;
                  sum = sum + trace | 0;
                  continue;
                }
                break;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                const awaiter = GetAwaiter(EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            try {
              try {
                await 0;
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = trace * 10 + 3 | 0;
            }
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingAll() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static async IAsyncEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                await Task.Yield();
                yield return x;
                yield return x + 2;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            trace = trace + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const item = new Lease;
            try {
              await 0;
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingFirst() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static async IAsyncEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                await Task.Yield();
                yield return x;
                yield return x + 2;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            trace = trace + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const item = new Lease;
            try {
              await 0;
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingSkip() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static async IAsyncEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                await Task.Yield();
                yield return x;
                yield return x + 2;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            trace = trace + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const item = new Lease;
            try {
              await 0;
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingAbort() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static async IAsyncEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                await Task.Yield();
                yield return x;
                yield return x + 2;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            trace = trace + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value2 = Values(x);
          try {
            const value3 = GetNone();
            const value = EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value3);
            try {
              const awaiter2 = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
              if (!IsAwaiterCompleted(awaiter2)) {
                try {
                  await awaiter2.$task;
                } catch { }
              }
              if (GetAwaiterResult(awaiter2)) {
                sum = EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value ?? null) !== null) {
                const awaiter = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            const item = new Lease;
            try {
              await 0;
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingTwice() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static async IAsyncEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                await Task.Yield();
                yield return x;
                yield return x + 2;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            trace = trace + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const item = new Lease;
            try {
              await 0;
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingNested() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static async IAsyncEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                await Task.Yield();
                yield return x;
                yield return x + 2;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            trace = trace + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            const value2 = GetNone();
            const value = EnsureNotNull(values).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value2);
            try {
              while (true) {
                const awaiter2 = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
                if (!IsAwaiterCompleted(awaiter2)) {
                  try {
                    await awaiter2.$task;
                  } catch { }
                }
                if (!GetAwaiterResult(awaiter2)) {
                  break;
                }
                const first = EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                for await (const item of values) {
                  sum = sum + Math.imul(first, item) | 0;
                  break;
                }
              }
            } finally {
              if ((value ?? null) !== null) {
                const awaiter = GetAwaiter(EnsureNotNull(value).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            const item = new Lease;
            try {
              await 0;
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingOuterFinally() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static async IAsyncEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                await Task.Yield();
                yield return x;
                yield return x + 2;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            trace = trace + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const item = new Lease;
            try {
              await 0;
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingState() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static async IAsyncEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                await Task.Yield();
                yield return x;
                yield return x + 2;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            trace = trace + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value3 = Values(x);
          try {
            const value4 = GetNone();
            const value2 = EnsureNotNull(value3).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value4);
            try {
              while (true) {
                const awaiter2 = GetAwaiter(EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
                if (!IsAwaiterCompleted(awaiter2)) {
                  try {
                    await awaiter2.$task;
                  } catch { }
                }
                if (GetAwaiterResult(awaiter2)) {
                  const value = EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                  trace = trace + value | 0;
                  sum = sum + trace | 0;
                  continue;
                }
                break;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                const awaiter = GetAwaiter(EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                GetAwaiterResult(awaiter);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            const item = new Lease;
            try {
              await 0;
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            await Task.Yield();
            yield return Next();
            yield return Next();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value;
          return value;
        }
        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            let value = new Probe$Closure1_0;
            value.x = x | 0;
            await 0;
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            await Task.Yield();
            yield return Next();
            yield return Next();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value;
          return value;
        }
        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            let value = new Probe$Closure1_0;
            value.x = x | 0;
            await 0;
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            await Task.Yield();
            yield return Next();
            yield return Next();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value;
          return value;
        }
        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            let value = new Probe$Closure1_0;
            value.x = x | 0;
            await 0;
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            await Task.Yield();
            yield return Next();
            yield return Next();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value;
          return value;
        }
        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            let value = new Probe$Closure1_0;
            value.x = x | 0;
            await 0;
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            await Task.Yield();
            yield return Next();
            yield return Next();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value;
          return value;
        }
        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            let value = new Probe$Closure1_0;
            value.x = x | 0;
            await 0;
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            await Task.Yield();
            yield return Next();
            yield return Next();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value;
          return value;
        }
        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            let value = new Probe$Closure1_0;
            value.x = x | 0;
            await 0;
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            await Task.Yield();
            yield return Next();
            yield return Next();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value;
          return value;
        }
        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            let value = new Probe$Closure1_0;
            value.x = x | 0;
            await 0;
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            await Task.Yield();
            yield return Next();
            yield return Next();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value;
          return value;
        }
        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            let value = new Probe$Closure1_0;
            value.x = x | 0;
            await 0;
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => value, $v => {
              value = Clone($v, value);
            }));
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                await Task.Yield();
                yield return item;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const array = Int32Array.of(x, x + 1, 3);
            for (const item of array) {
              await 0;
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                await Task.Yield();
                yield return item;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const array = Int32Array.of(x, x + 1, 3);
            for (const item of array) {
              await 0;
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArraySkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                await Task.Yield();
                yield return item;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const array = Int32Array.of(x, x + 1, 3);
            for (const item of array) {
              await 0;
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                await Task.Yield();
                yield return item;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const array = Int32Array.of(x, x + 1, 3);
            for (const item of array) {
              await 0;
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                await Task.Yield();
                yield return item;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const array = Int32Array.of(x, x + 1, 3);
            for (const item of array) {
              await 0;
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                await Task.Yield();
                yield return item;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const array = Int32Array.of(x, x + 1, 3);
            for (const item of array) {
              await 0;
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                await Task.Yield();
                yield return item;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const array = Int32Array.of(x, x + 1, 3);
            for (const item of array) {
              await 0;
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                await Task.Yield();
                yield return item;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const array = Int32Array.of(x, x + 1, 3);
            for (const item of array) {
              await 0;
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return ++trace;
            yield return trace += x;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const value2 = trace + 1 | 0;
            trace = value2;
            yield value2;
            const value = trace + x | 0;
            trace = value;
            yield value;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return ++trace;
            yield return trace += x;
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = x;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const value2 = trace + 1 | 0;
            trace = value2;
            yield value2;
            const value = trace + x | 0;
            trace = value;
            yield value;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return ++trace;
            yield return trace += x;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const value2 = trace + 1 | 0;
            trace = value2;
            yield value2;
            const value = trace + x | 0;
            trace = value;
            yield value;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return ++trace;
            yield return trace += x;
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = x;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const value2 = trace + 1 | 0;
            trace = value2;
            yield value2;
            const value = trace + x | 0;
            trace = value;
            yield value;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return ++trace;
            yield return trace += x;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const value2 = trace + 1 | 0;
            trace = value2;
            yield value2;
            const value = trace + x | 0;
            trace = value;
            yield value;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return ++trace;
            yield return trace += x;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const value2 = trace + 1 | 0;
            trace = value2;
            yield value2;
            const value = trace + x | 0;
            trace = value;
            yield value;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return ++trace;
            yield return trace += x;
        }

        public static async Task<int> Run(int x)
        {
            trace = x;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = x;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const value2 = trace + 1 | 0;
            trace = value2;
            yield value2;
            const value = trace + x | 0;
            trace = value;
            yield value;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            yield return ++trace;
            yield return trace += x;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const value2 = trace + 1 | 0;
            trace = value2;
            yield value2;
            const value = trace + x | 0;
            trace = value;
            yield value;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            await Task.Yield();
            yield return pair.x;
            yield return pair.Item2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            await Task.Yield();
            yield return pair.x;
            yield return pair.Item2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            await Task.Yield();
            yield return pair.x;
            yield return pair.Item2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            await Task.Yield();
            yield return pair.x;
            yield return pair.Item2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            await Task.Yield();
            yield return pair.x;
            yield return pair.Item2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            await Task.Yield();
            yield return pair.x;
            yield return pair.Item2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            await Task.Yield();
            yield return pair.x;
            yield return pair.Item2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            await Task.Yield();
            yield return pair.x;
            yield return pair.Item2;
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            yield x;
            yield x + 1 | 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            await Task.Yield();
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const value = (x | 0) >= 0 ? x : null;
            await 0;
            yield value ?? 7;
            yield value ?? 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            await Task.Yield();
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const value = (x | 0) >= 0 ? x : null;
            await 0;
            yield value ?? 7;
            yield value ?? 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            await Task.Yield();
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const value = (x | 0) >= 0 ? x : null;
            await 0;
            yield value ?? 7;
            yield value ?? 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            await Task.Yield();
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const value = (x | 0) >= 0 ? x : null;
            await 0;
            yield value ?? 7;
            yield value ?? 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            await Task.Yield();
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const value = (x | 0) >= 0 ? x : null;
            await 0;
            yield value ?? 7;
            yield value ?? 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            await Task.Yield();
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const value = (x | 0) >= 0 ? x : null;
            await 0;
            yield value ?? 7;
            yield value ?? 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            await Task.Yield();
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const value = (x | 0) >= 0 ? x : null;
            await 0;
            yield value ?? 7;
            yield value ?? 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            await Task.Yield();
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            const value = (x | 0) >= 0 ? x : null;
            await 0;
            yield value ?? 7;
            yield value ?? 0;
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (i % 2 | 0) {
                await 0;
                yield i;
              }
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (i % 2 | 0) {
                await 0;
                yield i;
              }
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (i % 2 | 0) {
                await 0;
                yield i;
              }
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (i % 2 | 0) {
                await 0;
                yield i;
              }
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (i % 2 | 0) {
                await 0;
                yield i;
              }
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (i % 2 | 0) {
                await 0;
                yield i;
              }
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 3)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace = trace * 5 + 1;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 3) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 + 1 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (i % 2 | 0) {
                await 0;
                yield i;
              }
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (i % 2 | 0) {
                await 0;
                yield i;
              }
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedAll() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = sum * 11 + item | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const array = Int32Array.of(x, 0);
            for (const item of array) {
              if ((item | 0) < 0) {
                return;
              }
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedFirst() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const array = Int32Array.of(x, 0);
            for (const item of array) {
              if ((item | 0) < 0) {
                return;
              }
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedSkip() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              if ((item | 0) > 0) {
                sum = sum + item | 0;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const array = Int32Array.of(x, 0);
            for (const item of array) {
              if ((item | 0) < 0) {
                return;
              }
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedAbort() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              sum = item;
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              break;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const array = Int32Array.of(x, 0);
            for (const item of array) {
              if ((item | 0) < 0) {
                return;
              }
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedTwice() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                await foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              sum = item;
              break;
            }
            for await (const item2 of values) {
              sum = sum * 3 + item2 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const array = Int32Array.of(x, 0);
            for (const item of array) {
              if ((item | 0) < 0) {
                return;
              }
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedNested() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    var first = item;
                    await foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const values = Values(x);
          try {
            for await (const item of values) {
              for await (const item2 of values) {
                sum = sum + Math.imul(item, item2) | 0;
                break;
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const array = Int32Array.of(x, 0);
            for (const item of array) {
              if ((item | 0) < 0) {
                return;
              }
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedOuterFinally() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    await foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            try {
              for await (const item of value) {
                if ((item | 0) !== 1) {
                  sum = sum + item | 0;
                  continue;
                }
                break;
              }
            } finally {
              trace = trace * 5 | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const array = Int32Array.of(x, 0);
            for (const item of array) {
              if ((item | 0) < 0) {
                return;
              }
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedState() => Check(
        """
        static int trace;

        static async IAsyncEnumerable<int> Values(int x)
        {
            await Task.Yield();
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static async Task<int> Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                await foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export async function Run(x) {
          x |= 0;
          trace = 0;
          let sum = 0;
          const value = Values(x);
          try {
            for await (const item of value) {
              trace = trace + item | 0;
              sum = sum + trace | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              sum = sum - 7 | 0;
            } else
              throw $caught;
          }
          return sum * 31 + trace | 0;
        }
        function Values(x) {
          return { async *[Symbol.asyncIterator]() {
            await 0;
            const array = Int32Array.of(x, 0);
            for (const item of array) {
              if ((item | 0) < 0) {
                return;
              }
              yield item;
            }
          } };
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
