using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class FloatingClassificationTests : SyntaxTest
{
    [Fact]
    public Task DoubleNaN() => Check(
        """
        public static bool Run(int x)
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
            return double.IsNaN(n);
        }
        """,
        """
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
          return Boolean(Number.isNaN(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task DoubleNormal() => Check(
        """
        public static bool Run(int x)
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
            return double.IsNormal(n);
        }
        """,
        """
        import { Normal } from "./bcl/NumericModule.js";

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
          return Boolean(Normal(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task DoubleFinite() => Check(
        """
        public static bool Run(int x)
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
            return double.IsFinite(n);
        }
        """,
        """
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
          return Boolean(Number.isFinite(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task DoubleSubnormal() => Check(
        """
        public static bool Run(int x)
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
            return double.IsSubnormal(n);
        }
        """,
        """
        import { Subnormal } from "./bcl/NumericModule.js";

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
          return Boolean(Subnormal(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task DoubleSign() => Check(
        """
        public static bool Run(int x)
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
            return double.IsNegative(n);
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
          return Boolean(Double.IsNegative(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task DoubleInfinity() => Check(
        """
        public static bool Run(int x)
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
            return double.IsInfinity(n);
        }
        """,
        """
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
          return Math.abs(result) === Infinity;
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task DoubleEqual() => Check(
        """
        public static bool Run(int x)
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
            return n == 0;
        }
        """,
        """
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
          return result === 0;
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task DoubleGreaterEqual() => Check(
        """
        public static bool Run(int x)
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
            return n >= 0;
        }
        """,
        """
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
          return result >= 0;
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task DoubleNegatedLess() => Check(
        """
        public static bool Run(int x)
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
            return !(n < 0);
        }
        """,
        """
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
          return !(result < 0);
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task DoubleEqualsNaN() => Check(
        """
        public static bool Run(int x)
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
            return n.Equals(double.NaN);
        }
        """,
        """
        import { EqualFloat } from "./bcl/NumericModule.js";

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
          return Boolean(EqualFloat(result, -NaN));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task DoubleCompare() => Check(
        """
        public static bool Run(int x)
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
            return n.CompareTo(0d) < 0;
        }
        """,
        """
        import { CompareFloat } from "./bcl/NumericModule.js";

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
          return (CompareFloat(result, 0) | 0) < 0;
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleNaN() => Check(
        """
        public static bool Run(int x)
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
            return float.IsNaN(n);
        }
        """,
        """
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
          return Boolean(Number.isNaN(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleNormal() => Check(
        """
        public static bool Run(int x)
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
            return float.IsNormal(n);
        }
        """,
        """
        import { SingleBits, SingleFromBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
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

        class MathF {
          static Abs(x) {
            return Math.Abs$89aff798772b798e(x);
          }
        }

        class Single {
          static IsNormal(f) {
            return (BitConverter.SingleToUInt32Bits(Single.Abs(f)) - 8388608 | 0) >>> 0 < 2130706432 ? 1 : 0;
          }
          static Abs(value) {
            return MathF.Abs(value);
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
          return Boolean(Single.IsNormal(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleFinite() => Check(
        """
        public static bool Run(int x)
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
            return float.IsFinite(n);
        }
        """,
        """
        import { SingleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToUInt32Bits(value) {
            return SingleBits(value);
          }
        }

        class Single {
          static IsFinite(f) {
            return (~BitConverter.SingleToUInt32Bits(f) & 2139095040) !== 0 ? 1 : 0;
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
          return Boolean(Single.IsFinite(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleSubnormal() => Check(
        """
        public static bool Run(int x)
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
            return float.IsSubnormal(n);
        }
        """,
        """
        import { SingleBits, SingleFromBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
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

        class MathF {
          static Abs(x) {
            return Math.Abs$89aff798772b798e(x);
          }
        }

        class Single {
          static IsSubnormal(f) {
            return (BitConverter.SingleToUInt32Bits(Single.Abs(f)) - 1 | 0) >>> 0 < 8388607 ? 1 : 0;
          }
          static Abs(value) {
            return MathF.Abs(value);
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
          return Boolean(Single.IsSubnormal(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleSign() => Check(
        """
        public static bool Run(int x)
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
            return float.IsNegative(n);
        }
        """,
        """
        import { SingleBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
          static SingleToInt32Bits(value) {
            return SingleBits(value);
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
          return Boolean(Single.IsNegative(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleInfinity() => Check(
        """
        public static bool Run(int x)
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
            return float.IsInfinity(n);
        }
        """,
        """
        import { SingleBits, SingleFromBits } from "./bcl/UnsafeModule.js";

        class BitConverter {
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

        class MathF {
          static Abs(x) {
            return Math.Abs$89aff798772b798e(x);
          }
        }

        class Single {
          static IsInfinity(f) {
            return (BitConverter.SingleToUInt32Bits(Single.Abs(f)) | 0) === 2139095040 ? 1 : 0;
          }
          static Abs(value) {
            return MathF.Abs(value);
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
          return Boolean(Single.IsInfinity(result));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleEqual() => Check(
        """
        public static bool Run(int x)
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
            return n == 0;
        }
        """,
        """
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
          return result === Math.fround(0);
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleGreaterEqual() => Check(
        """
        public static bool Run(int x)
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
            return n >= 0;
        }
        """,
        """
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
          return result >= Math.fround(0);
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleNegatedLess() => Check(
        """
        public static bool Run(int x)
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
            return !(n < 0);
        }
        """,
        """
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
          return !(result < Math.fround(0));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleEqualsNaN() => Check(
        """
        public static bool Run(int x)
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
            return n.Equals(float.NaN);
        }
        """,
        """
        import { EqualFloat } from "./bcl/NumericModule.js";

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
          return Boolean(EqualFloat(result, Math.fround(-NaN)));
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SingleCompare() => Check(
        """
        public static bool Run(int x)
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
            return n.CompareTo(0f) < 0;
        }
        """,
        """
        import { CompareFloat } from "./bcl/NumericModule.js";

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
          return (CompareFloat(result, Math.fround(0)) | 0) < 0;
        }

        """u8,
        [-4, -3, -2, -1, 0, 1, 2, 3, 4]);
}
