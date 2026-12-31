using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class SpreadTests : SyntaxTest
{
    [Fact]
    public Task ArrayPrefix() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1
            };
            int[] b = [..a, x];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1);
          const array2 = new Int32Array(3);
          array2.set(array);
          array2[2] = x;
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArraySuffix() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1
            };
            int[] b = [x, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1);
          const array2 = new Int32Array(3);
          array2[0] = x;
          array2.set(array, 1);
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayMiddle() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1
            };
            int[] b = [x++, ..a, x++];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array2 = Int32Array.of(x, 1);
          const array = new Int32Array(4);
          array[0] = x;
          array.set(array2, 1);
          array[3] = x + 1;
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayRepeat() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1
            };
            int[] b = [..a, 3, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array2 = Int32Array.of(x, 1);
          const array = new Int32Array(5);
          array.set(array2);
          array[2] = 3;
          array.set(array2, 3);
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayNested() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1
            };
            int[] b = [..a, ..new[]
            {
                x,
                2
            }, 1];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1);
          const array2 = Int32Array.of(x, 2);
          const array3 = new Int32Array(5);
          array3.set(array);
          array3.set(array2, 2);
          array3[4] = 1;
          let total = 0;
          for (const item of array3) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayOther() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1
            };
            int[] b = [..new[]
            {
                x++
            }, ..a, x];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1);
          const array3 = Int32Array.of(x);
          const array2 = new Int32Array(4);
          array2.set(array3);
          array2.set(array, 1);
          array2[3] = x + 1;
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyPrefix() => Check(
        """
        public static int Run(int x)
        {
            var a = Array.Empty<int>();
            int[] b = [..a, x];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x);
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptySuffix() => Check(
        """
        public static int Run(int x)
        {
            var a = Array.Empty<int>();
            int[] b = [x, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x);
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyMiddle() => Check(
        """
        public static int Run(int x)
        {
            var a = Array.Empty<int>();
            int[] b = [x++, ..a, x++];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, x + 1);
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyRepeat() => Check(
        """
        public static int Run(int x)
        {
            var a = Array.Empty<int>();
            int[] b = [..a, x, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let array;
          const value5 = array = Empty("System.Int32[]", $array$int32);
          const array2 = CreateArray(Int32Array, 1 + (EnsureNotNull(array).length + EnsureNotNull(value5).length) | 0, "System.Int32", null);
          const value = SpanFromArray(array);
          CopySpanTo(value, SliceSpan(WritableSpan(array2, null), 0, GetSpanLength(value)));
          const value3 = 0 + GetSpanLength(value) | 0;
          SetArrayElement(array2, value3, x, false);
          const value4 = value3 + 1 | 0;
          const value2 = SpanFromArray(value5);
          CopySpanTo(value2, SliceSpan(WritableSpan(array2, null), value4, GetSpanLength(value2)));
          value4 + GetSpanLength(value2) | 0;
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyNested() => Check(
        """
        public static int Run(int x)
        {
            var a = Array.Empty<int>();
            int[] b = [..a, ..new[]
            {
                x,
                2
            }, 1];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const array2 = new Int32Array(3);
          array2.set(array);
          array2[2] = 1;
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOther() => Check(
        """
        public static int Run(int x)
        {
            var a = Array.Empty<int>();
            int[] b = [..new[]
            {
                x++
            }, ..a, x];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array2 = Int32Array.of(x);
          const array = new Int32Array(2);
          array.set(array2);
          array[1] = x + 1;
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanPrefix() => Check(
        """
        public static int Run(int x)
        {
            var a = new ReadOnlySpan<int>(new[] { x, 1 });
            int[] b = [..a, x];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1);
          const array2 = new Int32Array(3);
          array2.set(array);
          array2[2] = x;
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanSuffix() => Check(
        """
        public static int Run(int x)
        {
            var a = new ReadOnlySpan<int>(new[] { x, 1 });
            int[] b = [x, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1);
          const array2 = new Int32Array(3);
          array2[0] = x;
          array2.set(array, 1);
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanMiddle() => Check(
        """
        public static int Run(int x)
        {
            var a = new ReadOnlySpan<int>(new[] { x, 1 });
            int[] b = [x++, ..a, x++];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array2 = Int32Array.of(x, 1);
          const array = new Int32Array(4);
          array[0] = x;
          array.set(array2, 1);
          array[3] = x + 1;
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanRepeat() => Check(
        """
        public static int Run(int x)
        {
            var a = new ReadOnlySpan<int>(new[] { x, 1 });
            int[] b = [..a, 3, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array2 = Int32Array.of(x, 1);
          const array = new Int32Array(5);
          array.set(array2);
          array[2] = 3;
          array.set(array2, 3);
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanNested() => Check(
        """
        public static int Run(int x)
        {
            var a = new ReadOnlySpan<int>(new[] { x, 1 });
            int[] b = [..a, ..new[]
            {
                x,
                2
            }, 1];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1);
          const array2 = Int32Array.of(x, 2);
          const array3 = new Int32Array(5);
          array3.set(array);
          array3.set(array2, 2);
          array3[4] = 1;
          let total = 0;
          for (const item of array3) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SpanOther() => Check(
        """
        public static int Run(int x)
        {
            var a = new ReadOnlySpan<int>(new[] { x, 1 });
            int[] b = [..new[]
            {
                x++
            }, ..a, x];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1);
          const array3 = Int32Array.of(x);
          const array2 = new Int32Array(4);
          array2.set(array3);
          array2.set(array, 1);
          array2[3] = x + 1;
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalPrefix() => Check(
        """
        public static int Run(int x)
        {
            var a = x < 0 ? new[]
            {
                x
            }

            : new[]
            {
                1,
                x
            };
            int[] b = [..a, x];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let array3;
          let array4;
          const array = x >= 0 ? (array4 = CreateArray(Int32Array, 2, "System.Int32", null), SetArrayElement(array4, 0, 1, false), SetArrayElement(array4, 1, x, false), array4) : (array3 = CreateArray(Int32Array, 1, "System.Int32", null), SetArrayElement(array3, 0, x, false), array3);
          const array2 = CreateArray(Int32Array, 1 + EnsureNotNull(array).length | 0, "System.Int32", null);
          const value = SpanFromArray(array);
          CopySpanTo(value, SliceSpan(WritableSpan(array2, null), 0, GetSpanLength(value)));
          SetArrayElement(array2, 0 + GetSpanLength(value) | 0, x, false);
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalSuffix() => Check(
        """
        public static int Run(int x)
        {
            var a = x < 0 ? new[]
            {
                x
            }

            : new[]
            {
                1,
                x
            };
            int[] b = [x, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let array3;
          let array4;
          const array = x >= 0 ? (array4 = CreateArray(Int32Array, 2, "System.Int32", null), SetArrayElement(array4, 0, 1, false), SetArrayElement(array4, 1, x, false), array4) : (array3 = CreateArray(Int32Array, 1, "System.Int32", null), SetArrayElement(array3, 0, x, false), array3);
          const array2 = CreateArray(Int32Array, 1 + EnsureNotNull(array).length | 0, "System.Int32", null);
          SetArrayElement(array2, 0, x, false);
          const value = SpanFromArray(array);
          CopySpanTo(value, SliceSpan(WritableSpan(array2, null), 1, GetSpanLength(value)));
          1 + GetSpanLength(value) | 0;
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalMiddle() => Check(
        """
        public static int Run(int x)
        {
            var a = x < 0 ? new[]
            {
                x
            }

            : new[]
            {
                1,
                x
            };
            int[] b = [x++, ..a, x++];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, CreateEmptySpan, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let value = CreateEmptySpan();
          let merged;
          if (x >= 0) {
            merged = CreateArray(Int32Array, 2, "System.Int32", null);
            SetArrayElement(merged, 0, 1, false);
            SetArrayElement(merged, 1, x, false);
          } else {
            merged = CreateArray(Int32Array, 1, "System.Int32", null);
            SetArrayElement(merged, 0, x, false);
          }
          const array = merged;
          const array2 = CreateArray(Int32Array, 2 + EnsureNotNull(array).length | 0, "System.Int32", null);
          SetArrayElement(array2, 0, x, false);
          value = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value, $v => {
            value = $v;
          }), SliceSpan(WritableSpan(array2, null), 1, GetSpanLength(value)));
          const value2 = 1 + GetSpanLength(value) | 0;
          SetArrayElement(array2, value2, x + 1 | 0, false);
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalRepeat() => Check(
        """
        public static int Run(int x)
        {
            var a = x < 0 ? new[]
            {
                x
            }

            : new[]
            {
                1,
                x
            };
            int[] b = [..a, 3, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let array;
          let array3;
          let array4;
          const value5 = array = x >= 0 ? (array4 = CreateArray(Int32Array, 2, "System.Int32", null), SetArrayElement(array4, 0, 1, false), SetArrayElement(array4, 1, x, false), array4) : (array3 = CreateArray(Int32Array, 1, "System.Int32", null), SetArrayElement(array3, 0, x, false), array3);
          const array2 = CreateArray(Int32Array, 1 + (EnsureNotNull(array).length + EnsureNotNull(value5).length) | 0, "System.Int32", null);
          const value = SpanFromArray(array);
          CopySpanTo(value, SliceSpan(WritableSpan(array2, null), 0, GetSpanLength(value)));
          const value3 = 0 + GetSpanLength(value) | 0;
          SetArrayElement(array2, value3, 3, false);
          const value4 = value3 + 1 | 0;
          const value2 = SpanFromArray(value5);
          CopySpanTo(value2, SliceSpan(WritableSpan(array2, null), value4, GetSpanLength(value2)));
          value4 + GetSpanLength(value2) | 0;
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalNested() => Check(
        """
        public static int Run(int x)
        {
            var a = x < 0 ? new[]
            {
                x
            }

            : new[]
            {
                1,
                x
            };
            int[] b = [..a, ..new[]
            {
                x,
                2
            }, 1];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let array4;
          let array5;
          const array = x >= 0 ? (array5 = CreateArray(Int32Array, 2, "System.Int32", null), SetArrayElement(array5, 0, 1, false), SetArrayElement(array5, 1, x, false), array5) : (array4 = CreateArray(Int32Array, 1, "System.Int32", null), SetArrayElement(array4, 0, x, false), array4);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", [x, 2]);
          const array3 = CreateArray(Int32Array, 1 + (EnsureNotNull(array).length + array2.length) | 0, "System.Int32", null);
          const value = SpanFromArray(array);
          CopySpanTo(value, SliceSpan(WritableSpan(array3, null), 0, GetSpanLength(value)));
          const value3 = 0 + GetSpanLength(value) | 0;
          const value2 = SpanFromArray(array2);
          CopySpanTo(value2, SliceSpan(WritableSpan(array3, null), value3, GetSpanLength(value2)));
          SetArrayElement(array3, value3 + GetSpanLength(value2) | 0, 1, false);
          let total = 0;
          for (const item of array3) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalOther() => Check(
        """
        public static int Run(int x)
        {
            var a = x < 0 ? new[]
            {
                x
            }

            : new[]
            {
                1,
                x
            };
            int[] b = [..new[]
            {
                x++
            }, ..a, x];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, CreateEmptySpan, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x |= 0;
          let value = CreateEmptySpan();
          let value2 = CreateEmptySpan();
          let merged;
          if (x >= 0) {
            merged = CreateArray(Int32Array, 2, "System.Int32", null);
            SetArrayElement(merged, 0, 1, false);
            SetArrayElement(merged, 1, x, false);
          } else {
            merged = CreateArray(Int32Array, 1, "System.Int32", null);
            SetArrayElement(merged, 0, x, false);
          }
          const array = merged;
          const array3 = CreateArray(Int32Array, 1, "System.Int32", null);
          array3[0] = x;
          const array2 = CreateArray(Int32Array, 1 + (array3.length + EnsureNotNull(array).length) | 0, "System.Int32", null);
          value = SpanFromArray(array3);
          CopySpanTo(CreateReference(() => value, $v => {
            value = $v;
          }), SliceSpan(WritableSpan(array2, null), 0, GetSpanLength(value)));
          const value3 = 0 + GetSpanLength(value) | 0;
          value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array2, null), value3, GetSpanLength(value2)));
          SetArrayElement(array2, value3 + GetSpanLength(value2) | 0, x + 1 | 0, false);
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SideEffectsPrefix() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x++,
                x++
            };
            int[] b = [..a, x];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array2 = new Int32Array(2);
          const value = x + 1 | 0;
          array2[0] = x;
          array2[1] = value;
          const array = new Int32Array(3);
          array.set(array2);
          array[2] = value + 1;
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SideEffectsSuffix() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x++,
                x++
            };
            int[] b = [x, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array2 = new Int32Array(2);
          const value = x + 1 | 0;
          array2[0] = x;
          array2[1] = value;
          const array = new Int32Array(3);
          array[0] = value + 1;
          array.set(array2, 1);
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SideEffectsMiddle() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x++,
                x++
            };
            int[] b = [x++, ..a, x++];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array2 = new Int32Array(2);
          const value2 = x + 1 | 0;
          array2[0] = x;
          const value = value2 + 1 | 0;
          array2[1] = value2;
          const array = new Int32Array(4);
          array[0] = value;
          array.set(array2, 1);
          array[3] = value + 1;
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SideEffectsRepeat() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x++,
                x++
            };
            int[] b = [..a, 3, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array2 = Int32Array.of(x, x + 1);
          const array = new Int32Array(5);
          array.set(array2);
          array[2] = 3;
          array.set(array2, 3);
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SideEffectsNested() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x++,
                x++
            };
            int[] b = [..a, ..new[]
            {
                x,
                2
            }, 1];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array3 = new Int32Array(2);
          const value = x + 1 | 0;
          array3[0] = x;
          array3[1] = value;
          const array = Int32Array.of(value + 1, 2);
          const array2 = new Int32Array(5);
          array2.set(array3);
          array2.set(array, 2);
          array2[4] = 1;
          let total = 0;
          for (const item of array2) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SideEffectsOther() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x++,
                x++
            };
            int[] b = [..new[]
            {
                x++
            }, ..a, x];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array3 = new Int32Array(2);
          const value2 = x + 1 | 0;
          array3[0] = x;
          const value = value2 + 1 | 0;
          array3[1] = value2;
          const array2 = Int32Array.of(value);
          const array = new Int32Array(4);
          array.set(array2);
          array.set(array3, 1);
          array[3] = value + 1;
          let total = 0;
          for (const item of array) {
            total = total * 7 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
