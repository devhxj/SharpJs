using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class BitwiseWriteTests : SyntaxTest
{
    [Fact]
    public Task LocalAnd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a &= x - 1);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x & x - 1;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalOr() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a |= 3);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x | 3;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalXor() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a ^= -4);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x ^ -4;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalShift() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a <<= x);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x << x;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalSigned() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a >>= 1);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x >> 1;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LocalLogical() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x;
            int v0 = (a >>>= 1);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = x >>> 1 | 0;
          return value * 101 + value * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldAnd() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a &= x - 1);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = a & x - 1;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldOr() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a |= 3);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = a | 3;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldXor() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a ^= -4);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = a ^ -4;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldShift() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a <<= x);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = a << x;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldSigned() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a >>= 1);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = a >> 1;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StaticFieldLogical() => Check(
        """
        static int a;

        public static int Run(int x)
        {
            int k = 0;
            a = x;
            int v0 = (a >>>= 1);
            return v0 * 101 + (a) * 7 + k * 17 + x;
        }
        """,
        """
        let a = 0;

        export function Run(x) {
          x |= 0;
          a = x;
          const value = a >>> 1 | 0;
          a = value;
          return value * 101 + a * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayAnd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] &= x - 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] & x - 1;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayOr() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] |= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] | 3;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayXor() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] ^= -4);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] ^ -4;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayShift() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] <<= x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] << x;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArraySigned() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] >>= 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] >> 1;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ArrayLogical() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (a[k++] >>>= 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] >>> 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixAnd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] &= x - 1);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get() & x - 1;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixOr() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] |= 3);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get() | 3;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixXor() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] ^= -4);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get() ^ -4;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixShift() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] <<= x);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get() << x;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixSigned() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] >>= 1);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get() >> 1;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task MatrixLogical() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[, ] a =
            {
                {
                    x,
                    2
                }
            };
            int v0 = (a[0, k++] >>>= 1);
            return v0 * 101 + (a[0, 0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const reference = RectangularAddress(array, [0, 0]);
          const value = reference.get() >>> 1 | 0;
          reference.set(value);
          return value * 101 + RectangularGet(array, [0, 0]) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedAnd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] &= x - 1);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] & x - 1;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedOr() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] |= 3);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] | 3;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedXor() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] ^= -4);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] ^ -4;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedShift() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] <<= x);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] << x;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedSigned() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] >>= 1);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] >> 1;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task JaggedLogical() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int[][] a = [[x, 2]];
            int v0 = (a[k++][0] >>>= 1);
            return v0 * 101 + (a[0][0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] >>> 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleAnd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N &= x - 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() & x - 1;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleOr() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N |= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() | 3;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleXor() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N ^= -4);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() ^ -4;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleShift() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N <<= x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() << x;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleSigned() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N >>= 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() >> 1;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task TupleLogical() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = (N: x, M: 2);
            int v0 = (a.N >>>= 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        import { TupleAddress, TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x |= 0;
          const value = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value, 1, 0);
          const value2 = reference.get() >>> 1 | 0;
          reference.set(value2);
          return value2 * 101 + TupleGet(value, 1) * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanAnd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] &= x - 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] & x - 1;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanOr() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] |= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] | 3;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanXor() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] ^= -4);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] ^ -4;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanShift() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] <<= x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] << x;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanSigned() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] >>= 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] >> 1;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SpanLogical() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            Span<int> a = stackalloc int[]
            {
                x,
                2
            };
            int v0 = (a[k++] >>>= 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const value = array[0] >>> 1 | 0;
          array[0] = value;
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldAnd() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N &= x - 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.N & x - 1;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldOr() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N |= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.N | 3;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldXor() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N ^= -4);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.N ^ -4;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldShift() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N <<= x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.N << x;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldSigned() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N >>= 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.N >> 1;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FieldLogical() => Check(
        """
        sealed class C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N >>>= 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.N >>> 1 | 0;
          c.N = value;
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayAnd() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N &= x - 1);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = value.N & x - 1;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayOr() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N |= 3);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = value.N | 3;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayXor() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N ^= -4);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = value.N ^ -4;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayShift() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N <<= x);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = value.N << x;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArraySigned() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N >>= 1);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = value.N >> 1;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task StructArrayLogical() => Check(
        """
        struct C
        {
            public int N;
        }

        public static int Run(int x)
        {
            int k = 0;
            C[] a = [new C
            {
                N = x
            }

            ];
            int v0 = (a[k++].N >>>= 1);
            return v0 * 101 + (a[0].N) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x;
          SetArrayElement(array, 0, c, true);
          const value = GetArrayElement(array, 0, false);
          const value2 = value.N >>> 1 | 0;
          value.N = value2;
          return value2 * 101 + GetArrayElement(array, 0, false).N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyAnd() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N &= x - 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = c.get_N() & x - 1;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyOr() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N |= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = c.get_N() | 3;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyXor() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N ^= -4);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = c.get_N() ^ -4;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyShift() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N <<= x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = c.get_N() << x;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertySigned() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N >>= 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = c.get_N() >> 1;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task PropertyLogical() => Check(
        """
        sealed class C
        {
            public int N { get; set; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.N >>>= 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.set_N(x);
          const value = c.get_N() >>> 1 | 0;
          c.set_N(value);
          return value * 101 + c.get_N() * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorAnd() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V &= x - 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_V() & x - 1;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorOr() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V |= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_V() | 3;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorXor() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V ^= -4);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_V() ^ -4;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorShift() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V <<= x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_V() << x;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorSigned() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V >>= 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_V() >> 1;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task AccessorLogical() => Check(
        """
        sealed class C
        {
            public int N;
            public int V { get => N + 1; set => N = value * 2; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a.V >>>= 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            this.N = value * 2 | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_V() >>> 1 | 0;
          c.set_V(value);
          return value * 101 + c.N * 7 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerAnd() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] &= x - 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_Item(0) & x - 1;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerOr() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] |= 3);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_Item(0) | 3;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerXor() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] ^= -4);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_Item(0) ^ -4;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerShift() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] <<= x);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_Item(0) << x;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerSigned() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] >>= 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_Item(0) >> 1;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IndexerLogical() => Check(
        """
        sealed class C
        {
            public int N;
            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            int k = 0;
            var a = new C
            {
                N = x
            };
            int v0 = (a[k++] >>>= 1);
            return v0 * 101 + (a.N) * 7 + k * 17 + x;
        }
        """,
        """
        class C {
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            this.N = value - i | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const c = new C;
          c.N = x;
          const value = c.get_Item(0) >>> 1 | 0;
          c.set_Item(0, value);
          return value * 101 + c.N * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListAnd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] &= x - 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0) & x - 1;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListOr() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] |= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0) | 3;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListXor() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] ^= -4);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0) ^ -4;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListShift() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] <<= x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0) << x;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListSigned() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] >>= 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0) >> 1;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ListLogical() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new List<int>
            {
                x,
                2
            };
            int v0 = (a[k++] >>>= 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Add, Create, GetItem, SetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          const value = GetItem(value2, 0) >>> 1 | 0;
          SetItem(value2, 0, value);
          return value * 101 + GetItem(value2, 0) * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryAnd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] &= x - 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32") & x - 1;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryOr() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] |= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32") | 3;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryXor() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] ^= -4);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32") ^ -4;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryShift() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] <<= x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32") << x;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionarySigned() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] >>= 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32") >> 1;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DictionaryLogical() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            var a = new Dictionary<int, int>
            {
                [0] = x
            };
            int v0 = (a[k++] >>>= 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 0, x, "System.Int32");
          const value = GetItem(value2, 0, "System.Int32") >>> 1 | 0;
          SetItem(value2, 0, value, "System.Int32");
          return value * 101 + GetItem(value2, 0, "System.Int32") * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnAnd() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) &= x - 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get() & x - 1;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnOr() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) |= 3);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get() | 3;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnXor() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) ^= -4);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get() ^ -4;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnShift() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) <<= x);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get() << x;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnSigned() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) >>= 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get() >> 1;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task RefReturnLogical() => Check(
        """
        static ref int At(int[] a, int i) => ref a[i];

        public static int Run(int x)
        {
            int k = 0;
            int[] a = [x, 2];
            int v0 = (At(a, k++) >>>= 1);
            return v0 * 101 + (a[0]) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        function At(a, i) {
          return GetArrayElementReference(a, i, false);
        }
        export function Run(x) {
          x |= 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const reference = At(array, 0);
          const value = reference.get() >>> 1 | 0;
          reference.set(value);
          return value * 101 + array[0] * 7 + 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefAnd() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v &= x - 1);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = result.get() & x - 1;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefOr() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v |= 3);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = result.get() | 3;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefXor() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v ^= -4);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = result.get() ^ -4;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefShift() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v <<= x);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = result.get() << x;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefSigned() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v >>= 1);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = result.get() >> 1;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ConditionalRefLogical() => Check(
        """
        public static int Run(int x)
        {
            int k = 0;
            int a = x, b = 3;
            ref int v = ref (x > 0 ? ref a : ref b);
            int v0 = (v >>>= 1);
            return v0 * 101 + ((a * 10 + b)) * 7 + k * 17 + x;
        }
        """,
        """
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value4 = result.get() >>> 1 | 0;
          result.set(value4);
          return value4 * 101 + (value2 * 10 + value3) * 7 + value * 17 + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
