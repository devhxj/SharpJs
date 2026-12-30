using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class PatternBranchTests : SyntaxTest
{
    [Fact]
    public Task RangeConditional() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a is >= 0 and < 3 ? x + 3 : x - 4;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x < 0 || x >= 3 ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RangeShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a is >= 0 and < 3 && ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if (!((value | 0) < 0) && !((value | 0) >= 3)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RangeFallback() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a is >= 0 and < 3 || ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if (!(!((value | 0) < 0) && (value | 0) < 3)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RangeGuard() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            if (a is >= 0 and < 3)
                return ++x;
            return x - 1;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if ((value | 0) < 0 || (value | 0) >= 3) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RangeSwitch() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a switch
            {
                >= 0 and < 3 when x % 2 == 0 => x + 1,
                >= 0 and < 3 => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          if (x < 0 || x >= 3) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RangeWhen() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            switch (a)
            {
                case >= 0 and < 3 when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if (!((value | 0) < 0) && !((value | 0) >= 3)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionConditional() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a is -1 or 2 or 4 ? x + 3 : x - 4;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x !== 2 && (x !== 4 && x !== -1) ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a is -1 or 2 or 4 && ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if (!((value | 0) !== 2 && ((value | 0) !== 4 && (value | 0) !== -1))) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionFallback() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a is -1 or 2 or 4 || ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if ((value | 0) !== 2 && ((value | 0) !== 4 && (value | 0) !== -1)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionGuard() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            if (a is -1 or 2 or 4)
                return ++x;
            return x - 1;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if ((value | 0) !== 2 && ((value | 0) !== 4 && (value | 0) !== -1)) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionSwitch() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a switch
            {
                -1 or 2 or 4 when x % 2 == 0 => x + 1,
                -1 or 2 or 4 => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          if (x !== -1 && (x !== 2 && x !== 4)) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UnionWhen() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            switch (a)
            {
                case -1 or 2 or 4 when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if (!((value | 0) !== -1 && ((value | 0) !== 2 && (value | 0) !== 4))) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotConditional() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a is not (0 or 1) ? x + 3 : x - 4;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !x || x === 1 ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a is not (0 or 1) && ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if (value && (value | 0) !== 1) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotFallback() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a is not (0 or 1) || ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if (!(value && (value | 0) !== 1)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotGuard() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            if (a is not (0 or 1))
                return ++x;
            return x - 1;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if (!value || (value | 0) === 1) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotSwitch() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            return a switch
            {
                not (0 or 1)when x % 2 == 0 => x + 1,
                not (0 or 1) => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          if (x >>> 0 <= 1) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NotWhen() => Check(
        """
        public static int Run(int x)
        {
            int a = x;
            switch (a)
            {
                case not (0 or 1)when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          if (!(x >>> 0 <= 1)) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableConditional() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            return a is> 0 ? x + 3 : x - 4;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = x >= 0 ? x : null;
          return (value ?? null) === null || ((value ?? 0) | 0) <= 0 ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            return a is> 0 && ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = (x | 0) >= 0 ? x : null;
          if ((value ?? null) !== null && !(((value ?? 0) | 0) <= 0)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableFallback() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            return a is> 0 || ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = (x | 0) >= 0 ? x : null;
          if (!((value ?? null) !== null && ((value ?? 0) | 0) > 0)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableGuard() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            if (a is> 0)
                return ++x;
            return x - 1;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = (x | 0) >= 0 ? x : null;
          if ((value ?? null) === null || ((value ?? 0) | 0) <= 0) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableSwitch() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            return a switch
            {
                > 0 when x % 2 == 0 => x + 1,
                > 0 => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          result = merged;
          if ((result ?? null) === null || ((result ?? 0) | 0) <= 0) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableWhen() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            switch (a)
            {
                case> 0 when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          if ((x | 0) >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          result = merged;
          if ((result ?? null) !== null && !(((result ?? 0) | 0) <= 0)) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullConditional() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            return a is null ? x + 3 : x - 4;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = x >= 0 ? x : null;
          return (value ?? null) !== null ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            return a is null && ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = (x | 0) >= 0 ? x : null;
          if ((value ?? null) === null) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullFallback() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            return a is null || ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = (x | 0) >= 0 ? x : null;
          if ((value ?? null) !== null) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullGuard() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            if (a is null)
                return ++x;
            return x - 1;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value = (x | 0) >= 0 ? x : null;
          if ((value ?? null) !== null) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullSwitch() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            return a switch
            {
                null when x % 2 == 0 => x + 1,
                null => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          result = merged;
          if ((result ?? null) !== null) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullWhen() => Check(
        """
        public static int Run(int x)
        {
            int? a = x < 0 ? null : x;
            switch (a)
            {
                case null when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          if ((x | 0) >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          result = merged;
          if ((result ?? null) === null) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxConditional() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            return a is int and > 0 ? x + 3 : x - 4;
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          return IsInstance(value, "System.Int32") === null || (UnboxAny(value, "System.Int32", true) | 0) <= 0 ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            return a is int and > 0 && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x | 0) >= 0 ? Box("System.Int32", x, true) : null;
          if (IsInstance(value, "System.Int32") !== null && !((UnboxAny(value, "System.Int32", true) | 0) <= 0)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxFallback() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            return a is int and > 0 || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x | 0) >= 0 ? Box("System.Int32", x, true) : null;
          if (!(IsInstance(value, "System.Int32") !== null && (UnboxAny(value, "System.Int32", true) | 0) > 0)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxGuard() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            if (a is int and > 0)
                return ++x;
            return x - 1;
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x | 0) >= 0 ? Box("System.Int32", x, true) : null;
          if (IsInstance(value, "System.Int32") === null || (UnboxAny(value, "System.Int32", true) | 0) <= 0) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxSwitch() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            return a switch
            {
                int and > 0 when x % 2 == 0 => x + 1,
                int and > 0 => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          if (IsInstance(value, "System.Int32") === null || (UnboxAny(value, "System.Int32", true) | 0) <= 0) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BoxWhen() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x;
            switch (a)
            {
                case int and > 0 when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x | 0) >= 0 ? Box("System.Int32", x, true) : null;
          if (IsInstance(value, "System.Int32") !== null && !((UnboxAny(value, "System.Int32", true) | 0) <= 0)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextConditional() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            return a is string { Length: > 0 } ? x + 3 : x - 4;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let text;
          let merged;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          return (string ?? null) !== null && (text = string, 1) && (_108a0cebdc4430d6(text) | 0) > 0 ? x + 3 | 0 : x - 4 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            return a is string { Length: > 0 } && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let text;
          let merged;
          if ((x | 0) >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          if ((string ?? null) !== null && (text = string, 1) && !((_108a0cebdc4430d6(text) | 0) <= 0)) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextFallback() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            return a is string { Length: > 0 } || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let text;
          let merged;
          if ((x | 0) >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          if (!((string ?? null) !== null && (text = string, 1) && (_108a0cebdc4430d6(text) | 0) > 0)) {
            const value = x + 1 | 0;
            x = value;
            if (value <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextGuard() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            if (a is string { Length: > 0 })
                return ++x;
            return x - 1;
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let text;
          let merged;
          if ((x | 0) >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          if ((string ?? null) === null || !(text = string, 1) || (_108a0cebdc4430d6(text) | 0) <= 0) {
            return x - 1 | 0;
          }
          const value = x + 1 | 0;
          x = value;
          return value;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextSwitch() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            return a switch
            {
                string { Length: > 0 }when x % 2 == 0 => x + 1,
                string { Length: > 0 } => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let text;
          let merged;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          if ((string ?? null) === null || !(text = string, 1) || (_108a0cebdc4430d6(text) | 0) <= 0) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TextWhen() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? null : x == 0 ? "" : "hi";
            switch (a)
            {
                case string { Length: > 0 }when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let text;
          let merged;
          if ((x | 0) >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          if ((string ?? null) !== null && (text = string, 1) && !((_108a0cebdc4430d6(text) | 0) <= 0)) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeConditional() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            return a is not string ? x + 3 : x - 4;
        }
        """,
        """
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x >= 0 ? Box("System.Int32", x, true) : "a";
          return IsInstance(result, "System.String") === null ? x + 3 | 0 : x - 4 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            return a is not string && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          if (IsInstance((x | 0) >= 0 ? Box("System.Int32", x, true) : "a", "System.String") === null) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeFallback() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            return a is not string || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          if (IsInstance((x | 0) >= 0 ? Box("System.Int32", x, true) : "a", "System.String") !== null) {
            const value = x + 1 | 0;
            x = value;
            if (value <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeGuard() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            if (a is not string)
                return ++x;
            return x - 1;
        }
        """,
        """
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          if (IsInstance((x | 0) >= 0 ? Box("System.Int32", x, true) : "a", "System.String") !== null) {
            return x - 1 | 0;
          }
          const value = x + 1 | 0;
          x = value;
          return value;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeSwitch() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            return a switch
            {
                not string when x % 2 == 0 => x + 1,
                not string => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          if (IsInstance(x >= 0 ? Box("System.Int32", x, true) : "a", "System.String") !== null) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TypeWhen() => Check(
        """
        public static int Run(int x)
        {
            object a = x < 0 ? "a" : x;
            switch (a)
            {
                case not string when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          if (IsInstance((x | 0) >= 0 ? Box("System.Int32", x, true) : "a", "System.String") === null) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleConditional() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            return a is (>= 0, < 4) ? x + 3 : x - 4;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          return (TupleGet(value, 1) | 0) < 0 || (TupleGet(value, 2) | 0) >= 4 ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            return a is (>= 0, < 4) && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          if (!((TupleGet(value, 1) | 0) < 0) && !((TupleGet(value, 2) | 0) >= 4)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleFallback() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            return a is (>= 0, < 4) || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          if (!(!((TupleGet(value, 1) | 0) < 0) && (TupleGet(value, 2) | 0) < 4)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleGuard() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            if (a is (>= 0, < 4))
                return ++x;
            return x - 1;
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          if ((TupleGet(value, 1) | 0) < 0 || (TupleGet(value, 2) | 0) >= 4) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleSwitch() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            return a switch
            {
                (>= 0, < 4)when x % 2 == 0 => x + 1,
                (>= 0, < 4) => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          if ((TupleGet(value, 1) | 0) < 0 || (TupleGet(value, 2) | 0) >= 4) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleWhen() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, x + 1);
            switch (a)
            {
                case (>= 0, < 4)when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          if (!((TupleGet(value, 1) | 0) < 0) && !((TupleGet(value, 2) | 0) >= 4)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleConditional() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            return a is (_, (1, > 0)) ? x + 3 : x - 4;
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          return (TupleGet(value, 1) | 0) !== 1 || (TupleGet(value, 2) | 0) <= 0 ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            return a is (_, (1, > 0)) && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          if ((TupleGet(value, 1) | 0) === 1 && !((TupleGet(value, 2) | 0) <= 0)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleFallback() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            return a is (_, (1, > 0)) || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          if (!((TupleGet(value, 1) | 0) === 1 && (TupleGet(value, 2) | 0) > 0)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleGuard() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            if (a is (_, (1, > 0)))
                return ++x;
            return x - 1;
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          if ((TupleGet(value, 1) | 0) !== 1 || (TupleGet(value, 2) | 0) <= 0) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleSwitch() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            return a switch
            {
                (_, (1, > 0))when x % 2 == 0 => x + 1,
                (_, (1, > 0)) => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          if ((TupleGet(value, 1) | 0) !== 1 || (TupleGet(value, 2) | 0) <= 0) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTupleWhen() => Check(
        """
        public static int Run(int x)
        {
            var a = (x, (1, x - 1));
            switch (a)
            {
                case (_, (1, > 0))when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          if ((TupleGet(value, 1) | 0) === 1 && !((TupleGet(value, 2) | 0) <= 0)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactConditional() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            return a is [>= 0, 2, > 1] ? x + 3 : x - 4;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = x + 1 | 0;
          return (array ?? null) === null || ((array.length | 0) !== 3 || ((array[0] | 0) < 0 || ((array[1] | 0) !== 2 || (array[2] | 0) <= 1))) ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            return a is [>= 0, 2, > 1] && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = x + 1 | 0;
          if ((array ?? null) !== null && ((array.length | 0) === 3 && (!((array[0] | 0) < 0) && ((array[1] | 0) === 2 && !((array[2] | 0) <= 1))))) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactFallback() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            return a is [>= 0, 2, > 1] || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = x + 1 | 0;
          if (!((array ?? null) !== null && ((array.length | 0) === 3 && ((array[0] | 0) >= 0 && ((array[1] | 0) === 2 && (array[2] | 0) > 1))))) {
            const value = x + 1 | 0;
            x = value;
            if (value <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactGuard() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            if (a is [>= 0, 2, > 1])
                return ++x;
            return x - 1;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = x + 1 | 0;
          if ((array ?? null) === null || ((array.length | 0) !== 3 || ((array[0] | 0) < 0 || ((array[1] | 0) !== 2 || (array[2] | 0) <= 1)))) {
            return x - 1 | 0;
          }
          const value = x + 1 | 0;
          x = value;
          return value;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactSwitch() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            return a switch
            {
                [>= 0, 2, > 1] when x % 2 == 0 => x + 1,
                [>= 0, 2, > 1] => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = x + 1 | 0;
          if ((array ?? null) === null || ((array.length | 0) !== 3 || ((array[0] | 0) < 0 || ((array[1] | 0) !== 2 || (array[2] | 0) <= 1)))) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExactWhen() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, x + 1];
            switch (a)
            {
                case [>= 0, 2, > 1] when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = x + 1 | 0;
          if ((array ?? null) !== null && ((array.length | 0) === 3 && (!((array[0] | 0) < 0) && ((array[1] | 0) === 2 && !((array[2] | 0) <= 1))))) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceConditional() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            return a is [1, .., 2] ? x + 3 : x - 4;
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = 1;
            array2[1] = x;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = merged;
          if ((array ?? null) !== null) {
            const value = array.length;
            if (!((value | 0) < 2) && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
              return x + 3 | 0;
            }
          }
          return x - 4 | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            return a is [1, .., 2] && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = 1;
            array2[1] = x;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = merged;
          if ((array ?? null) !== null) {
            const value = array.length;
            if (!((value | 0) < 2) && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
              const value2 = x + 1 | 0;
              x = value2;
              if (value2 > 1) {
                return x;
              }
            }
          }
          return Math.imul(x, 2);
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceFallback() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            return a is [1, .., 2] || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          $join0: {
            if ((x | 0) >= 0) {
              const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
              array2[0] = 1;
              array2[1] = x;
              array2[2] = 2;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
            const array = merged;
            if ((array ?? null) !== null) {
              const value = EnsureNotNull(array).length;
              if ((value | 0) >= 2 && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
                break $join0;
              }
            }
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceGuard() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            if (a is [1, .., 2])
                return ++x;
            return x - 1;
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = 1;
            array2[1] = x;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = merged;
          if ((array ?? null) !== null) {
            const value = array.length;
            if (!((value | 0) < 2) && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
              const value2 = x + 1 | 0;
              x = value2;
              return value2;
            }
          }
          return x - 1 | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceSwitch() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            return a switch
            {
                [1, .., 2] when x % 2 == 0 => x + 1,
                [1, .., 2] => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = 1;
            array2[1] = x;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = merged;
          if ((array ?? null) !== null) {
            const value = array.length;
            if (!((value | 0) < 2) && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
              return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
            }
          }
          return x - 3 | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SliceWhen() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [1, x, 2];
            switch (a)
            {
                case [1, .., 2] when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = 1;
            array2[1] = x;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = merged;
          if ((array ?? null) !== null) {
            const value = array.length;
            if (!((value | 0) < 2) && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
              const value2 = x + 1 | 0;
              x = value2;
              if (value2 > 1) {
                return x;
              }
            }
          }
          return -x | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthConditional() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            return a is { Length: 1 } ? x + 3 : x - 4;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            if (x) {
              const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
              array2[0] = x;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const array = merged;
          return (array ?? null) === null || (array.length | 0) !== 1 ? x - 4 | 0 : x + 3 | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            return a is { Length: 1 } && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            if (x) {
              const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
              array2[0] = x;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const array = merged;
          if ((array ?? null) !== null && (array.length | 0) === 1) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthFallback() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            return a is { Length: 1 } || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            if (x) {
              const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
              array2[0] = x;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const array = merged;
          if (!((array ?? null) !== null && (array.length | 0) === 1)) {
            const value = x + 1 | 0;
            x = value;
            if (value <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthGuard() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            if (a is { Length: 1 })
                return ++x;
            return x - 1;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            if (x) {
              const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
              array2[0] = x;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const array = merged;
          if ((array ?? null) === null || (array.length | 0) !== 1) {
            return x - 1 | 0;
          }
          const value = x + 1 | 0;
          x = value;
          return value;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthSwitch() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            return a switch
            {
                { Length: 1 }when x % 2 == 0 => x + 1,
                { Length: 1 } => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            if (x) {
              const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
              array2[0] = x;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const array = merged;
          if ((array ?? null) === null || (array.length | 0) !== 1) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LengthWhen() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : x == 0 ? [] : [x];
            switch (a)
            {
                case { Length: 1 }when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            if (x) {
              const array2 = CreateArray(Int32Array, 1, "System.Int32", null);
              array2[0] = x;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
          } else {
            merged = null;
          }
          const array = merged;
          if ((array ?? null) !== null && (array.length | 0) === 1) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListConditional() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            return a is [1 or 2, ..] ? x + 3 : x - 4;
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          let flag;
          $join0: {
            const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value2, x);
            Add(value2, 2);
            const value = value2;
            if ((value ?? null) !== null && !((Count(value) | 0) < 1)) {
              if ((GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
                flag = 1;
                break $join0;
              }
            }
            flag = 0;
          }
          return flag ? x + 3 | 0 : x - 4 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            return a is [1 or 2, ..] && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          let flag;
          $join0: {
            const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value3, x);
            Add(value3, 2);
            const value = value3;
            if ((value ?? null) !== null && !((Count(value) | 0) < 1)) {
              if ((GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
                flag = 1;
                break $join0;
              }
            }
            flag = 0;
          }
          if (flag) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListFallback() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            return a is [1 or 2, ..] || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          let flag;
          $join0: {
            const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value3, x);
            Add(value3, 2);
            const value = value3;
            if ((value ?? null) !== null && !((Count(value) | 0) < 1)) {
              if ((GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
                flag = 1;
                break $join0;
              }
            }
            flag = 0;
          }
          if (!flag) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListGuard() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            if (a is [1 or 2, ..])
                return ++x;
            return x - 1;
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          let flag;
          $join0: {
            const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value3, x);
            Add(value3, 2);
            const value = value3;
            if ((value ?? null) !== null && !((Count(value) | 0) < 1)) {
              if ((GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
                flag = 1;
                break $join0;
              }
            }
            flag = 0;
          }
          if (!flag) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListSwitch() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            return a switch
            {
                [1 or 2, ..] when x % 2 == 0 => x + 1,
                [1 or 2, ..] => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = value2;
          if ((value ?? null) !== null && !((Count(value) | 0) < 1)) {
            if ((GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
              return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
            }
          }
          return x - 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListWhen() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = new()
            {
                x,
                2
            };
            switch (a)
            {
                case [1 or 2, ..] when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 2);
          const value = value3;
          if ((value ?? null) !== null && !((Count(value) | 0) < 1)) {
            if (!((GetItem(value, 0) - 1 | 0) >>> 0 > 1)) {
              const value2 = x + 1 | 0;
              x = value2;
              if (value2 > 1) {
                return x;
              }
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyConditional() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            return a is { N: 1 or 2 } ? x + 3 : x - 4;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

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
          let flag;
          let c;
          $join0: {
            if (x >= 0) {
              const c2 = C.$new();
              c2.N = x | 0;
              c = c2;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null) {
              if ((EnsureNotNull(value).N - 1 | 0) >>> 0 <= 1) {
                flag = 1;
                break $join0;
              }
            }
            flag = 0;
          }
          return flag ? x + 3 | 0 : x - 4 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyShortCircuit() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            return a is { N: 1 or 2 } && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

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
          let flag;
          let c;
          $join0: {
            if ((x | 0) >= 0) {
              const c2 = C.$new();
              c2.N = x | 0;
              c = c2;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null) {
              if ((EnsureNotNull(value).N - 1 | 0) >>> 0 <= 1) {
                flag = 1;
                break $join0;
              }
            }
            flag = 0;
          }
          if (flag) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyFallback() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            return a is { N: 1 or 2 } || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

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
          let flag;
          let c;
          $join0: {
            if ((x | 0) >= 0) {
              const c2 = C.$new();
              c2.N = x | 0;
              c = c2;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null) {
              if ((EnsureNotNull(value).N - 1 | 0) >>> 0 <= 1) {
                flag = 1;
                break $join0;
              }
            }
            flag = 0;
          }
          if (!flag) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyGuard() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            if (a is { N: 1 or 2 })
                return ++x;
            return x - 1;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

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
          let flag;
          let c;
          $join0: {
            if ((x | 0) >= 0) {
              const c2 = C.$new();
              c2.N = x | 0;
              c = c2;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null) {
              if ((EnsureNotNull(value).N - 1 | 0) >>> 0 <= 1) {
                flag = 1;
                break $join0;
              }
            }
            flag = 0;
          }
          if (!flag) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertySwitch() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            return a switch
            {
                { N: 1 or 2 }when x % 2 == 0 => x + 1,
                { N: 1 or 2 } => x * 2,
                _ => x - 3
            };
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
          let c;
          if (x >= 0) {
            const c2 = C.$new();
            c2.N = x | 0;
            c = c2;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            if ((value.N - 1 | 0) >>> 0 <= 1) {
              return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
            }
          }
          return x - 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyWhen() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                N = x
            };
            switch (a)
            {
                case { N: 1 or 2 }when ++x > 1:
                    return x;
                default:
                    return -x;
            }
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
          let c;
          if ((x | 0) >= 0) {
            const c2 = C.$new();
            c2.N = x | 0;
            c = c2;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            if (!((value.N - 1 | 0) >>> 0 > 1)) {
              const value2 = x + 1 | 0;
              x = value2;
              if (value2 > 1) {
                return x;
              }
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedConditional() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            return a is { S.Length: 1 } ? x + 3 : x - 4;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let c;
          if (x >= 0) {
            c = C.$new();
            const value2 = c;
            const result = x ? "a" : null;
            EnsureNotNull(value2).S = result;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            const s = value.S;
            if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
              return x + 3 | 0;
            }
          }
          return x - 4 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedShortCircuit() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            return a is { S.Length: 1 } && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let c;
          if ((x | 0) >= 0) {
            c = C.$new();
            const value3 = c;
            const result = x ? "a" : null;
            EnsureNotNull(value3).S = result;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            const s = value.S;
            if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
              const value2 = x + 1 | 0;
              x = value2;
              if (value2 > 1) {
                return x;
              }
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedFallback() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            return a is { S.Length: 1 } || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let c;
          $join0: {
            if ((x | 0) >= 0) {
              c = C.$new();
              const value3 = c;
              const result = x ? "a" : null;
              EnsureNotNull(value3).S = result;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null) {
              const s = EnsureNotNull(value).S;
              if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
                break $join0;
              }
            }
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedGuard() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            if (a is { S.Length: 1 })
                return ++x;
            return x - 1;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let c;
          if ((x | 0) >= 0) {
            c = C.$new();
            const value3 = c;
            const result = x ? "a" : null;
            EnsureNotNull(value3).S = result;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            const s = value.S;
            if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
              const value2 = x + 1 | 0;
              x = value2;
              return value2;
            }
          }
          return x - 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedSwitch() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            return a switch
            {
                { S.Length: 1 }when x % 2 == 0 => x + 1,
                { S.Length: 1 } => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let c;
          if (x >= 0) {
            c = C.$new();
            const value2 = c;
            const result = x ? "a" : null;
            EnsureNotNull(value2).S = result;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            const s = value.S;
            if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
              return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
            }
          }
          return x - 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ExtendedWhen() => Check(
        """
        sealed class C
        {
            public string S;
        }

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C
            {
                S = x == 0 ? null : "a"
            };
            switch (a)
            {
                case { S.Length: 1 }when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let c;
          if ((x | 0) >= 0) {
            c = C.$new();
            const value3 = c;
            const result = x ? "a" : null;
            EnsureNotNull(value3).S = result;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            const s = value.S;
            if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
              const value2 = x + 1 | 0;
              x = value2;
              if (value2 > 1) {
                return x;
              }
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalConditional() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            return a is (> 0, 2) ? x + 3 : x - 4;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value2;
          let value3;
          const value = x >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
          if ((value ?? null) !== null) {
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v | 0;
            });
            const reference = CreateReference(() => value3, $v => {
              value3 = $v | 0;
            });
            value.Deconstruct(reference2, reference);
            if ((value2 | 0) > 0 && (value3 | 0) === 2) {
              return x + 3 | 0;
            }
          }
          return x - 4 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalShortCircuit() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            return a is (> 0, 2) && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value2;
          let value3;
          const value = (x | 0) >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
          if ((value ?? null) !== null) {
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v | 0;
            });
            const reference = CreateReference(() => value3, $v => {
              value3 = $v | 0;
            });
            value.Deconstruct(reference2, reference);
            if ((value2 | 0) > 0 && (value3 | 0) === 2) {
              const value4 = x + 1 | 0;
              x = value4;
              if (value4 > 1) {
                return x;
              }
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalFallback() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            return a is (> 0, 2) || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value2;
          let value3;
          $join0: {
            const value = (x | 0) >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
            if ((value ?? null) !== null) {
              const reference2 = CreateReference(() => value2, $v => {
                value2 = $v | 0;
              });
              const reference = CreateReference(() => value3, $v => {
                value3 = $v | 0;
              });
              EnsureNotNull(value).Deconstruct(reference2, reference);
              if ((value2 | 0) > 0 && (value3 | 0) === 2) {
                break $join0;
              }
            }
            const value4 = x + 1 | 0;
            x = value4;
            if (value4 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalGuard() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            if (a is (> 0, 2))
                return ++x;
            return x - 1;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value2;
          let value3;
          const value = (x | 0) >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
          if ((value ?? null) !== null) {
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v | 0;
            });
            const reference = CreateReference(() => value3, $v => {
              value3 = $v | 0;
            });
            value.Deconstruct(reference2, reference);
            if ((value2 | 0) > 0 && (value3 | 0) === 2) {
              const value4 = x + 1 | 0;
              x = value4;
              return value4;
            }
          }
          return x - 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalSwitch() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            return a switch
            {
                (> 0, 2)when x % 2 == 0 => x + 1,
                (> 0, 2) => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value2;
          let value3;
          const value = x >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
          if ((value ?? null) !== null) {
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v | 0;
            });
            const reference = CreateReference(() => value3, $v => {
              value3 = $v | 0;
            });
            value.Deconstruct(reference2, reference);
            if ((value2 | 0) > 0 && (value3 | 0) === 2) {
              return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
            }
          }
          return x - 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PositionalWhen() => Check(
        """
        record C(int Left, int Right);

        public static int Run(int x)
        {
            C a = x < 0 ? null : new C(x, 2);
            switch (a)
            {
                case (> 0, 2)when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$Left = 0;
          $backing$Right = 0;
          static $new$3644c7285def9590(Left, Right) {
            const $o = new C;
            $o.$ctor$3644c7285def9590(Left, Right);
            return $o;
          }
          $ctor$3644c7285def9590(Left, Right) {
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          get_Left() {
            return EnsureNotNull(this).$backing$Left;
          }
          get_Right() {
            return EnsureNotNull(this).$backing$Right;
          }
          Deconstruct(Left, Right) {
            const left = C.prototype.get_Left.call(this);
            Left.set(left | 0);
            const right = C.prototype.get_Right.call(this);
            Right.set(right | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value2;
          let value3;
          const value = (x | 0) >= 0 ? C.$new$3644c7285def9590(x, 2) : null;
          if ((value ?? null) !== null) {
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v | 0;
            });
            const reference = CreateReference(() => value3, $v => {
              value3 = $v | 0;
            });
            value.Deconstruct(reference2, reference);
            if ((value2 | 0) > 0 && (value3 | 0) === 2) {
              const value4 = x + 1 | 0;
              x = value4;
              if (value4 > 1) {
                return x;
              }
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumConditional() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            return a is Mode.On or Mode.Auto ? x + 3 : x - 4;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          return value !== 1 && value !== 2 ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumShortCircuit() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            return a is Mode.On or Mode.Auto && ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if (!((value | 0) !== 1 && (value | 0) !== 2)) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumFallback() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            return a is Mode.On or Mode.Auto || ++x > 1 ? x : x * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if ((value | 0) !== 1 && (value | 0) !== 2) {
            const value2 = x + 1 | 0;
            x = value2;
            if (value2 <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumGuard() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            if (a is Mode.On or Mode.Auto)
                return ++x;
            return x - 1;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          if ((value | 0) !== 1 && (value | 0) !== 2) {
            return x - 1 | 0;
          }
          const value2 = x + 1 | 0;
          x = value2;
          return value2;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumSwitch() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            return a switch
            {
                Mode.On or Mode.Auto when x % 2 == 0 => x + 1,
                Mode.On or Mode.Auto => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          if ((x - 1 | 0) >>> 0 > 1) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EnumWhen() => Check(
        """
        enum Mode
        {
            Off,
            On,
            Auto
        }

        public static int Run(int x)
        {
            Mode a = (Mode)x;
            switch (a)
            {
                case Mode.On or Mode.Auto when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          if (!((x - 1 | 0) >>> 0 > 1)) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListConditional() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            return a is ['a', ..] ? x + 3 : x - 4;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          return (text ?? null) === null || ((_108a0cebdc4430d6(text) | 0) < 1 || (_c1eba4adc0194ef4(text, 0) | 0) !== 97) ? x - 4 | 0 : x + 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            return a is ['a', ..] && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          if ((text ?? null) !== null && (!((_108a0cebdc4430d6(text) | 0) < 1) && (_c1eba4adc0194ef4(text, 0) | 0) === 97)) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListFallback() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            return a is ['a', ..] || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          if (!((text ?? null) !== null && ((_108a0cebdc4430d6(text) | 0) >= 1 && (_c1eba4adc0194ef4(text, 0) | 0) === 97))) {
            const value = x + 1 | 0;
            x = value;
            if (value <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListGuard() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            if (a is ['a', ..])
                return ++x;
            return x - 1;
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          if ((text ?? null) === null || ((_108a0cebdc4430d6(text) | 0) < 1 || (_c1eba4adc0194ef4(text, 0) | 0) !== 97)) {
            return x - 1 | 0;
          }
          const value = x + 1 | 0;
          x = value;
          return value;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListSwitch() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            return a switch
            {
                ['a', ..] when x % 2 == 0 => x + 1,
                ['a', ..] => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          if ((text ?? null) === null || ((_108a0cebdc4430d6(text) | 0) < 1 || (_c1eba4adc0194ef4(text, 0) | 0) !== 97)) {
            return x - 3 | 0;
          }
          return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StringListWhen() => Check(
        """
        public static int Run(int x)
        {
            string a = x < 0 ? null : x == 0 ? "" : "ab";
            switch (a)
            {
                case ['a', ..] when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if ((x | 0) >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          if ((text ?? null) !== null && (!((_108a0cebdc4430d6(text) | 0) < 1) && (_c1eba4adc0194ef4(text, 0) | 0) === 97)) {
            const value = x + 1 | 0;
            x = value;
            if (value > 1) {
              return x;
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListConditional() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            return a is [ [> 0], [1, ..]] ? x + 3 : x - 4;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const array6 = CreateArray(null, 2, "System.Int32[]", null);
          const array5 = CreateArray(Int32Array, 1, "System.Int32", null);
          array5[0] = x;
          SetArrayElement(array6, 0, array5, false);
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = 1;
          array4[1] = 2;
          SetArrayElement(array6, 1, array4, false);
          const array = array6;
          if ((array ?? null) !== null && (array.length | 0) === 2) {
            const array2 = GetArrayElement(array, 0, false);
            if ((array2 ?? null) !== null && ((EnsureNotNull(array2).length | 0) === 1 && !((GetArrayElement(array2, 0, false) | 0) <= 0))) {
              const array3 = GetArrayElement(array, 1, false);
              if ((array3 ?? null) !== null && (!((EnsureNotNull(array3).length | 0) < 1) && (GetArrayElement(array3, 0, false) | 0) === 1)) {
                return x + 3 | 0;
              }
            }
          }
          return x - 4 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            return a is [ [> 0], [1, ..]] && ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const array6 = CreateArray(null, 2, "System.Int32[]", null);
          const array5 = CreateArray(Int32Array, 1, "System.Int32", null);
          array5[0] = x;
          SetArrayElement(array6, 0, array5, false);
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = 1;
          array4[1] = 2;
          SetArrayElement(array6, 1, array4, false);
          const array = array6;
          if ((array ?? null) !== null && (array.length | 0) === 2) {
            const array2 = GetArrayElement(array, 0, false);
            if ((array2 ?? null) !== null && ((EnsureNotNull(array2).length | 0) === 1 && !((GetArrayElement(array2, 0, false) | 0) <= 0))) {
              const array3 = GetArrayElement(array, 1, false);
              if ((array3 ?? null) !== null && (!((EnsureNotNull(array3).length | 0) < 1) && (GetArrayElement(array3, 0, false) | 0) === 1)) {
                const value = x + 1 | 0;
                x = value;
                if (value > 1) {
                  return x;
                }
              }
            }
          }
          return Math.imul(x, 2);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListFallback() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            return a is [ [> 0], [1, ..]] || ++x > 1 ? x : x * 2;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          $join0: {
            const array6 = CreateArray(null, 2, "System.Int32[]", null);
            const array5 = CreateArray(Int32Array, 1, "System.Int32", null);
            array5[0] = x;
            SetArrayElement(array6, 0, array5, false);
            const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
            array4[0] = 1;
            array4[1] = 2;
            SetArrayElement(array6, 1, array4, false);
            const array = array6;
            if ((array ?? null) !== null && (array.length | 0) === 2) {
              const array2 = GetArrayElement(array, 0, false);
              if ((array2 ?? null) !== null && ((EnsureNotNull(array2).length | 0) === 1 && !((GetArrayElement(array2, 0, false) | 0) <= 0))) {
                const array3 = GetArrayElement(array, 1, false);
                if ((array3 ?? null) !== null && ((EnsureNotNull(array3).length | 0) >= 1 && (GetArrayElement(array3, 0, false) | 0) === 1)) {
                  break $join0;
                }
              }
            }
            const value = x + 1 | 0;
            x = value;
            if (value <= 1) {
              return Math.imul(x, 2);
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListGuard() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            if (a is [ [> 0], [1, ..]])
                return ++x;
            return x - 1;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const array6 = CreateArray(null, 2, "System.Int32[]", null);
          const array5 = CreateArray(Int32Array, 1, "System.Int32", null);
          array5[0] = x;
          SetArrayElement(array6, 0, array5, false);
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = 1;
          array4[1] = 2;
          SetArrayElement(array6, 1, array4, false);
          const array = array6;
          if ((array ?? null) !== null && (array.length | 0) === 2) {
            const array2 = GetArrayElement(array, 0, false);
            if ((array2 ?? null) !== null && ((EnsureNotNull(array2).length | 0) === 1 && !((GetArrayElement(array2, 0, false) | 0) <= 0))) {
              const array3 = GetArrayElement(array, 1, false);
              if ((array3 ?? null) !== null && (!((EnsureNotNull(array3).length | 0) < 1) && (GetArrayElement(array3, 0, false) | 0) === 1)) {
                const value = x + 1 | 0;
                x = value;
                return value;
              }
            }
          }
          return x - 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListSwitch() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            return a switch
            {
                [ [> 0], [1, ..]] when x % 2 == 0 => x + 1,
                [ [> 0], [1, ..]] => x * 2,
                _ => x - 3
            };
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const array6 = CreateArray(null, 2, "System.Int32[]", null);
          const array5 = CreateArray(Int32Array, 1, "System.Int32", null);
          array5[0] = x;
          SetArrayElement(array6, 0, array5, false);
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = 1;
          array4[1] = 2;
          SetArrayElement(array6, 1, array4, false);
          const array = array6;
          if ((array ?? null) !== null && (array.length | 0) === 2) {
            const array2 = GetArrayElement(array, 0, false);
            if ((array2 ?? null) !== null && ((EnsureNotNull(array2).length | 0) === 1 && !((GetArrayElement(array2, 0, false) | 0) <= 0))) {
              const array3 = GetArrayElement(array, 1, false);
              if ((array3 ?? null) !== null && (!((EnsureNotNull(array3).length | 0) < 1) && (GetArrayElement(array3, 0, false) | 0) === 1)) {
                return RemainderInt32(x, 2) ? Math.imul(x, 2) : x + 1 | 0;
              }
            }
          }
          return x - 3 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedListWhen() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[x], [1, 2]];
            switch (a)
            {
                case [ [> 0], [1, ..]] when ++x > 1:
                    return x;
                default:
                    return -x;
            }
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const array6 = CreateArray(null, 2, "System.Int32[]", null);
          const array5 = CreateArray(Int32Array, 1, "System.Int32", null);
          array5[0] = x;
          SetArrayElement(array6, 0, array5, false);
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = 1;
          array4[1] = 2;
          SetArrayElement(array6, 1, array4, false);
          const array = array6;
          if ((array ?? null) !== null && (array.length | 0) === 2) {
            const array2 = GetArrayElement(array, 0, false);
            if ((array2 ?? null) !== null && ((EnsureNotNull(array2).length | 0) === 1 && !((GetArrayElement(array2, 0, false) | 0) <= 0))) {
              const array3 = GetArrayElement(array, 1, false);
              if ((array3 ?? null) !== null && (!((EnsureNotNull(array3).length | 0) < 1) && (GetArrayElement(array3, 0, false) | 0) === 1)) {
                const value = x + 1 | 0;
                x = value;
                if (value > 1) {
                  return x;
                }
              }
            }
          }
          return -x | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
