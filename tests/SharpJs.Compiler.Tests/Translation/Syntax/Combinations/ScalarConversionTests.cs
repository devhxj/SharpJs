using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ScalarConversionTests : SyntaxTest
{
    [Fact]
    public Task SByteToByte() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            byte b = unchecked((byte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToShort() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            short b = unchecked((short)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToUshort() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            ushort b = unchecked((ushort)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToChar() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            char b = unchecked((char)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToInt() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            int b = unchecked((int)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToUint() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            uint b = unchecked((uint)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToLong() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            long b = unchecked((long)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToUlong() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            ulong b = unchecked((ulong)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToFloat() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            float b = unchecked((float)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(x << 24 >> 24), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToDouble() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            double b = unchecked((double)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x << 24 >> 24, -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToSbyte() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            sbyte b = unchecked((sbyte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 255) << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToShort() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            short b = unchecked((short)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToUshort() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            ushort b = unchecked((ushort)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToChar() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            char b = unchecked((char)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToInt() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            int b = unchecked((int)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToUint() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            uint b = unchecked((uint)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToLong() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            long b = unchecked((long)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = (x & 255) >>> 0;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToUlong() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            ulong b = unchecked((ulong)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = (x & 255) >>> 0;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToFloat() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            float b = unchecked((float)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(x & 255), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToDouble() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            double b = unchecked((double)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x & 255, -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToSbyte() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            sbyte b = unchecked((sbyte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToByte() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            byte b = unchecked((byte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToUshort() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            ushort b = unchecked((ushort)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToChar() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            char b = unchecked((char)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToInt() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            int b = unchecked((int)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToUint() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            uint b = unchecked((uint)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToLong() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            long b = unchecked((long)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToUlong() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            ulong b = unchecked((ulong)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToFloat() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            float b = unchecked((float)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(x << 16 >> 16), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToDouble() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            double b = unchecked((double)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x << 16 >> 16, -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToSbyte() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            sbyte b = unchecked((sbyte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToByte() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            byte b = unchecked((byte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535 & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToShort() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            short b = unchecked((short)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) << 16 >> 16;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToChar() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            char b = unchecked((char)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToInt() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            int b = unchecked((int)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToUint() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            uint b = unchecked((uint)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToLong() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            long b = unchecked((long)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = (x & 65535) >>> 0;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToUlong() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ulong b = unchecked((ulong)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = (x & 65535) >>> 0;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToFloat() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            float b = unchecked((float)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(x & 65535), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToDouble() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            double b = unchecked((double)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x & 65535, -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToSbyte() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            sbyte b = unchecked((sbyte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToByte() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            byte b = unchecked((byte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535 & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToShort() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            short b = unchecked((short)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) << 16 >> 16;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToUshort() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            ushort b = unchecked((ushort)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToInt() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            int b = unchecked((int)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToUint() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            uint b = unchecked((uint)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToLong() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            long b = unchecked((long)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = (x & 65535) >>> 0;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToUlong() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            ulong b = unchecked((ulong)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = (x & 65535) >>> 0;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToFloat() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            float b = unchecked((float)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(x & 65535), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToDouble() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            double b = unchecked((double)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x & 65535, -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToSbyte() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            sbyte b = unchecked((sbyte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToByte() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            byte b = unchecked((byte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToShort() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            short b = unchecked((short)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToUshort() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            ushort b = unchecked((ushort)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToChar() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            char b = unchecked((char)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToUint() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            uint b = unchecked((uint)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToLong() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            long b = unchecked((long)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToUlong() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            ulong b = unchecked((ulong)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToFloat() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            float b = unchecked((float)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(x), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToDouble() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            double b = unchecked((double)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x, -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToSbyte() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            sbyte b = unchecked((sbyte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToByte() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            byte b = unchecked((byte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToShort() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            short b = unchecked((short)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToUshort() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            ushort b = unchecked((ushort)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToChar() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            char b = unchecked((char)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToInt() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            int b = unchecked((int)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToLong() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            long b = unchecked((long)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x >>> 0;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToUlong() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            ulong b = unchecked((ulong)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x >>> 0;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToFloat() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            float b = unchecked((float)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(x >>> 0), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToDouble() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            double b = unchecked((double)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x >>> 0, -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToSbyte() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            sbyte b = unchecked((sbyte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToByte() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            byte b = unchecked((byte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToShort() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            short b = unchecked((short)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToUshort() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            ushort b = unchecked((ushort)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToChar() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            char b = unchecked((char)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToInt() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            int b = unchecked((int)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToUint() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            uint b = unchecked((uint)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToUlong() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            ulong b = unchecked((ulong)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToFloat() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            float b = unchecked((float)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(x), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToDouble() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            double b = unchecked((double)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x, -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToSbyte() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            sbyte b = unchecked((sbyte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToByte() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            byte b = unchecked((byte)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToShort() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            short b = unchecked((short)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToUshort() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ushort b = unchecked((ushort)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToChar() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            char b = unchecked((char)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x & 65535;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToInt() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            int b = unchecked((int)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToUint() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            uint b = unchecked((uint)a);
            return (int)b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToLong() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            long b = unchecked((long)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToFloat() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            float b = unchecked((float)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(x < 0 ? x + 1.8446744073709552E+19 : x), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToDouble() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            double b = unchecked((double)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x < 0 ? x + 1.8446744073709552E+19 : x, -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToSbyte() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            sbyte b = unchecked((sbyte)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) / Math.fround(2)), -128, 127);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToByte() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            byte b = unchecked((byte)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) / Math.fround(2)), 0, 255);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToShort() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            short b = unchecked((short)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) / Math.fround(2)), -32768, 32767);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToUshort() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            ushort b = unchecked((ushort)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) / Math.fround(2)), 0, 65535);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToChar() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            char b = unchecked((char)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) / Math.fround(2)), 0, 65535);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToInt() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            int b = unchecked((int)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) / Math.fround(2)), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToUint() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            uint b = unchecked((uint)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) / Math.fround(2)), 0, 4294967295);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToLong() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            long b = unchecked((long)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        import { FloatToInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = FloatToInt64(Math.fround(Math.fround(x) / Math.fround(2)));
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToUlong() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            ulong b = unchecked((ulong)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        import { FloatToUInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = FloatToUInt64(Math.fround(Math.fround(x) / Math.fround(2)));
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToDouble() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            double b = unchecked((double)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(Math.fround(x) / Math.fround(2)), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToSbyte() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            sbyte b = unchecked((sbyte)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x / 2, -128, 127);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToByte() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            byte b = unchecked((byte)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x / 2, 0, 255);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToShort() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            short b = unchecked((short)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x / 2, -32768, 32767);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToUshort() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            ushort b = unchecked((ushort)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x / 2, 0, 65535);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToChar() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            char b = unchecked((char)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x / 2, 0, 65535);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToInt() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            int b = unchecked((int)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x / 2, -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToUint() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            uint b = unchecked((uint)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(x / 2, 0, 4294967295);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToLong() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            long b = unchecked((long)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        import { FloatToInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = FloatToInt64(x / 2);
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToUlong() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            ulong b = unchecked((ulong)a);
            return (int)(b ^ (b >> 32));
        }
        """,
        """
        import { FloatToUInt64 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = FloatToUInt64(x / 2);
          return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToFloat() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            float b = unchecked((float)a);
            return (int)b;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          return FloatToInt32(Math.fround(x / 2), -2147483648, 2147483647);
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DecimalToInt() => Check(
        """
        public static int Run(int x)
        {
            decimal a = (decimal)x / (decimal)2;
            try
            {
                int b = unchecked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -31;
            }
        }
        """,
        """
        import { DecimalConstant, _01c3eef23f897238, _87bb8767b60b19b0, _d8444f4532723413 } from "./bcl/DecimalModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = _d8444f4532723413(_01c3eef23f897238(x), DecimalConstant("2", 0));
          try {
            return _87bb8767b60b19b0(value);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -31;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DecimalToLong() => Check(
        """
        public static int Run(int x)
        {
            decimal a = (decimal)x / (decimal)2;
            try
            {
                long b = unchecked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -31;
            }
        }
        """,
        """
        import { DecimalConstant, _01c3eef23f897238, _64bfd71b3ca51c19, _d8444f4532723413 } from "./bcl/DecimalModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = _d8444f4532723413(_01c3eef23f897238(x), DecimalConstant("2", 0));
          try {
            const value2 = _64bfd71b3ca51c19(value);
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asIntN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -31;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DecimalToDouble() => Check(
        """
        public static int Run(int x)
        {
            decimal a = (decimal)x / (decimal)2;
            try
            {
                double b = unchecked((double)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -31;
            }
        }
        """,
        """
        import { DecimalConstant, _01c3eef23f897238, _d8444f4532723413, _da4461a69ca58341 } from "./bcl/DecimalModule.js";
        import { FloatToInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = _d8444f4532723413(_01c3eef23f897238(x), DecimalConstant("2", 0));
          try {
            return FloatToInt32(_da4461a69ca58341(value), -2147483648, 2147483647);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -31;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
