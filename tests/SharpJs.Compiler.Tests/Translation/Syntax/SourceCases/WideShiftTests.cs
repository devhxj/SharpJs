using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class WideShiftTests : SyntaxTest
{
    // 两次读取同一本地变量，输入在移位之前已按 number 存储。旋转后写入第二个宽整数槽。
    private static NumberInputs Rotate(int[] inputs) => new(inputs, (count, exact) =>
    {
        const ulong input = 0x8000000000000005ul;
        Assert.Equal(System.Numerics.BitOperations.RotateLeft(input, count).ToString(), exact);
        var stored = unchecked((ulong)(long)(double)unchecked((long)input));
        return NumberText(unchecked((long)System.Numerics.BitOperations.RotateLeft(stored, count)), unsigned: true);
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
          x = x | 0;
          const value = Number(BigInt.asIntN(64, BigInt(-5) << BigInt(x & 63)));
          return String(value === 2 ** 63 ? 9223372036854775807n : BigInt(value));
        }

        """u8,
        StoredBits([-65, -1, 0, 1, 31, 32, 63, 64, 65]));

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
          x = x | 0;
          const value = Number(BigInt.asIntN(64, BigInt.asIntN(64, BigInt(-5)) >> BigInt(x & 63)));
          return String(value === 2 ** 63 ? 9223372036854775807n : BigInt(value));
        }

        """u8,
        StoredBits([-65, -1, 0, 1, 31, 32, 63, 64, 65]));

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
          x = x | 0;
          const value = Number(BigInt.asIntN(64, BigInt.asUintN(64, BigInt(-5)) >> BigInt(x & 63)));
          return String(value === 2 ** 63 ? 9223372036854775807n : BigInt(value));
        }

        """u8,
        StoredBits([-65, -1, 0, 1, 31, 32, 63, 64, 65]));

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
          x = x | 0;
          const value = -5;
          const value2 = Number(BigInt.asIntN(64, BigInt(value) << BigInt(x & 63) | BigInt.asUintN(64, BigInt(value)) >> BigInt((64 - x | 0) & 63)));
          return String(value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2));
        }

        """u8,
        StoredBits([-65, -1, 0, 1, 31, 32, 63, 64, 65]));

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
          x = x | 0;
          const value = Number(BigInt.asIntN(64, -9223372036854775803n << BigInt(x & 63)));
          return String(BigInt.asUintN(64, value === 2 ** 63 ? 9223372036854775807n : BigInt(value)));
        }

        """u8,
        StoredBits([-65, -1, 0, 1, 31, 32, 63, 64, 65], unsigned: true));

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
          x = x | 0;
          const value = Number(BigInt.asIntN(64, BigInt.asUintN(64, -9223372036854775803n) >> BigInt(x & 63)));
          return String(BigInt.asUintN(64, value === 2 ** 63 ? 9223372036854775807n : BigInt(value)));
        }

        """u8,
        StoredBits([-65, -1, 0, 1, 31, 32, 63, 64, 65], unsigned: true));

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
          x = x | 0;
          const value = Number(BigInt.asIntN(64, BigInt.asUintN(64, -9223372036854775803n) >> BigInt(x & 63)));
          return String(BigInt.asUintN(64, value === 2 ** 63 ? 9223372036854775807n : BigInt(value)));
        }

        """u8,
        StoredBits([-65, -1, 0, 1, 31, 32, 63, 64, 65], unsigned: true));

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
          x = x | 0;
          const value = -9.223372036854776E+18;
          const value2 = Number(BigInt.asIntN(64, BigInt(value) << BigInt(x & 63) | BigInt.asUintN(64, BigInt(value)) >> BigInt((64 - x | 0) & 63)));
          return String(BigInt.asUintN(64, value2 === 2 ** 63 ? 9223372036854775807n : BigInt(value2)));
        }

        """u8,
        Rotate([-65, -1, 0, 1, 31, 32, 63, 64, 65]));
}
