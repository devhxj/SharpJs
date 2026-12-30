using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class SwitchTests : SyntaxTest
{
    [Fact]
    public Task DenseCases() => Check(
        """
        public static int Run(int x)
        {
            switch (x)
            {
                case -1:
                    return 9;
                case 0:
                    return 7;
                case 1:
                    return 5;
                case 2:
                    return 3;
                case 3:
                    return 1;
                default:
                    return x;
            }
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          switch (x) {
            case -1:
              return 9;
            case 0:
              return 7;
            case 1:
              return 5;
            case 2:
              return 3;
            case 3:
              return 1;
            default:
              return x;
          }
        }

        """u8,
        [-2, -1, 0, 1, 2, 3, 4]);

    [Fact]
    public Task SparseCases() => Check(
        """
        public static int Run(int x) => x switch
        {
            -100 => 2,
            0 => 4,
            300 => 8,
            9999 => 16,
            _ => -1
        };
        """,
        """
        export function Run(x) {
          x = x | 0;
          switch (x) {
            case -100:
              return 2;
            case 0:
              return 4;
            case 300:
              return 8;
            case 9999:
              return 16;
            default:
              return -1;
          }
        }

        """u8,
        [-100, 0, 1, 300, 9999]);

    [Fact]
    public Task SharedLabels() => Check(
        """
        public static int Run(int x)
        {
            switch (x)
            {
                case -3:
                case 4:
                    return 1;
                case 0:
                case 1:
                    return 2;
                default:
                    return 3;
            }
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          switch (x) {
            case -3:
            case 4:
              return 1;
            case 0:
            case 1:
              return 2;
            default:
              return 3;
          }
        }

        """u8,
        [-3, 0, 1, 2, 4]);

    [Fact]
    public Task BreakMergesValues() => Check(
        """
        public static int Run(int x)
        {
            int n = x;
            switch (x)
            {
                case 0:
                    n += 2;
                    break;
                case 1:
                    n *= 4;
                    break;
                default:
                    n--;
                    break;
            }

            return n * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          const value = x;
          switch (x) {
            case 0:
              result = value + 2 | 0;
              break;
            case 1:
              result = Math.imul(value, 4);
              break;
            default:
              result = value - 1 | 0;
              break;
          }
          return Math.imul(result, 2);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task GotoCaseAndDefault() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            switch (x)
            {
                case 0:
                    n++;
                    goto case 1;
                case 1:
                    n += 2;
                    goto default;
                default:
                    n += 4;
                    break;
            }

            return n;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total;
          $join0: {
            total = 0;
            if (x) {
              if (x !== 1) {
                break $join0;
              }
            } else {
              total = total + 1 | 0;
            }
            total = total + 2 | 0;
          }
          return total + 4 | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ContinueOuterLoop() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            for (int i = 0; i < x; i++)
            {
                switch (i)
                {
                    case 0:
                        continue;
                    case 2:
                        n += 3;
                        break;
                }

                n++;
            }

            return n;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            if (i) {
              if (i === 2) {
                total = total + 3 | 0;
              }
              total = total + 1 | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StringWithNull() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? null : x == 0 ? "" : x == 1 ? "one" : "two";
            return s switch
            {
                null => 1,
                "" => 2,
                "one" => 3,
                _ => 4
            };
        }
        """,
        """
        import { _108a0cebdc4430d6, _9b73fcd16f4f84ce } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            switch (x) {
              case 1:
                merged = "one";
                break;
              case 0:
                merged = "";
                break;
              default:
                merged = "two";
                break;
            }
          } else {
            merged = null;
          }
          const text = merged;
          if ((text ?? null) === null) {
            return 1;
          }
          if ((text ?? null) !== null && !_108a0cebdc4430d6(text)) {
            return 2;
          }
          return _9b73fcd16f4f84ce(text, "one") ? 3 : 4;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EnumLabels() => Check(
        """
        enum Mode
        {
            None,
            Slow,
            Fast = 4
        }

        public static int Run(int x) => (Mode)x switch
        {
            Mode.None => 2,
            Mode.Slow => 3,
            Mode.Fast => 4,
            _ => -1
        };
        """,
        """
        export function Run(x) {
          x = x | 0;
          switch (x) {
            case 0:
              return 2;
            case 1:
              return 3;
            case 4:
              return 4;
            default:
              return -1;
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NullableSwitch() => Check(
        """
        public static int Run(int x)
        {
            int? n = x < 0 ? null : x;
            return n switch
            {
                null => 9,
                0 => 3,
                _ => n.Value
            };
        }
        """,
        """
        import { NullableValue } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let value = x >= 0 ? x : null;
          if ((value ?? null) === null) {
            return 9;
          }
          return value ?? 0 ? NullableValue(value) : 3;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task WhenGuardWrites() => Check(
        """
        public static int Run(int x)
        {
            int n = 0;
            return x switch
            {
                > 0 when ++n == x => 10 + n,
                > 0 => 20 + n,
                _ => n
            };
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = 0;
          if (x <= 0) {
            return value;
          }
          const value3 = value + 1 | 0;
          const value2 = value3;
          return value3 === x ? 10 + value2 | 0 : 20 + value2 | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task GoverningValueEvaluatedOnce() => Check(
        """
        public static int Run(int x)
        {
            int n = x++ switch
            {
                0 => 1,
                1 => 2,
                _ => 3
            };
            return n * 10 + x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result;
          const value = x;
          x = value + 1 | 0;
          switch (value | 0) {
            case 0:
              result = 1;
              break;
            case 1:
              result = 2;
              break;
            default:
              result = 3;
              break;
          }
          return Math.imul(result, 10) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
