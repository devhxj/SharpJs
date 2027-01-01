using System.Globalization;
using System.Numerics;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class IntegerBoundaryTests : SyntaxTest
{
    private enum Operation { Add, Subtract, Multiply, Square, NarrowInt, NarrowUint, NarrowByte, OppositeSignedness }

    /// <summary>以任意精度整数独立核对 checked 范围与 unchecked 的低位截断。</summary>
    private static CheckedInputs Boundary(int[] inputs, bool unsigned, bool check, Operation op) => new(inputs, (x, actual) =>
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String(AddCheckedInt64(result, 1n));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(BigInt.asIntN(64, result + 1n));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String(SubtractCheckedInt64(result, 1n));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(BigInt.asIntN(64, result - 1n));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String(MultiplyCheckedInt64(result, 3n));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(BigInt.asIntN(64, result * 3n));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String(AddCheckedInt64(result, 1n));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(BigInt.asIntN(64, result + 1n));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String(SubtractCheckedInt64(result, 1n));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(BigInt.asIntN(64, result - 1n));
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
          x |= 0;
          let total;
          switch (x) {
            case -3:
              total = -9223372036854775808n;
              break;
            case -2:
              total = -9223372036854775807n;
              break;
            case -1:
              total = 0n;
              break;
            case 0:
              total = 1n;
              break;
            case 1:
              total = 9223372036854775806n;
              break;
            case 2:
              total = 9223372036854775807n;
              break;
            default:
              total = 9007199254740993n;
          }
          try {
            return String(MultiplyCheckedInt64(total, total));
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
          x |= 0;
          let value;
          switch (x) {
            case -3:
              value = -9223372036854775808n;
              break;
            case -2:
              value = -9223372036854775807n;
              break;
            case -1:
              value = 0n;
              break;
            case 0:
              value = 1n;
              break;
            case 1:
              value = 9223372036854775806n;
              break;
            case 2:
              value = 9223372036854775807n;
              break;
            default:
              value = 9007199254740993n;
          }
          return String(BigInt.asIntN(64, value * value));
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
        import { ConvertCheckedWide } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String(Number(ConvertCheckedWide(result, -2147483648n, 2147483647n)) | 0);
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(Number(BigInt.asIntN(32, result)));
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
        import { ConvertCheckedWide } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String((Number(ConvertCheckedWide(result, 0n, 4294967295n)) | 0) >>> 0);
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(Number(BigInt.asIntN(32, result)) >>> 0);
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
        import { ConvertCheckedWide } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String(Number(ConvertCheckedWide(result, 0n, 255n)) | 0);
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(Number(BigInt.asUintN(8, result)));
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
        import { ConvertCheckedWide } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            const value = ConvertCheckedWide(result, 0n, 18446744073709551615n);
            return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = -9223372036854775808n;
              break;
            case -2:
              result = -9223372036854775807n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = 9223372036854775806n;
              break;
            case 2:
              result = 9223372036854775807n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(BigInt.asUintN(64, result));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            const value = AddCheckedUInt64(result, 1n);
            return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          const value = BigInt.asIntN(64, result + 1n);
          return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            const value = SubtractCheckedUInt64(result, 1n);
            return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          const value = BigInt.asIntN(64, result - 1n);
          return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            const value = MultiplyCheckedUInt64(result, 3n);
            return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          const value = BigInt.asIntN(64, result * 3n);
          return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            const value = AddCheckedUInt64(result, 1n);
            return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          const value = BigInt.asIntN(64, result + 1n);
          return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            const value = SubtractCheckedUInt64(result, 1n);
            return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          const value = BigInt.asIntN(64, result - 1n);
          return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let total;
          switch (x) {
            case -3:
              total = 0n;
              break;
            case -2:
              total = 1n;
              break;
            case -1:
              total = 0n;
              break;
            case 0:
              total = 1n;
              break;
            case 1:
              total = -2n;
              break;
            case 2:
              total = -1n;
              break;
            default:
              total = 9007199254740993n;
          }
          try {
            const value = MultiplyCheckedUInt64(total, total);
            return String(BigInt.asUintN(64, value));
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
          x |= 0;
          let value2;
          switch (x) {
            case -3:
              value2 = 0n;
              break;
            case -2:
              value2 = 1n;
              break;
            case -1:
              value2 = 0n;
              break;
            case 0:
              value2 = 1n;
              break;
            case 1:
              value2 = -2n;
              break;
            case 2:
              value2 = -1n;
              break;
            default:
              value2 = 9007199254740993n;
          }
          const value = BigInt.asIntN(64, value2 * value2);
          return String(BigInt.asUintN(64, value));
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
        import { ConvertCheckedWide } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String(Number(ConvertCheckedWide(BigInt.asUintN(64, result), -2147483648n, 2147483647n)) | 0);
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(Number(BigInt.asIntN(32, result)));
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
        import { ConvertCheckedWide } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String((Number(ConvertCheckedWide(BigInt.asUintN(64, result), 0n, 4294967295n)) | 0) >>> 0);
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(Number(BigInt.asIntN(32, result)) >>> 0);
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
        import { ConvertCheckedWide } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String(Number(ConvertCheckedWide(BigInt.asUintN(64, result), 0n, 255n)) | 0);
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(Number(BigInt.asUintN(8, result)));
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
        import { ConvertCheckedWide } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          try {
            return String(ConvertCheckedWide(BigInt.asUintN(64, result), -9223372036854775808n, 9223372036854775807n));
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
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = 0n;
              break;
            case -2:
              result = 1n;
              break;
            case -1:
              result = 0n;
              break;
            case 0:
              result = 1n;
              break;
            case 1:
              result = -2n;
              break;
            case 2:
              result = -1n;
              break;
            default:
              result = 9007199254740993n;
          }
          return String(result);
        }

        """u8,
        Boundary([-3, -2, -1, 0, 1, 2, 3], unsigned: true, check: false, Operation.OppositeSignedness));
}
