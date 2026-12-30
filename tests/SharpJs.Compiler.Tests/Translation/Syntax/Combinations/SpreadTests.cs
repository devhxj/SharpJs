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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          const value = 0;
          const array2 = CreateArray(Int32Array, 1 + array.length | 0, "System.Int32", null);
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array2, null), value, GetSpanLength(value2)));
          SetArrayElement(array2, value + GetSpanLength(value2) | 0, x | 0, false);
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = x;
          array4[1] = 1;
          const array = array4;
          const value = 0;
          const array2 = CreateArray(Int32Array, 1 + array.length | 0, "System.Int32", null);
          SetArrayElement(array2, value, x | 0, false);
          const value3 = value + 1 | 0;
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array2, null), value3, GetSpanLength(value2)));
          value3 + GetSpanLength(value2) | 0;
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = x;
          array4[1] = 1;
          const value7 = x;
          x = value7 + 1 | 0;
          value = value7;
          const array = array4;
          const value2 = 0;
          const array2 = CreateArray(Int32Array, 2 + array.length | 0, "System.Int32", null);
          SetArrayElement(array2, value2, value | 0, false);
          const value4 = value2 + 1 | 0;
          let value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array2, null), value4, GetSpanLength(value3)));
          const value5 = value4 + GetSpanLength(value3) | 0;
          const value6 = x;
          x = value6 + 1 | 0;
          SetArrayElement(array2, value5, value6 | 0, false);
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let array;
          const array5 = CreateArray(Int32Array, 2, "System.Int32", null);
          array5[0] = x;
          array5[1] = 1;
          const value7 = array = array5;
          const value = 3;
          const array2 = value7;
          const value2 = 0;
          const array3 = CreateArray(Int32Array, 1 + (EnsureNotNull(array).length + EnsureNotNull(array2).length | 0) | 0, "System.Int32", null);
          let value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array3, null), value2, GetSpanLength(value3)));
          const value5 = value2 + GetSpanLength(value3) | 0;
          SetArrayElement(array3, value5, value | 0, false);
          const value6 = value5 + 1 | 0;
          let value4 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value4, $v => {
            value4 = $v;
          }), SliceSpan(WritableSpan(array3, null), value6, GetSpanLength(value4)));
          value6 + GetSpanLength(value4) | 0;
          let total = 0;
          const array4 = array3;
          for (const item of array4) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          const value = 0;
          const array3 = CreateArray(Int32Array, 1 + (array.length + array2.length | 0) | 0, "System.Int32", null);
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array3, null), value, GetSpanLength(value2)));
          const value4 = value + GetSpanLength(value2) | 0;
          let value3 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array3, null), value4, GetSpanLength(value3)));
          SetArrayElement(array3, value4 + GetSpanLength(value3) | 0, 1, false);
          let total = 0;
          const array4 = array3;
          for (const item of array4) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          const array6 = CreateArray(Int32Array, 1, "System.Int32", null);
          const value5 = x;
          x = value5 + 1 | 0;
          array6[0] = value5;
          const array2 = array6;
          const array3 = array;
          const value = 0;
          const array4 = CreateArray(Int32Array, 1 + (array2.length + array3.length | 0) | 0, "System.Int32", null);
          let value2 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array4, null), value, GetSpanLength(value2)));
          const value4 = value + GetSpanLength(value2) | 0;
          let value3 = SpanFromArray(array3);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array4, null), value4, GetSpanLength(value3)));
          SetArrayElement(array4, value4 + GetSpanLength(value3) | 0, x | 0, false);
          let total = 0;
          const array5 = array4;
          for (const item of array5) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = Empty("System.Int32[]", $array$int32);
          const value = 0;
          const array2 = CreateArray(Int32Array, 1 + EnsureNotNull(array).length | 0, "System.Int32", null);
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array2, null), value, GetSpanLength(value2)));
          SetArrayElement(array2, value + GetSpanLength(value2) | 0, x | 0, false);
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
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
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = Empty("System.Int32[]", $array$int32);
          const value = 0;
          const array2 = CreateArray(Int32Array, 1 + EnsureNotNull(array).length | 0, "System.Int32", null);
          SetArrayElement(array2, value, x | 0, false);
          const value3 = value + 1 | 0;
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array2, null), value3, GetSpanLength(value2)));
          value3 + GetSpanLength(value2) | 0;
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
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
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          const value8 = Empty("System.Int32[]", $array$int32);
          const value7 = x;
          x = value7 + 1 | 0;
          value = value7;
          const array = value8;
          const value2 = 0;
          const array2 = CreateArray(Int32Array, 2 + EnsureNotNull(array).length | 0, "System.Int32", null);
          SetArrayElement(array2, value2, value | 0, false);
          const value4 = value2 + 1 | 0;
          let value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array2, null), value4, GetSpanLength(value3)));
          const value5 = value4 + GetSpanLength(value3) | 0;
          const value6 = x;
          x = value6 + 1 | 0;
          SetArrayElement(array2, value5, value6 | 0, false);
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyRepeat() => Check(
        """
        public static int Run(int x)
        {
            var a = Array.Empty<int>();
            int[] b = [..a, 3, ..a];
            int sum = 0;
            foreach (int v in b)
                sum = sum * 7 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let array;
          const value7 = array = Empty("System.Int32[]", $array$int32);
          const value = 3;
          const array2 = value7;
          const value2 = 0;
          const array3 = CreateArray(Int32Array, 1 + (EnsureNotNull(array).length + EnsureNotNull(array2).length | 0) | 0, "System.Int32", null);
          let value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array3, null), value2, GetSpanLength(value3)));
          const value5 = value2 + GetSpanLength(value3) | 0;
          SetArrayElement(array3, value5, value | 0, false);
          const value6 = value5 + 1 | 0;
          let value4 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value4, $v => {
            value4 = $v;
          }), SliceSpan(WritableSpan(array3, null), value6, GetSpanLength(value4)));
          value6 + GetSpanLength(value4) | 0;
          let total = 0;
          const array4 = array3;
          for (const item of array4) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = Empty("System.Int32[]", $array$int32);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          const value = 0;
          const array3 = CreateArray(Int32Array, 1 + (EnsureNotNull(array).length + array2.length | 0) | 0, "System.Int32", null);
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array3, null), value, GetSpanLength(value2)));
          const value4 = value + GetSpanLength(value2) | 0;
          let value3 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array3, null), value4, GetSpanLength(value3)));
          SetArrayElement(array3, value4 + GetSpanLength(value3) | 0, 1, false);
          let total = 0;
          const array4 = array3;
          for (const item of array4) {
            total = Math.imul(total, 7) + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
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
        import { CreateArray, Empty, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = Empty("System.Int32[]", $array$int32);
          const array6 = CreateArray(Int32Array, 1, "System.Int32", null);
          const value5 = x;
          x = value5 + 1 | 0;
          array6[0] = value5;
          const array2 = array6;
          const array3 = array;
          const value = 0;
          const array4 = CreateArray(Int32Array, 1 + (array2.length + EnsureNotNull(array3).length | 0) | 0, "System.Int32", null);
          let value2 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array4, null), value, GetSpanLength(value2)));
          const value4 = value + GetSpanLength(value2) | 0;
          let value3 = SpanFromArray(array3);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array4, null), value4, GetSpanLength(value3)));
          SetArrayElement(array4, value4 + GetSpanLength(value3) | 0, x | 0, false);
          let total = 0;
          const array5 = array4;
          for (const item of array5) {
            total = Math.imul(total, 7) + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array3 = CreateArray(Int32Array, 2, "System.Int32", null);
          array3[0] = x;
          array3[1] = 1;
          let value = SpanFromArray(array3);
          const value2 = 0;
          const array = CreateArray(Int32Array, 1 + GetSpanLength(value) | 0, "System.Int32", null);
          CopySpanTo(CreateReference(() => value, $v => {
            value = $v;
          }), SliceSpan(WritableSpan(array, null), value2, GetSpanLength(value)));
          SetArrayElement(array, value2 + GetSpanLength(value) | 0, x | 0, false);
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array3 = CreateArray(Int32Array, 2, "System.Int32", null);
          array3[0] = x;
          array3[1] = 1;
          let value = SpanFromArray(array3);
          const value2 = 0;
          const array = CreateArray(Int32Array, 1 + GetSpanLength(value) | 0, "System.Int32", null);
          SetArrayElement(array, value2, x | 0, false);
          const value3 = value2 + 1 | 0;
          CopySpanTo(CreateReference(() => value, $v => {
            value = $v;
          }), SliceSpan(WritableSpan(array, null), value3, GetSpanLength(value)));
          value3 + GetSpanLength(value) | 0;
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          const array3 = CreateArray(Int32Array, 2, "System.Int32", null);
          array3[0] = x;
          array3[1] = 1;
          const value8 = SpanFromArray(array3);
          const value7 = x;
          x = value7 + 1 | 0;
          value = value7;
          let value2 = value8;
          const value3 = 0;
          const array = CreateArray(Int32Array, 2 + GetSpanLength(value2) | 0, "System.Int32", null);
          SetArrayElement(array, value3, value | 0, false);
          const value4 = value3 + 1 | 0;
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array, null), value4, GetSpanLength(value2)));
          const value5 = value4 + GetSpanLength(value2) | 0;
          const value6 = x;
          x = value6 + 1 | 0;
          SetArrayElement(array, value5, value6 | 0, false);
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array3 = CreateArray(Int32Array, 2, "System.Int32", null);
          array3[0] = x;
          array3[1] = 1;
          const value7 = SpanFromArray(array3);
          let value = value7;
          const value2 = 3;
          let value3 = value7;
          const value4 = 0;
          const array = CreateArray(Int32Array, 1 + (GetSpanLength(value) + GetSpanLength(value3) | 0) | 0, "System.Int32", null);
          CopySpanTo(CreateReference(() => value, $v => {
            value = $v;
          }), SliceSpan(WritableSpan(array, null), value4, GetSpanLength(value)));
          const value5 = value4 + GetSpanLength(value) | 0;
          SetArrayElement(array, value5, value2 | 0, false);
          const value6 = value5 + 1 | 0;
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array, null), value6, GetSpanLength(value3)));
          value6 + GetSpanLength(value3) | 0;
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = x;
          array4[1] = 1;
          let value = SpanFromArray(array4);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          const value2 = 0;
          const array2 = CreateArray(Int32Array, 1 + (GetSpanLength(value) + array.length | 0) | 0, "System.Int32", null);
          CopySpanTo(CreateReference(() => value, $v => {
            value = $v;
          }), SliceSpan(WritableSpan(array2, null), value2, GetSpanLength(value)));
          const value4 = value2 + GetSpanLength(value) | 0;
          let value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array2, null), value4, GetSpanLength(value3)));
          SetArrayElement(array2, value4 + GetSpanLength(value3) | 0, 1, false);
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array5 = CreateArray(Int32Array, 2, "System.Int32", null);
          array5[0] = x;
          array5[1] = 1;
          const value = SpanFromArray(array5);
          const array4 = CreateArray(Int32Array, 1, "System.Int32", null);
          const value6 = x;
          x = value6 + 1 | 0;
          array4[0] = value6;
          const array = array4;
          let value2 = value;
          const value3 = 0;
          const array2 = CreateArray(Int32Array, 1 + (array.length + GetSpanLength(value2) | 0) | 0, "System.Int32", null);
          let value4 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value4, $v => {
            value4 = $v;
          }), SliceSpan(WritableSpan(array2, null), value3, GetSpanLength(value4)));
          const value5 = value3 + GetSpanLength(value4) | 0;
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array2, null), value5, GetSpanLength(value2)));
          SetArrayElement(array2, value5 + GetSpanLength(value2) | 0, x | 0, false);
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let array;
          let array4;
          let array5;
          array = x >= 0 ? (array5 = CreateArray(Int32Array, 2, "System.Int32", null), SetArrayElement(array5, 0, 1, false), SetArrayElement(array5, 1, x | 0, false), array5) : (array4 = CreateArray(Int32Array, 1, "System.Int32", null), SetArrayElement(array4, 0, x | 0, false), array4);
          const value = 0;
          const array2 = CreateArray(Int32Array, 1 + EnsureNotNull(array).length | 0, "System.Int32", null);
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array2, null), value, GetSpanLength(value2)));
          SetArrayElement(array2, value + GetSpanLength(value2) | 0, x | 0, false);
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let array4;
          let array5;
          const array = x >= 0 ? (array5 = CreateArray(Int32Array, 2, "System.Int32", null), SetArrayElement(array5, 0, 1, false), SetArrayElement(array5, 1, x | 0, false), array5) : (array4 = CreateArray(Int32Array, 1, "System.Int32", null), SetArrayElement(array4, 0, x | 0, false), array4);
          const value = 0;
          const array2 = CreateArray(Int32Array, 1 + EnsureNotNull(array).length | 0, "System.Int32", null);
          SetArrayElement(array2, value, x | 0, false);
          const value3 = value + 1 | 0;
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array2, null), value3, GetSpanLength(value2)));
          value3 + GetSpanLength(value2) | 0;
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, CreateEmptySpan, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value3 = CreateEmptySpan();
          let merged;
          if (x >= 0) {
            merged = CreateArray(Int32Array, 2, "System.Int32", null);
            SetArrayElement(merged, 0, 1, false);
            SetArrayElement(merged, 1, x | 0, false);
          } else {
            merged = CreateArray(Int32Array, 1, "System.Int32", null);
            SetArrayElement(merged, 0, x | 0, false);
          }
          const value7 = x;
          x = value7 + 1 | 0;
          const value = value7;
          const array = merged;
          const value2 = 0;
          const array2 = CreateArray(Int32Array, 2 + EnsureNotNull(array).length | 0, "System.Int32", null);
          SetArrayElement(array2, value2, value | 0, false);
          const value4 = value2 + 1 | 0;
          value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array2, null), value4, GetSpanLength(value3)));
          const value5 = value4 + GetSpanLength(value3) | 0;
          const value6 = x;
          x = value6 + 1 | 0;
          SetArrayElement(array2, value5, value6 | 0, false);
          let total = 0;
          const array3 = array2;
          let total2 = 0;
          while (true) {
            if (total2 >= (array3.length | 0)) {
              break;
            }
            total = Math.imul(total, 7) + (array3[total2] ?? ThrowIndexOutOfRange()) | 0;
            total2 = total2 + 1 | 0;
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
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let array;
          let array5;
          let array6;
          const value7 = array = x >= 0 ? (array6 = CreateArray(Int32Array, 2, "System.Int32", null), SetArrayElement(array6, 0, 1, false), SetArrayElement(array6, 1, x | 0, false), array6) : (array5 = CreateArray(Int32Array, 1, "System.Int32", null), SetArrayElement(array5, 0, x | 0, false), array5);
          const value = 3;
          const array2 = value7;
          const value2 = 0;
          const array3 = CreateArray(Int32Array, 1 + (EnsureNotNull(array).length + EnsureNotNull(array2).length | 0) | 0, "System.Int32", null);
          let value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array3, null), value2, GetSpanLength(value3)));
          const value5 = value2 + GetSpanLength(value3) | 0;
          SetArrayElement(array3, value5, value | 0, false);
          const value6 = value5 + 1 | 0;
          let value4 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value4, $v => {
            value4 = $v;
          }), SliceSpan(WritableSpan(array3, null), value6, GetSpanLength(value4)));
          value6 + GetSpanLength(value4) | 0;
          let total = 0;
          const array4 = array3;
          for (const item of array4) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let array;
          let array5;
          let array6;
          array = x >= 0 ? (array6 = CreateArray(Int32Array, 2, "System.Int32", null), SetArrayElement(array6, 0, 1, false), SetArrayElement(array6, 1, x | 0, false), array6) : (array5 = CreateArray(Int32Array, 1, "System.Int32", null), SetArrayElement(array5, 0, x | 0, false), array5);
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          const value = 0;
          const array3 = CreateArray(Int32Array, 1 + (EnsureNotNull(array).length + array2.length | 0) | 0, "System.Int32", null);
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array3, null), value, GetSpanLength(value2)));
          const value4 = value + GetSpanLength(value2) | 0;
          let value3 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array3, null), value4, GetSpanLength(value3)));
          SetArrayElement(array3, value4 + GetSpanLength(value3) | 0, 1, false);
          let total = 0;
          const array4 = array3;
          for (const item of array4) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, CreateEmptySpan, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value2 = CreateEmptySpan();
          let value3 = CreateEmptySpan();
          let merged;
          if (x >= 0) {
            merged = CreateArray(Int32Array, 2, "System.Int32", null);
            SetArrayElement(merged, 0, 1, false);
            SetArrayElement(merged, 1, x | 0, false);
          } else {
            merged = CreateArray(Int32Array, 1, "System.Int32", null);
            SetArrayElement(merged, 0, x | 0, false);
          }
          const array = merged;
          const array6 = CreateArray(Int32Array, 1, "System.Int32", null);
          const value5 = x;
          x = value5 + 1 | 0;
          array6[0] = value5;
          const array2 = array6;
          const array3 = array;
          const value = 0;
          const array4 = CreateArray(Int32Array, 1 + (array2.length + EnsureNotNull(array3).length | 0) | 0, "System.Int32", null);
          value2 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array4, null), value, GetSpanLength(value2)));
          const value4 = value + GetSpanLength(value2) | 0;
          value3 = SpanFromArray(array3);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array4, null), value4, GetSpanLength(value3)));
          SetArrayElement(array4, value4 + GetSpanLength(value3) | 0, x | 0, false);
          let total = 0;
          const array5 = array4;
          let total2 = 0;
          while (true) {
            if (total2 >= (array5.length | 0)) {
              break;
            }
            total = Math.imul(total, 7) + (array5[total2] ?? ThrowIndexOutOfRange()) | 0;
            total2 = total2 + 1 | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          const value4 = x;
          x = value4 + 1 | 0;
          array4[0] = value4;
          const value3 = x;
          x = value3 + 1 | 0;
          array4[1] = value3;
          const array = array4;
          const value = 0;
          const array2 = CreateArray(Int32Array, 1 + array.length | 0, "System.Int32", null);
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array2, null), value, GetSpanLength(value2)));
          SetArrayElement(array2, value + GetSpanLength(value2) | 0, x | 0, false);
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          const value6 = x;
          x = value6 + 1 | 0;
          array4[0] = value6;
          const value5 = x;
          x = value5 + 1 | 0;
          array4[1] = value5;
          const value = x;
          const array = array4;
          const value2 = 0;
          const array2 = CreateArray(Int32Array, 1 + array.length | 0, "System.Int32", null);
          SetArrayElement(array2, value2, value | 0, false);
          const value4 = value2 + 1 | 0;
          let value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array2, null), value4, GetSpanLength(value3)));
          value4 + GetSpanLength(value3) | 0;
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          const value9 = x;
          x = value9 + 1 | 0;
          array4[0] = value9;
          const value8 = x;
          x = value8 + 1 | 0;
          array4[1] = value8;
          const value7 = x;
          x = value7 + 1 | 0;
          value = value7;
          const array = array4;
          const value2 = 0;
          const array2 = CreateArray(Int32Array, 2 + array.length | 0, "System.Int32", null);
          SetArrayElement(array2, value2, value | 0, false);
          const value4 = value2 + 1 | 0;
          let value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array2, null), value4, GetSpanLength(value3)));
          const value5 = value4 + GetSpanLength(value3) | 0;
          const value6 = x;
          x = value6 + 1 | 0;
          SetArrayElement(array2, value5, value6 | 0, false);
          let total = 0;
          const array3 = array2;
          for (const item of array3) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array5 = CreateArray(Int32Array, 2, "System.Int32", null);
          const value8 = x;
          x = value8 + 1 | 0;
          array5[0] = value8;
          const value7 = x;
          x = value7 + 1 | 0;
          array5[1] = value7;
          const array = array5;
          const value = 3;
          const array2 = array5;
          const value2 = 0;
          const array3 = CreateArray(Int32Array, 1 + (array.length + array2.length | 0) | 0, "System.Int32", null);
          let value3 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array3, null), value2, GetSpanLength(value3)));
          const value5 = value2 + GetSpanLength(value3) | 0;
          SetArrayElement(array3, value5, value | 0, false);
          const value6 = value5 + 1 | 0;
          let value4 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value4, $v => {
            value4 = $v;
          }), SliceSpan(WritableSpan(array3, null), value6, GetSpanLength(value4)));
          value6 + GetSpanLength(value4) | 0;
          let total = 0;
          const array4 = array3;
          for (const item of array4) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array5 = CreateArray(Int32Array, 2, "System.Int32", null);
          const value6 = x;
          x = value6 + 1 | 0;
          array5[0] = value6;
          const value5 = x;
          x = value5 + 1 | 0;
          array5[1] = value5;
          const array = array5;
          const array2 = CreateArray(Int32Array, 2, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          const value = 0;
          const array3 = CreateArray(Int32Array, 1 + (array.length + array2.length | 0) | 0, "System.Int32", null);
          let value2 = SpanFromArray(array);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array3, null), value, GetSpanLength(value2)));
          const value4 = value + GetSpanLength(value2) | 0;
          let value3 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array3, null), value4, GetSpanLength(value3)));
          SetArrayElement(array3, value4 + GetSpanLength(value3) | 0, 1, false);
          let total = 0;
          const array4 = array3;
          for (const item of array4) {
            total = Math.imul(total, 7) + item | 0;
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
        import { CreateArray, SetArrayElement } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array7 = CreateArray(Int32Array, 2, "System.Int32", null);
          const value7 = x;
          x = value7 + 1 | 0;
          array7[0] = value7;
          const value6 = x;
          x = value6 + 1 | 0;
          array7[1] = value6;
          const array = array7;
          const array6 = CreateArray(Int32Array, 1, "System.Int32", null);
          const value5 = x;
          x = value5 + 1 | 0;
          array6[0] = value5;
          const array2 = array6;
          const array3 = array;
          const value = 0;
          const array4 = CreateArray(Int32Array, 1 + (array2.length + array3.length | 0) | 0, "System.Int32", null);
          let value2 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value2, $v => {
            value2 = $v;
          }), SliceSpan(WritableSpan(array4, null), value, GetSpanLength(value2)));
          const value4 = value + GetSpanLength(value2) | 0;
          let value3 = SpanFromArray(array3);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array4, null), value4, GetSpanLength(value3)));
          SetArrayElement(array4, value4 + GetSpanLength(value3) | 0, x | 0, false);
          let total = 0;
          const array5 = array4;
          for (const item of array5) {
            total = Math.imul(total, 7) + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
