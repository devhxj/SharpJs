using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class IteratorTests : SyntaxTest
{
    [Fact]
    public Task YieldReturn() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            int sum = 0;
            foreach (var item in Items(x))
                sum = sum * 10 + item;
            return sum;
        }
        """,
        """
        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          let total = 0;
          for (const item of Items(x)) {
            total = total * 10 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task YieldBreak() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            if (n < 0)
                yield break;
            yield return n;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            int sum = 0;
            foreach (var item in Items(x))
                sum += item;
            return sum;
        }
        """,
        """
        function Items(n) {
          return { *[Symbol.iterator]() {
            if ((n | 0) >= 0) {
              yield n;
              yield n + 1 | 0;
            }
          } };
        }
        export function Run(x) {
          x |= 0;
          let total = 0;
          for (const item of Items(x)) {
            total = total + item | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task YieldLoop() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            for (int i = 0; i < n; i++)
                yield return i;
        }

        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in Items(x))
                sum += i;
            return sum;
        }
        """,
        """
        function Items(n) {
          return { *[Symbol.iterator]() {
            for (let i = 0; i < (n | 0); i++) {
              yield i;
            }
          } };
        }
        export function Run(x) {
          x |= 0;
          let total = 0;
          for (const item of Items(x)) {
            total = total + item | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EarlyDisposal() => Check(
        """
        static int n;

        static IEnumerable<int> Items(int x)
        {
            try
            {
                yield return x;
                yield return x + 1;
            }
            finally
            {
                n += 7;
            }
        }

        public static int Run(int x)
        {
            n = 0;
            foreach (var item in Items(x))
            {
                n += item;
                break;
            }

            return n;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";

        let n = 0;

        function Items(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              yield x;
              yield x + 1 | 0;
            } finally {
              n = n + 7 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          n = 0;
          const value2 = GetCollectionEnumerator(Items(x));
          try {
            if (MoveNextCollectionEnumerator(value2)) {
              const value = GetCollectionEnumeratorCurrent(value2);
              n = n + value | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return n;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RepeatedEnumeration() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n++;
            yield return n;
        }

        public static int Run(int x)
        {
            var items = Items(x);
            int sum = 0;
            foreach (int i in items)
                sum += i;
            foreach (int i in items)
                sum += i;
            return sum;
        }
        """,
        """
        function Items(n) {
          return { [Symbol.iterator]: () => function*(n) {
            const value = n;
            n = value + 1 | 0;
            yield value;
            yield n;
          }(n) };
        }
        export function Run(x) {
          x |= 0;
          const value = Items(x);
          let total = 0;
          for (const item2 of value) {
            total = total + item2 | 0;
          }
          for (const item of value) {
            total = total + item | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AsyncStream() => Check(
        """
        static async IAsyncEnumerable<int> Items(int n)
        {
            yield return n;
            await Task.Yield();
            yield return n + 1;
        }

        public static async Task<int> Run(int x)
        {
            int sum = 0;
            await foreach (var v in Items(x))
                sum += v;
            return sum;
        }
        """,
        """
        function Items(n) {
          return { async *[Symbol.asyncIterator]() {
            yield n;
            await 0;
            yield n + 1 | 0;
          } };
        }
        export async function Run(x) {
          x |= 0;
          let sum = 0;
          for await (const item of Items(x)) {
            sum = sum + item | 0;
          }
          return sum;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AsyncBreak() => Check(
        """
        static int n;

        static async IAsyncEnumerable<int> Items(int x)
        {
            try
            {
                await Task.Yield();
                yield return x;
            }
            finally
            {
                n += 3;
            }
        }

        public static async Task<int> Run(int x)
        {
            n = 0;
            await foreach (var item in Items(x))
            {
                n += item;
                break;
            }

            return n;
        }
        """,
        """
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted } from "./bcl/TaskModule.js";

        let n = 0;

        function Items(x) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            try {
              await 0;
              yield x;
            } finally {
              n = n + 3 | 0;
            }
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }
        export async function Run(x) {
          x |= 0;
          n = 0;
          const value4 = Items(x);
          const value3 = GetNone();
          const value2 = EnsureNotNull(value4).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value3);
          try {
            const awaiter2 = GetAwaiter(EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync());
            if (!IsAwaiterCompleted(awaiter2)) {
              try {
                await awaiter2.$task;
              } catch { }
            }
            if (GetAwaiterResult(awaiter2)) {
              const value = EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
              n = n + value | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              const awaiter = GetAwaiter(value2.$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync());
              if (!IsAwaiterCompleted(awaiter)) {
                try {
                  await awaiter.$task;
                } catch { }
              }
              GetAwaiterResult(awaiter);
            }
          }
          return n;
        }

        """u8,
        [-3, 0, 1, 4]);
}
