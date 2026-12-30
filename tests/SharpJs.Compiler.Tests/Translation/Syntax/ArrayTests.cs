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
          x = x | 0;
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
          x = x | 0;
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
          x = x | 0;
          const array2 = new Int32Array(3);
          array2[0] = x;
          const value2 = array2;
          const value = x;
          x = value + 1 | 0;
          value2[1] = value;
          value2[2] = x;
          const array = value2;
          return (Math.imul(100, array[0]) + Math.imul(10, array[1]) | 0) + array[2] | 0;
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
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array4 = CreateArray(null, 2, "System.Int32[]", null);
          const array3 = CreateArray(Int32Array, 1, "System.Int32", null);
          array3[0] = 1;
          SetArrayElement(array4, 0, array3, false);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = 2;
          array2[1] = x;
          SetArrayElement(array4, 1, array2, false);
          const array = array4;
          const reference = GetArrayElementReference(GetArrayElement(array, 1, false), 1, false);
          const value = reference.get();
          reference.set(value + 1 | 0);
          return (GetArrayElement(GetArrayElement(array, 1, false), 1, false) | 0) + (GetArrayElement(GetArrayElement(array, 0, false), 0, false) | 0) | 0;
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
          x = x | 0;
          const array = RectangularArray("System.Int32", [2, 2], Int32Array, null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          RectangularSet(array, [1, 1], x);
          const value = array;
          const reference = RectangularAddress(value, [1, 1]);
          const value2 = reference.get();
          reference.set(value2 + RectangularGet(value, [0, 1]) | 0);
          return RectangularGet(value, [1, 1]) + ArrayDimension(value, 1) | 0;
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
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          reference.set(value + 1 | 0);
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
          x = x | 0;
          const array2 = new Int32Array(2);
          array2[0] = 2;
          array2[1] = 3;
          const array = array2;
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
        import { CreateArray, InitializeArray, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          InitializeArray(array, "\u0000\u0007\u0000\u0000\u0000\u0008\u0000\u0000\u0000\t\u0000\u0000\u0000");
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
        import { CreateArray, InitializeArray, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x ? Create(x, 1) : FromStart(0);
          const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
          InitializeArray(array2, "\u0000\u0003\u0000\u0000\u0000\u0005\u0000\u0000\u0000\u0007\u0000\u0000\u0000");
          const array = array2;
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
            return b[0] + b.Length;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetSubArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { End, FromStart } from "./bcl/IndexModule.js";
        import { Create } from "./bcl/RangeModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Range {
          static StartAt(start) {
            return Create(start, End());
          }
        }

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array2, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0004\u0000\u0000\u0000");
          const array = GetSubArray(array2, Range.StartAt(FromStart(x)), "System.Int32[]", $array$int32);
          return (GetArrayElement(array, 0, false) | 0) + EnsureNotNull(array).length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [0, 1, 2, 3]);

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
        import { CreateArray, GetSubArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { Create, Start } from "./bcl/IndexModule.js";
        import { Create as Create$1 } from "./bcl/RangeModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Range {
          static EndAt(end) {
            return Create$1(Start(), end);
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0004\u0000\u0000\u0000");
          return EnsureNotNull(GetSubArray(array, Range.EndAt(Create(x, 1)), "System.Int32[]", $array$int32)).length;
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
          x = x | 0;
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          const value2 = array2;
          const array = GetSubArray(value2, All(), "System.Int32[]", $array$int32);
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          reference.set(value + 5 | 0);
          return Math.imul(value2[0], 10) + (GetArrayElement(array, 0, false) | 0) | 0;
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
        import { CreateArray, GetArrayElement, GetSubArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart } from "./bcl/IndexModule.js";
        import { Create as Create$1 } from "./bcl/RangeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Create$1(FromStart(x), Create(1, 1));
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000\u0004\u0000\u0000\u0000");
          return GetArrayElement(GetSubArray(array, value, "System.Int32[]", $array$int32), 0, false) | 0;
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
          x = x | 0;
          const array = CreateArray(null, 1, "System.String", null);
          try {
            const value2 = array;
            const value = 0;
            SetArrayElement(value2, value, x >= 0 ? Box("System.Int32", x, true) : "ok", false);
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
