using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class LocalFunctionTests : SyntaxTest
{
    [Fact]
    public Task StaticFunction() => Check(
        """
        public static int Run(int x)
        {
            static int Square(int n) => n * n;
            return Square(x) + Square(x + 1);
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Square(n) {
            return Math.imul(n, n);
          }
          return Square(x) + Square(x + 1 | 0) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ReadsCapture() => Check(
        """
        public static int Run(int x)
        {
            int Read() => x + 1;
            return Read();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Read() {
            return x + 1 | 0;
          }
          return Read();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task WritesCapture() => Check(
        """
        public static int Run(int x)
        {
            int Next() => ++x;
            return Next() * 10 + Next();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Next() {
            return x = x + 1 | 0;
          }
          return Next() * 10 + Next() | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task Recursive() => Check(
        """
        public static int Run(int x)
        {
            static int Sum(int n) => n <= 0 ? 0 : n + Sum(n - 1);
            return Sum(x);
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Sum(n) {
            return (n | 0) > 0 ? n + Sum(n - 1 | 0) | 0 : 0;
          }
          return Sum(x);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RecursiveWithCapture() => Check(
        """
        public static int Run(int x)
        {
            int Add(int n) => n == 0 ? x : Add(n - 1) + x;
            return Add(3);
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Add(n) {
            return n ? Add(n - 1 | 0) + x | 0 : x;
          }
          return Add(3);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SiblingCalls() => Check(
        """
        public static int Run(int x)
        {
            int Next() => x++;
            int Pair() => Next() * 10 + Next();
            return Pair();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Next() {
            const x2 = x;
            x = x2 + 1 | 0;
            return x2;
          }
          function Pair() {
            return Next() * 10 + Next() | 0;
          }
          return Pair();
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedFunctions() => Check(
        """
        public static int Run(int x)
        {
            int Outer(int y)
            {
                int Inner(int z) => x + y + z;
                return Inner(3);
            }

            return Outer(x + 1);
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Outer(y) {
            function Inner(z) {
              return x + y + z | 0;
            }
            return Inner(3);
          }
          return Outer(x + 1 | 0);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task GenericLocal() => Check(
        """
        public static int Run(int x)
        {
            static T Identity<T>(T n) => n;
            return Identity(x) + Identity(1);
        }
        """,
        """
        function $local$Run$Identity$0_0(n) {
          return n;
        }
        export function Run(x) {
          x |= 0;
          return $local$Run$Identity$0_0(x) + $local$Run$Identity$0_0(1) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task MutualRecursion() => Check(
        """
        public static int Run(int x)
        {
            static bool Even(int n) => n <= 0 || Odd(n - 1);
            static bool Odd(int n) => n > 0 && Even(n - 1);
            return Even(x) ? 1 : 0;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          function Even(n) {
            return ((n | 0) <= 0 || Odd(n - 1 | 0)) | 0;
          }
          function Odd(n) {
            return ((n | 0) > 0 && Even(n - 1 | 0)) | 0;
          }
          return (Even(x) | 0) !== 0 ? 1 : 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
