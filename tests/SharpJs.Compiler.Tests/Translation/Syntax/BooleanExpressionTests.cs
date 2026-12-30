using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class BooleanExpressionTests : SyntaxTest
{
    [Fact]
    public Task LogicalNegation() => Check(
        """
        public static bool Run(int x) => !(x > 1);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x > 1);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AndAlso() => Check(
        """
        public static bool Run(int x) => x != 0 && 12 / x > 0;
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return Boolean(x && (DivideInt32(12, x) | 0) > 0);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task OrElse() => Check(
        """
        public static bool Run(int x) => x == 0 || 12 / x > 0;
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return !x || (DivideInt32(12, x) | 0) > 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task MixedPrecedence() => Check(
        """
        public static bool Run(int x) => x < 0 || x > 0 && x % 2 == 0;
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return x < 0 || x > 0 && (RemainderInt32(x, 2) | 0) === 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NonShortCircuitAnd() => Check(
        """
        public static int Run(int x)
        {
            bool b = x > 0 & ++x > 1;
            return b ? x : -x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value2 = (x | 0) > 0 ? 1 : 0;
          const value = x + 1 | 0;
          x = value;
          return value2 & (value > 1 ? 1 : 0) ? x : -x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NonShortCircuitOr() => Check(
        """
        public static int Run(int x)
        {
            bool b = x > 0 | ++x > 1;
            return b ? x : -x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value2 = (x | 0) > 0 ? 1 : 0;
          const value = x + 1 | 0;
          x = value;
          return value2 | (value > 1 ? 1 : 0) ? x : -x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ExclusiveOr() => Check(
        """
        public static bool Run(int x) => (x > 0) ^ (x % 2 == 0);
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return Boolean((x > 0 ? 1 : 0) ^ ((RemainderInt32(x, 2) | 0) === 0 ? 1 : 0));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ShortCircuitWrite() => Check(
        """
        public static int Run(int x)
        {
            bool b = x > 0 && ++x > 2;
            return b ? x : -x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          if ((x | 0) > 0) {
            const value = x + 1 | 0;
            x = value;
            if (value > 2) {
              return x;
            }
          } else { }
          return -x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ShortCircuitFallback() => Check(
        """
        public static int Run(int x)
        {
            bool b = x < 0 || x++ == 0;
            return b ? x : -x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          if (x >= 0) {
            const value = x;
            x = value + 1 | 0;
            if ((value | 0) !== 0) {
              return -x | 0;
            }
          } else { }
          return x;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task UnsignedOrder() => Check(
        """
        public static bool Run(int x) => (uint)x < 3u;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x >>> 0 < 3;
        }

        """u8,
        [int.MinValue, -1, 0, 1, int.MaxValue]);

    [Fact]
    public Task NaNLessOrEqual() => Check(
        """
        public static bool Run(int x) => 0.0 / x <= 0.0;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return 0 / x <= 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NaNNotEqual() => Check(
        """
        public static bool Run(int x) => 0.0 / x != 0.0;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return 0 / x !== 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConditionalEffects() => Check(
        """
        public static int Run(int x)
        {
            int y = x < 0 ? x++ : --x;
            return y * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            merged = x - 1 | 0;
            x = merged;
          } else {
            merged = x;
            x = merged + 1 | 0;
          }
          return Math.imul(merged, 10) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedConditional() => Check(
        """
        public static int Run(int x) => x < 0 ? -1 : x == 0 ? 0 : 1;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x >= 0 ? x !== 0 ? 1 : 0 : -1;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task BooleanEquality() => Check(
        """
        public static bool Run(int x) => (x > 0) == ((x & 1) == 0);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x > 0 ? 1 : 0) === ((x & 1) === 0 ? 1 : 0);
        }

        """u8,
        [-3, 0, 1, 4]);
}
