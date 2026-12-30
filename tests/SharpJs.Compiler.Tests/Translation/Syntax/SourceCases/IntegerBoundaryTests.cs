using System.Globalization;
using System.Numerics;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class IntegerBoundaryTests : SyntaxTest
{
    private enum Operation { Add, Subtract, Multiply, Square, NarrowInt, NarrowUint, NarrowByte, OppositeSignedness }

    /// <summary>独立计算同一组输入的定宽整数结果和 JS 数值结果。用整数范围验证受检操作，普通运算直接用 double。</summary>
    private static NumberInputs Boundary(int[] inputs, bool unsigned, bool check, Operation op) => new(inputs, (x, actual) =>
    {
        long min = unsigned ? 0 : long.MinValue;
        long max = unsigned ? -1 : long.MaxValue;
        long slot = x switch { -3 => min, -2 => min + 1, -1 => 0, 0 => 1, 1 => max - 1, 2 => max, _ => 9007199254740993 };
        var width = op switch { Operation.NarrowInt or Operation.NarrowUint => 32, Operation.NarrowByte => 8, _ => 64 };
        bool outputUnsigned = op switch
        {
            Operation.NarrowInt => false,
            Operation.NarrowUint or Operation.NarrowByte => true,
            Operation.OppositeSignedness => !unsigned,
            _ => unsigned
        };
        BigInteger Calculate(BigInteger a) => op switch
        {
            Operation.Add => a + 1,
            Operation.Subtract => a - 1,
            Operation.Multiply => a * 3,
            Operation.Square => a * a,
            _ => a
        };
        BigInteger Value(long bits) => unsigned ? new BigInteger(unchecked((ulong)bits)) : new BigInteger(bits);
        var size = BigInteger.One << width;
        var low = outputUnsigned ? BigInteger.Zero : -(size >> 1);
        bool Outside(BigInteger value) => value < low || value >= low + size;
        BigInteger Wrap(BigInteger value) => ((value - low) & (size - 1)) + low;
        var exact = Calculate(Value(slot));
        Assert.Equal(check && Outside(exact) ? "overflow" : Wrap(exact).ToString(CultureInfo.InvariantCulture), actual);
        double input = slot;
        if (check)
        {
            // CLR 有符号上界在 binary64 中与 2^63 同值，解释为可表示的最大正槽。
            var result = Calculate(Value(long.CreateSaturating(input)));
            if (Outside(result)) return "overflow";
            return width == 64 ? NumberText(long.CreateTruncating(result), outputUnsigned) : result.ToString(CultureInfo.InvariantCulture);
        }
        var number = op switch
        {
            Operation.Add => input + 1,
            Operation.Subtract => input - 1,
            Operation.Multiply => input * 3,
            Operation.Square => input * input,
            _ => input
        };
        return width == 64 ? NumberText(number, outputUnsigned) : Wrap(new BigInteger(number)).ToString(CultureInfo.InvariantCulture);
    });

    [Fact]
    public Task SignedCheckedAdd() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(a + 1);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { AddCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = AddCheckedInt64(value, 1);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: true, Operation.Add));

    [Fact]
    public Task SignedUncheckedAdd() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(a + 1);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result + 1;
          return String(value === 2 ** 63 ? 9223372036854775807n : BigInt(value));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: false, Operation.Add));

    [Fact]
    public Task SignedCheckedSubtract() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(a - 1);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { SubtractCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = SubtractCheckedInt64(value, 1);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: true, Operation.Subtract));

    [Fact]
    public Task SignedUncheckedSubtract() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(a - 1);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result - 1;
          return String(value === 2 ** 63 ? 9223372036854775807n : BigInt(value));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: false, Operation.Subtract));

    [Fact]
    public Task SignedCheckedMultiply() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(a * 3);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { MultiplyCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = MultiplyCheckedInt64(value, 3);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: true, Operation.Multiply));

    [Fact]
    public Task SignedUncheckedMultiply() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(a * 3);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result * 3;
          return String(value === 2 ** 63 ? 9223372036854775807n : BigInt(value));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: false, Operation.Multiply));

    [Fact]
    public Task SignedCheckedIncrement() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(++a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { AddCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = AddCheckedInt64(value, 1);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: true, Operation.Add));

    [Fact]
    public Task SignedUncheckedIncrement() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(++a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result + 1;
          return String(value === 2 ** 63 ? 9223372036854775807n : BigInt(value));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: false, Operation.Add));

    [Fact]
    public Task SignedCheckedDecrement() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(--a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { SubtractCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = SubtractCheckedInt64(value, 1);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: true, Operation.Subtract));

    [Fact]
    public Task SignedUncheckedDecrement() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(--a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result - 1;
          return String(value === 2 ** 63 ? 9223372036854775807n : BigInt(value));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: false, Operation.Subtract));

    [Fact]
    public Task SignedCheckedSquare() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(a * a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { MultiplyCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = MultiplyCheckedInt64(value, value);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: true, Operation.Square));

    [Fact]
    public Task SignedUncheckedSquare() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(a * a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value2 = result;
          const value = value2 * value2;
          return String(value === 2 ** 63 ? 9223372036854775807n : BigInt(value));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: false, Operation.Square));

    [Fact]
    public Task SignedCheckedNarrowInt() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked((int)a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = ConvertChecked(value, -2147483648, 2147483647, false, false);
            return String(value2);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: true, Operation.NarrowInt));

    [Fact]
    public Task SignedUncheckedNarrowInt() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked((int)a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result | 0;
          return String(value);
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: false, Operation.NarrowInt));

    [Fact]
    public Task SignedCheckedNarrowUint() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked((uint)a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = ConvertChecked(value, 0, 4294967295, false, false);
            return String(value2 >>> 0);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: true, Operation.NarrowUint));

    [Fact]
    public Task SignedUncheckedNarrowUint() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked((uint)a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result | 0;
          return String(value >>> 0);
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: false, Operation.NarrowUint));

    [Fact]
    public Task SignedCheckedNarrowByte() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked((byte)a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = ConvertChecked(value, 0, 255, false, false);
            return String(value2);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: true, Operation.NarrowByte));

    [Fact]
    public Task SignedUncheckedNarrowByte() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked((byte)a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result & 255;
          return String(value);
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: false, Operation.NarrowByte));

    [Fact]
    public Task SignedCheckedOppositeSignedness() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked((ulong)a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = ConvertChecked(value, 0, 1.8446744073709552E+19, true, false);
            return String(BigInt.asUintN(64, value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: true, Operation.OppositeSignedness));

    [Fact]
    public Task SignedUncheckedOppositeSignedness() => Check(
        """
        public static string Run(int x)
        {
            long a = x switch
            {
                -3 => long.MinValue,
                -2 => long.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => long.MaxValue - 1,
                2 => long.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked((ulong)a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = -9.223372036854776E+18;
              break;
            case -2:
              result = -9.223372036854776E+18;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = 9.223372036854776E+18;
              break;
            case 2:
              result = 9.223372036854776E+18;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          return String(BigInt.asUintN(64, result === 2 ** 63 ? 9223372036854775807n : BigInt(result)));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: false, check: false, Operation.OppositeSignedness));

    [Fact]
    public Task UnsignedCheckedAdd() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(a + 1);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { AddCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = AddCheckedUInt64(value, 1);
            return String(BigInt.asUintN(64, value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: true, Operation.Add));

    [Fact]
    public Task UnsignedUncheckedAdd() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(a + 1);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result + 1;
          return String(BigInt.asUintN(64, value === 2 ** 63 ? 9223372036854775807n : BigInt(value)));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.Add));

    [Fact]
    public Task UnsignedCheckedSubtract() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(a - 1);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { SubtractCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = SubtractCheckedUInt64(value, 1);
            return String(BigInt.asUintN(64, value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: true, Operation.Subtract));

    [Fact]
    public Task UnsignedUncheckedSubtract() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(a - 1);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result - 1;
          return String(BigInt.asUintN(64, value === 2 ** 63 ? 9223372036854775807n : BigInt(value)));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.Subtract));

    [Fact]
    public Task UnsignedCheckedMultiply() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(a * 3);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { MultiplyCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = MultiplyCheckedUInt64(value, 3);
            return String(BigInt.asUintN(64, value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: true, Operation.Multiply));

    [Fact]
    public Task UnsignedUncheckedMultiply() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(a * 3);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result * 3;
          return String(BigInt.asUintN(64, value === 2 ** 63 ? 9223372036854775807n : BigInt(value)));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.Multiply));

    [Fact]
    public Task UnsignedCheckedIncrement() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(++a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { AddCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = AddCheckedUInt64(value, 1);
            return String(BigInt.asUintN(64, value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: true, Operation.Add));

    [Fact]
    public Task UnsignedUncheckedIncrement() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(++a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result + 1;
          return String(BigInt.asUintN(64, value === 2 ** 63 ? 9223372036854775807n : BigInt(value)));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.Add));

    [Fact]
    public Task UnsignedCheckedDecrement() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(--a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { SubtractCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = SubtractCheckedUInt64(value, 1);
            return String(BigInt.asUintN(64, value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: true, Operation.Subtract));

    [Fact]
    public Task UnsignedUncheckedDecrement() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(--a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result - 1;
          return String(BigInt.asUintN(64, value === 2 ** 63 ? 9223372036854775807n : BigInt(value)));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.Subtract));

    [Fact]
    public Task UnsignedCheckedSquare() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked(a * a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { MultiplyCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = MultiplyCheckedUInt64(value, value);
            return String(BigInt.asUintN(64, value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: true, Operation.Square));

    [Fact]
    public Task UnsignedUncheckedSquare() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked(a * a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value2 = result;
          const value = value2 * value2;
          return String(BigInt.asUintN(64, value === 2 ** 63 ? 9223372036854775807n : BigInt(value)));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.Square));

    [Fact]
    public Task UnsignedCheckedNarrowInt() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked((int)a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = ConvertChecked(value < 0 ? value + 1.8446744073709552E+19 : value, -2147483648, 2147483647, false, false);
            return String(value2);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: true, Operation.NarrowInt));

    [Fact]
    public Task UnsignedUncheckedNarrowInt() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked((int)a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result | 0;
          return String(value);
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.NarrowInt));

    [Fact]
    public Task UnsignedCheckedNarrowUint() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked((uint)a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = ConvertChecked(value < 0 ? value + 1.8446744073709552E+19 : value, 0, 4294967295, false, false);
            return String(value2 >>> 0);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: true, Operation.NarrowUint));

    [Fact]
    public Task UnsignedUncheckedNarrowUint() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked((uint)a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result | 0;
          return String(value >>> 0);
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.NarrowUint));

    [Fact]
    public Task UnsignedCheckedNarrowByte() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked((byte)a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = ConvertChecked(value < 0 ? value + 1.8446744073709552E+19 : value, 0, 255, false, false);
            return String(value2);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: true, Operation.NarrowByte));

    [Fact]
    public Task UnsignedUncheckedNarrowByte() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked((byte)a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result & 255;
          return String(value);
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.NarrowByte));

    [Fact]
    public Task UnsignedCheckedOppositeSignedness() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            try
            {
                var value = checked((long)a);
                return value.ToString();
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          const value = result;
          try {
            const value2 = ConvertChecked(value, 0, 9.223372036854776E+18, true, false);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: true, Operation.OppositeSignedness));

    [Fact]
    public Task UnsignedUncheckedOppositeSignedness() => Check(
        """
        public static string Run(int x)
        {
            ulong a = x switch
            {
                -3 => ulong.MinValue,
                -2 => ulong.MinValue + 1,
                -1 => 0,
                0 => 1,
                1 => ulong.MaxValue - 1,
                2 => ulong.MaxValue,
                _ => 9007199254740993
            };
            var value = unchecked((long)a);
            return value.ToString();
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -3:
              result = 0;
              break;
            case -2:
              result = 1;
              break;
            case -1:
              result = 0;
              break;
            case 0:
              result = 1;
              break;
            case 1:
              result = -2;
              break;
            case 2:
              result = -1;
              break;
            default:
              result = 9007199254740992;
              break;
          }
          return String(result === 2 ** 63 ? 9223372036854775807n : BigInt(result));
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.OppositeSignedness));
}
