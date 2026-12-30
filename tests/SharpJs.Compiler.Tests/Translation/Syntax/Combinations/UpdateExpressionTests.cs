using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class UpdateExpressionTests : SyntaxTest
{
    [Fact]
    public Task SBytePrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = ((x << 24 >> 24) + 1 | 0) << 24 >> 24;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SBytePostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          return Math.imul(value, 17) + ((value + 1 | 0) << 24 >> 24) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SBytePrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = ((x << 24 >> 24) - 1 | 0) << 24 >> 24;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SBytePostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          return Math.imul(value, 17) + ((value - 1 | 0) << 24 >> 24) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task BytePrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = ((x & 255) + 1 | 0) & 255;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task BytePostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          return Math.imul(value, 17) + ((value + 1 | 0) & 255) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task BytePrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = ((x & 255) - 1 | 0) & 255;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task BytePostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          return Math.imul(value, 17) + ((value - 1 | 0) & 255) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = ((x << 16 >> 16) + 1 | 0) << 16 >> 16;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          return Math.imul(value, 17) + ((value + 1 | 0) << 16 >> 16) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = ((x << 16 >> 16) - 1 | 0) << 16 >> 16;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          return Math.imul(value, 17) + ((value - 1 | 0) << 16 >> 16) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = ((x & 65535) + 1 | 0) & 65535;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          return Math.imul(value, 17) + ((value + 1 | 0) & 65535) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = ((x & 65535) - 1 | 0) & 65535;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          return Math.imul(value, 17) + ((value - 1 | 0) & 65535) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = ((x & 65535) + 1 | 0) & 65535;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          return Math.imul(value, 17) + ((value + 1 | 0) & 65535) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = ((x & 65535) - 1 | 0) & 65535;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          return Math.imul(value, 17) + ((value - 1 | 0) & 65535) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x + 1 | 0;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x, 17) + (x + 1 | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x - 1 | 0;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.imul(x, 17) + (x - 1 | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x + 1 | 0;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          return Math.imul(value, 17) + (value + 1 | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x - 1 | 0;
          return Math.imul(value, 17) + value | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          return Math.imul(value, 17) + (value - 1 | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x + 1;
          return Math.imul(value | 0, 17) + (value | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value2 = x;
          const value = value2 + 1;
          return Math.imul(value2 | 0, 17) + (value | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x - 1;
          return Math.imul(value | 0, 17) + (value | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value2 = x;
          const value = value2 - 1;
          return Math.imul(value2 | 0, 17) + (value | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x + 1;
          return Math.imul(value | 0, 17) + (value | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value2 = x;
          const value = value2 + 1;
          return Math.imul(value2 | 0, 17) + (value | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x - 1;
          return Math.imul(value | 0, 17) + (value | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value2 = x;
          const value = value2 - 1;
          return Math.imul(value2 | 0, 17) + (value | 0) | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            float a = unchecked((float)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) + Math.fround(1));
          return Math.imul(FloatToInt32(value, -2147483648, 2147483647), 17) + FloatToInt32(value, -2147483648, 2147483647) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            float a = unchecked((float)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(x);
          return Math.imul(FloatToInt32(value, -2147483648, 2147483647), 17) + FloatToInt32(Math.fround(value + Math.fround(1)), -2147483648, 2147483647) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            float a = unchecked((float)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) - Math.fround(1));
          return Math.imul(FloatToInt32(value, -2147483648, 2147483647), 17) + FloatToInt32(value, -2147483648, 2147483647) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FloatPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            float a = unchecked((float)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(x);
          return Math.imul(FloatToInt32(value, -2147483648, 2147483647), 17) + FloatToInt32(Math.fround(value - Math.fround(1)), -2147483648, 2147483647) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoublePrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            double a = unchecked((double)x);
            var v = ++a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x + 1;
          return Math.imul(FloatToInt32(value, -2147483648, 2147483647), 17) + FloatToInt32(value, -2147483648, 2147483647) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoublePostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            double a = unchecked((double)x);
            var v = a++;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          return Math.imul(FloatToInt32(value, -2147483648, 2147483647), 17) + FloatToInt32(value + 1, -2147483648, 2147483647) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoublePrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            double a = unchecked((double)x);
            var v = --a;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x - 1;
          return Math.imul(FloatToInt32(value, -2147483648, 2147483647), 17) + FloatToInt32(value, -2147483648, 2147483647) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DoublePostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            double a = unchecked((double)x);
            var v = a--;
            return (int)v * 17 + (int)a;
        }
        """,
        """
        import { FloatToInt32 } from "./bcl/NumericModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          return Math.imul(FloatToInt32(value, -2147483648, 2147483647), 17) + FloatToInt32(value - 1, -2147483648, 2147483647) | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
