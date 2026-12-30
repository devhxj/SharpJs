using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class CheckedConversionTests : SyntaxTest
{
    [Fact]
    public Task SByteToByte() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                byte b = checked((byte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            return ConvertChecked(value, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToShort() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                short b = checked((short)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToUshort() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                ushort b = checked((ushort)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToChar() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                char b = checked((char)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToInt() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToUint() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                uint b = checked((uint)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            return ConvertChecked(value, 0, 4294967295, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToLong() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            const value2 = value;
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asIntN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SByteToUlong() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                ulong b = checked((ulong)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            const value2 = ConvertChecked(value, 0, 1.8446744073709552E+19, true, false);
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asUintN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToSbyte() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                sbyte b = checked((sbyte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          try {
            return ConvertChecked(value >>> 0, -128, 127, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToShort() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                short b = checked((short)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToUshort() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                ushort b = checked((ushort)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToChar() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                char b = checked((char)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToInt() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToUint() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                uint b = checked((uint)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToLong() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          try {
            const value2 = value >>> 0;
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asIntN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ByteToUlong() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                ulong b = checked((ulong)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 255;
          try {
            const value2 = value >>> 0;
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asUintN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToSbyte() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                sbyte b = checked((sbyte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            return ConvertChecked(value, -128, 127, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToByte() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                byte b = checked((byte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            return ConvertChecked(value, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToUshort() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                ushort b = checked((ushort)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToChar() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                char b = checked((char)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToInt() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToUint() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                uint b = checked((uint)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            return ConvertChecked(value, 0, 4294967295, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToLong() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            const value2 = value;
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asIntN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortToUlong() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                ulong b = checked((ulong)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            const value2 = ConvertChecked(value, 0, 1.8446744073709552E+19, true, false);
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asUintN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToSbyte() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                sbyte b = checked((sbyte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          try {
            return ConvertChecked(value >>> 0, -128, 127, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToByte() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                byte b = checked((byte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          try {
            return ConvertChecked(value >>> 0, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToShort() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                short b = checked((short)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          try {
            return ConvertChecked(value >>> 0, -32768, 32767, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToChar() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                char b = checked((char)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToInt() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToUint() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                uint b = checked((uint)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          try {
            return value;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToLong() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          try {
            const value2 = value >>> 0;
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asIntN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortToUlong() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                ulong b = checked((ulong)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x & 65535;
          try {
            const value2 = value >>> 0;
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asUintN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToSbyte() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                sbyte b = checked((sbyte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          try {
            return ConvertChecked(ch >>> 0, -128, 127, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToByte() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                byte b = checked((byte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          try {
            return ConvertChecked(ch >>> 0, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToShort() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                short b = checked((short)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          try {
            return ConvertChecked(ch >>> 0, -32768, 32767, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToUshort() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                ushort b = checked((ushort)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          try {
            return ch;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToInt() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          try {
            return ch;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToUint() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                uint b = checked((uint)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          try {
            return ch;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToLong() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          try {
            const value = ch >>> 0;
            return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asIntN(64, BigInt(value)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharToUlong() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                ulong b = checked((ulong)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const ch = x & 65535;
          try {
            const value = ch >>> 0;
            return Number(BigInt.asIntN(32, BigInt(value) ^ BigInt.asUintN(64, BigInt(value)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToSbyte() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                sbyte b = checked((sbyte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, -128, 127, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToByte() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                byte b = checked((byte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToShort() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                short b = checked((short)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, -32768, 32767, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToUshort() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                ushort b = checked((ushort)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToChar() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                char b = checked((char)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToUint() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                uint b = checked((uint)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, 0, 4294967295, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToLong() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            const value2 = value;
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asIntN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntToUlong() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                ulong b = checked((ulong)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            const value2 = ConvertChecked(value, 0, 1.8446744073709552E+19, true, false);
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asUintN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToSbyte() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                sbyte b = checked((sbyte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value >>> 0, -128, 127, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToByte() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                byte b = checked((byte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value >>> 0, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToShort() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                short b = checked((short)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value >>> 0, -32768, 32767, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToUshort() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                ushort b = checked((ushort)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value >>> 0, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToChar() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                char b = checked((char)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value >>> 0, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToInt() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value >>> 0, -2147483648, 2147483647, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToLong() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            const value2 = value >>> 0;
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asIntN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntToUlong() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                ulong b = checked((ulong)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            const value2 = value >>> 0;
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asUintN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToSbyte() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                sbyte b = checked((sbyte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, -128, 127, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToByte() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                byte b = checked((byte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToShort() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                short b = checked((short)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, -32768, 32767, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToUshort() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                ushort b = checked((ushort)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToChar() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                char b = checked((char)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToInt() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, -2147483648, 2147483647, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToUint() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                uint b = checked((uint)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value, 0, 4294967295, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongToUlong() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                ulong b = checked((ulong)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            const value2 = ConvertChecked(value, 0, 1.8446744073709552E+19, true, false);
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asUintN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToSbyte() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                sbyte b = checked((sbyte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value < 0 ? value + 1.8446744073709552E+19 : value, -128, 127, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToByte() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                byte b = checked((byte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value < 0 ? value + 1.8446744073709552E+19 : value, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToShort() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                short b = checked((short)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value < 0 ? value + 1.8446744073709552E+19 : value, -32768, 32767, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToUshort() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                ushort b = checked((ushort)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value < 0 ? value + 1.8446744073709552E+19 : value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToChar() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                char b = checked((char)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value < 0 ? value + 1.8446744073709552E+19 : value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToInt() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value < 0 ? value + 1.8446744073709552E+19 : value, -2147483648, 2147483647, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToUint() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                uint b = checked((uint)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            return ConvertChecked(value < 0 ? value + 1.8446744073709552E+19 : value, 0, 4294967295, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongToLong() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x;
          try {
            const value2 = ConvertChecked(value, 0, 9.223372036854776E+18, true, false);
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asIntN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToSbyte() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            try
            {
                sbyte b = checked((sbyte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) / Math.fround(2));
          try {
            return ConvertChecked(value, -128, 127, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToByte() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            try
            {
                byte b = checked((byte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) / Math.fround(2));
          try {
            return ConvertChecked(value, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToShort() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            try
            {
                short b = checked((short)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) / Math.fround(2));
          try {
            return ConvertChecked(value, -32768, 32767, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToUshort() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            try
            {
                ushort b = checked((ushort)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) / Math.fround(2));
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToChar() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            try
            {
                char b = checked((char)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) / Math.fround(2));
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToInt() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            try
            {
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) / Math.fround(2));
          try {
            return ConvertChecked(value, -2147483648, 2147483647, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToUint() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            try
            {
                uint b = checked((uint)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) / Math.fround(2));
          try {
            return ConvertChecked(value, 0, 4294967295, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToLong() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            try
            {
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) / Math.fround(2));
          try {
            const value2 = ConvertChecked(value, -9.223372036854776E+18, 9.223372036854776E+18, true, true);
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asIntN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task FloatToUlong() => Check(
        """
        public static int Run(int x)
        {
            float a = (float)x / (float)2;
            try
            {
                ulong b = checked((ulong)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = Math.fround(Math.fround(x) / Math.fround(2));
          try {
            const value2 = ConvertChecked(value, 0, 1.8446744073709552E+19, true, true);
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asUintN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToSbyte() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            try
            {
                sbyte b = checked((sbyte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x / 2;
          try {
            return ConvertChecked(value, -128, 127, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToByte() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            try
            {
                byte b = checked((byte)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x / 2;
          try {
            return ConvertChecked(value, 0, 255, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToShort() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            try
            {
                short b = checked((short)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x / 2;
          try {
            return ConvertChecked(value, -32768, 32767, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToUshort() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            try
            {
                ushort b = checked((ushort)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x / 2;
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToChar() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            try
            {
                char b = checked((char)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x / 2;
          try {
            return ConvertChecked(value, 0, 65535, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToInt() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            try
            {
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x / 2;
          try {
            return ConvertChecked(value, -2147483648, 2147483647, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToUint() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            try
            {
                uint b = checked((uint)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x / 2;
          try {
            return ConvertChecked(value, 0, 4294967295, false, false);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToLong() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            try
            {
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x / 2;
          try {
            const value2 = ConvertChecked(value, -9.223372036854776E+18, 9.223372036854776E+18, true, true);
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asIntN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task DoubleToUlong() => Check(
        """
        public static int Run(int x)
        {
            double a = (double)x / (double)2;
            try
            {
                ulong b = checked((ulong)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
            }
        }
        """,
        """
        import { ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x / 2;
          try {
            const value2 = ConvertChecked(value, 0, 1.8446744073709552E+19, true, true);
            return Number(BigInt.asIntN(32, BigInt(value2) ^ BigInt.asUintN(64, BigInt(value2)) >> 32n));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -19;
            } else
              throw $caught;
          }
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
                int b = checked((int)a);
                return (int)b;
            }
            catch (OverflowException)
            {
                return -19;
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
              return -19;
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
                long b = checked((long)a);
                return (int)(b ^ (b >> 32));
            }
            catch (OverflowException)
            {
                return -19;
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
              return -19;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
