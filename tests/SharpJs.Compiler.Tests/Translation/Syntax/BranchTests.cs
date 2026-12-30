using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class BranchTests : SyntaxTest
{
    [Fact]
    public Task IfWithoutElse() => Check(
        """
        public static int Run(int x)
        {
            if (x < 0)
                x = -x;
            return x + 1;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          if (!(x >= 0)) {
            x = -x | 0;
          }
          return x + 1 | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task IfElse() => Check(
        """
        public static int Run(int x)
        {
            int y;
            if (x == 0)
                y = 5;
            else
                y = 10 / x;
            return y - 1;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return (x ? DivideInt32(10, x) : 5) - 1 | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ElseIfChain() => Check(
        """
        public static int Run(int x)
        {
            if (x < 0)
                return -1;
            else if (x == 0)
                return 0;
            else if (x == 1)
                return 1;
            else
                return 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          if (x < 0) {
            return -1;
          }
          switch (x) {
            case 0:
              return 0;
            case 1:
              return 1;
            default:
              return 2;
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedIfWithDanglingElse() => Check(
        """
        public static int Run(int x)
        {
            int y = 0;
            if (x > 0)
                if (x == 1)
                    y = 1;
                else
                    y = 2;
            return y;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = 0;
          if (!(x <= 0)) {
            result = x === 1 ? 1 : 2;
          }
          return result;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task GuardedReturn() => Check(
        """
        public static int Run(int x)
        {
            if (x == 0)
                return 42;
            return 12 / x;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return x ? DivideInt32(12, x) : 42;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task GotoForward() => Check(
        """
        public static int Run(int x)
        {
            int n = 2;
            if (x < 0)
                goto Done;
            n += x;
            Done:
                return n * 2;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let total = 2;
          if (!(x < 0)) {
            total = total + x | 0;
          }
          return Math.imul(total, 2);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task GotoBackward() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            Again:
                sum += x;
            if (--x > 0)
                goto Again;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          do {
            total = total + x | 0;
            value = x - 1 | 0;
            x = value;
          } while ((value | 0) > 0);
          return total;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RefConditional() => Check(
        """
        public static int Run(int x)
        {
            int a = 2, b = 3;
            ref int n = ref (x < 0 ? ref a : ref b);
            n += x;
            return a * 10 + b;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = 2;
          let value2 = 3;
          const reference = x >= 0 ? CreateReference(() => value2, $v => {
            value2 = $v | 0;
          }) : CreateReference(() => value, $v => {
            value = $v | 0;
          });
          const value3 = reference.get();
          reference.set(value3 + x | 0);
          return Math.imul(value, 10) + value2 | 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
