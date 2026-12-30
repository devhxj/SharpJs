using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class DeclarationTests : SyntaxTest
{
    [Fact]
    public Task ExplicitLocals() => Check(
        """
        public static int Run(int x)
        {
            int a = x, b = a + 2;
            return a * b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x, x + 2 | 0);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task InferredType() => Check(
        """
        public static int Run(int x)
        {
            var next = x + 1;
            var square = next * next;
            return square - x;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x + 1 | 0;
          return Math.imul(value, value) - x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConstAndDefault() => Check(
        """
        public static int Run(int x)
        {
            const int mask = 0b1010_1100;
            int fallback = default;
            return x < 0 ? fallback : x ^ mask;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = 0;
          return x >= 0 ? x ^ 172 : value;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SiblingScopes() => Check(
        """
        public static int Run(int x)
        {
            int result;
            {
                int delta = x + 1;
                result = delta * 2;
            }

            {
                int delta = x - 1;
                result -= delta;
            }

            return result;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x + 1 | 0, 2) - (x - 1 | 0) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task DiscardEvaluatesCall() => Check(
        """
        static int Tick(ref int n) => n++;

        public static int Run(int x)
        {
            _ = Tick(ref x);
            return x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          Tick(CreateReference(() => x, $v => {
            x = $v | 0;
          }));
          return x;
        }
        function Tick(n) {
          const reference = n;
          const value = reference.get();
          reference.set(value + 1 | 0);
          return value;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EscapedIdentifier() => Check(
        """
        public static int Run(int x)
        {
            int @class = x + 1;
            int @default = x - 1;
            return @class * @default;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x + 1 | 0, x - 1 | 0);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NameOfMember() => Check(
        """
        public static string Run(int x) => x == 0 ? nameof(Run) : nameof(x);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x ? "x" : "Run";
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task StaticFieldInitializer() => Check(
        """
        static int current = 2;

        public static int Run(int x) => current += x;
        """,
        """
        import { CreateTypeInitializationError } from "./bcl/ExceptionModule.js";

        let current = 0;
        (() => {
          try {
            current = 2;
          } catch ($initCause) {
            throw CreateTypeInitializationError("Probe", $initCause);
          }
        })();

        export function Run(x) {
          x = x | 0;
          const value = current + x | 0;
          current = value | 0;
          return value;
        }

        """u8,
        [-3, 0, 1, 4]);
}
