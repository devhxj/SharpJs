using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class CompoundStorageTests : SyntaxTest
{
    [Fact]
    public Task SByteAdd() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] += b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 + value2 | 0) << 24 >> 24);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteSubtract() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] -= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 - value2 | 0) << 24 >> 24);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteMultiply() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] *= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Math.imul(value3, value2) << 24 >> 24);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteDivide() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] /= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(DivideInt32(value3, value2) << 24 >> 24);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteRemainder() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] %= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(RemainderInt32(value3, value2) << 24 >> 24);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteBitAnd() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] &= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 & value2) << 24 >> 24);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteBitOr() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] |= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 | value2) << 24 >> 24);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteXor() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] ^= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 ^ value2) << 24 >> 24);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteLeft() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] <<= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get() << (x & 63) << 24 >> 24;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteRight() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] >>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get() >> (x & 63) << 24 >> 24;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteLogical() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            sbyte[] values = [a];
            values[0] >>>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          const array = CreateArray(Int8Array, 1, "System.SByte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = (reference.get() >>> (x & 63) | 0) << 24 >> 24;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteAdd() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] += b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 + value2 | 0) & 255);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteSubtract() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] -= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 - value2 | 0) & 255);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteMultiply() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] *= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Math.imul(value3, value2) & 255);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteDivide() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] /= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(DivideInt32(value3, value2) & 255);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteRemainder() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] %= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(RemainderInt32(value3, value2) & 255);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteBitAnd() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] &= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 & value2 & 255);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteBitOr() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] |= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 | value2) & 255);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteXor() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] ^= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 ^ value2) & 255);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteLeft() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] <<= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get() << (x & 63) & 255;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteRight() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] >>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get() >> (x & 63) & 255;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteLogical() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            byte[] values = [a];
            values[0] >>>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          const array = CreateArray(Uint8Array, 1, "System.Byte", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = (reference.get() >>> (x & 63) | 0) & 255;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortAdd() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] += b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 + value2 | 0) << 16 >> 16);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortSubtract() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] -= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 - value2 | 0) << 16 >> 16);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortMultiply() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] *= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Math.imul(value3, value2) << 16 >> 16);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortDivide() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] /= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(DivideInt32(value3, value2) << 16 >> 16);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortRemainder() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] %= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(RemainderInt32(value3, value2) << 16 >> 16);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortBitAnd() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] &= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 & value2) << 16 >> 16);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortBitOr() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] |= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 | value2) << 16 >> 16);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortXor() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] ^= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 ^ value2) << 16 >> 16);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortLeft() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] <<= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get() << (x & 63) << 16 >> 16;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortRight() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] >>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get() >> (x & 63) << 16 >> 16;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortLogical() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            short[] values = [a];
            values[0] >>>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          const array = CreateArray(Int16Array, 1, "System.Int16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = (reference.get() >>> (x & 63) | 0) << 16 >> 16;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortAdd() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] += b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 + value2 | 0) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortSubtract() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] -= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 - value2 | 0) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortMultiply() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] *= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Math.imul(value3, value2) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortDivide() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] /= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(DivideInt32(value3, value2) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortRemainder() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] %= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(RemainderInt32(value3, value2) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortBitAnd() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] &= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 & value2 & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortBitOr() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] |= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 | value2) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortXor() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] ^= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set((value3 ^ value2) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortLeft() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] <<= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get() << (x & 63) & 65535;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortRight() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] >>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get() >> (x & 63) & 65535;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortLogical() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            ushort[] values = [a];
            values[0] >>>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          const array = CreateArray(Uint16Array, 1, "System.UInt16", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = (reference.get() >>> (x & 63) | 0) & 65535;
          reference.set(value2 | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharAdd() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] += b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          reference.set((value + ch2 | 0) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharSubtract() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] -= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          reference.set((value - ch2 | 0) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharMultiply() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] *= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          reference.set(Math.imul(value, ch2) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharDivide() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] /= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = DivideInt32(reference.get(), ch2) & 65535;
          reference.set(value | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharRemainder() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] %= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = RemainderInt32(reference.get(), ch2) & 65535;
          reference.set(value | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharBitAnd() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] &= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          reference.set(value & ch2 & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharBitOr() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] |= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          reference.set((value | ch2) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharXor() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] ^= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get();
          reference.set((value ^ ch2) & 65535);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharLeft() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] <<= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get() << (x & 63) & 65535;
          reference.set(value | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharRight() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] >>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = reference.get() >> (x & 63) & 65535;
          reference.set(value | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharLogical() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            char[] values = [a];
            values[0] >>>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          const array = CreateArray(Uint16Array, 1, "System.Char", null);
          array[0] = ch;
          const reference = GetArrayElementReference(array, 0, false);
          const value = (reference.get() >>> (x & 63) | 0) & 65535;
          reference.set(value | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntAdd() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] += b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x & 2) + 1 | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(value2 + value | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntSubtract() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] -= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x & 2) + 1 | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(value2 - value | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntMultiply() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] *= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x & 2) + 1 | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(Math.imul(value2, value) | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntDivide() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] /= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x & 2) + 1 | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(DivideInt32(value2, value) | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntRemainder() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] %= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x & 2) + 1 | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(RemainderInt32(value2, value) | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntBitAnd() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] &= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x & 2) + 1 | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(value2 & value);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntBitOr() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] |= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x & 2) + 1 | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(value2 | value);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntXor() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] ^= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = (x & 2) + 1 | 0;
          const array = CreateArray(Int32Array, 1, "System.Int32", null);
          array[0] = x;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(value2 ^ value);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntLeft() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] <<= (x & 63);
            return (int)values[0];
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
          reference.set(value << (x & 63));
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntRight() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] >>= (x & 63);
            return (int)values[0];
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
          reference.set(value >> (x & 63));
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntLogical() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            int[] values = [a];
            values[0] >>>= (x & 63);
            return (int)values[0];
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
          reference.set(value >>> (x & 63) | 0);
          return array[0];
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntAdd() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] += b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 + value2 | 0);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntSubtract() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] -= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 - value2 | 0);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntMultiply() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] *= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Math.imul(value3, value2) | 0);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntDivide() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] /= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { DivideUInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(DivideUInt32(value3, value2) | 0);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntRemainder() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] %= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { RemainderUInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(RemainderUInt32(value3, value2) | 0);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntBitAnd() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] &= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 & value2);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntBitOr() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] |= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 | value2);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntXor() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] ^= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 ^ value2);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntLeft() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] <<= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(value2 << (x & 63));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntRight() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] >>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(value2 >>> (x & 63) | 0);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntLogical() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            uint[] values = [a];
            values[0] >>>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const array = CreateArray(Uint32Array, 1, "System.UInt32", null);
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(value2 >>> (x & 63) | 0);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongAdd() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] += b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 + value2);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongSubtract() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] -= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 - value2);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongMultiply() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] *= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 * value2);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongDivide() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] /= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(DivideInt64(value3, value2));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongRemainder() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] %= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { RemainderInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(RemainderInt64(value3, value2));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongBitAnd() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] &= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt(value3) & BigInt(value2))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongBitOr() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] |= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt(value3) | BigInt(value2))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongXor() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] ^= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt(value3) ^ BigInt(value2))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongLeft() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] <<= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt(value2) << BigInt(x & 63))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongRight() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] >>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt.asIntN(64, BigInt(value2)) >> BigInt(x & 63))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongLogical() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            long[] values = [a];
            values[0] >>>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const array = CreateArray(Float64Array, 1, "System.Int64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt.asUintN(64, BigInt(value2)) >> BigInt(x & 63))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongAdd() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] += b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 + value2);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongSubtract() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] -= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 - value2);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongMultiply() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] *= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(value3 * value2);
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongDivide() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] /= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { DivideUInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(DivideUInt64(value3, value2));
          return array[0] | 0;
        }

        """u8,
        StoredQuotient([int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]));

    [Fact]
    public Task ULongRemainder() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] %= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";
        import { RemainderUInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(RemainderUInt64(value3, value2));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongBitAnd() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] &= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt(value3) & BigInt(value2))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongBitOr() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] |= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt(value3) | BigInt(value2))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongXor() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] ^= b;
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value3 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt(value3) ^ BigInt(value2))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongLeft() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] <<= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt(value2) << BigInt(x & 63))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongRight() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] >>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt.asUintN(64, BigInt(value2)) >> BigInt(x & 63))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongLogical() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            ulong[] values = [a];
            values[0] >>>= (x & 63);
            return (int)values[0];
        }
        """,
        """
        import { CreateArray, GetArrayElementReference } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          const array = CreateArray(Float64Array, 1, "System.UInt64", null, "BigInt64");
          array[0] = value;
          const reference = GetArrayElementReference(array, 0, false);
          const value2 = reference.get();
          reference.set(Number(BigInt.asIntN(64, BigInt.asUintN(64, BigInt(value2)) >> BigInt(x & 63))));
          return array[0] | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
