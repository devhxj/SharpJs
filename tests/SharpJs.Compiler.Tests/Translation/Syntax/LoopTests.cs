using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class LoopTests : SyntaxTest
{
    [Fact]
    public Task ForAscending() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
                sum += i;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            total = total + i | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForDescending() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; --i)
                sum += i + 1;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            total = total + (i + 1 | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForTwoCounters() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
                sum = sum * 10 + i + j;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = (Math.imul(total, 10) + total2 | 0) + i | 0;
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForWithoutCondition() => Check(
        """
        public static int Run(int x)
        {
            int i = 0;
            for (;;)
            {
                if (i >= x)
                    break;
                i += 2;
            }

            return i;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let i = 0;
          for (; i < x; i = i + 2 | 0) { }
          return i;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForContinueRunsIncrement() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                n += i;
            }

            return n;
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            if (RemainderInt32(i, 2)) {
              total = total + i | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForBreakSkipsIncrement() => Check(
        """
        public static int Run(int x)
        {
            int i = 0;
            for (; i < 6; i++)
            {
                if (i == x)
                    break;
            }

            return i;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let i = 0;
          for (; i < 6 && i !== x; i = i + 1 | 0) { }
          return i;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedForBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < x; j++)
                {
                    if (i == j)
                        break;
                    sum += i + j;
                }

            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = 0; j < x && i !== j; j = j + 1 | 0) {
              total = total + (i + j | 0) | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task WhilePreTest() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            while (x > 0)
            {
                n += x;
                x--;
            }

            return n;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          while (x > 0) {
            total = total + x | 0;
            x = x - 1 | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task WhileConditionWrites() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            while (x-- > 0)
                n += x;
            return n * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          while (true) {
            const value = x;
            x = value - 1 | 0;
            if ((value | 0) <= 0) {
              break;
            }
            total = total + x | 0;
          }
          return Math.imul(total, 10) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task WhileContinue() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            while (x > 0)
            {
                if (--x == 1)
                    continue;
                n += x;
            }

            return n;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          while ((x | 0) > 0) {
            const value = x - 1 | 0;
            x = value;
            if (value !== 1) {
              total = total + x | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task DoWhilePostTest() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            do
            {
                n += x;
            }
            while (--x > 0);
            return n;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          do {
            total = total + x | 0;
            value = x - 1 | 0;
            x = value;
          } while ((value | 0) > 0);
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task DoContinueChecksCondition() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            do
            {
                if (x == 1)
                    continue;
                n += x;
            }
            while (--x > 0);
            return n;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          do {
            if ((x | 0) !== 1) {
              total = total + x | 0;
            }
            value = x - 1 | 0;
            x = value;
          } while ((value | 0) > 0);
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForEachArray() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            foreach (var v in new[]
            {
                x,
                1,
                x + 2
            }

            )
                n = n * 10 + v;
            return n;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array = new Int32Array(3);
          array[0] = x;
          array[1] = 1;
          array[2] = x + 2 | 0;
          for (const item of array) {
            total = Math.imul(total, 10) + item | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForEachString() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            foreach (char c in x < 0 ? "" : "aΩ😀")
                n += c;
            return n;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x >= 0 ? "aΩ\uD83D\uDE00" : "";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            total = total + _c1eba4adc0194ef4(text, i) | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForEachList() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int n in new List<int>
            {
                1,
                x,
                3
            }

            )
            {
                if (n == 0)
                    break;
                sum += n;
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, 1);
          Add(value3, x);
          Add(value3, 3);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              if (!value2) {
                break;
              }
              total = total + value2 | 0;
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForEachDeconstruct() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            foreach (var(a, b)in new[]
            {
                (x, 1),
                (2, x)
            }

            )
                n += a * 10 + b;
            return n;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array = CreateArray(null, 2, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 1]), true);
          SetArrayElement(array, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [2, x]), true);
          for (let i = 0; i < (array.length | 0); i++) {
            const value = GetArrayElement(array, i, true);
            total = total + (Math.imul(TupleGet(value, 1), 10) + TupleGet(value, 2) | 0) | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ForEachSpan() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<int> items = [x, 2, 3];
            int n = 0;
            foreach (int v in items)
                n += v;
            return n;
        }
        """,
        """
        import { CreateInlineArray, GetInlineArrayElementReference, GetSpanItemReference, GetSpanLength, InlineArrayAsReadOnlySpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = CreateInlineArray(3, 0, false);
          GetInlineArrayElementReference(value, 0).set(x | 0);
          GetInlineArrayElementReference(value, 1).set(2);
          GetInlineArrayElementReference(value, 2).set(3);
          const value3 = InlineArrayAsReadOnlySpan(value, 3);
          let total = 0;
          let value2 = value3;
          for (let i = 0; i < (GetSpanLength(value2) | 0); i++) {
            total = total + GetSpanItemReference(value2, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedLoopExit() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                {
                    if (i + j == x)
                        goto Done;
                    n++;
                }

            Done:
                return n;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          $exit0: for (let i = 0; i < 3; i++) {
            for (let j = 0; j < 3; j++) {
              if ((i + j | 0) === x) {
                break $exit0;
              }
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);
}
