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
          x = x | 0;
          const value = 0;
          const value2 = x & (x - 1 | 0);
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x | 3;
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x ^ -4;
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x << x;
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x >> 1;
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value2 = x >>> 1 | 0;
          return ((Math.imul(value2, 101) + Math.imul(value2, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = a & (x - 1 | 0);
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = a | 3;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = a ^ -4;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = a << x;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = a >> 1;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          a = x | 0;
          const value2 = a >>> 1 | 0;
          a = value2 | 0;
          return ((Math.imul(value2, 101) + Math.imul(a, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(array, value5, false);
          const value4 = reference.get() & (x - 1 | 0);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(array, value5, false);
          const value4 = reference.get() | 3;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(array, value5, false);
          const value4 = reference.get() ^ -4;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(array, value5, false);
          const value4 = reference.get() << x;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(array, value5, false);
          const value4 = reference.get() >> 1;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(array, value5, false);
          const value4 = reference.get() >>> 1 | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value6]);
          const value5 = reference.get() & (x - 1 | 0);
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value6]);
          const value5 = reference.get() | 3;
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value6]);
          const value5 = reference.get() ^ -4;
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value6]);
          const value5 = reference.get() << x;
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value6]);
          const value5 = reference.get() >> 1;
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = RectangularArray("System.Int32", [1, 2], Int32Array, null);
          RectangularSet(array, [0, 0], x);
          RectangularSet(array, [0, 1], 2);
          const value2 = array;
          const value6 = value;
          const value4 = value6 + 1 | 0;
          const reference = RectangularAddress(value2, [0, value6]);
          const value5 = reference.get() >>> 1 | 0;
          const value3 = value5;
          reference.set(value5 | 0);
          return ((Math.imul(value3, 101) + Math.imul(RectangularGet(value2, [0, 0]), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value5, false), 0, false);
          const value4 = reference.get() & (x - 1 | 0);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value5, false), 0, false);
          const value4 = reference.get() | 3;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value5, false), 0, false);
          const value4 = reference.get() ^ -4;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value5, false), 0, false);
          const value4 = reference.get() << x;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value5, false), 0, false);
          const value4 = reference.get() >> 1;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const array3 = CreateArray(null, 1, "System.Int32[]", null);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          SetArrayElement(array3, 0, array2, false);
          const array = array3;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = GetArrayElementReference(GetArrayElement(array, value5, false), 0, false);
          const value4 = reference.get() >>> 1 | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value4 = reference.get() & (x - 1 | 0);
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value4 = reference.get() | 3;
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value4 = reference.get() ^ -4;
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value4 = reference.get() << x;
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value4 = reference.get() >> 1;
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]);
          const reference = TupleAddress(value2, 1, 0);
          const value4 = reference.get() >>> 1 | 0;
          const value3 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value3, 101) + Math.imul(TupleGet(value2, 1), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = 0;
            const value7 = LocAlloc(8);
            MemoryStore(value7, x, 4, "Int32");
            MemoryStore(value7 + 4, 2, 4, "Int32");
            let value2 = SpanFromPointer(value7, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v;
            });
            const value6 = value;
            const value4 = value6 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value6);
            const value5 = reference.get() & (x - 1 | 0);
            const value3 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value3, 101) + Math.imul(GetSpanItemReference(value2, 0).get(), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = 0;
            const value7 = LocAlloc(8);
            MemoryStore(value7, x, 4, "Int32");
            MemoryStore(value7 + 4, 2, 4, "Int32");
            let value2 = SpanFromPointer(value7, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v;
            });
            const value6 = value;
            const value4 = value6 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value6);
            const value5 = reference.get() | 3;
            const value3 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value3, 101) + Math.imul(GetSpanItemReference(value2, 0).get(), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = 0;
            const value7 = LocAlloc(8);
            MemoryStore(value7, x, 4, "Int32");
            MemoryStore(value7 + 4, 2, 4, "Int32");
            let value2 = SpanFromPointer(value7, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v;
            });
            const value6 = value;
            const value4 = value6 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value6);
            const value5 = reference.get() ^ -4;
            const value3 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value3, 101) + Math.imul(GetSpanItemReference(value2, 0).get(), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = 0;
            const value7 = LocAlloc(8);
            MemoryStore(value7, x, 4, "Int32");
            MemoryStore(value7 + 4, 2, 4, "Int32");
            let value2 = SpanFromPointer(value7, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v;
            });
            const value6 = value;
            const value4 = value6 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value6);
            const value5 = reference.get() << x;
            const value3 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value3, 101) + Math.imul(GetSpanItemReference(value2, 0).get(), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = 0;
            const value7 = LocAlloc(8);
            MemoryStore(value7, x, 4, "Int32");
            MemoryStore(value7 + 4, 2, 4, "Int32");
            let value2 = SpanFromPointer(value7, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v;
            });
            const value6 = value;
            const value4 = value6 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value6);
            const value5 = reference.get() >> 1;
            const value3 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value3, 101) + Math.imul(GetSpanItemReference(value2, 0).get(), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
        import { LocAlloc, MemoryMark, MemoryRelease, MemoryStore, SpanFromPointer } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const $memoryMark = MemoryMark();
          try {
            const value = 0;
            const value7 = LocAlloc(8);
            MemoryStore(value7, x, 4, "Int32");
            MemoryStore(value7 + 4, 2, 4, "Int32");
            let value2 = SpanFromPointer(value7, 2, 4, "Int32", Int32Array);
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v;
            });
            const value6 = value;
            const value4 = value6 + 1 | 0;
            const reference = GetSpanItemReference(reference2, value6);
            const value5 = reference.get() >>> 1 | 0;
            const value3 = value5;
            reference.set(value5 | 0);
            return ((Math.imul(value3, 101) + Math.imul(GetSpanItemReference(value2, 0).get(), 7) | 0) + Math.imul(value4, 17) | 0) + x | 0;
          } finally {
            MemoryRelease($memoryMark);
          }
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
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.N & (x - 1 | 0);
          const value2 = value3;
          value4.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.N | 3;
          const value2 = value3;
          value4.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.N ^ -4;
          const value2 = value3;
          value4.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.N << x;
          const value2 = value3;
          value4.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.N >> 1;
          const value2 = value3;
          value4.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.N >>> 1 | 0;
          const value2 = value3;
          value4.N = value3 | 0;
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value4 = GetArrayElement(array, value6, false);
          const value5 = value4.N & (x - 1 | 0);
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value4 = GetArrayElement(array, value6, false);
          const value5 = value4.N | 3;
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value4 = GetArrayElement(array, value6, false);
          const value5 = value4.N ^ -4;
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value4 = GetArrayElement(array, value6, false);
          const value5 = value4.N << x;
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value4 = GetArrayElement(array, value6, false);
          const value5 = value4.N >> 1;
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array2 = CreateArray(null, 1, "Probe/C", () => new C);
          let c = new C;
          c.N = x | 0;
          SetArrayElement(array2, 0, c, true);
          const array = array2;
          const value6 = value;
          const value3 = value6 + 1 | 0;
          const value4 = GetArrayElement(array, value6, false);
          const value5 = value4.N >>> 1 | 0;
          const value2 = value5;
          value4.N = value5 | 0;
          return ((Math.imul(value2, 101) + Math.imul(GetArrayElement(array, 0, false).N, 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const value3 = value4.get_N() & (x - 1 | 0);
          const value2 = value3;
          value4.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const value3 = value4.get_N() | 3;
          const value2 = value3;
          value4.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const value3 = value4.get_N() ^ -4;
          const value2 = value3;
          value4.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const value3 = value4.get_N() << x;
          const value2 = value3;
          value4.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const value3 = value4.get_N() >> 1;
          const value2 = value3;
          value4.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.set_N(x);
          const value4 = c;
          const value3 = value4.get_N() >>> 1 | 0;
          const value2 = value3;
          value4.set_N(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.get_N(), 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.get_V() & (x - 1 | 0);
          const value2 = value3;
          value4.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.get_V() | 3;
          const value2 = value3;
          value4.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.get_V() ^ -4;
          const value2 = value3;
          value4.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.get_V() << x;
          const value2 = value3;
          value4.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.get_V() >> 1;
          const value2 = value3;
          value4.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_V() {
            return this.N + 1 | 0;
          }
          set_V(value) {
            const value2 = Math.imul(value, 2);
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value4 = c;
          const value3 = value4.get_V() >>> 1 | 0;
          const value2 = value3;
          value4.set_V(value3);
          return ((Math.imul(value2, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value7 = value;
          const value5 = value7 + 1 | 0;
          const value3 = value7;
          const value6 = value2.get_Item(value3) & (x - 1 | 0);
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value7 = value;
          const value5 = value7 + 1 | 0;
          const value3 = value7;
          const value6 = value2.get_Item(value3) | 3;
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value7 = value;
          const value5 = value7 + 1 | 0;
          const value3 = value7;
          const value6 = value2.get_Item(value3) ^ -4;
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value7 = value;
          const value5 = value7 + 1 | 0;
          const value3 = value7;
          const value6 = value2.get_Item(value3) << x;
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value7 = value;
          const value5 = value7 + 1 | 0;
          const value3 = value7;
          const value6 = value2.get_Item(value3) >> 1;
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "System.Object"], C.prototype, null);
          }
          N = 0;
          get_Item(i) {
            return this.N + i | 0;
          }
          set_Item(i, value) {
            const value2 = value - i | 0;
            this.N = value2 | 0;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const value = 0;
          const c = C.$new();
          c.N = x | 0;
          const value2 = c;
          const value7 = value;
          const value5 = value7 + 1 | 0;
          const value3 = value7;
          const value6 = value2.get_Item(value3) >>> 1 | 0;
          const value4 = value6;
          value2.set_Item(value3, value6);
          return ((Math.imul(value4, 101) + Math.imul(c.N, 7) | 0) + Math.imul(value5, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 2);
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4) & (x - 1 | 0);
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 2);
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4) | 3;
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 2);
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4) ^ -4;
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 2);
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4) << x;
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 2);
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4) >> 1;
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value9, x);
          Add(value9, 2);
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4) >>> 1 | 0;
          const value5 = value7;
          SetItem(value3, value4, value7);
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value9, 0, x, "System.Int32");
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4, "System.Int32") & (x - 1 | 0);
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value9, 0, x, "System.Int32");
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4, "System.Int32") | 3;
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value9, 0, x, "System.Int32");
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4, "System.Int32") ^ -4;
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value9, 0, x, "System.Int32");
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4, "System.Int32") << x;
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value9, 0, x, "System.Int32");
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4, "System.Int32") >> 1;
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const value9 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value9, 0, x, "System.Int32");
          const value2 = value9;
          const value3 = value2;
          const value8 = value;
          const value6 = value8 + 1 | 0;
          const value4 = value8;
          const value7 = GetItem(value3, value4, "System.Int32") >>> 1 | 0;
          const value5 = value7;
          SetItem(value3, value4, value7, "System.Int32");
          return ((Math.imul(value5, 101) + Math.imul(GetItem(value2, 0, "System.Int32"), 7) | 0) + Math.imul(value6, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = At(array, value5);
          const value4 = reference.get() & (x - 1 | 0);
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = At(array, value5);
          const value4 = reference.get() | 3;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = At(array, value5);
          const value4 = reference.get() ^ -4;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = At(array, value5);
          const value4 = reference.get() << x;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = At(array, value5);
          const value4 = reference.get() >> 1;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value5 = value;
          const value3 = value5 + 1 | 0;
          const reference = At(array, value5);
          const value4 = reference.get() >>> 1 | 0;
          const value2 = value4;
          reference.set(value4 | 0);
          return ((Math.imul(value2, 101) + Math.imul(array[0], 7) | 0) + Math.imul(value3, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = result.get() & (x - 1 | 0);
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = result.get() | 3;
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = result.get() ^ -4;
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = result.get() << x;
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = result.get() >> 1;
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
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
          x = x | 0;
          const value = 0;
          let value2 = x;
          let value3 = 3;
          const result = x <= 0 ? CreateReference(() => value3, $v => {
            value3 = $v | 0;
          }) : CreateReference(() => value2, $v => {
            value2 = $v | 0;
          });
          const value5 = result.get() >>> 1 | 0;
          const value4 = value5;
          result.set(value5 | 0);
          return ((Math.imul(value4, 101) + Math.imul(Math.imul(value2, 10) + value3 | 0, 7) | 0) + Math.imul(value, 17) | 0) + x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
