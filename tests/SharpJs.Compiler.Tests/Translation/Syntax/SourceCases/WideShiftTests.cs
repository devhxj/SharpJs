using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class WideShiftTests : SyntaxTest
{
    private static CheckedInputs Rotate(int[] inputs) => new(inputs, (count, exact) =>
    {
        const ulong input = 0x8000000000000005ul;
        Assert.Equal(System.Numerics.BitOperations.RotateLeft(input, count).ToString(), exact);
    });

    [Fact]
    public Task SignedShift() => Check(
        """
        public static string Run(int x)
        {
            long a = -5L;
            int count = x;
            return (a << count).ToString();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return String(BigInt.asIntN(64, -5n << BigInt(x & 63)));
        }

        """u8,
        [-65, -1, 0, 1, 31, 32, 63, 64, 65]);

    [Fact]
    public Task SignedArithmetic() => Check(
        """
        public static string Run(int x)
        {
            long a = -5L;
            int count = x;
            return (a >> count).ToString();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return String(-5n >> BigInt(x & 63));
        }

        """u8,
        [-65, -1, 0, 1, 31, 32, 63, 64, 65]);

    [Fact]
    public Task SignedLogical() => Check(
        """
        public static string Run(int x)
        {
            long a = -5L;
            int count = x;
            return (a >>> count).ToString();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return String(BigInt.asIntN(64, 18446744073709551611n >> BigInt(x & 63)));
        }

        """u8,
        [-65, -1, 0, 1, 31, 32, 63, 64, 65]);

    [Fact]
    public Task SignedRotate() => Check(
        """
        public static string Run(int x)
        {
            long a = -5L;
            int count = x;
            return ((a << count) | (a >>> (64 - count))).ToString();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = -5n;
          return String(BigInt.asIntN(64, value << BigInt(x & 63)) | BigInt.asIntN(64, BigInt.asUintN(64, value) >> BigInt(64 - x & 63)));
        }

        """u8,
        [-65, -1, 0, 1, 31, 32, 63, 64, 65]);

    [Fact]
    public Task UnsignedShift() => Check(
        """
        public static string Run(int x)
        {
            ulong a = 0x8000000000000005UL;
            int count = x;
            return (a << count).ToString();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = BigInt.asIntN(64, -9223372036854775803n << BigInt(x & 63));
          return String(BigInt.asUintN(64, value));
        }

        """u8,
        [-65, -1, 0, 1, 31, 32, 63, 64, 65]);

    [Fact]
    public Task UnsignedArithmetic() => Check(
        """
        public static string Run(int x)
        {
            ulong a = 0x8000000000000005UL;
            int count = x;
            return (a >> count).ToString();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = BigInt.asIntN(64, 9223372036854775813n >> BigInt(x & 63));
          return String(BigInt.asUintN(64, value));
        }

        """u8,
        [-65, -1, 0, 1, 31, 32, 63, 64, 65]);

    [Fact]
    public Task UnsignedLogical() => Check(
        """
        public static string Run(int x)
        {
            ulong a = 0x8000000000000005UL;
            int count = x;
            return (a >>> count).ToString();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = BigInt.asIntN(64, 9223372036854775813n >> BigInt(x & 63));
          return String(BigInt.asUintN(64, value));
        }

        """u8,
        [-65, -1, 0, 1, 31, 32, 63, 64, 65]);

    [Fact]
    public Task UnsignedRotate() => Check(
        """
        public static string Run(int x)
        {
            ulong a = 0x8000000000000005UL;
            int count = x;
            return ((a << count) | (a >>> (64 - count))).ToString();
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const value = -9223372036854775803n;
          const value2 = BigInt.asIntN(64, value << BigInt(x & 63)) | BigInt.asIntN(64, BigInt.asUintN(64, value) >> BigInt(64 - x & 63));
          return String(BigInt.asUintN(64, value2));
        }

        """u8,
        Rotate([-65, -1, 0, 1, 31, 32, 63, 64, 65]));
}
