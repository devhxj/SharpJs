using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class CompositionTests : SyntaxTest
{
    [Fact]
    public Task PatternWithShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            object o = x < 0 ? null : x;
            return o is int n && n != 0 && 12 / n > 1 ? n : 9;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          if (IsInstance(value, "System.Int32") !== null) {
            const int32 = UnboxAny(value, "System.Int32", true);
            if (int32 && (DivideInt32(12, int32) | 0) > 1) {
              return int32;
            }
          }
          return 9;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SwitchInsideForeach() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int n in new[]
            {
                x,
                0,
                3
            }

            )
                sum += n switch
                {
                    < 0 => -n,
                    0 => 1,
                    _ => n * 2
                };
            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          let total = 0;
          const array = new Int32Array(3);
          array[0] = x;
          array[2] = 3;
          for (const item of array) {
            const value = item;
            const value2 = total;
            if ((value | 0) < 0) {
              result = -value | 0;
            } else {
              result = value ? Math.imul(value, 2) : 1;
            }
            total = value2 + result | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NullableTupleDeconstruction() => Check(
        """
        public static int Run(int x)
        {
            (int, int)? pair = x < 0 ? null : (x, 2);
            var(a, b) = pair ?? (7, 3);
            return a * 10 + b;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          if (x >= 0) {
            merged = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          } else {
            result = null;
            merged = Clone(result);
          }
          result = Clone(merged);
          const result2 = (result ?? null) === null ? TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [7, 3]) : Clone(NullableDefault(CreateReference(() => result, $v => {
            result = Clone($v, result);
          }), TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0])));
          return Math.imul(TupleGet(result2, 1), 10) + TupleGet(result2, 2) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConditionalDelegateWithAssignment() => Check(
        """
        public static int Run(int x)
        {
            int? n = null;
            Func<int, int> f = x < 0 ? null : v => v * 2;
            n ??= f?.Invoke(x++);
            return (n ?? 9) + x * 10;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return Math.imul(v, 2);
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          let result = null;
          if (x >= 0) {
            merged = Probe$Lambdas.$callback0_0;
            if ((merged ?? null) === null) {
              merged = CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
              Probe$Lambdas.$callback0_0 = merged;
            }
          } else {
            merged = null;
          }
          const value = merged;
          let value2 = result;
          if ((value2 ?? null) === null) {
            if ((value ?? null) === null) {
              merged2 = null;
            } else {
              const value3 = x;
              x = value3 + 1 | 0;
              merged2 = value(value3);
            }
            result = merged2;
          }
          return (result ?? 9) + Math.imul(x, 10) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ArrayIndexThroughRef() => Check(
        """
        static ref int Slot(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int[] a = [x, 2];
            int i = 0;
            Slot(a, i++) += a[i];
            return a[0] * 10 + i;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          let total = 0;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = Slot(array, value2);
          const value = reference.get();
          reference.set(value + (array[total] ?? ThrowIndexOutOfRange()) | 0);
          return Math.imul(array[0], 10) + total | 0;
        }
        function Slot(a, i) {
          return GetArrayElementReference(a, i, false);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ClosureWithFinally() => Check(
        """
        public static int Run(int x)
        {
            Func<int> read = () => x;
            try
            {
                x *= 2;
            }
            finally
            {
                x += 3;
            }

            return read();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return EnsureNotNull(this).x;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0);
          try {
            const x3 = value.x;
            value.x = Math.imul(x3, 2) | 0;
          } finally {
            const x2 = value.x;
            value.x = x2 + 3 | 0;
          }
          return callback();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AsyncWithLoopAndFinally() => Check(
        """
        public static async Task<int> Run(int x)
        {
            int n = 0;
            try
            {
                for (int i = 0; i < x; i++)
                {
                    if (i == 1)
                        continue;
                    n += await Task.FromResult(i);
                }
            }
            finally
            {
                n += 5;
            }

            return n;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { AwaitAsync, CreateAsyncBuilder, GetAsyncTask, GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, SetAsyncException, SetAsyncResult, StartAsyncBuilder, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        class Probe$Run$State0 {
          constructor() {
            RegisterType(this, ["Probe/<Run>d__0", "System.Runtime.CompilerServices.IAsyncStateMachine", "System.ValueType", "System.Object"], Probe$Run$State0.prototype, Probe$Run$State0.$copy);
          }
          $awaiter1 = null;
          $builder = null;
          $local$i$3 = 0;
          $local$n$2 = 0;
          $state = 0;
          _3C_3E7__wrap3 = 0;
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Run$State0;
            $c.$awaiter1 = $source.$awaiter1;
            $c.$builder = $source.$builder;
            $c.$local$i$3 = $source.$local$i$3;
            $c.$local$n$2 = $source.$local$n$2;
            $c.$state = $source.$state;
            $c._3C_3E7__wrap3 = $source._3C_3E7__wrap3;
            $c.x = $source.x;
            return $c;
          }
          MoveNext() {
            let n;
            let result;
            let total = this.$state;
            try {
              if (total) {
                this.$local$n$2 = 0;
              }
              try {
                $exit1: {
                  let $pc = 0;
                  $dispatch0: while (true) {
                    switch ($pc) {
                      case 0:
                        {
                          if (total) {
                            this.$local$i$3 = 0;
                            $pc = 3;
                            continue $dispatch0;
                          }
                          result = this.$awaiter1;
                          this.$awaiter1 = null;
                          const value4 = -1;
                          total = value4;
                          this.$state = value4 | 0;
                          $pc = 1;
                          continue $dispatch0;
                        }
                        break $dispatch0;
                      case 1:
                        {
                          const value = GetAwaiterResult(result);
                          this.$local$n$2 = this._3C_3E7__wrap3 + value | 0;
                          $pc = 2;
                          continue $dispatch0;
                        }
                        break $dispatch0;
                      case 2:
                        {
                          this.$local$i$3 = this.$local$i$3 + 1 | 0;
                          $pc = 3;
                          continue $dispatch0;
                        }
                        break $dispatch0;
                      case 3:
                        {
                          if ((this.$local$i$3 | 0) < (this.x | 0)) {
                            if ((this.$local$i$3 | 0) !== 1) {
                              this._3C_3E7__wrap3 = this.$local$n$2 | 0;
                              result = GetAwaiter(TagTask(TaskFromResult(this.$local$i$3), "System.Threading.Tasks.Task<System.Int32>"));
                              if (!IsAwaiterCompleted(result)) {
                                const value3 = 0;
                                total = value3;
                                this.$state = value3 | 0;
                                this.$awaiter1 = result;
                                AwaitAsync(CreateReference(() => this.$builder, $v => {
                                  this.$builder = $v;
                                }), CreateReference(() => result, $v => {
                                  result = $v;
                                }), this, $sm => $sm.MoveNext());
                                return;
                              }
                              $pc = 1;
                              continue $dispatch0;
                            }
                            $pc = 2;
                            continue $dispatch0;
                          }
                          break $exit1;
                        }
                        break $dispatch0;
                    }
                  }
                }
              } finally {
                if (!((total | 0) >= 0)) {
                  this.$local$n$2 = this.$local$n$2 + 5 | 0;
                }
              }
              n = this.$local$n$2;
            } catch ($caught) {
              const value2 = $caught;
              this.$state = -2 | 0;
              SetAsyncException(this.$builder, value2);
              return;
            }
            this.$state = -2 | 0;
            SetAsyncResult(this.$builder, n);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value = new Probe$Run$State0;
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
    public Task InterpolatedConditional() => Check(
        """
        public static string Run(int x) => $"{(x < 0 ? "negative" : "other")}:{x + 1}";
        """,
        """
        import { AppendFormatted, AppendLiteral, Create, ToStringAndClear } from "./bcl/DefaultInterpolatedStringHandlerModule.js";
        import { Box, CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Create(1, 2);
          const reference = CreateReference(() => value, $v => {
            value = $v;
          });
          AppendFormatted(reference, x >= 0 ? "other" : "negative");
          AppendLiteral(CreateReference(() => value, $v => {
            value = $v;
          }), ":");
          AppendFormatted(CreateReference(() => value, $v => {
            value = $v;
          }), Box("System.Int32", x + 1 | 0, true));
          return ToStringAndClear(CreateReference(() => value, $v => {
            value = $v;
          }));
        }

        """u8,
        [-3, 0, 1, 4]);
}
