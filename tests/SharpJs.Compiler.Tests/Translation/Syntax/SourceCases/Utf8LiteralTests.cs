using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class Utf8LiteralTests : SyntaxTest
{
    [Fact]
    public Task AsciiIndex() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "abc"u8;
            return s[(int)((uint)x % (uint)s.Length)];
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { RemainderUInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Utf8("abc");
          const value2 = RemainderUInt32(x, GetSpanLength(value));
          return GetSpanItemReference(value, value2).get();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AsciiSlice() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "abc"u8;
            var tail = s[(x & 1)..^1];
            int sum = x;
            foreach (var item in tail)
                sum = sum * 31 + item;
            return sum;
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          let value = Utf8("abc");
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 1;
          const value4 = SliceSpan(reference, value2, (GetSpanLength(reference) - 1 | 0) - value2 | 0);
          let total = x;
          let value3 = value4;
          for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
            total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AsciiCopy() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "abc"u8;
            var copy = s.ToArray();
            copy[0] = (byte)x;
            return s[0] * 31 + copy[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Utf8("abc");
          const array = SpanToArray(value, "System.Byte[]", $array$uint8);
          SetArrayElement(array, 0, x & 255, false);
          return Math.imul(GetSpanItemReference(value, 0).get(), 31) + (GetArrayElement(array, 0, false) & 255) | 0;
        }

        function $array$uint8($length) {
          return CreateArray(Uint8Array, $length, "System.Byte", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ZeroIndex() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "a\0b"u8;
            return s[(int)((uint)x % (uint)s.Length)];
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { RemainderUInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Utf8("a\u0000b");
          const value2 = RemainderUInt32(x, GetSpanLength(value));
          return GetSpanItemReference(value, value2).get();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ZeroSlice() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "a\0b"u8;
            var tail = s[(x & 1)..^1];
            int sum = x;
            foreach (var item in tail)
                sum = sum * 31 + item;
            return sum;
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          let value = Utf8("a\u0000b");
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 1;
          const value4 = SliceSpan(reference, value2, (GetSpanLength(reference) - 1 | 0) - value2 | 0);
          let total = x;
          let value3 = value4;
          for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
            total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ZeroCopy() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "a\0b"u8;
            var copy = s.ToArray();
            copy[0] = (byte)x;
            return s[0] * 31 + copy[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Utf8("a\u0000b");
          const array = SpanToArray(value, "System.Byte[]", $array$uint8);
          SetArrayElement(array, 0, x & 255, false);
          return Math.imul(GetSpanItemReference(value, 0).get(), 31) + (GetArrayElement(array, 0, false) & 255) | 0;
        }

        function $array$uint8($length) {
          return CreateArray(Uint8Array, $length, "System.Byte", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GreekIndex() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "aΩb"u8;
            return s[(int)((uint)x % (uint)s.Length)];
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { RemainderUInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Utf8("aΩb");
          const value2 = RemainderUInt32(x, GetSpanLength(value));
          return GetSpanItemReference(value, value2).get();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GreekSlice() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "aΩb"u8;
            var tail = s[(x & 1)..^1];
            int sum = x;
            foreach (var item in tail)
                sum = sum * 31 + item;
            return sum;
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          let value = Utf8("aΩb");
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 1;
          const value4 = SliceSpan(reference, value2, (GetSpanLength(reference) - 1 | 0) - value2 | 0);
          let total = x;
          let value3 = value4;
          for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
            total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GreekCopy() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "aΩb"u8;
            var copy = s.ToArray();
            copy[0] = (byte)x;
            return s[0] * 31 + copy[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Utf8("aΩb");
          const array = SpanToArray(value, "System.Byte[]", $array$uint8);
          SetArrayElement(array, 0, x & 255, false);
          return Math.imul(GetSpanItemReference(value, 0).get(), 31) + (GetArrayElement(array, 0, false) & 255) | 0;
        }

        function $array$uint8($length) {
          return CreateArray(Uint8Array, $length, "System.Byte", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SupplementaryIndex() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "😀a"u8;
            return s[(int)((uint)x % (uint)s.Length)];
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { RemainderUInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Utf8("\uD83D\uDE00a");
          const value2 = RemainderUInt32(x, GetSpanLength(value));
          return GetSpanItemReference(value, value2).get();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SupplementarySlice() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "😀a"u8;
            var tail = s[(x & 1)..^1];
            int sum = x;
            foreach (var item in tail)
                sum = sum * 31 + item;
            return sum;
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          let value = Utf8("\uD83D\uDE00a");
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 1;
          const value4 = SliceSpan(reference, value2, (GetSpanLength(reference) - 1 | 0) - value2 | 0);
          let total = x;
          let value3 = value4;
          for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
            total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SupplementaryCopy() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "😀a"u8;
            var copy = s.ToArray();
            copy[0] = (byte)x;
            return s[0] * 31 + copy[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Utf8("\uD83D\uDE00a");
          const array = SpanToArray(value, "System.Byte[]", $array$uint8);
          SetArrayElement(array, 0, x & 255, false);
          return Math.imul(GetSpanItemReference(value, 0).get(), 31) + (GetArrayElement(array, 0, false) & 255) | 0;
        }

        function $array$uint8($length) {
          return CreateArray(Uint8Array, $length, "System.Byte", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapeIndex() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "\u03a9\n"u8;
            return s[(int)((uint)x % (uint)s.Length)];
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { RemainderUInt32 } from "./bcl/NumericModule.js";
        import { GetSpanItemReference, GetSpanLength } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Utf8("Ω\n");
          const value2 = RemainderUInt32(x, GetSpanLength(value));
          return GetSpanItemReference(value, value2).get();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapeSlice() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "\u03a9\n"u8;
            var tail = s[(x & 1)..^1];
            int sum = x;
            foreach (var item in tail)
                sum = sum * 31 + item;
            return sum;
        }
        """,
        """
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { GetSpanItemReference, GetSpanLength, SliceSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let reference;
          let value = Utf8("Ω\n");
          reference = CreateReference(() => value, $v => {
            value = $v;
          });
          const value2 = x & 1;
          const value4 = SliceSpan(reference, value2, (GetSpanLength(reference) - 1 | 0) - value2 | 0);
          let total = x;
          let value3 = value4;
          for (let i = 0; i < (GetSpanLength(value3) | 0); i++) {
            total = Math.imul(total, 31) + GetSpanItemReference(value3, i).get() | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EscapeCopy() => Check(
        """
        public static int Run(int x)
        {
            ReadOnlySpan<byte> s = "\u03a9\n"u8;
            var copy = s.ToArray();
            copy[0] = (byte)x;
            return s[0] * 31 + copy[0];
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { Utf8 } from "./bcl/MemoryModule.js";
        import { GetSpanItemReference, SpanToArray } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value = Utf8("Ω\n");
          const array = SpanToArray(value, "System.Byte[]", $array$uint8);
          SetArrayElement(array, 0, x & 255, false);
          return Math.imul(GetSpanItemReference(value, 0).get(), 31) + (GetArrayElement(array, 0, false) & 255) | 0;
        }

        function $array$uint8($length) {
          return CreateArray(Uint8Array, $length, "System.Byte", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
