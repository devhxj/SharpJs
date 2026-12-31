using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class MutationTests : SyntaxTest
{
    [Fact]
    public Task LocalPreInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (++a);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x + 1 | 0;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalPostInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a++);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return x * 101 + (x + 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalPreDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (--a);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x - 1 | 0;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalPostDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a--);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return x * 101 + (x - 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalAssign() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a = ++x);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x + 1 | 0;
          return value * 101 + value * 7 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalAdd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a += x + 2);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x + (x + 2) | 0;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalSubtract() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a -= ++x);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value2 = x + 1 | 0;
          const value = x - value2 | 0;
          return value * 101 + value * 7 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalMultiply() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a *= x++);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = Math.imul(x, x);
          return value * 101 + value * 7 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalDivide() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a /= 3);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x / 3 | 0;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalModulo() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a %= 3);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x % 3 | 0;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalChecked() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            try
            {
                int v0 = (checked(a += 2));
                return v0 * 101 + (a) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let total = x;
          try {
            total = AddCheckedInt32(total, 2);
            return total * 101 + total * 7 + value * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return total;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalConditional() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a += x < 0 ? ++x : x--);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let merged;
          const value = 0;
          const value3 = x;
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = value3 + merged | 0;
          return value2 * 101 + value2 * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalWriteAgain() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a += (a = 4));
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x + 4 | 0;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldPreInc() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (++a);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = a + 1 | 0;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldPostInc() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a++);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const a2 = a;
          a = a2 + 1 | 0;
          return a2 * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldPreDec() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (--a);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = a - 1 | 0;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldPostDec() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a--);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const a2 = a;
          a = a2 - 1 | 0;
          return a2 * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldAssign() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a = ++x);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = x + 1 | 0;
          a = value;
          return value * 101 + a * 7 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldAdd() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a += x + 2);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = a + (x + 2) | 0;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldSubtract() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a -= ++x);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const a2 = a;
          const value2 = x + 1 | 0;
          const value = a2 - value2 | 0;
          a = value;
          return value * 101 + a * 7 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldMultiply() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a *= x++);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = Math.imul(a, x);
          a = value;
          return value * 101 + a * 7 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldDivide() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a /= 3);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = (a | 0) / 3 | 0;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldModulo() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a %= 3);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = (a | 0) % 3 | 0;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldChecked() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            try
            {
                int v0 = (checked(a += 2));
                return v0 * 101 + (a) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let a = 0;

        export function Run(x) {
          x |= 0;
          const value = 0;
          a = x;
          try {
            const value2 = AddCheckedInt32(a, 2);
            a = value2;
            return value2 * 101 + a * 7 + value * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return a;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldConditional() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a += x < 0 ? ++x : x--);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          const value = 0;
          a = x | 0;
          const a2 = a;
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = a2 + merged | 0;
          a = value2;
          return value2 * 101 + a * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldWriteAgain() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a += (a = 4));
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const a2 = a;
          a = 4;
          const value = a2 + 4 | 0;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayPreInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (++a[k++]);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] + 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayPostInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++]++);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0];
          array[0] = value + 1;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayPreDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (--a[k++]);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] - 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayPostDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++]--);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0];
          array[0] = value - 1;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayAssign() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] = ++x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = x + 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayAdd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] += x + 2);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] + (x + 2) | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArraySubtract() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] -= ++x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value3 = array[0];
          const value2 = x + 1 | 0;
          const value = value3 - value2 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayMultiply() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] *= x++);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = Math.imul(array[0], x);
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayDivide() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] /= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] / 3 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayModulo() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] %= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] % 3 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayChecked() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            try
            {
                int v0 = (checked(a[k++] += 2));
                return v0 * 101 + (a[0]) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a[0];
            }
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          const array = Int32Array.of(x, 2);
          try {
            const value2 = AddCheckedInt32(value, 1);
            const reference = GetArrayElementReference(array, value, false);
            const value3 = AddCheckedInt32(reference.get(), 2);
            reference.set(value3);
            return value3 * 101 + array[0] * 7 + value2 * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return array[0];
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayConditional() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] += x < 0 ? ++x : x--);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          const array = Int32Array.of(x, 2);
          const value = 1;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = value3 + merged | 0;
          reference.set(value2);
          return value2 * 101 + array[0] * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayWriteAgain() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] += (a[0] = 4));
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value2 = array[0];
          array[0] = 4;
          const value = value2 + 4 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixPreInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (++a[0, k++]);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get() + 1 | 0;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixPostInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++]++);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get();
          reference.set(value + 1 | 0);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixPreDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (--a[0, k++]);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get() - 1 | 0;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixPostDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++]--);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get();
          reference.set(value - 1 | 0);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixAssign() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] = ++x);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value = x + 1 | 0;
          RectangularSet(array, [0, 0], value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixAdd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] += x + 2);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get() + (x + 2) | 0;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixSubtract() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] -= ++x);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value3 = reference.get();
          const value2 = x + 1 | 0;
          const value = value3 - value2 | 0;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixMultiply() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] *= x++);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = Math.imul(reference.get(), x);
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixDivide() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] /= 3);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = (reference.get() | 0) / 3 | 0;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixModulo() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] %= 3);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = (reference.get() | 0) % 3 | 0;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixChecked() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            try
            {
                int v0 = (checked(a[0, k++] += 2));
                return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a[0, 0];
            }
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          try {
            const value2 = AddCheckedInt32(value, 1);
            const reference = RectangularAddress(array, [0, value]);
            const value3 = AddCheckedInt32(reference.get(), 2);
            reference.set(value3);
            return value3 * 101 + RectangularGet(array, [0, 0]) * 7 + value2 * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return RectangularGet(array, [0, 0]);
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixConditional() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] += x < 0 ? ++x : x--);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value = 1;
          const reference = RectangularAddress(array, [0, 0]);
          const value3 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = value3 + merged | 0;
          reference.set(value2);
          return value2 * 101 + RectangularGet(array, [0, 0]) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixWriteAgain() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] += (a[0, 0] = 4));
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value2 = reference.get();
          RectangularSet(array, [0, 0], 4);
          const value = value2 + 4 | 0;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedPreInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (++a[k++][0]);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] + 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedPostInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0]++);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0];
          array[0] = value + 1;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedPreDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (--a[k++][0]);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] - 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedPostDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0]--);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0];
          array[0] = value - 1;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedAssign() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] = ++x);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = x + 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedAdd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] += x + 2);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] + (x + 2) | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedSubtract() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] -= ++x);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value3 = array[0];
          const value2 = x + 1 | 0;
          const value = value3 - value2 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedMultiply() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] *= x++);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = Math.imul(array[0], x);
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedDivide() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] /= 3);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] / 3 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedModulo() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] %= 3);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] % 3 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedChecked() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            try
            {
                int v0 = (checked(a[k++][0] += 2));
                return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a[0][0];
            }
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          const array = CreateArray(null, 1, "System.Int32[]", null);
          SetArrayElement(array, 0, CreateArray(Int32Array, 2, "System.Int32", [x, 2]), false);
          try {
            const value2 = AddCheckedInt32(value, 1);
            const reference = GetArrayElementReference(GetArrayElement(array, value, false), 0, false);
            const value3 = AddCheckedInt32(reference.get(), 2);
            reference.set(value3);
            return value3 * 101 + (GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0) * 7 + value2 * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedConditional() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] += x < 0 ? ++x : x--);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          const array = Int32Array.of(x, 2);
          const value = 1;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = value3 + merged | 0;
          reference.set(value2);
          return value2 * 101 + array[0] * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedWriteAgain() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] += (a[0][0] = 4));
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value2 = array[0];
          array[0] = 4;
          const value = value2 + 4 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TuplePreInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (++a.N);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() + 1 | 0;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TuplePostInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N++);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get();
          const value3 = value2 + 1 | 0;
          reference.set(value3);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TuplePreDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (--a.N);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() - 1 | 0;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TuplePostDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N--);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get();
          const value3 = value2 - 1 | 0;
          reference.set(value3);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleAssign() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N = ++x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleCreate, TupleGet, TupleSet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const value2 = x + 1 | 0;
          TupleSet(value, 1, value2, 0);
          return value2 * 101 + TupleGet(value, 1) * 7 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleAdd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N += x + 2);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() + (x + 2) | 0;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleSubtract() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N -= ++x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value4 = reference.get();
          const value3 = x + 1 | 0;
          const value2 = value4 - value3 | 0;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + value3 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleMultiply() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N *= x++);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = Math.imul(reference.get(), x);
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleDivide() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N /= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = (reference.get() | 0) / 3 | 0;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleModulo() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N %= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = (reference.get() | 0) % 3 | 0;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleChecked() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            try
            {
                int v0 = (checked(a.N += 2));
                return v0 * 101 + (a.N) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a.N;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          const value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          try {
            const reference = TupleAddress(value2, 1, 0);
            const value3 = AddCheckedInt32(reference.get(), 2);
            reference.set(value3);
            return value3 * 101 + TupleGet(value2, 1) * 7 + value * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return TupleGet(value2, 1);
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleConditional() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N += x < 0 ? ++x : x--);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          const value = 0;
          const value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value4 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value3 = value4 + merged | 0;
          reference.set(value3);
          return value3 * 101 + TupleGet(value2, 1) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleWriteAgain() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N += (a.N = 4));
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet, TupleSet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value3 = reference.get();
          TupleSet(value, 1, 4, 0);
          const value2 = value3 + 4 | 0;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanPreInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (++a[k++]);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] + 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanPostInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++]++);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0];
          array[0] = value + 1;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanPreDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (--a[k++]);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] - 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanPostDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++]--);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0];
          array[0] = value - 1;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanAssign() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] = ++x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = x = x + 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanAdd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] += x + 2);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] + (x + 2) | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanSubtract() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] -= ++x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value3 = array[0];
          const value2 = x = x + 1 | 0;
          const value = value3 - value2 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanMultiply() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] *= x++);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = Math.imul(array[0], x);
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanDivide() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] /= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] / 3 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanModulo() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] %= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] % 3 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanChecked() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            try
            {
                int v0 = (checked(a[k++] += 2));
                return v0 * 101 + (a[0]) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a[0];
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          const array = Int32Array.of(x, 2);
          try {
            const value2 = AddCheckedInt32(value, 1);
            const value3 = AddCheckedInt32(array[value], 2);
            array[value] = value3;
            return value3 * 101 + array[0] * 7 + value2 * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return array[0];
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanConditional() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] += x < 0 ? ++x : x--);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let merged;
          const array = Int32Array.of(x, 2);
          const value = 1;
          const value3 = array[0];
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = value3 + merged | 0;
          array[0] = value2;
          return value2 * 101 + array[0] * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanWriteAgain() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] += (a[0] = 4));
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value2 = array[0];
          array[0] = 4;
          const value = value2 + 4 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldPreInc() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (++a.N);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.N + 1 | 0;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldPostInc() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N++);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const n = c.N;
          c.N = n + 1 | 0;
          return n * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldPreDec() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (--a.N);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.N - 1 | 0;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldPostDec() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N--);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const n = c.N;
          c.N = n - 1 | 0;
          return n * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldAssign() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N = ++x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = x + 1 | 0;
          c.N = value;
          return value * 101 + c.N * 7 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldAdd() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N += x + 2);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.N + (x + 2) | 0;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldSubtract() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N -= ++x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const n = c.N;
          const value2 = x + 1 | 0;
          const value = n - value2 | 0;
          c.N = value;
          return value * 101 + c.N * 7 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldMultiply() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N *= x++);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = Math.imul(c.N, x);
          c.N = value;
          return value * 101 + c.N * 7 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldDivide() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N /= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = (c.N | 0) / 3 | 0;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldModulo() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N %= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = (c.N | 0) % 3 | 0;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldChecked() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            try
            {
                int v0 = (checked(a.N += 2));
                return v0 * 101 + (a.N) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a.N;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const value = 0;
          const c = new C;
          c.N = x;
          try {
            const value2 = AddCheckedInt32(c.N, 2);
            c.N = value2;
            return value2 * 101 + c.N * 7 + value * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return c.N;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldConditional() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N += x < 0 ? ++x : x--);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const value = 0;
          const c = new C;
          c.N = x | 0;
          const n = c.N;
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = n + merged | 0;
          c.N = value2;
          return value2 * 101 + c.N * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldWriteAgain() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N += (a.N = 4));
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const n = c.N;
          c.N = 4;
          const value = n + 4 | 0;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayPreInc() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (++a[k++].N);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = value.N + 1 | 0;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayPostInc() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N++);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const n = value.N;
          value.N = n + 1 | 0;
          return n * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayPreDec() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (--a[k++].N);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = value.N - 1 | 0;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayPostDec() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N--);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const n = value.N;
          value.N = n - 1 | 0;
          return n * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayAssign() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N = ++x);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = x + 1 | 0;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayAdd() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N += x + 2);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = value.N + (x + 2) | 0;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArraySubtract() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N -= ++x);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const n = value.N;
          const value3 = x + 1 | 0;
          const value2 = n - value3 | 0;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + value3 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayMultiply() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N *= x++);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = Math.imul(value.N, x);
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayDivide() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N /= 3);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = (value.N | 0) / 3 | 0;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayModulo() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N %= 3);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = (value.N | 0) % 3 | 0;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayChecked() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            try
            {
                int v0 = (checked(a[k++].N += 2));
                return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a[0].N;
            }
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          try {
            const value2 = AddCheckedInt32(value, 1);
            const value3 = GetArrayElement(array, value, false);
            const value4 = AddCheckedInt32(value3.N, 2);
            value3.N = value4;
            return value4 * 101 + GetArrayElement(array, 0, false).N * 7 + value2 * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return GetArrayElement(array, 0, false).N;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayConditional() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N += x < 0 ? ++x : x--);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array, 0, c, true);
          const value = 1;
          const reference = ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, 0, false));
          const value3 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = value3 + merged | 0;
          reference.set(value2);
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayWriteAgain() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N += (a[0].N = 4));
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const n = value.N;
          GetArrayElement(array, 0, false).N = 4;
          const value2 = n + 4 | 0;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyPreInc() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (++a.N);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = c.get_N() + 1 | 0;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyPostInc() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N++);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const n = c.get_N();
          c.set_N(n + 1 | 0);
          return n * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyPreDec() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (--a.N);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = c.get_N() - 1 | 0;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyPostDec() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N--);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const n = c.get_N();
          c.set_N(n - 1 | 0);
          return n * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyAssign() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N = ++x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = x + 1 | 0;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyAdd() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N += x + 2);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = c.get_N() + (x + 2) | 0;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertySubtract() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N -= ++x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const n = c.get_N();
          const value2 = x + 1 | 0;
          const value = n - value2 | 0;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyMultiply() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N *= x++);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = Math.imul(c.get_N(), x);
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyDivide() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N /= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = (c.get_N() | 0) / 3 | 0;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyModulo() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N %= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = (c.get_N() | 0) % 3 | 0;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyChecked() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            try
            {
                int v0 = (checked(a.N += 2));
                return v0 * 101 + (a.N) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a.N;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = 0;
          const c = new C;
          c.set_N(x);
          try {
            const value2 = AddCheckedInt32(c.get_N(), 2);
            c.set_N(value2);
            return value2 * 101 + c.get_N() * 7 + value * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return c.get_N();
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyConditional() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N += x < 0 ? ++x : x--);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const value = 0;
          const c = new C;
          c.set_N(x);
          const n = c.get_N();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = n + merged | 0;
          c.set_N(value2);
          return value2 * 101 + c.get_N() * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyWriteAgain() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N += (a.N = 4));
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const n = c.get_N();
          c.set_N(4);
          const value = n + 4 | 0;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorPreInc() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (++a.V);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_V() + 1 | 0;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorPostInc() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V++);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const v = c.get_V();
          c.set_V(v + 1 | 0);
          return v * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorPreDec() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (--a.V);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_V() - 1 | 0;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorPostDec() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V--);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const v = c.get_V();
          c.set_V(v - 1 | 0);
          return v * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorAssign() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V = ++x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = x + 1 | 0;
          c.set_V(value);
          return value * 101 + c.N * 7 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorAdd() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V += x + 2);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_V() + (x + 2) | 0;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorSubtract() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V -= ++x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const v = c.get_V();
          const value2 = x + 1 | 0;
          const value = v - value2 | 0;
          c.set_V(value);
          return value * 101 + c.N * 7 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorMultiply() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V *= x++);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = Math.imul(c.get_V(), x);
          c.set_V(value);
          return value * 101 + c.N * 7 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorDivide() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V /= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = (c.get_V() | 0) / 3 | 0;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorModulo() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V %= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = (c.get_V() | 0) % 3 | 0;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorChecked() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            try
            {
                int v0 = (checked(a.V += 2));
                return v0 * 101 + (a.N) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a.N;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = 0;
          const c = new C;
          c.N = x;
          try {
            const value2 = AddCheckedInt32(c.get_V(), 2);
            c.set_V(value2);
            return value2 * 101 + c.N * 7 + value * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return c.N;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorConditional() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V += x < 0 ? ++x : x--);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const value = 0;
          const c = new C;
          c.N = x | 0;
          const v = c.get_V();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = v + merged | 0;
          c.set_V(value2);
          return value2 * 101 + c.N * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorWriteAgain() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V += (a.N = 4));
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const v = c.get_V();
          c.N = 4;
          const value = v + 4 | 0;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerPreInc() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (++a[k++]);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_Item(0) + 1 | 0;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerPostInc() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++]++);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const item = c.get_Item(0);
          c.set_Item(0, item + 1 | 0);
          return item * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerPreDec() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (--a[k++]);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_Item(0) - 1 | 0;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerPostDec() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++]--);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const item = c.get_Item(0);
          c.set_Item(0, item - 1 | 0);
          return item * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerAssign() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] = ++x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = x + 1 | 0;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerAdd() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] += x + 2);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_Item(0) + (x + 2) | 0;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerSubtract() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] -= ++x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const item = c.get_Item(0);
          const value2 = x + 1 | 0;
          const value = item - value2 | 0;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerMultiply() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] *= x++);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = Math.imul(c.get_Item(0), x);
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerDivide() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] /= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = (c.get_Item(0) | 0) / 3 | 0;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerModulo() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] %= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = (c.get_Item(0) | 0) % 3 | 0;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerChecked() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            try
            {
                int v0 = (checked(a[k++] += 2));
                return v0 * 101 + (a.N) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a.N;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = 0;
          const c = new C;
          c.N = x;
          try {
            const value2 = AddCheckedInt32(value, 1);
            const value3 = AddCheckedInt32(c.get_Item(value), 2);
            c.set_Item(value, value3);
            return value3 * 101 + c.N * 7 + value2 * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return c.N;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerConditional() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] += x < 0 ? ++x : x--);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const c = new C;
          c.N = x | 0;
          const value = 1;
          const value3 = 0;
          const item = c.get_Item(0);
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = item + merged | 0;
          c.set_Item(value3, value2);
          return value2 * 101 + c.N * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerWriteAgain() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] += (a.N = 4));
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const item = c.get_Item(0);
          c.N = 4;
          const value = item + 4 | 0;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListPreInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (++a[k++]);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0) + 1 | 0;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListPostInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++]++);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0);
          SetItem(value2, 0, value + 1 | 0);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListPreDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (--a[k++]);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0) - 1 | 0;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListPostDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++]--);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0);
          SetItem(value2, 0, value - 1 | 0);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListAssign() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] = ++x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = x + 1 | 0;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListAdd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] += x + 2);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0) + (x + 2) | 0;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListSubtract() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] -= ++x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, x);
          Add(value4, 2);
          const value3 = GetItem(value4, 0);
          const value2 = x + 1 | 0;
          const value = value3 - value2 | 0;
          SetItem(value4, 0, value);
          return value * 101 + GetItem(value4, 0) * 7 + 17 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListMultiply() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] *= x++);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = Math.imul(GetItem(value2, 0), x);
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListDivide() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] /= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = (GetItem(value2, 0) | 0) / 3 | 0;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListModulo() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] %= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = (GetItem(value2, 0) | 0) % 3 | 0;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListChecked() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            try
            {
                int v0 = (checked(a[k++] += 2));
                return v0 * 101 + (a[0]) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a[0];
            }
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, x);
          Add(value4, 2);
          try {
            const value2 = AddCheckedInt32(value, 1);
            const value3 = AddCheckedInt32(GetItem(value4, value), 2);
            SetItem(value4, value, value3);
            return value3 * 101 + GetItem(value4, 0) * 7 + value2 * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return GetItem(value4, 0);
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListConditional() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] += x < 0 ? ++x : x--);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value5, x);
          Add(value5, 2);
          const value = 1;
          const value4 = 0;
          const value3 = GetItem(value5, 0);
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = value3 + merged | 0;
          SetItem(value5, value4, value2);
          return value2 * 101 + GetItem(value5, 0) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListWriteAgain() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] += (a[0] = 4));
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 2);
          const value2 = GetItem(value3, 0);
          SetItem(value3, 0, 4);
          const value = value2 + 4 | 0;
          SetItem(value3, 0, value);
          return value * 101 + GetItem(value3, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryPreInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (++a[k++]);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32") + 1 | 0;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryPostInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++]++);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32");
          SetItem(value2, 0, value + 1 | 0, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryPreDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (--a[k++]);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32") - 1 | 0;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryPostDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++]--);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32");
          SetItem(value2, 0, value - 1 | 0, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryAssign() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] = ++x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = x + 1 | 0;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryAdd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] += x + 2);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32") + (x + 2) | 0;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionarySubtract() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] -= ++x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value4 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value4, 0, x, "System.Int32");
          const value3 = GetItem(value4, 0, "System.Int32");
          const value2 = x + 1 | 0;
          const value = value3 - value2 | 0;
          SetItem(value4, 0, value, "System.Int32");
          return value * 101 + GetItem(value4, 0, "System.Int32") * 7 + 17 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryMultiply() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] *= x++);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = Math.imul(GetItem(value2, 0, "System.Int32"), x);
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryDivide() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] /= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = (GetItem(value2, 0, "System.Int32") | 0) / 3 | 0;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryModulo() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] %= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = (GetItem(value2, 0, "System.Int32") | 0) % 3 | 0;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryChecked() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            try
            {
                int v0 = (checked(a[k++] += 2));
                return v0 * 101 + (a[0]) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a[0];
            }
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          const value4 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value4, 0, x, "System.Int32");
          try {
            const value2 = AddCheckedInt32(value, 1);
            const value3 = AddCheckedInt32(GetItem(value4, value, "System.Int32"), 2);
            SetItem(value4, value, value3, "System.Int32");
            return value3 * 101 + GetItem(value4, 0, "System.Int32") * 7 + value2 * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return GetItem(value4, 0, "System.Int32");
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryConditional() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] += x < 0 ? ++x : x--);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          let merged;
          const value5 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value5, 0, x, "System.Int32");
          const value = 1;
          const value4 = 0;
          const value3 = GetItem(value5, 0, "System.Int32");
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = value3 + merged | 0;
          SetItem(value5, value4, value2, "System.Int32");
          return value2 * 101 + GetItem(value5, 0, "System.Int32") * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryWriteAgain() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] += (a[0] = 4));
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value3 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value3, 0, x, "System.Int32");
          const value2 = GetItem(value3, 0, "System.Int32");
          SetItem(value3, 0, 4, "System.Int32");
          const value = value2 + 4 | 0;
          SetItem(value3, 0, value, "System.Int32");
          return value * 101 + GetItem(value3, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnPreInc() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (++At(a, k++));
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get() + 1 | 0;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnPostInc() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++)++);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get();
          reference.set(value + 1 | 0);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnPreDec() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (--At(a, k++));
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get() - 1 | 0;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnPostDec() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++)--);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get();
          reference.set(value - 1 | 0);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnAssign() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) = ++x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = x + 1 | 0;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnAdd() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) += x + 2);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get() + (x + 2) | 0;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnSubtract() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) -= ++x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value3 = reference.get();
          const value2 = x + 1 | 0;
          const value = value3 - value2 | 0;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + value2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnMultiply() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) *= x++);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = Math.imul(reference.get(), x);
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnDivide() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) /= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = (reference.get() | 0) / 3 | 0;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnModulo() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) %= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = (reference.get() | 0) % 3 | 0;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnChecked() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            try
            {
                int v0 = (checked(At(a, k++) += 2));
                return v0 * 101 + (a[0]) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return a[0];
            }
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          try {
            const value2 = AddCheckedInt32(value, 1);
            const reference = At(array, value);
            const value3 = AddCheckedInt32(reference.get(), 2);
            reference.set(value3);
            return value3 * 101 + array[0] * 7 + value2 * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return array[0];
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnConditional() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) += x < 0 ? ++x : x--);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          let merged;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const value = 1;
          const reference = At(array, 0);
          const value3 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value2 = value3 + merged | 0;
          reference.set(value2);
          return value2 * 101 + array[0] * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnWriteAgain() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) += (a[0] = 4));
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value2 = reference.get();
          array[0] = 4;
          const value = value2 + 4 | 0;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefPreInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (++v);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const reference = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = reference.get() + 1 | 0;
          reference.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefPostInc() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v++);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const reference = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = reference.get();
          reference.set(value4 + 1 | 0);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefPreDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (--v);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const reference = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = reference.get() - 1 | 0;
          reference.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefPostDec() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v--);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const reference = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = reference.get();
          reference.set(value4 - 1 | 0);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefAssign() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v = ++x);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = x + 1 | 0;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + value4 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefAdd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v += x + 2);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = result.get() + (x + 2) | 0;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefSubtract() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v -= ++x);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value6 = result.get();
          const value5 = x + 1 | 0;
          const value4 = value6 - value5 | 0;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + value5 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefMultiply() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v *= x++);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = Math.imul(result.get(), x);
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + (x + 1) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefDivide() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v /= 3);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = (result.get() | 0) / 3 | 0;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefModulo() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v %= 3);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = (result.get() | 0) % 3 | 0;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefChecked() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            try
            {
                int v0 = (checked(v += 2));
                return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
            }
            catch (OverflowException)
            {
                return (a * 10 + b);
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let reference;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          reference = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          try {
            const value4 = AddCheckedInt32(reference.get(), 2);
            reference.set(value4);
            return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return value2 * 10 + value3 | 0;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefConditional() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v += x < 0 ? ++x : x--);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = (x | 0) <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = result.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value4 = value5 + merged | 0;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
