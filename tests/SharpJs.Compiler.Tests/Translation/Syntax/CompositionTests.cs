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
          x |= 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          if (IsInstance(value, "System.Int32") !== null) {
            const int32 = UnboxAny(value, "System.Int32", true);
            if (int32 && DivideInt32(12, int32) > 1) {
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
          x |= 0;
          let result;
          let total = 0;
          const array = Int32Array.of(x, 0, 3);
          for (const item of array) {
            const value = total;
            if ((item | 0) >= 0) {
              result = item ? item * 2 | 0 : 1;
            } else {
              result = -item | 0;
            }
            total = value + result | 0;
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
          x |= 0;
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
          return TupleGet(result2, 1) * 10 + TupleGet(result2, 2) | 0;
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
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(v) {
            return v * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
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
          if ((result ?? null) === null) {
            if ((value ?? null) === null) {
              merged2 = null;
            } else {
              const value2 = x;
              x = value2 + 1 | 0;
              merged2 = value(value2);
            }
            result = merged2;
          }
          return (result ?? 9) + x * 10 | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = Slot(array, 0);
          const value = reference.get();
          reference.set(value + array[1] | 0);
          return array[0] * 10 + 1 | 0;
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
        class Probe$Closure0_0 {
          x = 0;
          $lambda$Run$0() {
            return this.x;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          try {
            const x3 = value.x;
            value.x = x3 * 2 | 0;
          } finally {
            const x2 = value.x;
            value.x = x2 + 3 | 0;
          }
          return value.$lambda$Run$0();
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
        import { GetAwaiter, GetAwaiterResult, IsAwaiterCompleted, TagTask, TaskFromResult } from "./bcl/TaskModule.js";

        export async function Run(x) {
          x |= 0;
          let n;
          let n2 = 0;
          try {
            for (let i = 0; i < x; i++) {
              if (i !== 1) {
                const awaiter = GetAwaiter(TagTask(TaskFromResult(i), "System.Threading.Tasks.Task<System.Int32>"));
                if (!IsAwaiterCompleted(awaiter)) {
                  try {
                    await awaiter.$task;
                  } catch { }
                }
                n2 = n2 + GetAwaiterResult(awaiter) | 0;
              }
            }
          } finally {
            n = n2 + 5 | 0;
          }
          return n;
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
        import { Box } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let value = Create(1, 2);
          AppendFormatted(value, x >= 0 ? "other" : "negative");
          AppendLiteral(value, ":");
          const value2 = Box("System.Int32", x + 1 | 0, true);
          AppendFormatted(value, value2);
          return ToStringAndClear(value);
        }

        """u8,
        [-3, 0, 1, 4]);
}
