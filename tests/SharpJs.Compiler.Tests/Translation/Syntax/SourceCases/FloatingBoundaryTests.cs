using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class FloatingBoundaryTests : SyntaxTest
{
    [Fact]
    public Task DoubleNegative() => Check(
        """
        public static string Run(int x)
        {
            double n = x switch
            {
                -4 => double.NaN,
                -3 => double.NegativeInfinity,
                -2 => -double.Epsilon,
                -1 => -0d,
                0 => 0d,
                1 => double.Epsilon,
                2 => double.PositiveInfinity,
                3 => double.MaxValue,
                _ => 1.5d
            };
            var value = -n;
            return double.IsNaN(value) ? "NaN" : BitConverter.DoubleToInt64Bits(value).ToString();
        }
        """,
        """
        import { DoubleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static DoubleToInt64Bits(value) {
            return DoubleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = -NaN;
              break;
            case -3:
              result = -Infinity;
              break;
            case -2:
              result = -5E-324;
              break;
            case -1:
              result = -0;
              break;
            case 0:
              result = 0;
              break;
            case 1:
              result = 5E-324;
              break;
            case 2:
              result = Infinity;
              break;
            case 3:
              result = 1.7976931348623157E+308;
              break;
            default:
              result = 1.5;
              break;
          }
          const value = -result;
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.DoubleToInt64Bits(value);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          }
        }

        """u8,
        StoredBits([-4, -3, -2, -1, 0, 1, 2, 3, 4]));

    [Fact]
    public Task DoubleReciprocal() => Check(
        """
        public static string Run(int x)
        {
            double n = x switch
            {
                -4 => double.NaN,
                -3 => double.NegativeInfinity,
                -2 => -double.Epsilon,
                -1 => -0d,
                0 => 0d,
                1 => double.Epsilon,
                2 => double.PositiveInfinity,
                3 => double.MaxValue,
                _ => 1.5d
            };
            var value = 1 / n;
            return double.IsNaN(value) ? "NaN" : BitConverter.DoubleToInt64Bits(value).ToString();
        }
        """,
        """
        import { DoubleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static DoubleToInt64Bits(value) {
            return DoubleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = -NaN;
              break;
            case -3:
              result = -Infinity;
              break;
            case -2:
              result = -5E-324;
              break;
            case -1:
              result = -0;
              break;
            case 0:
              result = 0;
              break;
            case 1:
              result = 5E-324;
              break;
            case 2:
              result = Infinity;
              break;
            case 3:
              result = 1.7976931348623157E+308;
              break;
            default:
              result = 1.5;
              break;
          }
          const value = 1 / result;
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.DoubleToInt64Bits(value);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          }
        }

        """u8,
        StoredBits([-4, -3, -2, -1, 0, 1, 2, 3, 4]));

    [Fact]
    public Task DoubleSquare() => Check(
        """
        public static string Run(int x)
        {
            double n = x switch
            {
                -4 => double.NaN,
                -3 => double.NegativeInfinity,
                -2 => -double.Epsilon,
                -1 => -0d,
                0 => 0d,
                1 => double.Epsilon,
                2 => double.PositiveInfinity,
                3 => double.MaxValue,
                _ => 1.5d
            };
            var value = n * n;
            return double.IsNaN(value) ? "NaN" : BitConverter.DoubleToInt64Bits(value).ToString();
        }
        """,
        """
        import { DoubleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static DoubleToInt64Bits(value) {
            return DoubleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = -NaN;
              break;
            case -3:
              result = -Infinity;
              break;
            case -2:
              result = -5E-324;
              break;
            case -1:
              result = -0;
              break;
            case 0:
              result = 0;
              break;
            case 1:
              result = 5E-324;
              break;
            case 2:
              result = Infinity;
              break;
            case 3:
              result = 1.7976931348623157E+308;
              break;
            default:
              result = 1.5;
              break;
          }
          const value3 = result;
          const value = value3 * value3;
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.DoubleToInt64Bits(value);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          }
        }

        """u8,
        StoredBits([-4, -3, -2, -1, 0, 1, 2, 3, 4]));

    [Fact]
    public Task DoubleNegativeZero() => Check(
        """
        public static string Run(int x)
        {
            double n = x switch
            {
                -4 => double.NaN,
                -3 => double.NegativeInfinity,
                -2 => -double.Epsilon,
                -1 => -0d,
                0 => 0d,
                1 => double.Epsilon,
                2 => double.PositiveInfinity,
                3 => double.MaxValue,
                _ => 1.5d
            };
            var value = n * -0d;
            return double.IsNaN(value) ? "NaN" : BitConverter.DoubleToInt64Bits(value).ToString();
        }
        """,
        """
        import { DoubleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static DoubleToInt64Bits(value) {
            return DoubleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = -NaN;
              break;
            case -3:
              result = -Infinity;
              break;
            case -2:
              result = -5E-324;
              break;
            case -1:
              result = -0;
              break;
            case 0:
              result = 0;
              break;
            case 1:
              result = 5E-324;
              break;
            case 2:
              result = Infinity;
              break;
            case 3:
              result = 1.7976931348623157E+308;
              break;
            default:
              result = 1.5;
              break;
          }
          const value = result * -0;
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.DoubleToInt64Bits(value);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          }
        }

        """u8,
        StoredBits([-4, -3, -2, -1, 0, 1, 2, 3, 4]));

    [Fact]
    public Task DoubleSum() => Check(
        """
        public static string Run(int x)
        {
            double n = x switch
            {
                -4 => double.NaN,
                -3 => double.NegativeInfinity,
                -2 => -double.Epsilon,
                -1 => -0d,
                0 => 0d,
                1 => double.Epsilon,
                2 => double.PositiveInfinity,
                3 => double.MaxValue,
                _ => 1.5d
            };
            var value = n + 0d;
            return double.IsNaN(value) ? "NaN" : BitConverter.DoubleToInt64Bits(value).ToString();
        }
        """,
        """
        import { DoubleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static DoubleToInt64Bits(value) {
            return DoubleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = -NaN;
              break;
            case -3:
              result = -Infinity;
              break;
            case -2:
              result = -5E-324;
              break;
            case -1:
              result = -0;
              break;
            case 0:
              result = 0;
              break;
            case 1:
              result = 5E-324;
              break;
            case 2:
              result = Infinity;
              break;
            case 3:
              result = 1.7976931348623157E+308;
              break;
            default:
              result = 1.5;
              break;
          }
          const value = result + 0;
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.DoubleToInt64Bits(value);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          }
        }

        """u8,
        StoredBits([-4, -3, -2, -1, 0, 1, 2, 3, 4]));

    [Fact]
    public Task DoubleAbs() => Check(
        """
        public static string Run(int x)
        {
            double n = x switch
            {
                -4 => double.NaN,
                -3 => double.NegativeInfinity,
                -2 => -double.Epsilon,
                -1 => -0d,
                0 => 0d,
                1 => double.Epsilon,
                2 => double.PositiveInfinity,
                3 => double.MaxValue,
                _ => 1.5d
            };
            var value = Math.Abs(n);
            return double.IsNaN(value) ? "NaN" : BitConverter.DoubleToInt64Bits(value).ToString();
        }
        """,
        """
        import { DoubleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static DoubleToInt64Bits(value) {
            return DoubleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = -NaN;
              break;
            case -3:
              result = -Infinity;
              break;
            case -2:
              result = -5E-324;
              break;
            case -1:
              result = -0;
              break;
            case 0:
              result = 0;
              break;
            case 1:
              result = 5E-324;
              break;
            case 2:
              result = Infinity;
              break;
            case 3:
              result = 1.7976931348623157E+308;
              break;
            default:
              result = 1.5;
              break;
          }
          const value = Math.abs(result);
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.DoubleToInt64Bits(value);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          }
        }

        """u8,
        StoredBits([-4, -3, -2, -1, 0, 1, 2, 3, 4]));

    [Fact]
    public Task DoubleMin() => Check(
        """
        public static string Run(int x)
        {
            double n = x switch
            {
                -4 => double.NaN,
                -3 => double.NegativeInfinity,
                -2 => -double.Epsilon,
                -1 => -0d,
                0 => 0d,
                1 => double.Epsilon,
                2 => double.PositiveInfinity,
                3 => double.MaxValue,
                _ => 1.5d
            };
            var value = Math.Min(n, 0d);
            return double.IsNaN(value) ? "NaN" : BitConverter.DoubleToInt64Bits(value).ToString();
        }
        """,
        """
        import { DoubleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static DoubleToInt64Bits(value) {
            return DoubleBits(value);
          }
        }

        class Double {
          static IsNegative(d) {
            return BitConverter.DoubleToInt64Bits(d) < 0 ? 1 : 0;
          }
        }

        class Math {
          static Min$2b8d95d2fa456cb4(val1, val2) {
            if (val1 !== val2) {
              if (Number.isNaN(val1)) {
                return val1;
              }
              return val1 < val2 ? val1 : val2;
            }
            return Double.IsNegative(val1) ? val1 : val2;
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = -NaN;
              break;
            case -3:
              result = -Infinity;
              break;
            case -2:
              result = -5E-324;
              break;
            case -1:
              result = -0;
              break;
            case 0:
              result = 0;
              break;
            case 1:
              result = 5E-324;
              break;
            case 2:
              result = Infinity;
              break;
            case 3:
              result = 1.7976931348623157E+308;
              break;
            default:
              result = 1.5;
              break;
          }
          const value = Math.Min$2b8d95d2fa456cb4(result, 0);
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.DoubleToInt64Bits(value);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          }
        }

        """u8,
        StoredBits([-4, -3, -2, -1, 0, 1, 2, 3, 4]));

    [Fact]
    public Task DoubleMax() => Check(
        """
        public static string Run(int x)
        {
            double n = x switch
            {
                -4 => double.NaN,
                -3 => double.NegativeInfinity,
                -2 => -double.Epsilon,
                -1 => -0d,
                0 => 0d,
                1 => double.Epsilon,
                2 => double.PositiveInfinity,
                3 => double.MaxValue,
                _ => 1.5d
            };
            var value = Math.Max(n, 0d);
            return double.IsNaN(value) ? "NaN" : BitConverter.DoubleToInt64Bits(value).ToString();
        }
        """,
        """
        import { DoubleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static DoubleToInt64Bits(value) {
            return DoubleBits(value);
          }
        }

        class Double {
          static IsNegative(d) {
            return BitConverter.DoubleToInt64Bits(d) < 0 ? 1 : 0;
          }
        }

        class Math {
          static Max$7b170c519a44d1bf(val1, val2) {
            if (val1 !== val2) {
              if (Number.isNaN(val1)) {
                return val1;
              }
              return val2 < val1 ? val1 : val2;
            }
            return Double.IsNegative(val2) ? val1 : val2;
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = -NaN;
              break;
            case -3:
              result = -Infinity;
              break;
            case -2:
              result = -5E-324;
              break;
            case -1:
              result = -0;
              break;
            case 0:
              result = 0;
              break;
            case 1:
              result = 5E-324;
              break;
            case 2:
              result = Infinity;
              break;
            case 3:
              result = 1.7976931348623157E+308;
              break;
            default:
              result = 1.5;
              break;
          }
          const value = Math.Max$7b170c519a44d1bf(result, 0);
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.DoubleToInt64Bits(value);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          }
        }

        """u8,
        StoredBits([-4, -3, -2, -1, 0, 1, 2, 3, 4]));

    [Fact]
    public Task DoubleRemainder() => Check(
        """
        public static string Run(int x)
        {
            double n = x switch
            {
                -4 => double.NaN,
                -3 => double.NegativeInfinity,
                -2 => -double.Epsilon,
                -1 => -0d,
                0 => 0d,
                1 => double.Epsilon,
                2 => double.PositiveInfinity,
                3 => double.MaxValue,
                _ => 1.5d
            };
            var value = n % 1d;
            return double.IsNaN(value) ? "NaN" : BitConverter.DoubleToInt64Bits(value).ToString();
        }
        """,
        """
        import { DoubleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static DoubleToInt64Bits(value) {
            return DoubleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = -NaN;
              break;
            case -3:
              result = -Infinity;
              break;
            case -2:
              result = -5E-324;
              break;
            case -1:
              result = -0;
              break;
            case 0:
              result = 0;
              break;
            case 1:
              result = 5E-324;
              break;
            case 2:
              result = Infinity;
              break;
            case 3:
              result = 1.7976931348623157E+308;
              break;
            default:
              result = 1.5;
              break;
          }
          const value = result % 1;
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.DoubleToInt64Bits(value);
            return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
          }
        }

        """u8,
        StoredBits([-4, -3, -2, -1, 0, 1, 2, 3, 4]));

    [Fact]
    public Task DoubleNarrow() => Check(
        """
        public static string Run(int x)
        {
            double n = x switch
            {
                -4 => double.NaN,
                -3 => double.NegativeInfinity,
                -2 => -double.Epsilon,
                -1 => -0d,
                0 => 0d,
                1 => double.Epsilon,
                2 => double.PositiveInfinity,
                3 => double.MaxValue,
                _ => 1.5d
            };
            try
            {
                return checked((int)n).ToString();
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
            case -4:
              result = -NaN;
              break;
            case -3:
              result = -Infinity;
              break;
            case -2:
              result = -5E-324;
              break;
            case -1:
              result = -0;
              break;
            case 0:
              result = 0;
              break;
            case 1:
              result = 5E-324;
              break;
            case 2:
              result = Infinity;
              break;
            case 3:
              result = 1.7976931348623157E+308;
              break;
            default:
              result = 1.5;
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
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleNegative() => Check(
        """
        public static string Run(int x)
        {
            float n = x switch
            {
                -4 => float.NaN,
                -3 => float.NegativeInfinity,
                -2 => -float.Epsilon,
                -1 => -0f,
                0 => 0f,
                1 => float.Epsilon,
                2 => float.PositiveInfinity,
                3 => float.MaxValue,
                _ => 1.5f
            };
            var value = -n;
            return float.IsNaN(value) ? "NaN" : BitConverter.SingleToInt32Bits(value).ToString();
        }
        """,
        """
        import { SingleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToInt32Bits(value) {
            return SingleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = Math.fround(-NaN);
              break;
            case -3:
              result = Math.fround(-Infinity);
              break;
            case -2:
              result = Math.fround(-1.401298464324817E-45);
              break;
            case -1:
              result = Math.fround(-0);
              break;
            case 0:
              result = Math.fround(0);
              break;
            case 1:
              result = Math.fround(1.401298464324817E-45);
              break;
            case 2:
              result = Math.fround(Infinity);
              break;
            case 3:
              result = Math.fround(3.4028234663852886E+38);
              break;
            default:
              result = Math.fround(1.5);
              break;
          }
          const value = Math.fround(-result);
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.SingleToInt32Bits(value);
            return String(value2);
          }
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleReciprocal() => Check(
        """
        public static string Run(int x)
        {
            float n = x switch
            {
                -4 => float.NaN,
                -3 => float.NegativeInfinity,
                -2 => -float.Epsilon,
                -1 => -0f,
                0 => 0f,
                1 => float.Epsilon,
                2 => float.PositiveInfinity,
                3 => float.MaxValue,
                _ => 1.5f
            };
            var value = 1 / n;
            return float.IsNaN(value) ? "NaN" : BitConverter.SingleToInt32Bits(value).ToString();
        }
        """,
        """
        import { SingleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToInt32Bits(value) {
            return SingleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = Math.fround(-NaN);
              break;
            case -3:
              result = Math.fround(-Infinity);
              break;
            case -2:
              result = Math.fround(-1.401298464324817E-45);
              break;
            case -1:
              result = Math.fround(-0);
              break;
            case 0:
              result = Math.fround(0);
              break;
            case 1:
              result = Math.fround(1.401298464324817E-45);
              break;
            case 2:
              result = Math.fround(Infinity);
              break;
            case 3:
              result = Math.fround(3.4028234663852886E+38);
              break;
            default:
              result = Math.fround(1.5);
              break;
          }
          const value = Math.fround(Math.fround(1) / result);
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.SingleToInt32Bits(value);
            return String(value2);
          }
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleSquare() => Check(
        """
        public static string Run(int x)
        {
            float n = x switch
            {
                -4 => float.NaN,
                -3 => float.NegativeInfinity,
                -2 => -float.Epsilon,
                -1 => -0f,
                0 => 0f,
                1 => float.Epsilon,
                2 => float.PositiveInfinity,
                3 => float.MaxValue,
                _ => 1.5f
            };
            var value = n * n;
            return float.IsNaN(value) ? "NaN" : BitConverter.SingleToInt32Bits(value).ToString();
        }
        """,
        """
        import { SingleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToInt32Bits(value) {
            return SingleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = Math.fround(-NaN);
              break;
            case -3:
              result = Math.fround(-Infinity);
              break;
            case -2:
              result = Math.fround(-1.401298464324817E-45);
              break;
            case -1:
              result = Math.fround(-0);
              break;
            case 0:
              result = Math.fround(0);
              break;
            case 1:
              result = Math.fround(1.401298464324817E-45);
              break;
            case 2:
              result = Math.fround(Infinity);
              break;
            case 3:
              result = Math.fround(3.4028234663852886E+38);
              break;
            default:
              result = Math.fround(1.5);
              break;
          }
          const value3 = result;
          const value = Math.fround(value3 * value3);
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.SingleToInt32Bits(value);
            return String(value2);
          }
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleNegativeZero() => Check(
        """
        public static string Run(int x)
        {
            float n = x switch
            {
                -4 => float.NaN,
                -3 => float.NegativeInfinity,
                -2 => -float.Epsilon,
                -1 => -0f,
                0 => 0f,
                1 => float.Epsilon,
                2 => float.PositiveInfinity,
                3 => float.MaxValue,
                _ => 1.5f
            };
            var value = n * -0f;
            return float.IsNaN(value) ? "NaN" : BitConverter.SingleToInt32Bits(value).ToString();
        }
        """,
        """
        import { SingleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToInt32Bits(value) {
            return SingleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = Math.fround(-NaN);
              break;
            case -3:
              result = Math.fround(-Infinity);
              break;
            case -2:
              result = Math.fround(-1.401298464324817E-45);
              break;
            case -1:
              result = Math.fround(-0);
              break;
            case 0:
              result = Math.fround(0);
              break;
            case 1:
              result = Math.fround(1.401298464324817E-45);
              break;
            case 2:
              result = Math.fround(Infinity);
              break;
            case 3:
              result = Math.fround(3.4028234663852886E+38);
              break;
            default:
              result = Math.fround(1.5);
              break;
          }
          const value = Math.fround(result * Math.fround(-0));
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.SingleToInt32Bits(value);
            return String(value2);
          }
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleSum() => Check(
        """
        public static string Run(int x)
        {
            float n = x switch
            {
                -4 => float.NaN,
                -3 => float.NegativeInfinity,
                -2 => -float.Epsilon,
                -1 => -0f,
                0 => 0f,
                1 => float.Epsilon,
                2 => float.PositiveInfinity,
                3 => float.MaxValue,
                _ => 1.5f
            };
            var value = n + 0f;
            return float.IsNaN(value) ? "NaN" : BitConverter.SingleToInt32Bits(value).ToString();
        }
        """,
        """
        import { SingleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToInt32Bits(value) {
            return SingleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = Math.fround(-NaN);
              break;
            case -3:
              result = Math.fround(-Infinity);
              break;
            case -2:
              result = Math.fround(-1.401298464324817E-45);
              break;
            case -1:
              result = Math.fround(-0);
              break;
            case 0:
              result = Math.fround(0);
              break;
            case 1:
              result = Math.fround(1.401298464324817E-45);
              break;
            case 2:
              result = Math.fround(Infinity);
              break;
            case 3:
              result = Math.fround(3.4028234663852886E+38);
              break;
            default:
              result = Math.fround(1.5);
              break;
          }
          const value = Math.fround(result + Math.fround(0));
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.SingleToInt32Bits(value);
            return String(value2);
          }
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleAbs() => Check(
        """
        public static string Run(int x)
        {
            float n = x switch
            {
                -4 => float.NaN,
                -3 => float.NegativeInfinity,
                -2 => -float.Epsilon,
                -1 => -0f,
                0 => 0f,
                1 => float.Epsilon,
                2 => float.PositiveInfinity,
                3 => float.MaxValue,
                _ => 1.5f
            };
            var value = Math.Abs(n);
            return float.IsNaN(value) ? "NaN" : BitConverter.SingleToInt32Bits(value).ToString();
        }
        """,
        """
        import { SingleBits, SingleFromBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToInt32Bits(value) {
            return SingleBits(value);
          }
          static SingleToUInt32Bits(value) {
            return SingleBits(value);
          }
          static UInt32BitsToSingle(value) {
            return SingleFromBits(value);
          }
        }

        class Math {
          static Abs$89aff798772b798e(value) {
            return BitConverter.UInt32BitsToSingle(BitConverter.SingleToUInt32Bits(value) & 2147483647);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = globalThis.Math.fround(-NaN);
              break;
            case -3:
              result = globalThis.Math.fround(-Infinity);
              break;
            case -2:
              result = globalThis.Math.fround(-1.401298464324817E-45);
              break;
            case -1:
              result = globalThis.Math.fround(-0);
              break;
            case 0:
              result = globalThis.Math.fround(0);
              break;
            case 1:
              result = globalThis.Math.fround(1.401298464324817E-45);
              break;
            case 2:
              result = globalThis.Math.fround(Infinity);
              break;
            case 3:
              result = globalThis.Math.fround(3.4028234663852886E+38);
              break;
            default:
              result = globalThis.Math.fround(1.5);
              break;
          }
          const value = Math.Abs$89aff798772b798e(result);
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.SingleToInt32Bits(value);
            return String(value2);
          }
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleMin() => Check(
        """
        public static string Run(int x)
        {
            float n = x switch
            {
                -4 => float.NaN,
                -3 => float.NegativeInfinity,
                -2 => -float.Epsilon,
                -1 => -0f,
                0 => 0f,
                1 => float.Epsilon,
                2 => float.PositiveInfinity,
                3 => float.MaxValue,
                _ => 1.5f
            };
            var value = Math.Min(n, 0f);
            return float.IsNaN(value) ? "NaN" : BitConverter.SingleToInt32Bits(value).ToString();
        }
        """,
        """
        import { SingleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToInt32Bits(value) {
            return SingleBits(value);
          }
        }

        class Math {
          static Min$462dabb934f20dc2(val1, val2) {
            if (val1 !== val2) {
              if (Number.isNaN(val1)) {
                return val1;
              }
              return val1 < val2 ? val1 : val2;
            }
            return Single.IsNegative(val1) ? val1 : val2;
          }
        }

        class Single {
          static IsNegative(f) {
            return (BitConverter.SingleToInt32Bits(f) | 0) < 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = globalThis.Math.fround(-NaN);
              break;
            case -3:
              result = globalThis.Math.fround(-Infinity);
              break;
            case -2:
              result = globalThis.Math.fround(-1.401298464324817E-45);
              break;
            case -1:
              result = globalThis.Math.fround(-0);
              break;
            case 0:
              result = globalThis.Math.fround(0);
              break;
            case 1:
              result = globalThis.Math.fround(1.401298464324817E-45);
              break;
            case 2:
              result = globalThis.Math.fround(Infinity);
              break;
            case 3:
              result = globalThis.Math.fround(3.4028234663852886E+38);
              break;
            default:
              result = globalThis.Math.fround(1.5);
              break;
          }
          const value = Math.Min$462dabb934f20dc2(result, globalThis.Math.fround(0));
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.SingleToInt32Bits(value);
            return String(value2);
          }
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleMax() => Check(
        """
        public static string Run(int x)
        {
            float n = x switch
            {
                -4 => float.NaN,
                -3 => float.NegativeInfinity,
                -2 => -float.Epsilon,
                -1 => -0f,
                0 => 0f,
                1 => float.Epsilon,
                2 => float.PositiveInfinity,
                3 => float.MaxValue,
                _ => 1.5f
            };
            var value = Math.Max(n, 0f);
            return float.IsNaN(value) ? "NaN" : BitConverter.SingleToInt32Bits(value).ToString();
        }
        """,
        """
        import { SingleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToInt32Bits(value) {
            return SingleBits(value);
          }
        }

        class Math {
          static Max$8ba8e27c76be0c4b(val1, val2) {
            if (val1 !== val2) {
              if (Number.isNaN(val1)) {
                return val1;
              }
              return val2 < val1 ? val1 : val2;
            }
            return Single.IsNegative(val2) ? val1 : val2;
          }
        }

        class Single {
          static IsNegative(f) {
            return (BitConverter.SingleToInt32Bits(f) | 0) < 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = globalThis.Math.fround(-NaN);
              break;
            case -3:
              result = globalThis.Math.fround(-Infinity);
              break;
            case -2:
              result = globalThis.Math.fround(-1.401298464324817E-45);
              break;
            case -1:
              result = globalThis.Math.fround(-0);
              break;
            case 0:
              result = globalThis.Math.fround(0);
              break;
            case 1:
              result = globalThis.Math.fround(1.401298464324817E-45);
              break;
            case 2:
              result = globalThis.Math.fround(Infinity);
              break;
            case 3:
              result = globalThis.Math.fround(3.4028234663852886E+38);
              break;
            default:
              result = globalThis.Math.fround(1.5);
              break;
          }
          const value = Math.Max$8ba8e27c76be0c4b(result, globalThis.Math.fround(0));
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.SingleToInt32Bits(value);
            return String(value2);
          }
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleRemainder() => Check(
        """
        public static string Run(int x)
        {
            float n = x switch
            {
                -4 => float.NaN,
                -3 => float.NegativeInfinity,
                -2 => -float.Epsilon,
                -1 => -0f,
                0 => 0f,
                1 => float.Epsilon,
                2 => float.PositiveInfinity,
                3 => float.MaxValue,
                _ => 1.5f
            };
            var value = n % 1f;
            return float.IsNaN(value) ? "NaN" : BitConverter.SingleToInt32Bits(value).ToString();
        }
        """,
        """
        import { SingleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToInt32Bits(value) {
            return SingleBits(value);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result;
          switch (x) {
            case -4:
              result = Math.fround(-NaN);
              break;
            case -3:
              result = Math.fround(-Infinity);
              break;
            case -2:
              result = Math.fround(-1.401298464324817E-45);
              break;
            case -1:
              result = Math.fround(-0);
              break;
            case 0:
              result = Math.fround(0);
              break;
            case 1:
              result = Math.fround(1.401298464324817E-45);
              break;
            case 2:
              result = Math.fround(Infinity);
              break;
            case 3:
              result = Math.fround(3.4028234663852886E+38);
              break;
            default:
              result = Math.fround(1.5);
              break;
          }
          const value = Math.fround(result % Math.fround(1));
          if (Number.isNaN(value)) {
            return "NaN";
          } else {
            const value2 = BitConverter.SingleToInt32Bits(value);
            return String(value2);
          }
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleNarrow() => Check(
        """
        public static string Run(int x)
        {
            float n = x switch
            {
                -4 => float.NaN,
                -3 => float.NegativeInfinity,
                -2 => -float.Epsilon,
                -1 => -0f,
                0 => 0f,
                1 => float.Epsilon,
                2 => float.PositiveInfinity,
                3 => float.MaxValue,
                _ => 1.5f
            };
            try
            {
                return checked((int)n).ToString();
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
            case -4:
              result = Math.fround(-NaN);
              break;
            case -3:
              result = Math.fround(-Infinity);
              break;
            case -2:
              result = Math.fround(-1.401298464324817E-45);
              break;
            case -1:
              result = Math.fround(-0);
              break;
            case 0:
              result = Math.fround(0);
              break;
            case 1:
              result = Math.fround(1.401298464324817E-45);
              break;
            case 2:
              result = Math.fround(Infinity);
              break;
            case 3:
              result = Math.fround(3.4028234663852886E+38);
              break;
            default:
              result = Math.fround(1.5);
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
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);
}
