using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class NumericOperatorTests : SyntaxTest
{
    [Fact]
    public Task UnaryMinus() => Check(
        """
        public static int Run(int x) => -x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return -x | 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task Complement() => Check(
        """
        public static int Run(int x) => ~x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return ~x;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task AdditionWraps() => Check(
        """
        public static int Run(int x) => unchecked(x + 1);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + 1 | 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task SubtractWraps() => Check(
        """
        public static int Run(int x) => unchecked(x - 1);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x - 1 | 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task LowProduct() => Check(
        """
        public static int Run(int x) => x * 100003;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x, 100003);
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task SignedDivision() => Check(
        """
        public static int Run(int x) => x / 3;
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideInt32(x, 3);
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task SignedRemainder() => Check(
        """
        public static int Run(int x) => x % 3;
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderInt32(x, 3);
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task UnsignedDivision() => Check(
        """
        public static int Run(int x) => (int)((uint)x / 3u);
        """,
        """
        import { DivideUInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideUInt32(x, 3);
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task UnsignedRemainder() => Check(
        """
        public static int Run(int x) => (int)((uint)x % 7u);
        """,
        """
        import { RemainderUInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderUInt32(x, 7);
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task GroupedArithmetic() => Check(
        """
        public static int Run(int x) => (x + 2) * (x - 3) - x / 2;
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return Math.imul(x + 2 | 0, x - 3 | 0) - DivideInt32(x, 2) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LeftShiftCount() => Check(
        """
        public static int Run(int x) => 3 << x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return 3 << x;
        }

        """u8,
        [-1, 0, 31, 32, 33]);

    [Fact]
    public Task ArithmeticRightShift() => Check(
        """
        public static int Run(int x) => -7 >> x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return -7 >> x;
        }

        """u8,
        [-1, 0, 31, 32, 33]);

    [Fact]
    public Task LogicalRightShift() => Check(
        """
        public static int Run(int x) => -7 >>> x;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return -7 >>> x | 0;
        }

        """u8,
        [-1, 0, 31, 32, 33]);

    [Fact]
    public Task BitwiseAndOrXor() => Check(
        """
        public static int Run(int x) => (x & 0xFF) | (x ^ 15) << 8;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255 | (x ^ 15) << 8;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task LongShift() => Check(
        """
        public static int Run(int x) => (int)((1L << x) >> 32);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt.asIntN(64, BigInt(1) << BigInt(x & 63)) >> 32n));
        }

        """u8,
        [-1, 0, 31, 32, 63, 64]);

    [Fact]
    public Task LongMultiply() => Check(
        """
        public static int Run(int x) => (int)(((long)x * 1000000001L) >> 32);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt.asIntN(64, BigInt(x * 1000000001)) >> 32n));
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task UnsignedLongShift() => Check(
        """
        public static int Run(int x) => (int)(((ulong)(long)x) >> 61);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt.asUintN(64, BigInt(x)) >> 61n));
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task SinglePrecision() => Check(
        """
        public static int Run(int x) => (int)((float)x + 1f) - x;
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) + Math.fround(1)), -2147483648, 2147483647) - x | 0;
        }

        """u8,
        [16777215, 16777216, 16777217, -16777217]);

    [Fact]
    public Task DoubleDivision() => Check(
        """
        public static int Run(int x) => (int)(x / 2.0 * 3.0);
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x / 2 * 3, -2147483648, 2147483647);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task DecimalDivision() => Check(
        """
        public static int Run(int x) => (int)(x / 2m * 3m);
        """,
        """
        import { DecimalConstant, _01c3eef23f897238, _73803c605efacb8d, _87bb8767b60b19b0, _d8444f4532723413 } from "./bcl/DecimalModule.js";

        export function Run(x) {
          x = x | 0;
          return _87bb8767b60b19b0(_73803c605efacb8d(_d8444f4532723413(_01c3eef23f897238(x), DecimalConstant("2", 0)), DecimalConstant("3", 0)));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CheckedAdd() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                return checked(x + 1);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          try {
            return AddCheckedInt32(x, 1);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task CheckedNegation() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                checked
                {
                    return -x;
                }
            }
            catch (OverflowException)
            {
                return 42;
            }
        }
        """,
        """
        import { SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          try {
            return SubtractCheckedInt32(0, x);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return 42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task DivideByZero() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                return 14 / x;
            }
            catch (DivideByZeroException)
            {
                return 99;
            }
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          try {
            return DivideInt32(14, x);
          } catch ($caught) {
            if (IsInstance($caught, "System.DivideByZeroException") !== null) {
              return 99;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, 0, 1, 4]);
}
