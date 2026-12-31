using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ArrayTests : SyntaxTest
{
    [Fact]
    public Task SizedWithDefaultValues() => Check(
        """
        public static int Run(int x)
        {
            var a = new int[x + 1];
            return a[x] + a.Length;
        }
        """,
        """
        import { CheckArrayLength, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = new Int32Array(CheckArrayLength(x + 1 | 0));
          return (array[x] ?? ThrowIndexOutOfRange()) + array.length | 0;
        }

        """u8,
        [-2, -1, 0, 1, 3, 9, int.MaxValue]);

    [Fact]
    public Task ConstantIndexInNewTypedArray() => Check(
        """
        public static int Run(int x)
        {
            var values = new int[3];
            values[0] = x;
            return values[0] + values.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = new Int32Array(3);
          array[0] = x;
          return array[0] + array.length | 0;
        }

        """u8,
        [-3, 0, 1, int.MaxValue]);

    [Fact]
    public Task ImplicitInitializer() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                x++,
                x
            };
            return 100 * a[0] + 10 * a[1] + a[2];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, x, x + 1);
          return 100 * array[0] + 10 * array[1] + array[2] | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task JaggedArray() => Check(
        """
        public static int Run(int x)
        {
            int[][] a = [[1], [2, x]];
            a[1][1]++;
            return a[1][1] + a[0][0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array2 = Int32Array.of(1);
          const array = Int32Array.of(2, x);
          array[1]++;
          return array[1] + array2[0] | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RectangularArray() => Check(
        """
        public static int Run(int x)
        {
            int[, ] a =
            {
                {
                    1,
                    2
                },
                {
                    3,
                    x
                }
            };
            a[1, 1] += a[0, 1];
            return a[1, 1] + a.GetLength(1);
        }
        """,
        """
        import { ArrayDimension, InitializeArray, RectangularAddress, RectangularArray, RectangularGet, RectangularSet } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = RectangularArray("System.Int32", [2, 2], Int32Array, null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          RectangularSet(array, [1, 1], x);
          const reference = RectangularAddress(array, [1, 1]);
          const value = reference.get();
          reference.set(value + RectangularGet(array, [0, 1]) | 0);
          return RectangularGet(array, [1, 1]) + ArrayDimension(array, 1) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SharedReference() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x];
            var b = a;
            b[0]++;
            return a[0];
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x);
          array[0]++;
          return array[0];
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task BoundsCheck() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [2, 3];
            try
            {
                return a[x];
            }
            catch (IndexOutOfRangeException)
            {
                return -1;
            }
        }
        """,
        """
        import { ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(2, 3);
          try {
            return array[x] ?? ThrowIndexOutOfRange();
          } catch ($caught) {
            if (IsInstance($caught, "System.IndexOutOfRangeException") !== null) {
              return -1;
            } else
              throw $caught;
          }
        }

        """u8,
        [-1, 0, 1, 2]);

    [Fact]
    public Task IndexFromEnd() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [7, 8, 9];
            return a[^x];
        }
        """,
        """
        import { ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(7, 8, 9);
          return array[array.length - x | 0] ?? ThrowIndexOutOfRange();
        }

        """u8,
        [1, 2, 3]);

    [Fact]
    public Task IndexVariable() => Check(
        """
        public static int Run(int x)
        {
            Index i = x == 0 ? 0 : ^x;
            int[] a = [3, 5, 7];
            return a[i];
        }
        """,
        """
        import { ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";

        export function Run(x) {
          x |= 0;
          const value = x ? Create(x, 1) : FromStart(0);
          const array = Int32Array.of(3, 5, 7);
          return array[GetOffset(value, array.length)] ?? ThrowIndexOutOfRange();
        }

        """u8,
        [0, 1, 2]);

    [Fact]
    public Task ClosedStartRange() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [1, 2, 3, 4];
            var b = a[x..];
            return b[0] * 10 + b.Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetSubArray } from "./bcl/ArrayModule.js";
        import { End, FromStart } from "./bcl/IndexModule.js";
        import { Create } from "./bcl/RangeModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Range {
          static StartAt(start) {
            return Create(start, End());
          }
        }

        export function Run(x) {
          x |= 0;
          const array = GetSubArray(CreateArray(Int32Array, 4, "System.Int32", [1, 2, 3, 4]), Range.StartAt(FromStart(x)), "System.Int32[]", $array$int32);
          return (GetArrayElement(array, 0, false) | 0) * 10 + EnsureNotNull(array).length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-1, 0, 1, 2, 3, 4, 5]);

    [Fact]
    public Task OpenStartRange() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [1, 2, 3, 4];
            return a[..^x].Length;
        }
        """,
        """
        import { CreateArray, GetSubArray } from "./bcl/ArrayModule.js";
        import { Create, Start } from "./bcl/IndexModule.js";
        import { Create as Create$1 } from "./bcl/RangeModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Range {
          static EndAt(end) {
            return Create$1(Start(), end);
          }
        }

        export function Run(x) {
          x |= 0;
          return EnsureNotNull(GetSubArray(CreateArray(Int32Array, 4, "System.Int32", [1, 2, 3, 4]), Range.EndAt(Create(x, 1)), "System.Int32[]", $array$int32)).length;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [0, 1, 2, 3]);

    [Fact]
    public Task WholeSliceCopies() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2];
            var b = a[..];
            b[0] += 5;
            return a[0] * 10 + b[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, GetSubArray } from "./bcl/ArrayModule.js";
        import { All } from "./bcl/RangeModule.js";

        export function Run(x) {
          x |= 0;
          const array2 = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const array = GetSubArray(array2, All(), "System.Int32[]", $array$int32);
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          reference.set(value + 5 | 0);
          return array2[0] * 10 + (GetArrayElement(array, 0, false) | 0) | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task RangeVariable() => Check(
        """
        public static int Run(int x)
        {
            Range r = x..^1;
            int[] a = [1, 2, 3, 4];
            return a[r][0];
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetSubArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart } from "./bcl/IndexModule.js";
        import { Create as Create$1 } from "./bcl/RangeModule.js";

        export function Run(x) {
          x |= 0;
          const value = Create$1(FromStart(x), Create(1, 1));
          return GetArrayElement(GetSubArray(CreateArray(Int32Array, 4, "System.Int32", [1, 2, 3, 4]), value, "System.Int32[]", $array$int32), 0, false) | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [0, 1, 2]);

    [Fact]
    public Task CovariantStore() => Check(
        """
        public static int Run(int x)
        {
            object[] a = new string[1];
            try
            {
                a[0] = x < 0 ? "ok" : x;
                return 1;
            }
            catch (ArrayTypeMismatchException)
            {
                return 2;
            }
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { Box, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const array = CreateArray(null, 1, "System.String", null);
          try {
            SetArrayElement(array, 0, x >= 0 ? Box("System.Int32", x, true) : "ok", false);
            return 1;
          } catch ($caught) {
            if (IsInstance($caught, "System.ArrayTypeMismatchException") !== null) {
              return 2;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, 0, 1, 4]);
}
