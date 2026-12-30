using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class SpanOffsetTests : SyntaxTest
{
    [Fact]
    public Task SbyteOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int8Array, 5, "System.SByte", null);
          array2[1] = x << 24 >> 24;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 24 >> 24;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int8Array, 5, "System.SByte", null);
          array2[1] = x << 24 >> 24;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 24 >> 24;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteFill() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((sbyte)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int8Array, 5, "System.SByte", null);
          array2[1] = x << 24 >> 24;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 24 >> 24;
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), x << 24 >> 24);
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteByRef() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int8Array, 5, "System.SByte", null);
          array[1] = x << 24 >> 24;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) << 24 >> 24;
          let value = WritableFrom(array, 1, null);
          let total2 = 0;
          while (true) {
            if (total2 >= (GetSpanLength(value) | 0)) {
              break;
            }
            const reference = GetSpanItemReference(value, total2);
            const value2 = (reference.get() + 1 | 0) << 24 >> 24;
            reference.set(value2 | 0);
            total2 = total2 + 1 | 0;
          }
          let total = 0;
          const array2 = array;
          let total3 = 0;
          while (true) {
            if (total3 >= (array2.length | 0)) {
              break;
            }
            total = Math.imul(total, 31) + (array2[total3] ?? ThrowIndexOutOfRange()) | 0;
            total3 = total3 + 1 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteRange() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int8Array, 5, "System.SByte", null);
          array2[1] = x << 24 >> 24;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 24 >> 24;
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(value6 | 0);
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteReadonly() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            ReadOnlySpan<sbyte> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int8Array, 5, "System.SByte", null);
          array[1] = x << 24 >> 24;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) << 24 >> 24;
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set((value3 + 1 | 0) << 24 >> 24);
          return GetSpanItemReference(value2, 0).get();
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteIndex() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Int8Array, 5, "System.SByte", null);
          array2[1] = x << 24 >> 24;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 24 >> 24;
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(value3 | 0);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteSnapshot() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int8Array, 5, "System.SByte", null);
          array[1] = x << 24 >> 24;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) << 24 >> 24;
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.SByte[]", $array$int8);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set((value2 + 1 | 0) << 24 >> 24);
          return Math.imul(GetArrayElement(value3, 0, false) << 24 >> 24, 10) + GetSpanItemReference(value, 0).get() | 0;
        }

        function $array$int8($length) {
          return CreateArray(Int8Array, $length, "System.SByte", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteAlias() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            ref sbyte v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int8Array, 5, "System.SByte", null);
          array2[1] = x << 24 >> 24;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 24 >> 24;
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(value3 | 0);
          const value2 = reference2.get();
          reference2.set((value2 + 1 | 0) << 24 >> 24);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int8Array, 5, "System.SByte", null);
          array[1] = x << 24 >> 24;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) << 24 >> 24;
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(value2 | 0);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + item | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SbyteRebind() => Check(
        """
        public static int Run(int x)
        {
            sbyte[] a = [default, (sbyte)x, (sbyte)2, (sbyte)3, (sbyte)(x + 1)];
            Span<sbyte> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int8Array, 5, "System.SByte", null);
          array2[1] = x << 24 >> 24;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 24 >> 24;
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(value2 | 0);
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint8Array, 5, "System.Byte", null);
          array2[1] = x & 255;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 255;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint8Array, 5, "System.Byte", null);
          array2[1] = x & 255;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 255;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteFill() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((byte)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint8Array, 5, "System.Byte", null);
          array2[1] = x & 255;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 255;
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), x & 255);
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteByRef() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint8Array, 5, "System.Byte", null);
          array[1] = x & 255;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 255;
          let value = WritableFrom(array, 1, null);
          let total2 = 0;
          while (true) {
            if (total2 >= (GetSpanLength(value) | 0)) {
              break;
            }
            const reference = GetSpanItemReference(value, total2);
            const value2 = (reference.get() + 1 | 0) & 255;
            reference.set(value2 | 0);
            total2 = total2 + 1 | 0;
          }
          let total = 0;
          const array2 = array;
          let total3 = 0;
          while (true) {
            if (total3 >= (array2.length | 0)) {
              break;
            }
            total = Math.imul(total, 31) + (array2[total3] ?? ThrowIndexOutOfRange()) | 0;
            total3 = total3 + 1 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteRange() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint8Array, 5, "System.Byte", null);
          array2[1] = x & 255;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 255;
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(value6 | 0);
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteReadonly() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            ReadOnlySpan<byte> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint8Array, 5, "System.Byte", null);
          array[1] = x & 255;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 255;
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set((value3 + 1 | 0) & 255);
          return GetSpanItemReference(value2, 0).get();
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteIndex() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Uint8Array, 5, "System.Byte", null);
          array2[1] = x & 255;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 255;
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(value3 | 0);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteSnapshot() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint8Array, 5, "System.Byte", null);
          array[1] = x & 255;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 255;
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.Byte[]", $array$uint8);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set((value2 + 1 | 0) & 255);
          return Math.imul(GetArrayElement(value3, 0, false) & 255, 10) + GetSpanItemReference(value, 0).get() | 0;
        }

        function $array$uint8($length) {
          return CreateArray(Uint8Array, $length, "System.Byte", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteAlias() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            ref byte v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint8Array, 5, "System.Byte", null);
          array2[1] = x & 255;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 255;
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(value3 | 0);
          const value2 = reference2.get();
          reference2.set((value2 + 1 | 0) & 255);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint8Array, 5, "System.Byte", null);
          array[1] = x & 255;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 255;
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(value2 | 0);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + item | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteRebind() => Check(
        """
        public static int Run(int x)
        {
            byte[] a = [default, (byte)x, (byte)2, (byte)3, (byte)(x + 1)];
            Span<byte> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint8Array, 5, "System.Byte", null);
          array2[1] = x & 255;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 255;
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(value2 | 0);
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int16Array, 5, "System.Int16", null);
          array2[1] = x << 16 >> 16;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 16 >> 16;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int16Array, 5, "System.Int16", null);
          array2[1] = x << 16 >> 16;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 16 >> 16;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortFill() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((short)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int16Array, 5, "System.Int16", null);
          array2[1] = x << 16 >> 16;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 16 >> 16;
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), x << 16 >> 16);
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortByRef() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int16Array, 5, "System.Int16", null);
          array[1] = x << 16 >> 16;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) << 16 >> 16;
          let value = WritableFrom(array, 1, null);
          let total2 = 0;
          while (true) {
            if (total2 >= (GetSpanLength(value) | 0)) {
              break;
            }
            const reference = GetSpanItemReference(value, total2);
            const value2 = (reference.get() + 1 | 0) << 16 >> 16;
            reference.set(value2 | 0);
            total2 = total2 + 1 | 0;
          }
          let total = 0;
          const array2 = array;
          let total3 = 0;
          while (true) {
            if (total3 >= (array2.length | 0)) {
              break;
            }
            total = Math.imul(total, 31) + (array2[total3] ?? ThrowIndexOutOfRange()) | 0;
            total3 = total3 + 1 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortRange() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int16Array, 5, "System.Int16", null);
          array2[1] = x << 16 >> 16;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 16 >> 16;
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(value6 | 0);
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortReadonly() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            ReadOnlySpan<short> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int16Array, 5, "System.Int16", null);
          array[1] = x << 16 >> 16;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) << 16 >> 16;
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set((value3 + 1 | 0) << 16 >> 16);
          return GetSpanItemReference(value2, 0).get();
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortIndex() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Int16Array, 5, "System.Int16", null);
          array2[1] = x << 16 >> 16;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 16 >> 16;
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(value3 | 0);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortSnapshot() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int16Array, 5, "System.Int16", null);
          array[1] = x << 16 >> 16;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) << 16 >> 16;
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.Int16[]", $array$int16);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set((value2 + 1 | 0) << 16 >> 16);
          return Math.imul(GetArrayElement(value3, 0, false) << 16 >> 16, 10) + GetSpanItemReference(value, 0).get() | 0;
        }

        function $array$int16($length) {
          return CreateArray(Int16Array, $length, "System.Int16", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortAlias() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            ref short v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int16Array, 5, "System.Int16", null);
          array2[1] = x << 16 >> 16;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 16 >> 16;
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(value3 | 0);
          const value2 = reference2.get();
          reference2.set((value2 + 1 | 0) << 16 >> 16);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int16Array, 5, "System.Int16", null);
          array[1] = x << 16 >> 16;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) << 16 >> 16;
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(value2 | 0);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + item | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortRebind() => Check(
        """
        public static int Run(int x)
        {
            short[] a = [default, (short)x, (short)2, (short)3, (short)(x + 1)];
            Span<short> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int16Array, 5, "System.Int16", null);
          array2[1] = x << 16 >> 16;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) << 16 >> 16;
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(value2 | 0);
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortFill() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((ushort)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), x & 65535);
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortByRef() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array[1] = x & 65535;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 65535;
          let value = WritableFrom(array, 1, null);
          let total2 = 0;
          while (true) {
            if (total2 >= (GetSpanLength(value) | 0)) {
              break;
            }
            const reference = GetSpanItemReference(value, total2);
            const value2 = (reference.get() + 1 | 0) & 65535;
            reference.set(value2 | 0);
            total2 = total2 + 1 | 0;
          }
          let total = 0;
          const array2 = array;
          let total3 = 0;
          while (true) {
            if (total3 >= (array2.length | 0)) {
              break;
            }
            total = Math.imul(total, 31) + (array2[total3] ?? ThrowIndexOutOfRange()) | 0;
            total3 = total3 + 1 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortRange() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(value6 | 0);
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortReadonly() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            ReadOnlySpan<ushort> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array[1] = x & 65535;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 65535;
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set((value3 + 1 | 0) & 65535);
          return GetSpanItemReference(value2, 0).get();
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortIndex() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(value3 | 0);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortSnapshot() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array[1] = x & 65535;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 65535;
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.UInt16[]", $array$uint16);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set((value2 + 1 | 0) & 65535);
          return Math.imul(GetArrayElement(value3, 0, false) & 65535, 10) + GetSpanItemReference(value, 0).get() | 0;
        }

        function $array$uint16($length) {
          return CreateArray(Uint16Array, $length, "System.UInt16", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortAlias() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            ref ushort v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(value3 | 0);
          const value2 = reference2.get();
          reference2.set((value2 + 1 | 0) & 65535);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array[1] = x & 65535;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 65535;
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(value2 | 0);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + item | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UshortRebind() => Check(
        """
        public static int Run(int x)
        {
            ushort[] a = [default, (ushort)x, (ushort)2, (ushort)3, (ushort)(x + 1)];
            Span<ushort> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.UInt16", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(value2 | 0);
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.Char", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.Char", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharFill() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((char)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.Char", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), x & 65535);
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharByRef() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 5, "System.Char", null);
          array[1] = x & 65535;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 65535;
          let value = WritableFrom(array, 1, null);
          let total2 = 0;
          while (true) {
            if (total2 >= (GetSpanLength(value) | 0)) {
              break;
            }
            const reference = GetSpanItemReference(value, total2);
            const value2 = (reference.get() + 1 | 0) & 65535;
            reference.set(value2 | 0);
            total2 = total2 + 1 | 0;
          }
          let total = 0;
          const array2 = array;
          let total3 = 0;
          while (true) {
            if (total3 >= (array2.length | 0)) {
              break;
            }
            total = Math.imul(total, 31) + (array2[total3] ?? ThrowIndexOutOfRange()) | 0;
            total3 = total3 + 1 | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharRange() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.Char", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(value6 | 0);
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharReadonly() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            ReadOnlySpan<char> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 5, "System.Char", null);
          array[1] = x & 65535;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 65535;
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set((value3 + 1 | 0) & 65535);
          return GetSpanItemReference(value2, 0).get();
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharIndex() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Uint16Array, 5, "System.Char", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(value3 | 0);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharSnapshot() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 5, "System.Char", null);
          array[1] = x & 65535;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 65535;
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.Char[]", $array$char);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set((value2 + 1 | 0) & 65535);
          return Math.imul(GetArrayElement(value3, 0, false) & 65535, 10) + GetSpanItemReference(value, 0).get() | 0;
        }

        function $array$char($length) {
          return CreateArray(Uint16Array, $length, "System.Char", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharAlias() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            ref char v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.Char", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(value3 | 0);
          const value2 = reference2.get();
          reference2.set((value2 + 1 | 0) & 65535);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint16Array, 5, "System.Char", null);
          array[1] = x & 65535;
          array[2] = 2;
          array[3] = 3;
          array[4] = (x + 1 | 0) & 65535;
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(value2 | 0);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + item | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharRebind() => Check(
        """
        public static int Run(int x)
        {
            char[] a = [default, (char)x, (char)2, (char)3, (char)(x + 1)];
            Span<char> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint16Array, 5, "System.Char", null);
          array2[1] = x & 65535;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = (x + 1 | 0) & 65535;
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(value2 | 0);
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 5, "System.Int32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 5, "System.Int32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntFill() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((int)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 5, "System.Int32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), x);
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntByRef() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 5, "System.Int32", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          for (let i = 0; i < (GetSpanLength(value) | 0); i++) {
            const reference = GetSpanItemReference(value, i);
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + item | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntRange() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 5, "System.Int32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(value6 | 0);
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntReadonly() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            ReadOnlySpan<int> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 5, "System.Int32", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set(value3 + 1 | 0);
          return GetSpanItemReference(value2, 0).get();
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntIndex() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Int32Array, 5, "System.Int32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(value3 | 0);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntSnapshot() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 5, "System.Int32", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.Int32[]", $array$int32);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set(value2 + 1 | 0);
          return Math.imul(GetArrayElement(value3, 0, false) | 0, 10) + GetSpanItemReference(value, 0).get() | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntAlias() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            ref int v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 5, "System.Int32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(value3 | 0);
          const value2 = reference2.get();
          reference2.set(value2 + 1 | 0);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 5, "System.Int32", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(value2 | 0);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + item | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntRebind() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [default, (int)x, (int)2, (int)3, (int)(x + 1)];
            Span<int> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 5, "System.Int32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(value2 | 0);
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + array[i] | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintFill() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((uint)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), x);
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintByRef() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          for (let i = 0; i < (GetSpanLength(value) | 0); i++) {
            const reference = GetSpanItemReference(value, i);
            const value2 = reference.get();
            reference.set(value2 + 1 | 0);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + (item | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintRange() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(value6 | 0);
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintReadonly() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            ReadOnlySpan<uint> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set(value3 + 1 | 0);
          return GetSpanItemReference(value2, 0).get();
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintIndex() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(value3 | 0);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintSnapshot() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.UInt32[]", $array$uint32);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set(value2 + 1 | 0);
          return Math.imul(GetArrayElement(value3, 0, false) | 0, 10) + GetSpanItemReference(value, 0).get() | 0;
        }

        function $array$uint32($length) {
          return CreateArray(Uint32Array, $length, "System.UInt32", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintAlias() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            ref uint v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(value3 | 0);
          const value2 = reference2.get();
          reference2.set(value2 + 1 | 0);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(value2 | 0);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + (item | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UintRebind() => Check(
        """
        public static int Run(int x)
        {
            uint[] a = [default, (uint)x, (uint)2, (uint)3, (uint)(x + 1)];
            Span<uint> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Uint32Array, 5, "System.UInt32", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(value2 | 0);
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongFill() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((long)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), x);
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongByRef() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          for (let i = 0; i < (GetSpanLength(value) | 0); i++) {
            const reference = GetSpanItemReference(value, i);
            const value2 = reference.get();
            reference.set(value2 + 1);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + (item | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongRange() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(value6);
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongReadonly() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            ReadOnlySpan<long> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set(value3 + 1);
          return GetSpanItemReference(value2, 0).get() | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongIndex() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(value3);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongSnapshot() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.Int64[]", $array$int64);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set(value2 + 1);
          return Math.imul(GetArrayElement(value3, 0, false) | 0, 10) + (GetSpanItemReference(value, 0).get() | 0) | 0;
        }

        function $array$int64($length) {
          return CreateArray(Float64Array, $length, "System.Int64", null, "BigInt64");
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongAlias() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            ref long v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(value3);
          const value2 = reference2.get();
          reference2.set(value2 + 1);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(value2);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + (item | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongRebind() => Check(
        """
        public static int Run(int x)
        {
            long[] a = [default, (long)x, (long)2, (long)3, (long)(x + 1)];
            Span<long> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Int64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(value2);
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongFill() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((ulong)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), x);
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongByRef() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          for (let i = 0; i < (GetSpanLength(value) | 0); i++) {
            const reference = GetSpanItemReference(value, i);
            const value2 = reference.get();
            reference.set(value2 + 1);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + (item | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongRange() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(value6);
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongReadonly() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            ReadOnlySpan<ulong> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set(value3 + 1);
          return GetSpanItemReference(value2, 0).get() | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongIndex() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(value3);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongSnapshot() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.UInt64[]", $array$uint64);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set(value2 + 1);
          return Math.imul(GetArrayElement(value3, 0, false) | 0, 10) + (GetSpanItemReference(value, 0).get() | 0) | 0;
        }

        function $array$uint64($length) {
          return CreateArray(Float64Array, $length, "System.UInt64", null, "BigInt64");
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongAlias() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            ref ulong v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(value3);
          const value2 = reference2.get();
          reference2.set(value2 + 1);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(value2);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + (item | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UlongRebind() => Check(
        """
        public static int Run(int x)
        {
            ulong[] a = [default, (ulong)x, (ulong)2, (ulong)3, (ulong)(x + 1)];
            Span<ulong> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.UInt64", null, "BigInt64");
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(value2);
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + (array[i] | 0) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float32Array, 5, "System.Single", null);
          array2[1] = Math.fround(x);
          array2[2] = Math.fround(2);
          array2[3] = Math.fround(3);
          array2[4] = Math.fround(x + 1 | 0);
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float32Array, 5, "System.Single", null);
          array2[1] = Math.fround(x);
          array2[2] = Math.fround(2);
          array2[3] = Math.fround(3);
          array2[4] = Math.fround(x + 1 | 0);
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatFill() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((float)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float32Array, 5, "System.Single", null);
          array2[1] = Math.fround(x);
          array2[2] = Math.fround(2);
          array2[3] = Math.fround(3);
          array2[4] = Math.fround(x + 1 | 0);
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), Math.fround(x));
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatByRef() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float32Array, 5, "System.Single", null);
          array[1] = Math.fround(x);
          array[2] = Math.fround(2);
          array[3] = Math.fround(3);
          array[4] = Math.fround(x + 1 | 0);
          let value = WritableFrom(array, 1, null);
          for (let i = 0; i < (GetSpanLength(value) | 0); i++) {
            const reference = GetSpanItemReference(value, i);
            const value2 = reference.get();
            reference.set(Math.fround(Math.fround(value2 + Math.fround(1))));
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + FloatToInt32(item, -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatRange() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float32Array, 5, "System.Single", null);
          array2[1] = Math.fround(x);
          array2[2] = Math.fround(2);
          array2[3] = Math.fround(3);
          array2[4] = Math.fround(x + 1 | 0);
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(Math.fround(value6));
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatReadonly() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            ReadOnlySpan<float> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float32Array, 5, "System.Single", null);
          array[1] = Math.fround(x);
          array[2] = Math.fround(2);
          array[3] = Math.fround(3);
          array[4] = Math.fround(x + 1 | 0);
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set(Math.fround(Math.fround(value3 + Math.fround(1))));
          return FloatToInt32(GetSpanItemReference(value2, 0).get(), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatIndex() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Float32Array, 5, "System.Single", null);
          array2[1] = Math.fround(x);
          array2[2] = Math.fround(2);
          array2[3] = Math.fround(3);
          array2[4] = Math.fround(x + 1 | 0);
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(Math.fround(value3));
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatSnapshot() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float32Array, 5, "System.Single", null);
          array[1] = Math.fround(x);
          array[2] = Math.fround(2);
          array[3] = Math.fround(3);
          array[4] = Math.fround(x + 1 | 0);
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.Single[]", $array$float32);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set(Math.fround(Math.fround(value2 + Math.fround(1))));
          return Math.imul(FloatToInt32(Math.fround(GetArrayElement(value3, 0, false)), -2147483648, 2147483647), 10) + FloatToInt32(GetSpanItemReference(value, 0).get(), -2147483648, 2147483647) | 0;
        }

        function $array$float32($length) {
          return CreateArray(Float32Array, $length, "System.Single", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatAlias() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            ref float v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float32Array, 5, "System.Single", null);
          array2[1] = Math.fround(x);
          array2[2] = Math.fround(2);
          array2[3] = Math.fround(3);
          array2[4] = Math.fround(x + 1 | 0);
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(Math.fround(value3));
          const value2 = reference2.get();
          reference2.set(Math.fround(Math.fround(value2 + Math.fround(1))));
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float32Array, 5, "System.Single", null);
          array[1] = Math.fround(x);
          array[2] = Math.fround(2);
          array[3] = Math.fround(3);
          array[4] = Math.fround(x + 1 | 0);
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(Math.fround(value2));
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + FloatToInt32(item, -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatRebind() => Check(
        """
        public static int Run(int x)
        {
            float[] a = [default, (float)x, (float)2, (float)3, (float)(x + 1)];
            Span<float> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float32Array, 5, "System.Single", null);
          array2[1] = Math.fround(x);
          array2[2] = Math.fround(2);
          array2[3] = Math.fround(3);
          array2[4] = Math.fround(x + 1 | 0);
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(Math.fround(value2));
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleOverlapRight() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            s[..3].CopyTo(s[1..]);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CopySpanTo, SliceSpan, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Double", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpan(value, 0, 3), SliceSpanFrom(value, 1));
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleOverlapLeft() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            s[1..].CopyTo(s);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CopySpanTo, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Double", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value2 = array2;
          const value = WritableFrom(value2, 1, null);
          CopySpanTo(SliceSpanFrom(value, 1), value);
          let total = 0;
          const array = value2;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleFill() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            s.Slice(1, 2).Fill((double)x);
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { FillSpan, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Double", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value = array2;
          FillSpan(SliceSpan(WritableFrom(value, 1, null), 1, 2), x);
          let total = 0;
          const array = value;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleByRef() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            foreach (ref var v in s)
                v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.Double", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          for (let i = 0; i < (GetSpanLength(value) | 0); i++) {
            const reference = GetSpanItemReference(value, i);
            const value2 = reference.get();
            reference.set(value2 + 1);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + FloatToInt32(item, -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleRange() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            Range r = 1..^1;
            s[r][0] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, FromStart, GetOffset } from "./bcl/IndexModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { Create as Create$1, End, Start as Start$1 } from "./bcl/RangeModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Double", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value7 = array2;
          let value = WritableFrom(value7, 1, null);
          const value2 = Create$1(FromStart(1), Create(1, 1));
          const reference2 = CreateReference(() => value, $v => {
            value = $v;
          });
          let value3 = value2;
          const value4 = GetSpanLength(reference2);
          let result = Start$1(value3);
          const value5 = GetOffset(result, value4);
          result = End(value3);
          const reference = GetSpanItemReference(SliceSpan(reference2, value5, GetOffset(result, value4) - value5 | 0), 0);
          const value6 = GetSpanItemReference(value, 0).get();
          reference.set(value6);
          let total = 0;
          const array = value7;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleReadonly() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            ReadOnlySpan<double> view = s;
            s[0]++;
            return (int)view[0];
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.Double", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          const value = WritableFrom(array, 1, null);
          const value2 = value;
          const reference = GetSpanItemReference(value, 0);
          const value3 = reference.get();
          reference.set(value3 + 1);
          return FloatToInt32(GetSpanItemReference(value2, 0).get(), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleIndex() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            Index i = ^(1 + (x & 1));
            s[i] = s[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Create, GetOffset } from "./bcl/IndexModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          const array2 = CreateArray(Float64Array, 5, "System.Double", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value4 = array2;
          let value = WritableFrom(value4, 1, null);
          const value2 = Create(1 + (x & 1) | 0, 1);
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const reference2 = GetSpanItemReference(reference, GetOffset(value2, GetSpanLength(reference)));
          const value3 = GetSpanItemReference(value, 0).get();
          reference2.set(value3);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleSnapshot() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            var copy = s.ToArray();
            s[0]++;
            return (int)copy[0] * 10 + (int)s[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, SpanToArray, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.Double", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          const value3 = SpanToArray(value, "System.Double[]", $array$float64);
          const reference = GetSpanItemReference(value, 0);
          const value2 = reference.get();
          reference.set(value2 + 1);
          return Math.imul(FloatToInt32(GetArrayElement(value3, 0, false), -2147483648, 2147483647), 10) + FloatToInt32(GetSpanItemReference(value, 0).get(), -2147483648, 2147483647) | 0;
        }

        function $array$float64($length) {
          return CreateArray(Float64Array, $length, "System.Double", null);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleAlias() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            ref double v = ref s[1];
            s[1] = s[0];
            v++;
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Double", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value4 = array2;
          const value = WritableFrom(value4, 1, null);
          const reference2 = GetSpanItemReference(value, 1);
          const reference = GetSpanItemReference(value, 1);
          const value3 = GetSpanItemReference(value, 0).get();
          reference.set(value3);
          const value2 = reference2.get();
          reference2.set(value2 + 1);
          let total = 0;
          const array = value4;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleReverseLoop() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            for (int i = s.Length - 1; i > 0; i--)
                s[i] = s[i - 1];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Float64Array, 5, "System.Double", null);
          array[1] = x;
          array[2] = 2;
          array[3] = 3;
          array[4] = x + 1 | 0;
          let value = WritableFrom(array, 1, null);
          for (let i = GetSpanLength(value) - 1 | 0; i > 0; i--) {
            const reference = GetSpanItemReference(value, i);
            const value2 = GetSpanItemReference(value, i - 1 | 0).get();
            reference.set(value2);
          }
          let total = 0;
          const array2 = array;
          for (const item of array2) {
            total = Math.imul(total, 31) + FloatToInt32(item, -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleRebind() => Check(
        """
        public static int Run(int x)
        {
            double[] a = [default, (double)x, (double)2, (double)3, (double)(x + 1)];
            Span<double> s = a.AsSpan(1);
            var old = s;
            s = s[1..];
            s[0] = old[0];
            int sum = 0;
            foreach (var z in a)
                sum = sum * 31 + (int)z;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, SliceSpanFrom, WritableFrom } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Float64Array, 5, "System.Double", null);
          array2[1] = x;
          array2[2] = 2;
          array2[3] = 3;
          array2[4] = x + 1 | 0;
          const value3 = array2;
          let result = WritableFrom(value3, 1, null);
          const value = result;
          result = SliceSpanFrom(result, 1);
          const reference = GetSpanItemReference(result, 0);
          const value2 = GetSpanItemReference(value, 0).get();
          reference.set(value2);
          let total = 0;
          const array = value3;
          for (let i = 0; i < (array.length | 0); i++) {
            total = Math.imul(total, 31) + FloatToInt32(array[i], -2147483648, 2147483647) | 0;
          }
          return total;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
