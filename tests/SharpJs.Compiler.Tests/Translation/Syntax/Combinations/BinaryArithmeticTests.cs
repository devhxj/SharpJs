using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class BinaryArithmeticTests : SyntaxTest
{
    [Fact]
    public Task SByteAdd() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            return unchecked((int)(a + b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x << 24 >> 24) + (((x & 2) + 1 | 0) << 24 >> 24) | 0;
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
            return unchecked((int)(a - b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x << 24 >> 24) - (((x & 2) + 1 | 0) << 24 >> 24) | 0;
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
            return unchecked((int)(a * b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x << 24 >> 24, ((x & 2) + 1 | 0) << 24 >> 24);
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
            return unchecked((int)(a / b));
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideInt32(x << 24 >> 24, ((x & 2) + 1 | 0) << 24 >> 24);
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
            return unchecked((int)(a % b));
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderInt32(x << 24 >> 24, ((x & 2) + 1 | 0) << 24 >> 24);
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
            return unchecked((int)(a & b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 & ((x & 2) + 1 | 0) << 24 >> 24;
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
            return unchecked((int)(a | b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 | ((x & 2) + 1 | 0) << 24 >> 24;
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
            return unchecked((int)(a ^ b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 ^ ((x & 2) + 1 | 0) << 24 >> 24;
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
            return unchecked((int)(a << (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 << (x & 63);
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
            return unchecked((int)(a >> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 >> (x & 63);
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
            return unchecked((int)(a >>> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 >>> (x & 63) | 0;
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
            return unchecked((int)(a + b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 255) + (((x & 2) + 1 | 0) & 255) | 0;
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
            return unchecked((int)(a - b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 255) - (((x & 2) + 1 | 0) & 255) | 0;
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
            return unchecked((int)(a * b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x & 255, ((x & 2) + 1 | 0) & 255);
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
            return unchecked((int)(a / b));
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideInt32(x & 255, ((x & 2) + 1 | 0) & 255);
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
            return unchecked((int)(a % b));
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderInt32(x & 255, ((x & 2) + 1 | 0) & 255);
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
            return unchecked((int)(a & b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255 & (((x & 2) + 1 | 0) & 255);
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
            return unchecked((int)(a | b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255 | ((x & 2) + 1 | 0) & 255;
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
            return unchecked((int)(a ^ b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255 ^ ((x & 2) + 1 | 0) & 255;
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
            return unchecked((int)(a << (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 255) << (x & 63);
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
            return unchecked((int)(a >> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 255) >> (x & 63);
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
            return unchecked((int)(a >>> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 255) >>> (x & 63) | 0;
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
            return unchecked((int)(a + b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x << 16 >> 16) + (((x & 2) + 1 | 0) << 16 >> 16) | 0;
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
            return unchecked((int)(a - b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x << 16 >> 16) - (((x & 2) + 1 | 0) << 16 >> 16) | 0;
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
            return unchecked((int)(a * b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x << 16 >> 16, ((x & 2) + 1 | 0) << 16 >> 16);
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
            return unchecked((int)(a / b));
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideInt32(x << 16 >> 16, ((x & 2) + 1 | 0) << 16 >> 16);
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
            return unchecked((int)(a % b));
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderInt32(x << 16 >> 16, ((x & 2) + 1 | 0) << 16 >> 16);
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
            return unchecked((int)(a & b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 & ((x & 2) + 1 | 0) << 16 >> 16;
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
            return unchecked((int)(a | b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 | ((x & 2) + 1 | 0) << 16 >> 16;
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
            return unchecked((int)(a ^ b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 ^ ((x & 2) + 1 | 0) << 16 >> 16;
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
            return unchecked((int)(a << (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 << (x & 63);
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
            return unchecked((int)(a >> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 >> (x & 63);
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
            return unchecked((int)(a >>> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 >>> (x & 63) | 0;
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
            return unchecked((int)(a + b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) + (((x & 2) + 1 | 0) & 65535) | 0;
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
            return unchecked((int)(a - b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) - (((x & 2) + 1 | 0) & 65535) | 0;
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
            return unchecked((int)(a * b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x & 65535, ((x & 2) + 1 | 0) & 65535);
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
            return unchecked((int)(a / b));
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideInt32(x & 65535, ((x & 2) + 1 | 0) & 65535);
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
            return unchecked((int)(a % b));
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderInt32(x & 65535, ((x & 2) + 1 | 0) & 65535);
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
            return unchecked((int)(a & b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535 & (((x & 2) + 1 | 0) & 65535);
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
            return unchecked((int)(a | b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535 | ((x & 2) + 1 | 0) & 65535;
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
            return unchecked((int)(a ^ b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535 ^ ((x & 2) + 1 | 0) & 65535;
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
            return unchecked((int)(a << (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) << (x & 63);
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
            return unchecked((int)(a >> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) >> (x & 63);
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
            return unchecked((int)(a >>> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) >>> (x & 63) | 0;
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
            return unchecked((int)(a + b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) + (((x & 2) + 1 | 0) & 65535) | 0;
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
            return unchecked((int)(a - b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) - (((x & 2) + 1 | 0) & 65535) | 0;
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
            return unchecked((int)(a * b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x & 65535, ((x & 2) + 1 | 0) & 65535);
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
            return unchecked((int)(a / b));
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideInt32(x & 65535, ((x & 2) + 1 | 0) & 65535);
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
            return unchecked((int)(a % b));
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderInt32(x & 65535, ((x & 2) + 1 | 0) & 65535);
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
            return unchecked((int)(a & b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535 & (((x & 2) + 1 | 0) & 65535);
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
            return unchecked((int)(a | b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535 | ((x & 2) + 1 | 0) & 65535;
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
            return unchecked((int)(a ^ b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535 ^ ((x & 2) + 1 | 0) & 65535;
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
            return unchecked((int)(a << (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) << (x & 63);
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
            return unchecked((int)(a >> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) >> (x & 63);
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
            return unchecked((int)(a >>> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) >>> (x & 63) | 0;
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
            return unchecked((int)(a + b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + ((x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a - b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x - ((x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a * b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x, (x & 2) + 1 | 0);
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
            return unchecked((int)(a / b));
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideInt32(x, (x & 2) + 1 | 0);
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
            return unchecked((int)(a % b));
        }
        """,
        """
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderInt32(x, (x & 2) + 1 | 0);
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
            return unchecked((int)(a & b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & ((x & 2) + 1 | 0);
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
            return unchecked((int)(a | b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x | ((x & 2) + 1 | 0);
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
            return unchecked((int)(a ^ b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x ^ ((x & 2) + 1 | 0);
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
            return unchecked((int)(a << (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << (x & 63);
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
            return unchecked((int)(a >> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x >> (x & 63);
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
            return unchecked((int)(a >>> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x >>> (x & 63) | 0;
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
            return unchecked((int)(a + b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + ((x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a - b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x - ((x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a * b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x, (x & 2) + 1 | 0);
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
            return unchecked((int)(a / b));
        }
        """,
        """
        import { DivideUInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideUInt32(x, (x & 2) + 1 | 0);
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
            return unchecked((int)(a % b));
        }
        """,
        """
        import { RemainderUInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderUInt32(x, (x & 2) + 1 | 0);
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
            return unchecked((int)(a & b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & ((x & 2) + 1 | 0);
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
            return unchecked((int)(a | b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x | ((x & 2) + 1 | 0);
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
            return unchecked((int)(a ^ b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x ^ ((x & 2) + 1 | 0);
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
            return unchecked((int)(a << (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << (x & 63);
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
            return unchecked((int)(a >> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x >>> (x & 63) | 0;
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
            return unchecked((int)(a >>> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x >>> (x & 63) | 0;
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
            return unchecked((int)(a + b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + ((x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a - b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x - ((x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a * b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x * ((x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a / b));
        }
        """,
        """
        import { DivideInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideInt64(x, (x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a % b));
        }
        """,
        """
        import { RemainderInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderInt64(x, (x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a & b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt(x) & BigInt((x & 2) + 1 | 0)));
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
            return unchecked((int)(a | b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt(x) | BigInt((x & 2) + 1 | 0)));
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
            return unchecked((int)(a ^ b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt(x) ^ BigInt((x & 2) + 1 | 0)));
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
            return unchecked((int)(a << (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt(x) << BigInt(x & 63 & 63)));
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
            return unchecked((int)(a >> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt.asIntN(64, BigInt(x)) >> BigInt(x & 63 & 63)));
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
            return unchecked((int)(a >>> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt.asUintN(64, BigInt(x)) >> BigInt(x & 63 & 63)));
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
            return unchecked((int)(a + b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x + ((x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a - b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x - ((x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a * b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x * ((x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a / b));
        }
        """,
        """
        import { DivideUInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return DivideUInt64(x, (x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a % b));
        }
        """,
        """
        import { RemainderUInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return RemainderUInt64(x, (x & 2) + 1 | 0) | 0;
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
            return unchecked((int)(a & b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt(x) & BigInt((x & 2) + 1 | 0)));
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
            return unchecked((int)(a | b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt(x) | BigInt((x & 2) + 1 | 0)));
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
            return unchecked((int)(a ^ b));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt(x) ^ BigInt((x & 2) + 1 | 0)));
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
            return unchecked((int)(a << (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt(x) << BigInt(x & 63 & 63)));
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
            return unchecked((int)(a >> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt.asUintN(64, BigInt(x)) >> BigInt(x & 63 & 63)));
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
            return unchecked((int)(a >>> (x & 63)));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Number(BigInt.asIntN(32, BigInt.asUintN(64, BigInt(x)) >> BigInt(x & 63 & 63)));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatAdd() => Check(
        """
        public static int Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return unchecked((int)(a + b));
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) + Math.fround((x & 2) + 1 | 0)), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatSubtract() => Check(
        """
        public static int Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return unchecked((int)(a - b));
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) - Math.fround((x & 2) + 1 | 0)), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatMultiply() => Check(
        """
        public static int Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return unchecked((int)(a * b));
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) * Math.fround((x & 2) + 1 | 0)), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatDivide() => Check(
        """
        public static int Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return unchecked((int)(a / b));
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) / Math.fround((x & 2) + 1 | 0)), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatRemainder() => Check(
        """
        public static int Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return unchecked((int)(a % b));
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) % Math.fround((x & 2) + 1 | 0)), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleAdd() => Check(
        """
        public static int Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return unchecked((int)(a + b));
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x + ((x & 2) + 1 | 0), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleSubtract() => Check(
        """
        public static int Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return unchecked((int)(a - b));
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x - ((x & 2) + 1 | 0), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleMultiply() => Check(
        """
        public static int Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return unchecked((int)(a * b));
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x * ((x & 2) + 1 | 0), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleDivide() => Check(
        """
        public static int Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return unchecked((int)(a / b));
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x / ((x & 2) + 1 | 0), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleRemainder() => Check(
        """
        public static int Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return unchecked((int)(a % b));
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x % ((x & 2) + 1 | 0), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
