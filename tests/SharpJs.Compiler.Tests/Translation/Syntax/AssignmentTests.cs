using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class AssignmentTests : SyntaxTest
{
    [Fact]
    public Task ChainedAssignment() => Check(
        """
        public static int Run(int x)
        {
            int a, b;
            a = b = x++;
            return 100 * a + 10 * b + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          x = value + 1 | 0;
          return (Math.imul(100, value) + Math.imul(10, value) | 0) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AssignmentAsArgument() => Check(
        """
        static int Pair(int a, int b) => a * 10 + b;

        public static int Run(int x) => Pair(x += 3, x);
        """,
        """
        function Pair(a, b) {
          return Math.imul(a, 10) + b | 0;
        }
        export function Run(x) {
          x = x | 0;
          const value = x + 3 | 0;
          x = value;
          return Pair(value, x);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task PostfixIncrement() => Check(
        """
        public static int Run(int x) => x++ + x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          x = value + 1 | 0;
          return value + x | 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task PrefixIncrement() => Check(
        """
        public static int Run(int x) => ++x + x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x + 1 | 0;
          x = value;
          return value + x | 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task PostfixDecrement() => Check(
        """
        public static int Run(int x) => x-- - x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          x = value - 1 | 0;
          return value - x | 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task PrefixDecrement() => Check(
        """
        public static int Run(int x) => --x - x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x - 1 | 0;
          x = value;
          return value - x | 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task CompoundWithWrite() => Check(
        """
        public static int Run(int x)
        {
            x += x++;
            return x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value2 = x;
          const value = x;
          x = value + 1 | 0;
          x = value2 + value | 0;
          return x;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CompoundArrayIndex() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 7];
            int i = 0;
            a[i++] *= x + 1;
            return a[0] + i * 10;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 7;
          const value3 = array;
          let total = 0;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(value3, value2, false);
          const value = reference.get();
          reference.set(Math.imul(value, x + 1 | 0) | 0);
          return value3[0] + Math.imul(total, 10) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ByteWraparound() => Check(
        """
        public static int Run(int x)
        {
            byte b = (byte)x;
            b += 2;
            return b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return ((x & 255) + 2 | 0) & 255;
        }

        """u8,
        [-1, 0, 254, 255, 256]);

    [Fact]
    public Task CheckedCompound() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                checked
                {
                    x *= 3;
                }

                return x;
            }
            catch (OverflowException)
            {
                return -17;
            }
        }
        """,
        """
        import { MultiplyCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          try {
            x = MultiplyCheckedInt32(x, 3);
            return x;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -17;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task ShiftAssignments() => Check(
        """
        public static int Run(int x)
        {
            x <<= 1;
            x >>>= 2;
            return x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          x <<= 1;
          x = x >>> 2 | 0;
          return x;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task BitwiseAssignments() => Check(
        """
        public static int Run(int x)
        {
            x |= 8;
            x &= 15;
            x ^= 3;
            return x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          x |= 8;
          x &= 15;
          x ^= 3;
          return x;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task DivisionAndRemainder() => Check(
        """
        public static int Run(int x)
        {
            x /= 3;
            x %= 5;
            return x;
        }
        """,
        """
        import { DivideInt32, RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          x = DivideInt32(x, 3);
          x = RemainderInt32(x, 5);
          return x;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task TupleSwap() => Check(
        """
        public static int Run(int x)
        {
            int a = x, b = 3;
            (a, b) = (b, a);
            return a * 10 + b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(3, 10) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
