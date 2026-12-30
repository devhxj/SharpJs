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
          return Math.imul(left, 10) + right | 0;
        }
        export function Run(x) {
          x = x | 0;
          const value3 = x;
          x = value3 + 1 | 0;
          const value = value3;
          const value2 = x;
          x = value2 + 1 | 0;
          return Pair(value2, value);
        }

        """u8,
        [-3, 0, 1, 4]);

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
          x = x | 0;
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
          x = x | 0;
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
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = x + 2 | 0;
          return Total(array);
        }
        function Total(a) {
          return (EnsureNotNull(a).length + (GetArrayElement(a, 0, false) | 0) | 0) + (GetArrayElement(a, 1, false) | 0) | 0;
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
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          return Total(x, Empty("System.Int32[]", $array$int32));
        }
        function Total(n, a) {
          return EnsureNotNull(a).length + n | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const value = array;
          Set(value);
          return value[0];
        }
        function Set(a) {
          const reference = GetArrayElementReference(a, 0, false);
          const value = reference.get();
          reference.set(value + 1 | 0);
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
          return (Math.imul(a, 100) + Math.imul(b, 10) | 0) + c | 0;
        }
        export function Run(x) {
          x = x | 0;
          const value2 = x;
          x = value2 + 1 | 0;
          const value = x + 1 | 0;
          x = value;
          return Pack(value2, value, x);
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
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          _3Cn_3EP = 0;
          static $new(n) {
            const $o = new Box;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          Read(a) {
            return Math.imul(EnsureNotNull(this)._3Cn_3EP, 10) + a | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value2 = x;
          x = value2 + 1 | 0;
          const box = Box.$new(value2);
          const value = x;
          x = value + 1 | 0;
          return Box.prototype.Read.call(box, value);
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
          return (n | 0) + 2 | 0;
        }
        export function Run(x) {
          x = x | 0;
          return Math.imul(Pick$60bad587a9873fe3(x), 10) + Pick$e1ea4b1efbe973b0(x) | 0;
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
          x = x | 0;
          return Choose(x, 2, x > 0 ? 1 : 0);
        }

        """u8,
        [-3, 0, 1, 4]);
}
