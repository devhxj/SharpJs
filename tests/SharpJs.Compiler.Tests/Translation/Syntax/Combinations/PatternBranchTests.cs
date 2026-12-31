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
          x |= 0;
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
          x |= 0;
          if (x >= 0 && x < 3) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          if (!(x >= 0 && x < 3)) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          return x >= 0 && x < 3 ? x + 1 | 0 : x - 1 | 0;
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
        export function Run(x) {
          x |= 0;
          if (x < 0 || x >= 3) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          if (x >= 0 && x < 3) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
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
          x |= 0;
          if (!(x !== 2 && (x !== 4 && x !== -1))) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          if (x !== 2 && (x !== 4 && x !== -1)) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          return x === 2 || (x === 4 || x === -1) ? x + 1 | 0 : x - 1 | 0;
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
        export function Run(x) {
          x |= 0;
          if (x !== -1 && (x !== 2 && x !== 4)) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          if (!(x !== -1 && (x !== 2 && x !== 4))) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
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
          x |= 0;
          if (x && x !== 1) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          if (!(x && x !== 1)) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          return x && x !== 1 ? x + 1 | 0 : x - 1 | 0;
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
        export function Run(x) {
          x |= 0;
          if (x >>> 0 <= 1) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          if (x >>> 0 > 1) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
          const value = x >= 0 ? x : null;
          return value === null || (value | 0) <= 0 ? x - 4 | 0 : x + 3 | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          if ((value ?? null) !== null && (value | 0) > 0) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          if (!((value ?? null) !== null && (value | 0) > 0)) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          return value !== null && (value | 0) > 0 ? x + 1 | 0 : x - 1 | 0;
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
        export function Run(x) {
          x |= 0;
          const value = x >= 0 ? x : null;
          if (value === null || (value | 0) <= 0) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          if ((value ?? null) !== null && (value | 0) > 0) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
          return (x >= 0 ? x : null) !== null ? x - 4 | 0 : x + 3 | 0;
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
          x |= 0;
          if (((x >= 0 ? x : null) ?? null) === null) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          if (((x >= 0 ? x : null) ?? null) !== null) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          return (x >= 0 ? x : null) === null ? x + 1 | 0 : x - 1 | 0;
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
        export function Run(x) {
          x |= 0;
          if ((x >= 0 ? x : null) !== null) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          if (((x >= 0 ? x : null) ?? null) === null) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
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
          x |= 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          if (IsInstance(value, "System.Int32") !== null && (UnboxAny(value, "System.Int32", true) | 0) > 0) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          if (!(IsInstance(value, "System.Int32") !== null && (UnboxAny(value, "System.Int32", true) | 0) > 0)) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          return IsInstance(value, "System.Int32") !== null && (UnboxAny(value, "System.Int32", true) | 0) > 0 ? x + 1 | 0 : x - 1 | 0;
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
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          if (IsInstance(value, "System.Int32") === null || (UnboxAny(value, "System.Int32", true) | 0) <= 0) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : null;
          if (IsInstance(value, "System.Int32") !== null && (UnboxAny(value, "System.Int32", true) | 0) > 0) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
          let text;
          let merged;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          return string === null || !(text = string, 1) || (_108a0cebdc4430d6(text) | 0) <= 0 ? x - 4 | 0 : x + 3 | 0;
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
          x |= 0;
          let text;
          let merged;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          if (string !== null && (text = string, 1) && (_108a0cebdc4430d6(text) | 0) > 0) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          let text;
          let merged;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          if (string === null || !(text = string, 1) || (_108a0cebdc4430d6(text) | 0) <= 0) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          let text;
          let merged;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          return string !== null && (text = string, 1) && (_108a0cebdc4430d6(text) | 0) > 0 ? x + 1 | 0 : x - 1 | 0;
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
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let text;
          let merged;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          if (string === null || !(text = string, 1) || (_108a0cebdc4430d6(text) | 0) <= 0) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          let text;
          let merged;
          if (x >= 0) {
            merged = x ? "hi" : "";
          } else {
            merged = null;
          }
          const string = IsInstance(merged, "System.String");
          if (string !== null && (text = string, 1) && (_108a0cebdc4430d6(text) | 0) > 0) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
          return IsInstance(x >= 0 ? Box("System.Int32", x, true) : "a", "System.String") === null ? x + 3 | 0 : x - 4 | 0;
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
          x |= 0;
          if (IsInstance(x >= 0 ? Box("System.Int32", x, true) : "a", "System.String") === null) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          if (IsInstance(x >= 0 ? Box("System.Int32", x, true) : "a", "System.String") !== null) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          return IsInstance(x >= 0 ? Box("System.Int32", x, true) : "a", "System.String") === null ? x + 1 | 0 : x - 1 | 0;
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
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          if (IsInstance(x >= 0 ? Box("System.Int32", x, true) : "a", "System.String") !== null) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          if (IsInstance(x >= 0 ? Box("System.Int32", x, true) : "a", "System.String") === null) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x;
          const value = x + 1 | 0;
          if (value2 >= 0 && value < 4) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          let value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          if (!((TupleGet(value, 1) | 0) >= 0 && (TupleGet(value, 2) | 0) < 4)) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          let value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          return (TupleGet(value, 1) | 0) >= 0 && (TupleGet(value, 2) | 0) < 4 ? x + 1 | 0 : x - 1 | 0;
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
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          let value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
          if ((TupleGet(value, 1) | 0) < 0 || (TupleGet(value, 2) | 0) >= 4) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x;
          const value = x + 1 | 0;
          if (value2 >= 0 && value < 4) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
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
          x |= 0;
          const value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          if ((TupleGet(value, 1) | 0) === 1 && (TupleGet(value, 2) | 0) > 0) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          let value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          if (!((TupleGet(value, 1) | 0) === 1 && (TupleGet(value, 2) | 0) > 0)) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          let value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          return (TupleGet(value, 1) | 0) === 1 && (TupleGet(value, 2) | 0) > 0 ? x + 1 | 0 : x - 1 | 0;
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
        import { Clone } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          let value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          if ((TupleGet(value, 1) | 0) !== 1 || (TupleGet(value, 2) | 0) <= 0) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          const value = Clone(TupleGet(TupleCreate("System.ValueTuple<System.Int32, System.ValueTuple<System.Int32, System.Int32>>", 2, [x, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x - 1 | 0])]), 2));
          if ((TupleGet(value, 1) | 0) === 1 && (TupleGet(value, 2) | 0) > 0) {
            x = x + 1 | 0;
            if (x > 1) {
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
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, x + 1);
          return array === null || (array.length !== 3 || (array[0] < 0 || (array[1] !== 2 || array[2] <= 1))) ? x - 4 | 0 : x + 3 | 0;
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
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, x + 1);
          if (array !== null && (array.length === 3 && (array[0] >= 0 && (array[1] === 2 && array[2] > 1)))) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, x + 1);
          if (!(array !== null && (array.length === 3 && (array[0] >= 0 && (array[1] === 2 && array[2] > 1))))) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, x + 1);
          return array !== null && (array.length === 3 && (array[0] >= 0 && (array[1] === 2 && array[2] > 1))) ? x + 1 | 0 : x - 1 | 0;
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
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, x + 1);
          if (array === null || (array.length !== 3 || (array[0] < 0 || (array[1] !== 2 || array[2] <= 1)))) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, x + 1);
          if (array !== null && (array.length === 3 && (array[0] >= 0 && (array[1] === 2 && array[2] > 1)))) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
          const array = x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [1, x, 2]) : Empty("System.Int32[]", $array$int32);
          if ((array ?? null) !== null) {
            const value = array.length;
            if (value >= 2 && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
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
          x |= 0;
          const array = x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [1, x, 2]) : Empty("System.Int32[]", $array$int32);
          if ((array ?? null) !== null) {
            const value = array.length;
            if (value >= 2 && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
              x = x + 1 | 0;
              if (x > 1) {
                return x;
              }
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          $join0: {
            const array = x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [1, x, 2]) : Empty("System.Int32[]", $array$int32);
            if ((array ?? null) !== null) {
              const value = EnsureNotNull(array).length;
              if (value >= 2 && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
                break $join0;
              }
            }
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          const array = x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [1, x, 2]) : Empty("System.Int32[]", $array$int32);
          if ((array ?? null) !== null) {
            const value = array.length;
            if (value >= 2 && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
              return x + 1 | 0;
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

        export function Run(x) {
          x |= 0;
          const array = x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [1, x, 2]) : Empty("System.Int32[]", $array$int32);
          if ((array ?? null) !== null) {
            const value = array.length;
            if (value >= 2 && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
              return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          const array = x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [1, x, 2]) : Empty("System.Int32[]", $array$int32);
          if ((array ?? null) !== null) {
            const value = array.length;
            if (value >= 2 && ((GetArrayElement(array, 0, false) | 0) === 1 && (GetArrayElement(array, value - 1 | 0, false) | 0) === 2)) {
              x = x + 1 | 0;
              if (x > 1) {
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
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? CreateArray(Int32Array, 1, "System.Int32", [x]) : Empty("System.Int32[]", $array$int32);
          } else {
            merged = null;
          }
          const array = merged;
          return (array ?? null) === null || array.length !== 1 ? x - 4 | 0 : x + 3 | 0;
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
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? CreateArray(Int32Array, 1, "System.Int32", [x]) : Empty("System.Int32[]", $array$int32);
          } else {
            merged = null;
          }
          const array = merged;
          if ((array ?? null) !== null && array.length === 1) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? CreateArray(Int32Array, 1, "System.Int32", [x]) : Empty("System.Int32[]", $array$int32);
          } else {
            merged = null;
          }
          const array = merged;
          if (!((array ?? null) !== null && array.length === 1)) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? CreateArray(Int32Array, 1, "System.Int32", [x]) : Empty("System.Int32[]", $array$int32);
          } else {
            merged = null;
          }
          const array = merged;
          return (array ?? null) !== null && array.length === 1 ? x + 1 | 0 : x - 1 | 0;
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

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? CreateArray(Int32Array, 1, "System.Int32", [x]) : Empty("System.Int32[]", $array$int32);
          } else {
            merged = null;
          }
          const array = merged;
          if ((array ?? null) === null || array.length !== 1) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? CreateArray(Int32Array, 1, "System.Int32", [x]) : Empty("System.Int32[]", $array$int32);
          } else {
            merged = null;
          }
          const array = merged;
          if ((array ?? null) !== null && array.length === 1) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
          let flag;
          $join0: {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value, x);
            Add(value, 2);
            if ((value ?? null) !== null && (Count(value) | 0) >= 1 && (GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
              flag = 1;
              break $join0;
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
          x |= 0;
          let flag;
          $join0: {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value, x);
            Add(value, 2);
            if ((value ?? null) !== null && (Count(value) | 0) >= 1 && (GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
              flag = 1;
              break $join0;
            }
            flag = 0;
          }
          if (flag) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          let flag;
          $join0: {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value, x);
            Add(value, 2);
            if ((value ?? null) !== null && (Count(value) | 0) >= 1 && (GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
              flag = 1;
              break $join0;
            }
            flag = 0;
          }
          if (!flag) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          let flag;
          $join0: {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            Add(value, x);
            Add(value, 2);
            if ((value ?? null) !== null && (Count(value) | 0) >= 1 && (GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
              flag = 1;
              break $join0;
            }
            flag = 0;
          }
          return flag ? x + 1 | 0 : x - 1 | 0;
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

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value, x);
          Add(value, 2);
          if ((value ?? null) !== null && (Count(value) | 0) >= 1 && (GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
            return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value, x);
          Add(value, 2);
          if ((value ?? null) !== null && (Count(value) | 0) >= 1 && (GetItem(value, 0) - 1 | 0) >>> 0 <= 1) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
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
        }

        export function Run(x) {
          x |= 0;
          let flag;
          let c;
          $join0: {
            if (x >= 0) {
              const c2 = new C;
              c2.N = x;
              c = c2;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null && (EnsureNotNull(value).N - 1 | 0) >>> 0 <= 1) {
              flag = 1;
              break $join0;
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
        }

        export function Run(x) {
          x |= 0;
          let flag;
          let c;
          $join0: {
            if (x >= 0) {
              const c2 = new C;
              c2.N = x;
              c = c2;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null && (EnsureNotNull(value).N - 1 | 0) >>> 0 <= 1) {
              flag = 1;
              break $join0;
            }
            flag = 0;
          }
          if (flag) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
        }

        export function Run(x) {
          x |= 0;
          let flag;
          let c;
          $join0: {
            if (x >= 0) {
              const c2 = new C;
              c2.N = x;
              c = c2;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null && (EnsureNotNull(value).N - 1 | 0) >>> 0 <= 1) {
              flag = 1;
              break $join0;
            }
            flag = 0;
          }
          if (!flag) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
        }

        export function Run(x) {
          x |= 0;
          let flag;
          let c;
          $join0: {
            if (x >= 0) {
              const c2 = new C;
              c2.N = x;
              c = c2;
            } else {
              c = null;
            }
            const value = c;
            if ((value ?? null) !== null && (EnsureNotNull(value).N - 1 | 0) >>> 0 <= 1) {
              flag = 1;
              break $join0;
            }
            flag = 0;
          }
          return flag ? x + 1 | 0 : x - 1 | 0;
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

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          let c;
          if (x >= 0) {
            const c2 = new C;
            c2.N = x;
            c = c2;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null && (value.N - 1 | 0) >>> 0 <= 1) {
            return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
        }

        export function Run(x) {
          x |= 0;
          let c;
          if (x >= 0) {
            const c2 = new C;
            c2.N = x;
            c = c2;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null && (value.N - 1 | 0) >>> 0 <= 1) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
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
        }

        export function Run(x) {
          x |= 0;
          let c;
          if (x >= 0) {
            c = new C;
            EnsureNotNull(c).S = x ? "a" : null;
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
        }

        export function Run(x) {
          x |= 0;
          let c;
          if (x >= 0) {
            c = new C;
            EnsureNotNull(c).S = x ? "a" : null;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            const s = value.S;
            if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
              x = x + 1 | 0;
              if (x > 1) {
                return x;
              }
            }
          }
          return x * 2 | 0;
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
        }

        export function Run(x) {
          x |= 0;
          let c;
          $join0: {
            if (x >= 0) {
              c = new C;
              EnsureNotNull(c).S = x ? "a" : null;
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
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
        }

        export function Run(x) {
          x |= 0;
          let c;
          if (x >= 0) {
            c = new C;
            EnsureNotNull(c).S = x ? "a" : null;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            const s = value.S;
            if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
              return x + 1 | 0;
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          S = null;
        }

        export function Run(x) {
          x |= 0;
          let c;
          if (x >= 0) {
            c = new C;
            EnsureNotNull(c).S = x ? "a" : null;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            const s = value.S;
            if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
              return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
        }

        export function Run(x) {
          x |= 0;
          let c;
          if (x >= 0) {
            c = new C;
            EnsureNotNull(c).S = x ? "a" : null;
          } else {
            c = null;
          }
          const value = c;
          if ((value ?? null) !== null) {
            const s = value.S;
            if ((s ?? null) !== null && (_108a0cebdc4430d6(s) | 0) === 1) {
              x = x + 1 | 0;
              if (x > 1) {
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
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor(Left, Right) {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          $backing$Left = 0;
          $backing$Right = 0;
          get_Left() {
            return this.$backing$Left;
          }
          get_Right() {
            return this.$backing$Right;
          }
          Deconstruct(Left, Right) {
            Left.set(this.get_Left() | 0);
            Right.set(this.get_Right() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value2;
          let value3;
          const value = x >= 0 ? new C(x, 2) : null;
          if (value !== null) {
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
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor(Left, Right) {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          $backing$Left = 0;
          $backing$Right = 0;
          get_Left() {
            return this.$backing$Left;
          }
          get_Right() {
            return this.$backing$Right;
          }
          Deconstruct(Left, Right) {
            Left.set(this.get_Left() | 0);
            Right.set(this.get_Right() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value2;
          let value3;
          const value = x >= 0 ? new C(x, 2) : null;
          if (value !== null) {
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v | 0;
            });
            const reference = CreateReference(() => value3, $v => {
              value3 = $v | 0;
            });
            value.Deconstruct(reference2, reference);
            if ((value2 | 0) > 0 && (value3 | 0) === 2) {
              x = x + 1 | 0;
              if (x > 1) {
                return x;
              }
            }
          }
          return x * 2 | 0;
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
          constructor(Left, Right) {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          $backing$Left = 0;
          $backing$Right = 0;
          get_Left() {
            return this.$backing$Left;
          }
          get_Right() {
            return this.$backing$Right;
          }
          Deconstruct(Left, Right) {
            Left.set(this.get_Left() | 0);
            Right.set(this.get_Right() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value2;
          let value3;
          $join0: {
            const value = x >= 0 ? new C(x, 2) : null;
            if (value !== null) {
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
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor(Left, Right) {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          $backing$Left = 0;
          $backing$Right = 0;
          get_Left() {
            return this.$backing$Left;
          }
          get_Right() {
            return this.$backing$Right;
          }
          Deconstruct(Left, Right) {
            Left.set(this.get_Left() | 0);
            Right.set(this.get_Right() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value2;
          let value3;
          const value = x >= 0 ? new C(x, 2) : null;
          if (value !== null) {
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v | 0;
            });
            const reference = CreateReference(() => value3, $v => {
              value3 = $v | 0;
            });
            value.Deconstruct(reference2, reference);
            if ((value2 | 0) > 0 && (value3 | 0) === 2) {
              return x + 1 | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor(Left, Right) {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          $backing$Left = 0;
          $backing$Right = 0;
          get_Left() {
            return this.$backing$Left;
          }
          get_Right() {
            return this.$backing$Right;
          }
          Deconstruct(Left, Right) {
            Left.set(this.get_Left() | 0);
            Right.set(this.get_Right() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value2;
          let value3;
          const value = x >= 0 ? new C(x, 2) : null;
          if (value !== null) {
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v | 0;
            });
            const reference = CreateReference(() => value3, $v => {
              value3 = $v | 0;
            });
            value.Deconstruct(reference2, reference);
            if ((value2 | 0) > 0 && (value3 | 0) === 2) {
              return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor(Left, Right) {
            RegisterType(this, ["Probe/C", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
            this.$backing$Left = Left | 0;
            this.$backing$Right = Right | 0;
          }
          $backing$Left = 0;
          $backing$Right = 0;
          get_Left() {
            return this.$backing$Left;
          }
          get_Right() {
            return this.$backing$Right;
          }
          Deconstruct(Left, Right) {
            Left.set(this.get_Left() | 0);
            Right.set(this.get_Right() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          let value2;
          let value3;
          const value = x >= 0 ? new C(x, 2) : null;
          if (value !== null) {
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v | 0;
            });
            const reference = CreateReference(() => value3, $v => {
              value3 = $v | 0;
            });
            value.Deconstruct(reference2, reference);
            if ((value2 | 0) > 0 && (value3 | 0) === 2) {
              x = x + 1 | 0;
              if (x > 1) {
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
          x |= 0;
          return x !== 1 && x !== 2 ? x - 4 | 0 : x + 3 | 0;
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
          x |= 0;
          const value = x;
          if (!(value !== 1 && value !== 2)) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          const value = x;
          if (value !== 1 && value !== 2) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          return x === 1 || x === 2 ? x + 1 | 0 : x - 1 | 0;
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
        export function Run(x) {
          x |= 0;
          if ((x - 1 | 0) >>> 0 > 1) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          if ((x - 1 | 0) >>> 0 <= 1) {
            x = x + 1 | 0;
            if (x > 1) {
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
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          return (text ?? null) === null || ((text.length | 0) < 1 || (_c1eba4adc0194ef4(text, 0) | 0) !== 97) ? x - 4 | 0 : x + 3 | 0;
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
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          if ((text ?? null) !== null && ((text.length | 0) >= 1 && (_c1eba4adc0194ef4(text, 0) | 0) === 97)) {
            x = x + 1 | 0;
            if (x > 1) {
              return x;
            }
          }
          return x * 2 | 0;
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
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          if (!((text ?? null) !== null && ((text.length | 0) >= 1 && (_c1eba4adc0194ef4(text, 0) | 0) === 97))) {
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          return (text ?? null) !== null && ((text.length | 0) >= 1 && (_c1eba4adc0194ef4(text, 0) | 0) === 97) ? x + 1 | 0 : x - 1 | 0;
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
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          if ((text ?? null) === null || ((text.length | 0) < 1 || (_c1eba4adc0194ef4(text, 0) | 0) !== 97)) {
            return x - 3 | 0;
          }
          return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ab" : "";
          } else {
            merged = null;
          }
          const text = merged;
          if ((text ?? null) !== null && ((text.length | 0) >= 1 && (_c1eba4adc0194ef4(text, 0) | 0) === 97)) {
            x = x + 1 | 0;
            if (x > 1) {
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
          x |= 0;
          const array3 = CreateArray(null, 2, "System.Int32[]", null);
          SetArrayElement(array3, 0, CreateArray(Int32Array, 1, "System.Int32", [x]), false);
          SetArrayElement(array3, 1, CreateArray(Int32Array, 2, "System.Int32", [1, 2]), false);
          if (array3 !== null && array3.length === 2) {
            const array = GetArrayElement(array3, 0, false);
            if ((array ?? null) !== null && (EnsureNotNull(array).length === 1 && (GetArrayElement(array, 0, false) | 0) > 0)) {
              const array2 = GetArrayElement(array3, 1, false);
              if ((array2 ?? null) !== null && (EnsureNotNull(array2).length >= 1 && (GetArrayElement(array2, 0, false) | 0) === 1)) {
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
          x |= 0;
          const array3 = CreateArray(null, 2, "System.Int32[]", null);
          SetArrayElement(array3, 0, CreateArray(Int32Array, 1, "System.Int32", [x]), false);
          SetArrayElement(array3, 1, CreateArray(Int32Array, 2, "System.Int32", [1, 2]), false);
          if (array3 !== null && array3.length === 2) {
            const array = GetArrayElement(array3, 0, false);
            if ((array ?? null) !== null && (EnsureNotNull(array).length === 1 && (GetArrayElement(array, 0, false) | 0) > 0)) {
              const array2 = GetArrayElement(array3, 1, false);
              if ((array2 ?? null) !== null && (EnsureNotNull(array2).length >= 1 && (GetArrayElement(array2, 0, false) | 0) === 1)) {
                x = x + 1 | 0;
                if (x > 1) {
                  return x;
                }
              }
            }
          }
          return x * 2 | 0;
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
          x |= 0;
          $join0: {
            const array3 = CreateArray(null, 2, "System.Int32[]", null);
            SetArrayElement(array3, 0, CreateArray(Int32Array, 1, "System.Int32", [x]), false);
            SetArrayElement(array3, 1, CreateArray(Int32Array, 2, "System.Int32", [1, 2]), false);
            if (array3 !== null && array3.length === 2) {
              const array = GetArrayElement(array3, 0, false);
              if ((array ?? null) !== null && (EnsureNotNull(array).length === 1 && (GetArrayElement(array, 0, false) | 0) > 0)) {
                const array2 = GetArrayElement(array3, 1, false);
                if ((array2 ?? null) !== null && (EnsureNotNull(array2).length >= 1 && (GetArrayElement(array2, 0, false) | 0) === 1)) {
                  break $join0;
                }
              }
            }
            x = x + 1 | 0;
            if (x <= 1) {
              return x * 2 | 0;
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
          x |= 0;
          const array3 = CreateArray(null, 2, "System.Int32[]", null);
          SetArrayElement(array3, 0, CreateArray(Int32Array, 1, "System.Int32", [x]), false);
          SetArrayElement(array3, 1, CreateArray(Int32Array, 2, "System.Int32", [1, 2]), false);
          if (array3 !== null && array3.length === 2) {
            const array = GetArrayElement(array3, 0, false);
            if ((array ?? null) !== null && (EnsureNotNull(array).length === 1 && (GetArrayElement(array, 0, false) | 0) > 0)) {
              const array2 = GetArrayElement(array3, 1, false);
              if ((array2 ?? null) !== null && (EnsureNotNull(array2).length >= 1 && (GetArrayElement(array2, 0, false) | 0) === 1)) {
                return x + 1 | 0;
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const array3 = CreateArray(null, 2, "System.Int32[]", null);
          SetArrayElement(array3, 0, CreateArray(Int32Array, 1, "System.Int32", [x]), false);
          SetArrayElement(array3, 1, CreateArray(Int32Array, 2, "System.Int32", [1, 2]), false);
          if (array3 !== null && array3.length === 2) {
            const array = GetArrayElement(array3, 0, false);
            if ((array ?? null) !== null && (EnsureNotNull(array).length === 1 && (GetArrayElement(array, 0, false) | 0) > 0)) {
              const array2 = GetArrayElement(array3, 1, false);
              if ((array2 ?? null) !== null && (EnsureNotNull(array2).length >= 1 && (GetArrayElement(array2, 0, false) | 0) === 1)) {
                return x % 2 | 0 ? x * 2 | 0 : x + 1 | 0;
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
          x |= 0;
          const array3 = CreateArray(null, 2, "System.Int32[]", null);
          SetArrayElement(array3, 0, CreateArray(Int32Array, 1, "System.Int32", [x]), false);
          SetArrayElement(array3, 1, CreateArray(Int32Array, 2, "System.Int32", [1, 2]), false);
          if (array3 !== null && array3.length === 2) {
            const array = GetArrayElement(array3, 0, false);
            if ((array ?? null) !== null && (EnsureNotNull(array).length === 1 && (GetArrayElement(array, 0, false) | 0) > 0)) {
              const array2 = GetArrayElement(array3, 1, false);
              if ((array2 ?? null) !== null && (EnsureNotNull(array2).length >= 1 && (GetArrayElement(array2, 0, false) | 0) === 1)) {
                x = x + 1 | 0;
                if (x > 1) {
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
