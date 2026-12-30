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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value = GetCollectionEnumerator(Items(x));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 10) + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            if ((value ?? null) !== null) {
              DisposeCollectionEnumerator(value);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            if ((n | 0) >= 0) {
              yield n;
              yield n + 1 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value = GetCollectionEnumerator(Items(x));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            if ((value ?? null) !== null) {
              DisposeCollectionEnumerator(value);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (n | 0); i++) {
              yield i;
            }
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value = GetCollectionEnumerator(Items(x));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            if ((value ?? null) !== null) {
              DisposeCollectionEnumerator(value);
            }
          }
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
          x = x | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";

        function Items(n) {
          return IteratorCursor({ [Symbol.iterator]: () => function*(n) {
            const V_1 = n;
            n = V_1 + 1 | 0;
            yield V_1;
            yield n;
          }(n) }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = Items(x);
          let total = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { GetNone } from "./bcl/CancellationTokenModule.js";
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask } from "./bcl/TaskModule.js";

        class Probe$Run$State1 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__1", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State1.prototype, Probe$Run$State1.$copy);
          }
          $awaiter1 = null;
          $awaiter2 = null;
          $builder = null;
          $local$sum$2 = 0;
          $state = 0;
          _3C_3E7__wrap2 = null;
          _3C_3E7__wrap3 = null;
          _3C_3E7__wrap4 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State1;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$awaiter2 = $source.$awaiter2;
            $c.$builder = $source.$builder;
            $c.$local$sum$2 = $source.$local$sum$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c._3C_3E7__wrap4 = $source._3C_3E7__wrap4;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let sum;
            let result;
            let value4;
            let result2;
            let value5;
            let merged;
            let value8;
            const value = this.$state;
            try {
              $join1: {
                $join0: {
                  if (value) {
                    if ((value | 0) === 1) {
                      result2 = this.$awaiter2;
                      this.$awaiter2 = null;
                      this.$state = -1 | 0;
                      break $join0;
                    }
                    this.$local$sum$2 = 0;
                    const value10 = Items(this.x);
                    const value2 = GetNone();
                    const value9 = EnsureNotNull(value10).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value2);
                    this._3C_3E7__wrap2 = value9;
                    this._3C_3E7__wrap3 = null;
                    this._3C_3E7__wrap4 = 0;
                  }
                  try {
                    $exit6: {
                      $start2: {
                        if (value) {
                          merged = 0;
                          break $start2;
                        }
                        result = this.$awaiter1;
                        this.$awaiter1 = null;
                        this.$state = -1 | 0;
                        merged = 1;
                      }
                      $await3: while (true) {
                        if (merged) {
                          $advance5: {
                            if (GetAwaiterResult(result)) {
                              const value3 = EnsureNotNull(this._3C_3E7__wrap2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                              this.$local$sum$2 = this.$local$sum$2 + value3 | 0;
                              break $advance5;
                            }
                            break $exit6;
                          }
                        }
                        merged = 1;
                        value4 = EnsureNotNull(this._3C_3E7__wrap2).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync();
                        result = GetAwaiter(value4);
                        if (!IsAwaiterCompleted(result)) {
                          this.$state = 0;
                          this.$awaiter1 = result;
                          AwaitAsync(CreateReference(() => this.$builder, $v => {
                            this.$builder = $v;
                          }), CreateReference(() => result, $v => {
                            result = $v;
                          }), this, $sm => $sm.MoveNext());
                          return;
                        }
                        continue $await3;
                      }
                    }
                  } catch ($caught) {
                    this._3C_3E7__wrap3 = $caught;
                  }
                  if ((this._3C_3E7__wrap2 ?? null) !== null) {
                    value5 = EnsureNotNull(this._3C_3E7__wrap2).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync();
                    result2 = GetAwaiter(value5);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 1;
                      this.$awaiter2 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join0;
                  }
                  break $join1;
                }
                GetAwaiterResult(result2);
              }
              const value7 = this._3C_3E7__wrap3;
              if ((value7 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value7, "System.Exception") ?? (value8 = EnsureNotNull(value7), (() => {
                  throw value8;
                })())));
              }
              this._3C_3E7__wrap3 = null;
              this._3C_3E7__wrap2 = null;
              sum = this.$local$sum$2;
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, sum);
          }
        }

        function Items(n) {
          return AsyncIterable({ async *[Symbol.asyncIterator]() {
            yield n;
            await 0;
            yield n + 1 | 0;
          } }, "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync", "$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current", "$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync");
        }
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State1;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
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
        import { ExceptionCapture, ExceptionDispatchThrow } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { AsyncIterable, AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask } from "./bcl/TaskModule.js";

        class Probe$Run$State2 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__2", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State2.prototype, Probe$Run$State2.$copy);
          }
          $awaiter1 = null;
          $awaiter2 = null;
          $builder = null;
          $state = 0;
          _3C_3E7__wrap1 = null;
          _3C_3E7__wrap2 = null;
          _3C_3E7__wrap3 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State2;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$awaiter2 = $source.$awaiter2;
            $c.$builder = $source.$builder;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap1 = $source._3C_3E7__wrap1;
            $c._3C_3E7__wrap2 = $source._3C_3E7__wrap2;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let n2;
            let result;
            let value4;
            let result2;
            let value5;
            let value8;
            const value = this.$state;
            try {
              $join1: {
                $join0: {
                  if (value) {
                    if ((value | 0) === 1) {
                      result2 = this.$awaiter2;
                      this.$awaiter2 = null;
                      this.$state = -1 | 0;
                      break $join0;
                    }
                    __set_n(0);
                    const value10 = Items(this.x);
                    const value2 = GetNone();
                    const value9 = EnsureNotNull(value10).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerable_601__int32$GetAsyncEnumerator(value2);
                    this._3C_3E7__wrap1 = value9;
                    this._3C_3E7__wrap2 = null;
                    this._3C_3E7__wrap3 = 0;
                  }
                  try {
                    if (value) {
                      value4 = EnsureNotNull(this._3C_3E7__wrap1).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$MoveNextAsync();
                      result = GetAwaiter(value4);
                      if (!IsAwaiterCompleted(result)) {
                        this.$state = 0;
                        this.$awaiter1 = result;
                        AwaitAsync(CreateReference(() => this.$builder, $v => {
                          this.$builder = $v;
                        }), CreateReference(() => result, $v => {
                          result = $v;
                        }), this, $sm => $sm.MoveNext());
                        return;
                      }
                    } else {
                      result = this.$awaiter1;
                      this.$awaiter1 = null;
                      this.$state = -1 | 0;
                    }
                    if (GetAwaiterResult(result)) {
                      const value3 = EnsureNotNull(this._3C_3E7__wrap1).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIAsyncEnumerator_601__int32$get_Current();
                      __set_n(n + value3 | 0);
                    }
                  } catch ($caught) {
                    this._3C_3E7__wrap2 = $caught;
                  }
                  if ((this._3C_3E7__wrap1 ?? null) !== null) {
                    value5 = EnsureNotNull(this._3C_3E7__wrap1).$i$System_2EPrivate_2ECoreLib_System_2EIAsyncDisposable$DisposeAsync();
                    result2 = GetAwaiter(value5);
                    if (!IsAwaiterCompleted(result2)) {
                      this.$state = 1;
                      this.$awaiter2 = result2;
                      AwaitAsync(CreateReference(() => this.$builder, $v => {
                        this.$builder = $v;
                      }), CreateReference(() => result2, $v => {
                        result2 = $v;
                      }), this, $sm => $sm.MoveNext());
                      return;
                    }
                    break $join0;
                  }
                  break $join1;
                }
                GetAwaiterResult(result2);
              }
              const value7 = this._3C_3E7__wrap2;
              if ((value7 ?? null) !== null) {
                ExceptionDispatchThrow(ExceptionCapture(IsInstance(value7, "System.Exception") ?? (value8 = EnsureNotNull(value7), (() => {
                  throw value8;
                })())));
              }
              this._3C_3E7__wrap2 = null;
              this._3C_3E7__wrap1 = null;
              n2 = n;
            } catch ($caught) {
              const value6 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value6);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, n2);
          }
        }

        let n = 0;
        function __set_n($v) {
          n = $v | 0;
        }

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
        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State2;
          value.$builder = CreateAsyncBuilder();
          value.x = x | 0;
          value.$state = -1 | 0;
          StartAsyncBuilder(CreateReference(() => value.$builder, $v => {
            value.$builder = $v;
          }), value, $sm => $sm.MoveNext());
          return TagTask(GetAsyncTask(value.$builder), "System.Threading.Tasks.Task<System.Int32>");
        }

        """u8,
        [-3, 0, 1, 4]);
}
