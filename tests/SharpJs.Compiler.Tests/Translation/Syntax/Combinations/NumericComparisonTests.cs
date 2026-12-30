using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class NumericComparisonTests : SyntaxTest
{
    [Fact]
    public Task SByteEqual() => Check(
        """
        public static bool Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 === ((x & 2) + 1 | 0) << 24 >> 24;
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task SByteNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 !== ((x & 2) + 1 | 0) << 24 >> 24;
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task SByteLess() => Check(
        """
        public static bool Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 < ((x & 2) + 1 | 0) << 24 >> 24;
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task SByteGreater() => Check(
        """
        public static bool Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 24 >> 24 > ((x & 2) + 1 | 0) << 24 >> 24;
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task SByteAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x << 24 >> 24 < ((x & 2) + 1 | 0) << 24 >> 24);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task SByteAtMost() => Check(
        """
        public static bool Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x << 24 >> 24 > ((x & 2) + 1 | 0) << 24 >> 24);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ByteEqual() => Check(
        """
        public static bool Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 255) === (((x & 2) + 1 | 0) & 255);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ByteNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 255) !== (((x & 2) + 1 | 0) & 255);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ByteLess() => Check(
        """
        public static bool Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 255) < (((x & 2) + 1 | 0) & 255);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ByteGreater() => Check(
        """
        public static bool Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 255) > (((x & 2) + 1 | 0) & 255);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ByteAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !((x & 255) < (((x & 2) + 1 | 0) & 255));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ByteAtMost() => Check(
        """
        public static bool Run(int x)
        {
            byte a = unchecked((byte)x);
            byte b = (byte)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !((x & 255) > (((x & 2) + 1 | 0) & 255));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ShortEqual() => Check(
        """
        public static bool Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 === ((x & 2) + 1 | 0) << 16 >> 16;
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ShortNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 !== ((x & 2) + 1 | 0) << 16 >> 16;
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ShortLess() => Check(
        """
        public static bool Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 < ((x & 2) + 1 | 0) << 16 >> 16;
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ShortGreater() => Check(
        """
        public static bool Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x << 16 >> 16 > ((x & 2) + 1 | 0) << 16 >> 16;
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ShortAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x << 16 >> 16 < ((x & 2) + 1 | 0) << 16 >> 16);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ShortAtMost() => Check(
        """
        public static bool Run(int x)
        {
            short a = unchecked((short)x);
            short b = (short)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x << 16 >> 16 > ((x & 2) + 1 | 0) << 16 >> 16);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UShortEqual() => Check(
        """
        public static bool Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) === (((x & 2) + 1 | 0) & 65535);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UShortNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) !== (((x & 2) + 1 | 0) & 65535);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UShortLess() => Check(
        """
        public static bool Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) < (((x & 2) + 1 | 0) & 65535);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UShortGreater() => Check(
        """
        public static bool Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) > (((x & 2) + 1 | 0) & 65535);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UShortAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !((x & 65535) < (((x & 2) + 1 | 0) & 65535));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UShortAtMost() => Check(
        """
        public static bool Run(int x)
        {
            ushort a = unchecked((ushort)x);
            ushort b = (ushort)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !((x & 65535) > (((x & 2) + 1 | 0) & 65535));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task CharEqual() => Check(
        """
        public static bool Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) === (((x & 2) + 1 | 0) & 65535);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task CharNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) !== (((x & 2) + 1 | 0) & 65535);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task CharLess() => Check(
        """
        public static bool Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) < (((x & 2) + 1 | 0) & 65535);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task CharGreater() => Check(
        """
        public static bool Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x & 65535) > (((x & 2) + 1 | 0) & 65535);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task CharAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !((x & 65535) < (((x & 2) + 1 | 0) & 65535));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task CharAtMost() => Check(
        """
        public static bool Run(int x)
        {
            char a = unchecked((char)x);
            char b = (char)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !((x & 65535) > (((x & 2) + 1 | 0) & 65535));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task IntEqual() => Check(
        """
        public static bool Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x === ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task IntNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x !== ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task IntLess() => Check(
        """
        public static bool Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x < ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task IntGreater() => Check(
        """
        public static bool Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x > ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task IntAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x < ((x & 2) + 1 | 0));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task IntAtMost() => Check(
        """
        public static bool Run(int x)
        {
            int a = unchecked((int)x);
            int b = (int)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x > ((x & 2) + 1 | 0));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UIntEqual() => Check(
        """
        public static bool Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x === ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UIntNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x !== ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UIntLess() => Check(
        """
        public static bool Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x >>> 0 < ((x & 2) + 1 | 0) >>> 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UIntGreater() => Check(
        """
        public static bool Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x >>> 0 > ((x & 2) + 1 | 0) >>> 0;
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UIntAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x >>> 0 < ((x & 2) + 1 | 0) >>> 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task UIntAtMost() => Check(
        """
        public static bool Run(int x)
        {
            uint a = unchecked((uint)x);
            uint b = (uint)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x >>> 0 > ((x & 2) + 1 | 0) >>> 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task LongEqual() => Check(
        """
        public static bool Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x === ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task LongNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x !== ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task LongLess() => Check(
        """
        public static bool Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x < ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task LongGreater() => Check(
        """
        public static bool Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x > ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task LongAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x < ((x & 2) + 1 | 0));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task LongAtMost() => Check(
        """
        public static bool Run(int x)
        {
            long a = unchecked((long)x);
            long b = (long)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !(x > ((x & 2) + 1 | 0));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ULongEqual() => Check(
        """
        public static bool Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x === ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ULongNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x !== ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ULongLess() => Check(
        """
        public static bool Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x < 0 ? x + 1.8446744073709552E+19 : x) < ($v => $v < 0 ? $v + 1.8446744073709552E+19 : $v)((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ULongGreater() => Check(
        """
        public static bool Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x < 0 ? x + 1.8446744073709552E+19 : x) > ($v => $v < 0 ? $v + 1.8446744073709552E+19 : $v)((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ULongAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !((x < 0 ? x + 1.8446744073709552E+19 : x) < ($v => $v < 0 ? $v + 1.8446744073709552E+19 : $v)((x & 2) + 1 | 0));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task ULongAtMost() => Check(
        """
        public static bool Run(int x)
        {
            ulong a = unchecked((ulong)x);
            ulong b = (ulong)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return !((x < 0 ? x + 1.8446744073709552E+19 : x) > ($v => $v < 0 ? $v + 1.8446744073709552E+19 : $v)((x & 2) + 1 | 0));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task FloatEqual() => Check(
        """
        public static bool Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.fround(x) === Math.fround((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task FloatNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.fround(x) !== Math.fround((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task FloatLess() => Check(
        """
        public static bool Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.fround(x) < Math.fround((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task FloatGreater() => Check(
        """
        public static bool Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.fround(x) > Math.fround((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task FloatAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.fround(x) >= Math.fround((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task FloatAtMost() => Check(
        """
        public static bool Run(int x)
        {
            float a = unchecked((float)x);
            float b = (float)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Math.fround(x) <= Math.fround((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DoubleEqual() => Check(
        """
        public static bool Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x === ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DoubleNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x !== ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DoubleLess() => Check(
        """
        public static bool Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x < ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DoubleGreater() => Check(
        """
        public static bool Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x > ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DoubleAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x >= ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DoubleAtMost() => Check(
        """
        public static bool Run(int x)
        {
            double a = unchecked((double)x);
            double b = (double)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x <= ((x & 2) + 1 | 0);
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DecimalEqual() => Check(
        """
        public static bool Run(int x)
        {
            decimal a = unchecked((decimal)x);
            decimal b = (decimal)((x & 2) + 1);
            return a == b;
        }
        """,
        """
        import { _01c3eef23f897238, _c94dd66c221bdded } from "./bcl/DecimalModule.js";

        export function Run(x) {
          x = x | 0;
          return Boolean(_c94dd66c221bdded(_01c3eef23f897238(x), _01c3eef23f897238((x & 2) + 1 | 0)));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DecimalNotEqual() => Check(
        """
        public static bool Run(int x)
        {
            decimal a = unchecked((decimal)x);
            decimal b = (decimal)((x & 2) + 1);
            return a != b;
        }
        """,
        """
        import { _01c3eef23f897238, _4802dcf93dc11d3e } from "./bcl/DecimalModule.js";

        export function Run(x) {
          x = x | 0;
          return Boolean(_4802dcf93dc11d3e(_01c3eef23f897238(x), _01c3eef23f897238((x & 2) + 1 | 0)));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DecimalLess() => Check(
        """
        public static bool Run(int x)
        {
            decimal a = unchecked((decimal)x);
            decimal b = (decimal)((x & 2) + 1);
            return a < b;
        }
        """,
        """
        import { _01c3eef23f897238, _2ef6a749ffb5fb70 } from "./bcl/DecimalModule.js";

        export function Run(x) {
          x = x | 0;
          return Boolean(_2ef6a749ffb5fb70(_01c3eef23f897238(x), _01c3eef23f897238((x & 2) + 1 | 0)));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DecimalGreater() => Check(
        """
        public static bool Run(int x)
        {
            decimal a = unchecked((decimal)x);
            decimal b = (decimal)((x & 2) + 1);
            return a > b;
        }
        """,
        """
        import { _01c3eef23f897238, _baf59beb03127b9e } from "./bcl/DecimalModule.js";

        export function Run(x) {
          x = x | 0;
          return Boolean(_baf59beb03127b9e(_01c3eef23f897238(x), _01c3eef23f897238((x & 2) + 1 | 0)));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DecimalAtLeast() => Check(
        """
        public static bool Run(int x)
        {
            decimal a = unchecked((decimal)x);
            decimal b = (decimal)((x & 2) + 1);
            return a >= b;
        }
        """,
        """
        import { _01c3eef23f897238, _541bb93c920bfe11 } from "./bcl/DecimalModule.js";

        export function Run(x) {
          x = x | 0;
          return Boolean(_541bb93c920bfe11(_01c3eef23f897238(x), _01c3eef23f897238((x & 2) + 1 | 0)));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);

    [Fact]
    public Task DecimalAtMost() => Check(
        """
        public static bool Run(int x)
        {
            decimal a = unchecked((decimal)x);
            decimal b = (decimal)((x & 2) + 1);
            return a <= b;
        }
        """,
        """
        import { _01c3eef23f897238, _2965c7c2905653e3 } from "./bcl/DecimalModule.js";

        export function Run(x) {
          x = x | 0;
          return Boolean(_2965c7c2905653e3(_01c3eef23f897238(x), _01c3eef23f897238((x & 2) + 1 | 0)));
        }

        """u8,
        [int.MinValue, -1, 0, 1, 2, 3, 4, 256, 257, int.MaxValue]);
}
