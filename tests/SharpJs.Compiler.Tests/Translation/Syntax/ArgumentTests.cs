using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ArgumentTests : SyntaxTest
{
    [Fact]
    public Task NamedReordering() => Check(
        """
        static int Pair(int left, int right) => left * 10 + right;

        public static int Run(int x) => Pair(right: x++, left: x++);
        """,
        """
        function Pair(left, right) {
          return left * 10 + right | 0;
        }
        export function Run(x) {
          x |= 0;
          return Pair(x + 1 | 0, x);
        }

        """u8,
        [int.MinValue, -3, 0, 1, 4, int.MaxValue - 1, int.MaxValue]);

    [Fact]
    public Task OptionalDefault() => Check(
        """
        static int Add(int a, int b = 7) => a + b;

        public static int Run(int x) => Add(x);
        """,
        """
        function Add(a, b) {
          return a + b | 0;
        }
        export function Run(x) {
          x |= 0;
          return Add(x, 7);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SkipOptionalByName() => Check(
        """
        static int Sum(int a, int b = 3, int c = 5) => a + b * c;

        public static int Run(int x) => Sum(x, c: x + 1);
        """,
        """
        export function Run(x) {
          x |= 0;
          return Sum(x, 3, x + 1 | 0);
        }
        function Sum(a, b, c) {
          return a + Math.imul(b, c) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ExpandedParams() => Check(
        """
        static int Total(params int[] a) => a.Length + a[0] + a[1];

        public static int Run(int x) => Total(x, x + 2);
        """,
        """
        export function Run(x) {
          x |= 0;
          return Total(Int32Array.of(x, x + 2));
        }
        function Total(a) {
          return a.length + a[0] + a[1] | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task EmptyParams() => Check(
        """
        static int Total(int n, params int[] a) => a.Length + n;

        public static int Run(int x) => Total(x);
        """,
        """
        export function Run(x) {
          x |= 0;
          return Total(x, new Int32Array(0));
        }
        function Total(n, a) {
          return a.length + n | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ExplicitParamsArray() => Check(
        """
        static void Set(params int[] a) => a[0]++;

        public static int Run(int x)
        {
            int[] a = [x];
            Set(a);
            return a[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x);
          Set(array);
          return array[0];
        }
        function Set(a) {
          a[0]++;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ArgumentOrder() => Check(
        """
        static int Pack(int a, int b, int c) => a * 100 + b * 10 + c;

        public static int Run(int x) => Pack(x++, ++x, x);
        """,
        """
        function Pack(a, b, c) {
          return a * 100 + b * 10 + c | 0;
        }
        export function Run(x) {
          x |= 0;
          const value = x + 2 | 0;
          return Pack(x, value, value);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ReceiverBeforeArgument() => Check(
        """
        sealed class Box(int n)
        {
            public int Read(int a) => n * 10 + a;
        }

        public static int Run(int x) => new Box(x++).Read(x++);
        """,
        """
        class Box {
          constructor(n) {
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          Read(a) {
            return this._3Cn_3EP * 10 + a | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          return new Box(x).Read(x + 1 | 0);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task OverloadResolution() => Check(
        """
        static int Pick(int n) => n + 1;

        static int Pick(long n) => (int)n + 2;

        public static int Run(int x) => Pick(x) * 10 + Pick((long)x);
        """,
        """
        function Pick$60bad587a9873fe3(n) {
          return n + 1 | 0;
        }
        function Pick$e1ea4b1efbe973b0(n) {
          return Number(BigInt.asIntN(32, n)) + 2 | 0;
        }
        export function Run(x) {
          x |= 0;
          return Pick$60bad587a9873fe3(x) * 10 + Pick$e1ea4b1efbe973b0(BigInt(x)) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task GenericInference() => Check(
        """
        static T Choose<T>(T a, T b, bool first) => first ? a : b;

        public static int Run(int x) => Choose(x, 2, x > 0);
        """,
        """
        function Choose(a, b, first) {
          return first ? a : b;
        }
        export function Run(x) {
          x |= 0;
          return Choose(x, 2, x > 0 ? 1 : 0);
        }

        """u8,
        [-3, 0, 1, 4]);
}
