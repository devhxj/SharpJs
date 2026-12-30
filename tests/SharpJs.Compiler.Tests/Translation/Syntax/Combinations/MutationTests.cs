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
          x = x | 0;
          const value = 0;
          const value2 = x + 1 | 0;
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          return ((Math.imul(x, 101) + Math.imul(x + 1 | 0, 7) | 0) + Math.imul(0, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x - 1 | 0;
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          return ((Math.imul(x, 101) + Math.imul(x - 1 | 0, 7) | 0) + Math.imul(0, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x + 1 | 0;
          x = value2;
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x + (x + 2 | 0) | 0;
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x;
          const value4 = x + 1 | 0;
          x = value4;
          const value3 = value2 - value4 | 0;
          return ((Math.imul(value3, 101) + Math.imul(value3, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x;
          const value4 = x;
          x = value4 + 1 | 0;
          const value3 = Math.imul(value2, value4);
          return ((Math.imul(value3, 101) + Math.imul(value3, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const value2 = DivideInt32(x, 3);
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const value2 = RemainderInt32(x, 3);
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let total = x;
          try {
            const value2 = AddCheckedInt32(total, 2);
            total = value2;
            return ((Math.imul(value2, 101) + Math.imul(total, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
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
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x + 4 | 0;
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = a + 1 | 0;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const a2 = a;
          a = a2 + 1 | 0;
          return ((Math.imul(a2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = a - 1 | 0;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const a2 = a;
          a = a2 - 1 | 0;
          return ((Math.imul(a2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = x + 1 | 0;
          x = value2;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = a + (x + 2 | 0) | 0;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const a2 = a;
          const value3 = x + 1 | 0;
          x = value3;
          const value2 = a2 - value3 | 0;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const a2 = a;
          const value3 = x;
          x = value3 + 1 | 0;
          const value2 = Math.imul(a2, value3);
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";

        let a = 0;

        export function Run(x) {
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = DivideInt32(a, 3);
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        let a = 0;

        export function Run(x) {
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = RemainderInt32(a, 3);
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          try {
            const value2 = AddCheckedInt32(a, 2);
            a = value2 | 0;
            return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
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
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const a2 = a;
          const value3 = 4;
          a = value3 | 0;
          const value2 = a2 + value3 | 0;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(array, value2, false);
          const value = reference.get() + 1 | 0;
          reference.set(value | 0);
          return ((Math.imul(value, 101) + Math.imul(array[0], 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(array, value2, false);
          const value = reference.get();
          reference.set(value + 1 | 0);
          return ((Math.imul(value, 101) + Math.imul(array[0], 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(array, value2, false);
          const value = reference.get() - 1 | 0;
          reference.set(value | 0);
          return ((Math.imul(value, 101) + Math.imul(array[0], 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(array, value2, false);
          const value = reference.get();
          reference.set(value - 1 | 0);
          return ((Math.imul(value, 101) + Math.imul(array[0], 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = new Int32Array(2);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const value4 = x + 1 | 0;
          x = value4;
          const value2 = value4;
          SetArrayElement(array, value5, value4 | 0, false);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(array, value5, false);
          const value4 = reference.get() + (x + 2 | 0) | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value7 = value;
          const value3 = value7 + 1 | 0;
          const reference = GetArrayElementReference(array, value7, false);
          const value6 = reference.get();
          const value5 = x + 1 | 0;
          x = value5;
          const value4 = value6 - value5 | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value7 = value;
          const value3 = value7 + 1 | 0;
          const reference = GetArrayElementReference(array, value7, false);
          const value6 = reference.get();
          const value5 = x;
          x = value5 + 1 | 0;
          const value4 = Math.imul(value6, value5);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(array, value5, false);
          const value4 = DivideInt32(reference.get(), 3);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(array, value5, false);
          const value4 = RemainderInt32(reference.get(), 3);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          const array = array2;
          try {
            const value5 = value;
            const value3 = AddCheckedInt32(value5, 1);
            const reference = GetArrayElementReference(array, value5, false);
            const value4 = AddCheckedInt32(reference.get(), 2);
            const value2 = value4;
            reference.set(value4 | 0);
            return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const reference = GetArrayElementReference(array, value6, false);
          const value5 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value4 = value5 + merged | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value8 = value;
          const value3 = value8 + 1 | 0;
          const reference = GetArrayElementReference(array, value8, false);
          const value7 = reference.get();
          const value6 = 4;
          const value2 = value6;
          array[0] = value6;
          const value5 = value7 + value2 | 0;
          const value4 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value = array;
          const value3 = total;
          total = value3 + 1 | 0;
          const reference = RectangularAddress(value, [0, value3]);
          const value2 = reference.get() + 1 | 0;
          reference.set(value2 | 0);
          return ((Math.imul(value2, 101) + Math.imul(RectangularGet(value, [0, 0]), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value = array;
          const value3 = total;
          total = value3 + 1 | 0;
          const reference = RectangularAddress(value, [0, value3]);
          const value2 = reference.get();
          reference.set(value2 + 1 | 0);
          return ((Math.imul(value2, 101) + Math.imul(RectangularGet(value, [0, 0]), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value = array;
          const value3 = total;
          total = value3 + 1 | 0;
          const reference = RectangularAddress(value, [0, value3]);
          const value2 = reference.get() - 1 | 0;
          reference.set(value2 | 0);
          return ((Math.imul(value2, 101) + Math.imul(RectangularGet(value, [0, 0]), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value = array;
          const value3 = total;
          total = value3 + 1 | 0;
          const reference = RectangularAddress(value, [0, value3]);
          const value2 = reference.get();
          reference.set(value2 - 1 | 0);
          return ((Math.imul(value2, 101) + Math.imul(RectangularGet(value, [0, 0]), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const value5 = x + 1 | 0;
          x = value5;
          const value3 = value5;
          RectangularSet(value2, [0, value6], value5);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value6]);
          const value5 = reference.get() + (x + 2 | 0) | 0;
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value8 = value;
          const value4 = value8 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value8]);
          const value7 = reference.get();
          const value6 = x + 1 | 0;
          x = value6;
          const value5 = value7 - value6 | 0;
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value8 = value;
          const value4 = value8 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value8]);
          const value7 = reference.get();
          const value6 = x;
          x = value6 + 1 | 0;
          const value5 = Math.imul(value7, value6);
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value6]);
          const value5 = DivideInt32(reference.get(), 3);
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value6]);
          const value5 = RemainderInt32(reference.get(), 3);
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          try {
            const value6 = value;
            const value4 = AddCheckedInt32(value6, 1);
            const reference = RectangularAddress(value2, [0, value6]);
            const value5 = AddCheckedInt32(reference.get(), 2);
            const value3 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return RectangularGet(value2, [0, 0]);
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
          x = x | 0;
          let merged;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value7 = value;
          const value4 = value7 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value7]);
          const value6 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value5 = value6 + merged | 0;
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value9 = value;
          const value4 = value9 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value9]);
          const value8 = reference.get();
          const value7 = 4;
          const value3 = value7;
          RectangularSet(value2, [0, 0], value7);
          const value6 = value8 + value3 | 0;
          const value5 = value6;
          reference.set(value6 | 0);
          return ((Math.imul(value5, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value2, false), 0, false);
          const value = reference.get() + 1 | 0;
          reference.set(value | 0);
          return ((Math.imul(value, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value2, false), 0, false);
          const value = reference.get();
          reference.set(value + 1 | 0);
          return ((Math.imul(value, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value2, false), 0, false);
          const value = reference.get() - 1 | 0;
          reference.set(value | 0);
          return ((Math.imul(value, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value2, false), 0, false);
          const value = reference.get();
          reference.set(value - 1 | 0);
          return ((Math.imul(value, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value5 = GetArrayElement(array, value6, false);
          const value4 = x + 1 | 0;
          x = value4;
          const value2 = value4;
          SetArrayElement(value5, 0, value4 | 0, false);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value5, false), 0, false);
          const value4 = reference.get() + (x + 2 | 0) | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value7 = value;
          const value3 = value7 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value7, false), 0, false);
          const value6 = reference.get();
          const value5 = x + 1 | 0;
          x = value5;
          const value4 = value6 - value5 | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value7 = value;
          const value3 = value7 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value7, false), 0, false);
          const value6 = reference.get();
          const value5 = x;
          x = value5 + 1 | 0;
          const value4 = Math.imul(value6, value5);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value5, false), 0, false);
          const value4 = DivideInt32(reference.get(), 3);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value5, false), 0, false);
          const value4 = RemainderInt32(reference.get(), 3);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          try {
            const value5 = value;
            const value3 = AddCheckedInt32(value5, 1);
            const reference = GetArrayElementReference(GetArrayElement(array, value5, false), 0, false);
            const value4 = AddCheckedInt32(reference.get(), 2);
            const value2 = value4;
            reference.set(value4 | 0);
            return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value6, false), 0, false);
          const value5 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value4 = value5 + merged | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value9 = value;
          const value3 = value9 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value9, false), 0, false);
          const value8 = reference.get();
          const value7 = GetArrayElement(array, 0, false);
          const value6 = 4;
          const value2 = value6;
          SetArrayElement(value7, 0, value6 | 0, false);
          const value5 = value8 + value2 | 0;
          const value4 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value3 = reference.get() + 1 | 0;
          reference.set(value3 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value3 = reference.get();
          const value4 = value3 + 1 | 0;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value3 = reference.get() - 1 | 0;
          reference.set(value3 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value3 = reference.get();
          const value4 = value3 - 1 | 0;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const value4 = x + 1 | 0;
          x = value4;
          const value3 = value4;
          TupleSet(value2, 1, value4, 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value4 = reference.get() + (x + 2 | 0) | 0;
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value6 = reference.get();
          const value5 = x + 1 | 0;
          x = value5;
          const value4 = value6 - value5 | 0;
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value6 = reference.get();
          const value5 = x;
          x = value5 + 1 | 0;
          const value4 = Math.imul(value6, value5);
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value4 = DivideInt32(reference.get(), 3);
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value4 = RemainderInt32(reference.get(), 3);
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          try {
            const reference = TupleAddress(value2, 1, 0);
            const value4 = AddCheckedInt32(reference.get(), 2);
            const value3 = value4;
            reference.set(value4 | 0);
            return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          let merged;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value5 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value4 = value5 + merged | 0;
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value7 = reference.get();
          const value6 = 4;
          const value3 = value6;
          TupleSet(value2, 1, value6, 0);
          const value5 = value7 + value3 | 0;
          const value4 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value4 = LocAlloc(8);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value4, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value3 = total;
            total = value3 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value3);
            const value2 = reference.get() + 1 | 0;
            reference.set(value2 | 0);
            return ((Math.imul(value2, 101) + Math.imul(GetSpanItemReference(value, 0).get(), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value4 = LocAlloc(8);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value4, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value3 = total;
            total = value3 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value3);
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
            return ((Math.imul(value2, 101) + Math.imul(GetSpanItemReference(value, 0).get(), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value4 = LocAlloc(8);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value4, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value3 = total;
            total = value3 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value3);
            const value2 = reference.get() - 1 | 0;
            reference.set(value2 | 0);
            return ((Math.imul(value2, 101) + Math.imul(GetSpanItemReference(value, 0).get(), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value4 = LocAlloc(8);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value4, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value3 = total;
            total = value3 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value3);
            const value2 = reference.get();
            reference.set(value2 - 1 | 0);
            return ((Math.imul(value2, 101) + Math.imul(GetSpanItemReference(value, 0).get(), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value4 = LocAlloc(8);
            MemoryStore(value4, x, 4, "Int32");
            MemoryStore(value4 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value4, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value3 = total;
            total = value3 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value3);
            const value2 = x = x + 1 | 0;
            reference.set(value2 | 0);
            return ((Math.imul(value2, 101) + Math.imul(GetSpanItemReference(value, 0).get(), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = 0;
            const value7 = LocAlloc(8);
            MemoryStore(value7, x, 4, "Int32");
            MemoryStore(value7 + 4, 2, 4, "Int32");
            let value2 = SpanFromPointer(value7, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v;
            });
            const value6 = value;
            const value4 = value6 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value6);
            const value5 = reference.get() + (x + 2 | 0) | 0;
            const value3 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value3, 101) + Math.imul(GetSpanItemReference(value2, 0).get(), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value6 = LocAlloc(8);
            MemoryStore(value6, x, 4, "Int32");
            MemoryStore(value6 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value6, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value5 = total;
            total = value5 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value5);
            const value4 = reference.get();
            const value3 = x = x + 1 | 0;
            const value2 = value4 - value3 | 0;
            reference.set(value2 | 0);
            return ((Math.imul(value2, 101) + Math.imul(GetSpanItemReference(value, 0).get(), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value6 = LocAlloc(8);
            MemoryStore(value6, x, 4, "Int32");
            MemoryStore(value6 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value6, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value5 = total;
            total = value5 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value5);
            const value4 = reference.get();
            const value3 = x;
            x = value3 + 1 | 0;
            const value2 = Math.imul(value4, value3);
            reference.set(value2 | 0);
            return ((Math.imul(value2, 101) + Math.imul(GetSpanItemReference(value, 0).get(), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = 0;
            const value7 = LocAlloc(8);
            MemoryStore(value7, x, 4, "Int32");
            MemoryStore(value7 + 4, 2, 4, "Int32");
            let value2 = SpanFromPointer(value7, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v;
            });
            const value6 = value;
            const value4 = value6 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value6);
            const value5 = DivideInt32(reference.get(), 3);
            const value3 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value3, 101) + Math.imul(GetSpanItemReference(value2, 0).get(), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = 0;
            const value7 = LocAlloc(8);
            MemoryStore(value7, x, 4, "Int32");
            MemoryStore(value7 + 4, 2, 4, "Int32");
            let value2 = SpanFromPointer(value7, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v;
            });
            const value6 = value;
            const value4 = value6 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value6);
            const value5 = RemainderInt32(reference.get(), 3);
            const value3 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value3, 101) + Math.imul(GetSpanItemReference(value2, 0).get(), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = 0;
            const value7 = LocAlloc(8);
            MemoryStore(value7, x, 4, "Int32");
            MemoryStore(value7 + 4, 2, 4, "Int32");
            let value2 = SpanFromPointer(value7, 2, 4, "Int32", Int32Array);
            try {
              const reference2 = CreateReference(() => value2, $v => {
                value2 = $v;
              });
              const value6 = value;
              const value4 = AddCheckedInt32(value6, 1);
              const reference = GetSpanItemReference(reference2, value6);
              const value5 = AddCheckedInt32(reference.get(), 2);
              const value3 = value5;
              reference.set(value5 | 0);
              return ((Math.imul(value3, 101) + Math.imul(GetSpanItemReference(value2, 0).get(), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.OverflowException") !== null) {
                return GetSpanItemReference(value2, 0).get();
              } else
                throw $caught;
            }
          } finally {
            MemoryRelease($memoryMark);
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let merged;
            let total = 0;
            const value5 = LocAlloc(8);
            MemoryStore(value5, x, 4, "Int32");
            MemoryStore(value5 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value5, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value4 = total;
            total = value4 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value4);
            const value3 = reference.get();
            if ((x | 0) >= 0) {
              merged = x;
              x = merged - 1 | 0;
            } else {
              merged = x + 1 | 0;
              x = merged;
            }
            const value2 = value3 + merged | 0;
            reference.set(value2 | 0);
            return ((Math.imul(value2, 101) + Math.imul(GetSpanItemReference(value, 0).get(), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            let total = 0;
            const value6 = LocAlloc(8);
            MemoryStore(value6, x, 4, "Int32");
            MemoryStore(value6 + 4, 2, 4, "Int32");
            let value = SpanFromPointer(value6, 2, 4, "Int32", Int32Array);
            const reference3 = CreateReference(() => value, $v => {
              value = $v;
            });
            const value5 = total;
            total = value5 + 1 | 0;
            const reference2 = GetSpanItemReference(reference3, value5);
            const value4 = reference2.get();
            const reference = GetSpanItemReference(value, 0);
            const value3 = 4;
            reference.set(value3 | 0);
            const value2 = value4 + value3 | 0;
            reference2.set(value2 | 0);
            return ((Math.imul(value2, 101) + Math.imul(GetSpanItemReference(value, 0).get(), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value3 = c;
          const value2 = value3.N + 1 | 0;
          value3.N = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const n = value2.N;
          value2.N = n + 1 | 0;
          return ((Math.imul(n, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value3 = c;
          const value2 = value3.N - 1 | 0;
          value3.N = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const n = value2.N;
          value2.N = n - 1 | 0;
          return ((Math.imul(n, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value3 = x + 1 | 0;
          x = value3;
          const value2 = value3;
          c.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.N + (x + 2 | 0) | 0;
          const value2 = value3;
          value4.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value5 = c;
          const n = value5.N;
          const value4 = x + 1 | 0;
          x = value4;
          const value3 = n - value4 | 0;
          const value2 = value3;
          value5.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value5 = c;
          const n = value5.N;
          const value4 = x;
          x = value4 + 1 | 0;
          const value3 = Math.imul(n, value4);
          const value2 = value3;
          value5.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = DivideInt32(value4.N, 3);
          const value2 = value3;
          value4.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = RemainderInt32(value4.N, 3);
          const value2 = value3;
          value4.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          try {
            const value5 = value2;
            const value4 = AddCheckedInt32(value5.N, 2);
            const value3 = value4;
            value5.N = value4 | 0;
            return ((Math.imul(value3, 101) + Math.imul(value2.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return value2.N;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const n = value4.N;
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value3 = n + merged | 0;
          const value2 = value3;
          value4.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value6 = c;
          const n = value6.N;
          const value5 = 4;
          const value2 = value5;
          c.N = value5 | 0;
          const value4 = n + value2 | 0;
          const value3 = value4;
          value6.N = value4 | 0;
          return ((Math.imul(value3, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value3 = total;
          total = value3 + 1 | 0;
          const value = GetArrayElement(array, value3, false);
          const value2 = value.N + 1 | 0;
          value.N = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value2 = total;
          total = value2 + 1 | 0;
          const value = GetArrayElement(array, value2, false);
          const n = value.N;
          value.N = n + 1 | 0;
          return ((Math.imul(n, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value3 = total;
          total = value3 + 1 | 0;
          const value = GetArrayElement(array, value3, false);
          const value2 = value.N - 1 | 0;
          value.N = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value2 = total;
          total = value2 + 1 | 0;
          const value = GetArrayElement(array, value2, false);
          const n = value.N;
          value.N = n - 1 | 0;
          return ((Math.imul(n, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value4 = GetArrayElement(array, value6, false);
          const value5 = x + 1 | 0;
          x = value5;
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value4 = GetArrayElement(array, value6, false);
          const value5 = value4.N + (x + 2 | 0) | 0;
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value7 = value;
          const value3 = value7 + 1 | 0;
          const value4 = GetArrayElement(array, value7, false);
          const n = value4.N;
          const value6 = x + 1 | 0;
          x = value6;
          const value5 = n - value6 | 0;
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value7 = value;
          const value3 = value7 + 1 | 0;
          const value4 = GetArrayElement(array, value7, false);
          const n = value4.N;
          const value6 = x;
          x = value6 + 1 | 0;
          const value5 = Math.imul(n, value6);
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";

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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value4 = GetArrayElement(array, value6, false);
          const value5 = DivideInt32(value4.N, 3);
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";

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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value4 = GetArrayElement(array, value6, false);
          const value5 = RemainderInt32(value4.N, 3);
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          try {
            const value6 = value;
            const value3 = AddCheckedInt32(value6, 1);
            const value4 = GetArrayElement(array, value6, false);
            const value5 = AddCheckedInt32(value4.N, 2);
            const value2 = value5;
            value4.N = value5 | 0;
            return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          let merged;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const reference = ($r => CreateReference(() => $r.N, $v => {
            $r.N = $v | 0;
          }))(GetArrayElement(array, value6, false));
          const value5 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value4 = value5 + merged | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value9 = value;
          const value3 = value9 + 1 | 0;
          const value6 = GetArrayElement(array, value9, false);
          const n = value6.N;
          const value5 = GetArrayElement(array, 0, false);
          const value8 = 4;
          const value2 = value8;
          value5.N = value8 | 0;
          const value7 = n + value2 | 0;
          const value4 = value7;
          value6.N = value7 | 0;
          return ((Math.imul(value4, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value3 = c;
          const value2 = value3.get_N() + 1 | 0;
          value3.set_N(value2);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value2 = c;
          const n = value2.get_N();
          value2.set_N(n + 1 | 0);
          return ((Math.imul(n, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value3 = c;
          const value2 = value3.get_N() - 1 | 0;
          value3.set_N(value2);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value2 = c;
          const n = value2.get_N();
          value2.set_N(n - 1 | 0);
          return ((Math.imul(n, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value3 = x + 1 | 0;
          x = value3;
          const value2 = value3;
          c.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const value3 = value4.get_N() + (x + 2 | 0) | 0;
          const value2 = value3;
          value4.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value5 = c;
          const n = value5.get_N();
          const value4 = x + 1 | 0;
          x = value4;
          const value3 = n - value4 | 0;
          const value2 = value3;
          value5.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value5 = c;
          const n = value5.get_N();
          const value4 = x;
          x = value4 + 1 | 0;
          const value3 = Math.imul(n, value4);
          const value2 = value3;
          value5.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const value3 = DivideInt32(value4.get_N(), 3);
          const value2 = value3;
          value4.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const value3 = RemainderInt32(value4.get_N(), 3);
          const value2 = value3;
          value4.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value2 = c;
          try {
            const value5 = value2;
            const value4 = AddCheckedInt32(value5.get_N(), 2);
            const value3 = value4;
            value5.set_N(value4);
            return ((Math.imul(value3, 101) + Math.imul(value2.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return value2.get_N();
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const n = value4.get_N();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value3 = n + merged | 0;
          const value2 = value3;
          value4.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value6 = c;
          const n = value6.get_N();
          const value5 = 4;
          const value3 = value5;
          c.set_N(value5);
          const value4 = n + value3 | 0;
          const value2 = value4;
          value6.set_N(value4);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value3 = c;
          const value2 = value3.get_V() + 1 | 0;
          value3.set_V(value2);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const v = value2.get_V();
          value2.set_V(v + 1 | 0);
          return ((Math.imul(v, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value3 = c;
          const value2 = value3.get_V() - 1 | 0;
          value3.set_V(value2);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const v = value2.get_V();
          value2.set_V(v - 1 | 0);
          return ((Math.imul(v, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value3 = x + 1 | 0;
          x = value3;
          const value2 = value3;
          c.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.get_V() + (x + 2 | 0) | 0;
          const value2 = value3;
          value4.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value5 = c;
          const v = value5.get_V();
          const value4 = x + 1 | 0;
          x = value4;
          const value3 = v - value4 | 0;
          const value2 = value3;
          value5.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value5 = c;
          const v = value5.get_V();
          const value4 = x;
          x = value4 + 1 | 0;
          const value3 = Math.imul(v, value4);
          const value2 = value3;
          value5.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = DivideInt32(value4.get_V(), 3);
          const value2 = value3;
          value4.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = RemainderInt32(value4.get_V(), 3);
          const value2 = value3;
          value4.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          try {
            const value5 = value2;
            const value4 = AddCheckedInt32(value5.get_V(), 2);
            const value3 = value4;
            value5.set_V(value4);
            return ((Math.imul(value3, 101) + Math.imul(value2.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return value2.N;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const v = value4.get_V();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value3 = v + merged | 0;
          const value2 = value3;
          value4.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value6 = c;
          const v = value6.get_V();
          const value5 = 4;
          const value3 = value5;
          c.N = value5 | 0;
          const value4 = v + value3 | 0;
          const value2 = value4;
          value6.set_V(value4);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = total;
          total = value3 + 1 | 0;
          value = value3;
          const value2 = value4.get_Item(value) + 1 | 0;
          value4.set_Item(value, value2);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          const c = C.$new();
          c.N = x | 0;
          const value3 = c;
          const value2 = total;
          total = value2 + 1 | 0;
          value = value2;
          const item = value3.get_Item(value);
          value3.set_Item(value, item + 1 | 0);
          return ((Math.imul(item, 101) + Math.imul(c.N, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = total;
          total = value3 + 1 | 0;
          value = value3;
          const value2 = value4.get_Item(value) - 1 | 0;
          value4.set_Item(value, value2);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          const c = C.$new();
          c.N = x | 0;
          const value3 = c;
          const value2 = total;
          total = value2 + 1 | 0;
          value = value2;
          const item = value3.get_Item(value);
          value3.set_Item(value, item - 1 | 0);
          return ((Math.imul(item, 101) + Math.imul(c.N, 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const value4 = x + 1 | 0;
          x = value4;
          const value2 = value4;
          c.set_Item(value5, value4);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value7 = value;
          const value5 = value7 + 1 | 0;
          const value3 = value7;
          const value6 = value2.get_Item(value3) + (x + 2 | 0) | 0;
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value8 = value;
          const value5 = value8 + 1 | 0;
          const value3 = value8;
          const item = value2.get_Item(value3);
          const value7 = x + 1 | 0;
          x = value7;
          const value6 = item - value7 | 0;
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value8 = value;
          const value5 = value8 + 1 | 0;
          const value3 = value8;
          const item = value2.get_Item(value3);
          const value7 = x;
          x = value7 + 1 | 0;
          const value6 = Math.imul(item, value7);
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value7 = value;
          const value5 = value7 + 1 | 0;
          const value3 = value7;
          const value6 = DivideInt32(value2.get_Item(value3), 3);
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value7 = value;
          const value5 = value7 + 1 | 0;
          const value3 = value7;
          const value6 = RemainderInt32(value2.get_Item(value3), 3);
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          try {
            const value3 = value2;
            const value8 = value;
            const value6 = AddCheckedInt32(value8, 1);
            const value4 = value8;
            const value7 = AddCheckedInt32(value3.get_Item(value4), 2);
            const value5 = value7;
            value3.set_Item(value4, value7);
            return ((Math.imul(value5, 101) + Math.imul(value2.N, 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return value2.N;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value9 = value;
          const value5 = value9 + 1 | 0;
          const value3 = value9;
          const value8 = value2;
          const value7 = value3;
          const item = value2.get_Item(value3);
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value6 = item + merged | 0;
          const value4 = value6;
          value8.set_Item(value7, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value9 = value;
          const value6 = value9 + 1 | 0;
          const value3 = value9;
          const item = value2.get_Item(value3);
          const value8 = 4;
          const value5 = value8;
          c.N = value8 | 0;
          const value7 = item + value5 | 0;
          const value4 = value7;
          value2.set_Item(value3, value7);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          let value2;
          let total = 0;
          const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value6, x);
          Add(value6, 2);
          const value = value6;
          const value5 = value;
          const value4 = total;
          total = value4 + 1 | 0;
          value2 = value4;
          const value3 = GetItem(value5, value2) + 1 | 0;
          SetItem(value5, value2, value3);
          return ((Math.imul(value3, 101) + Math.imul(GetItem(value, 0), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let value2;
          let total = 0;
          const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value6, x);
          Add(value6, 2);
          const value = value6;
          const value5 = value;
          const value4 = total;
          total = value4 + 1 | 0;
          value2 = value4;
          const value3 = GetItem(value5, value2);
          SetItem(value5, value2, value3 + 1 | 0);
          return ((Math.imul(value3, 101) + Math.imul(GetItem(value, 0), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let value2;
          let total = 0;
          const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value6, x);
          Add(value6, 2);
          const value = value6;
          const value5 = value;
          const value4 = total;
          total = value4 + 1 | 0;
          value2 = value4;
          const value3 = GetItem(value5, value2) - 1 | 0;
          SetItem(value5, value2, value3);
          return ((Math.imul(value3, 101) + Math.imul(GetItem(value, 0), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let value2;
          let total = 0;
          const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value6, x);
          Add(value6, 2);
          const value = value6;
          const value5 = value;
          const value4 = total;
          total = value4 + 1 | 0;
          value2 = value4;
          const value3 = GetItem(value5, value2);
          SetItem(value5, value2, value3 - 1 | 0);
          return ((Math.imul(value3, 101) + Math.imul(GetItem(value, 0), 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value7 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value7, x);
          Add(value7, 2);
          const value2 = value7;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const value5 = x + 1 | 0;
          x = value5;
          const value3 = value5;
          SetItem(value2, value6, value5);
          return ((Math.imul(value3, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 2);
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4) + (x + 2 | 0) | 0;
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value11 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value11, x);
          Add(value11, 2);
          const value2 = value11;
          const value3 = value2;
          const value10 = value;
          const value6 = value10 + 1 | 0;
          const value4 = value10;
          const value9 = GetItem(value3, value4);
          const value8 = x + 1 | 0;
          x = value8;
          const value7 = value9 - value8 | 0;
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value11 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value11, x);
          Add(value11, 2);
          const value2 = value11;
          const value3 = value2;
          const value10 = value;
          const value6 = value10 + 1 | 0;
          const value4 = value10;
          const value9 = GetItem(value3, value4);
          const value8 = x;
          x = value8 + 1 | 0;
          const value7 = Math.imul(value9, value8);
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 2);
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = DivideInt32(GetItem(value3, value4), 3);
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 2);
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = RemainderInt32(GetItem(value3, value4), 3);
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 2);
          const value2 = value9;
          try {
            const value3 = value2;
            const value8 = value;
            const value6 = AddCheckedInt32(value8, 1);
            const value4 = value8;
            const value7 = AddCheckedInt32(GetItem(value3, value4), 2);
            const value5 = value7;
            SetItem(value3, value4, value7);
            return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return GetItem(value2, 0);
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
          x = x | 0;
          let merged;
          const value = 0;
          const value12 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value12, x);
          Add(value12, 2);
          const value2 = value12;
          const value3 = value2;
          const value11 = value;
          const value6 = value11 + 1 | 0;
          const value4 = value11;
          const value10 = value3;
          const value9 = value4;
          const value8 = GetItem(value3, value4);
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value7 = value8 + merged | 0;
          const value5 = value7;
          SetItem(value10, value9, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value12 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value12, x);
          Add(value12, 2);
          const value2 = value12;
          const value3 = value2;
          const value11 = value;
          const value7 = value11 + 1 | 0;
          const value4 = value11;
          const value10 = GetItem(value3, value4);
          const value9 = 4;
          const value6 = value9;
          SetItem(value2, 0, value9);
          const value8 = value10 + value6 | 0;
          const value5 = value8;
          SetItem(value3, value4, value8);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value7, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value8 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value8, 0, x, "System.Int32");
          const value2 = value8;
          const value7 = value2;
          const value6 = value;
          const value5 = value6 + 1 | 0;
          const value3 = value6;
          const value4 = GetItem(value7, value3, "System.Int32") + 1 | 0;
          SetItem(value7, value3, value4, "System.Int32");
          return ((Math.imul(value4, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value8 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value8, 0, x, "System.Int32");
          const value2 = value8;
          const value7 = value2;
          const value6 = value;
          const value5 = value6 + 1 | 0;
          const value3 = value6;
          const value4 = GetItem(value7, value3, "System.Int32");
          SetItem(value7, value3, value4 + 1 | 0, "System.Int32");
          return ((Math.imul(value4, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value8 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value8, 0, x, "System.Int32");
          const value2 = value8;
          const value7 = value2;
          const value6 = value;
          const value5 = value6 + 1 | 0;
          const value3 = value6;
          const value4 = GetItem(value7, value3, "System.Int32") - 1 | 0;
          SetItem(value7, value3, value4, "System.Int32");
          return ((Math.imul(value4, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value8 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value8, 0, x, "System.Int32");
          const value2 = value8;
          const value7 = value2;
          const value6 = value;
          const value5 = value6 + 1 | 0;
          const value3 = value6;
          const value4 = GetItem(value7, value3, "System.Int32");
          SetItem(value7, value3, value4 - 1 | 0, "System.Int32");
          return ((Math.imul(value4, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value7 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value7, 0, x, "System.Int32");
          const value2 = value7;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const value5 = x + 1 | 0;
          x = value5;
          const value3 = value5;
          SetItem(value2, value6, value5, "System.Int32");
          return ((Math.imul(value3, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value9, 0, x, "System.Int32");
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4, "System.Int32") + (x + 2 | 0) | 0;
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value11 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value11, 0, x, "System.Int32");
          const value2 = value11;
          const value3 = value2;
          const value10 = value;
          const value6 = value10 + 1 | 0;
          const value4 = value10;
          const value9 = GetItem(value3, value4, "System.Int32");
          const value8 = x + 1 | 0;
          x = value8;
          const value7 = value9 - value8 | 0;
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value11 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value11, 0, x, "System.Int32");
          const value2 = value11;
          const value3 = value2;
          const value10 = value;
          const value6 = value10 + 1 | 0;
          const value4 = value10;
          const value9 = GetItem(value3, value4, "System.Int32");
          const value8 = x;
          x = value8 + 1 | 0;
          const value7 = Math.imul(value9, value8);
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value9, 0, x, "System.Int32");
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = DivideInt32(GetItem(value3, value4, "System.Int32"), 3);
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value9, 0, x, "System.Int32");
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = RemainderInt32(GetItem(value3, value4, "System.Int32"), 3);
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value9, 0, x, "System.Int32");
          const value2 = value9;
          try {
            const value3 = value2;
            const value8 = value;
            const value6 = AddCheckedInt32(value8, 1);
            const value4 = value8;
            const value7 = AddCheckedInt32(GetItem(value3, value4, "System.Int32"), 2);
            const value5 = value7;
            SetItem(value3, value4, value7, "System.Int32");
            return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return GetItem(value2, 0, "System.Int32");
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
          x = x | 0;
          let merged;
          const value = 0;
          const value12 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value12, 0, x, "System.Int32");
          const value2 = value12;
          const value3 = value2;
          const value11 = value;
          const value6 = value11 + 1 | 0;
          const value4 = value11;
          const value10 = value3;
          const value9 = value4;
          const value8 = GetItem(value3, value4, "System.Int32");
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value7 = value8 + merged | 0;
          const value5 = value7;
          SetItem(value10, value9, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value12 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value12, 0, x, "System.Int32");
          const value2 = value12;
          const value3 = value2;
          const value11 = value;
          const value7 = value11 + 1 | 0;
          const value4 = value11;
          const value10 = GetItem(value3, value4, "System.Int32");
          const value9 = 4;
          const value6 = value9;
          SetItem(value2, 0, value9, "System.Int32");
          const value8 = value10 + value6 | 0;
          const value5 = value8;
          SetItem(value3, value4, value8, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value7, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = At(array, value2);
          const value = reference.get() + 1 | 0;
          reference.set(value | 0);
          return ((Math.imul(value, 101) + Math.imul(array[0], 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = At(array, value2);
          const value = reference.get();
          reference.set(value + 1 | 0);
          return ((Math.imul(value, 101) + Math.imul(array[0], 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = At(array, value2);
          const value = reference.get() - 1 | 0;
          reference.set(value | 0);
          return ((Math.imul(value, 101) + Math.imul(array[0], 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          let total = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = At(array, value2);
          const value = reference.get();
          reference.set(value - 1 | 0);
          return ((Math.imul(value, 101) + Math.imul(array[0], 7) | 0) + Math.imul(total, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = At(array, value5);
          const value4 = x + 1 | 0;
          x = value4;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = At(array, value5);
          const value4 = reference.get() + (x + 2 | 0) | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value7 = value;
          const value3 = value7 + 1 | 0;
          const reference = At(array, value7);
          const value6 = reference.get();
          const value5 = x + 1 | 0;
          x = value5;
          const value4 = value6 - value5 | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value7 = value;
          const value3 = value7 + 1 | 0;
          const reference = At(array, value7);
          const value6 = reference.get();
          const value5 = x;
          x = value5 + 1 | 0;
          const value4 = Math.imul(value6, value5);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = At(array, value5);
          const value4 = DivideInt32(reference.get(), 3);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = At(array, value5);
          const value4 = RemainderInt32(reference.get(), 3);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          const array = array2;
          try {
            const value5 = value;
            const value3 = AddCheckedInt32(value5, 1);
            const reference = At(array, value5);
            const value4 = AddCheckedInt32(reference.get(), 2);
            const value2 = value4;
            reference.set(value4 | 0);
            return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          let merged;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const reference = At(array, value6);
          const value5 = reference.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value4 = value5 + merged | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value8 = value;
          const value3 = value8 + 1 | 0;
          const reference = At(array, value8);
          const value7 = reference.get();
          const value6 = 4;
          const value2 = value6;
          array[0] = value6;
          const value5 = value7 + value2 | 0;
          const value4 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const reference = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = reference.get() + 1 | 0;
          reference.set(value4 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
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
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const reference = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = reference.get() - 1 | 0;
          reference.set(value4 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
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
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = (x | 0) <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = x + 1 | 0;
          x = value5;
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = result.get() + (x + 2 | 0) | 0;
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = (x | 0) <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value7 = result.get();
          const value6 = x + 1 | 0;
          x = value6;
          const value5 = value7 - value6 | 0;
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value7 = result.get();
          const value6 = x;
          x = value6 + 1 | 0;
          const value5 = Math.imul(value7, value6);
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = DivideInt32(result.get(), 3);
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = RemainderInt32(result.get(), 3);
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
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
            const value5 = AddCheckedInt32(reference.get(), 2);
            const value4 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return Math.imul(value2, 10) + value3 | 0;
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
          x = x | 0;
          let merged;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = (x | 0) <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value6 = result.get();
          if ((x | 0) >= 0) {
            merged = x;
            x = merged - 1 | 0;
          } else {
            merged = x + 1 | 0;
            x = merged;
          }
          const value5 = value6 + merged | 0;
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
