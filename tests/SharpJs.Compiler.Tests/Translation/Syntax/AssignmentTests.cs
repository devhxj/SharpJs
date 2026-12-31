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
          x |= 0;
          return 100 * x + 10 * x + (x + 1) | 0;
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
          return a * 10 + b | 0;
        }
        export function Run(x) {
          x |= 0;
          const value = x + 3 | 0;
          return Pair(value, value);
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
          x |= 0;
          return x + (x + 1) | 0;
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
          x |= 0;
          const value = x + 1 | 0;
          return value + value | 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task PostfixDecrement() => Check(
        """
        public static int Run(int x) => x-- * 10 - x;
        """,
        """
        export function Run(x) {
          x |= 0;
          return x * 10 - (x - 1) | 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task PrefixDecrement() => Check(
        """
        public static int Run(int x) => --x * 10 - x;
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x - 1 | 0;
          return value * 10 - value | 0;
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
          x |= 0;
          return x + x | 0;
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
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 7);
          array[0] = Math.imul(array[0], x + 1);
          return array[0] + 10 | 0;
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
          x |= 0;
          return (x & 255) + 2 & 255;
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
          x |= 0;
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
          x |= 0;
          return x << 1 >>> 2 | 0;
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
          x |= 0;
          return (x | 8) & 15 ^ 3;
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
        export function Run(x) {
          x |= 0;
          return (x / 3 | 0) % 5 | 0;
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
          x |= 0;
          return 30 + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
