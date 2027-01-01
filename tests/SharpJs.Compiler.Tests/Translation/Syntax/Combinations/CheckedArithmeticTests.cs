using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class CheckedArithmeticTests : SyntaxTest
{
    [Fact]
    public Task SByteAdd() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            sbyte b = (sbyte)((x & 2) + 1);
            try
            {
                checked
                {
                    a = (sbyte)(a + b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 24 >> 24;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(AddCheckedInt32(value, value2), -128, 127);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (sbyte)(a - b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 24 >> 24;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(SubtractCheckedInt32(value, value2), -128, 127);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (sbyte)(a * b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { ConvertChecked, MultiplyCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 24 >> 24;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(MultiplyCheckedInt32(value, value2), -128, 127);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SBytePrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                var v = checked(++a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 24 >> 24;
          try {
            const value2 = ConvertChecked(AddCheckedInt32(value, 1), -128, 127);
            return value2 * 17 + value2 | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SBytePostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                var v = checked(a++);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 24 >> 24;
          try {
            return value * 17 + ConvertChecked(AddCheckedInt32(value, 1), -128, 127) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SBytePrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                var v = checked(--a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 24 >> 24;
          try {
            const value2 = ConvertChecked(SubtractCheckedInt32(value, 1), -128, 127);
            return value2 * 17 + value2 | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task SBytePostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            sbyte a = unchecked((sbyte)x);
            try
            {
                var v = checked(a--);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 24 >> 24;
          try {
            return value * 17 + ConvertChecked(SubtractCheckedInt32(value, 1), -128, 127) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (byte)(a + b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 255;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(AddCheckedInt32(value, value2), 0, 255);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (byte)(a - b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 255;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(SubtractCheckedInt32(value, value2), 0, 255);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (byte)(a * b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { ConvertChecked, MultiplyCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 255;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(MultiplyCheckedInt32(value, value2), 0, 255);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task BytePrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                var v = checked(++a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedUInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 255;
          try {
            const value2 = ConvertChecked(AddCheckedUInt32(value, 1) >>> 0, 0, 255);
            return value2 * 17 + value2 | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task BytePostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                var v = checked(a++);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedUInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 255;
          try {
            return value * 17 + ConvertChecked(AddCheckedUInt32(value, 1) >>> 0, 0, 255) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task BytePrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                var v = checked(--a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 255;
          try {
            const value2 = ConvertChecked(SubtractCheckedUInt32(value, 1) >>> 0, 0, 255);
            return value2 * 17 + value2 | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task BytePostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            byte a = unchecked((byte)x);
            try
            {
                var v = checked(a--);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 255;
          try {
            return value * 17 + ConvertChecked(SubtractCheckedUInt32(value, 1) >>> 0, 0, 255) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (short)(a + b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 16 >> 16;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(AddCheckedInt32(value, value2), -32768, 32767);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (short)(a - b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 16 >> 16;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(SubtractCheckedInt32(value, value2), -32768, 32767);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (short)(a * b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { ConvertChecked, MultiplyCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 16 >> 16;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(MultiplyCheckedInt32(value, value2), -32768, 32767);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                var v = checked(++a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 16 >> 16;
          try {
            const value2 = ConvertChecked(AddCheckedInt32(value, 1), -32768, 32767);
            return value2 * 17 + value2 | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                var v = checked(a++);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 16 >> 16;
          try {
            return value * 17 + ConvertChecked(AddCheckedInt32(value, 1), -32768, 32767) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                var v = checked(--a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 16 >> 16;
          try {
            const value2 = ConvertChecked(SubtractCheckedInt32(value, 1), -32768, 32767);
            return value2 * 17 + value2 | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ShortPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            short a = unchecked((short)x);
            try
            {
                var v = checked(a--);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x << 16 >> 16;
          try {
            return value * 17 + ConvertChecked(SubtractCheckedInt32(value, 1), -32768, 32767) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (ushort)(a + b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 65535;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(AddCheckedInt32(value, value2), 0, 65535);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (ushort)(a - b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 65535;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(SubtractCheckedInt32(value, value2), 0, 65535);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (ushort)(a * b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { ConvertChecked, MultiplyCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 65535;
          const value2 = (x & 2) + 1;
          try {
            return ConvertChecked(MultiplyCheckedInt32(value, value2), 0, 65535);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                var v = checked(++a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedUInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 65535;
          try {
            const value2 = ConvertChecked(AddCheckedUInt32(value, 1) >>> 0, 0, 65535);
            return value2 * 17 + value2 | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                var v = checked(a++);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedUInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 65535;
          try {
            return value * 17 + ConvertChecked(AddCheckedUInt32(value, 1) >>> 0, 0, 65535) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                var v = checked(--a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 65535;
          try {
            const value2 = ConvertChecked(SubtractCheckedUInt32(value, 1) >>> 0, 0, 65535);
            return value2 * 17 + value2 | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UShortPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            ushort a = unchecked((ushort)x);
            try
            {
                var v = checked(a--);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = x & 65535;
          try {
            return value * 17 + ConvertChecked(SubtractCheckedUInt32(value, 1) >>> 0, 0, 65535) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (char)(a + b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x & 65535;
          const ch2 = (x & 2) + 1;
          try {
            return ConvertChecked(AddCheckedInt32(ch, ch2), 0, 65535);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (char)(a - b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x & 65535;
          const ch2 = (x & 2) + 1;
          try {
            return ConvertChecked(SubtractCheckedInt32(ch, ch2), 0, 65535);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (char)(a * b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { ConvertChecked, MultiplyCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x & 65535;
          const ch2 = (x & 2) + 1;
          try {
            return ConvertChecked(MultiplyCheckedInt32(ch, ch2), 0, 65535);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                var v = checked(++a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedUInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x & 65535;
          try {
            const value = ConvertChecked(AddCheckedUInt32(ch, 1) >>> 0, 0, 65535);
            return value * 17 + value | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                var v = checked(a++);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedUInt32, ConvertChecked } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x & 65535;
          try {
            return ch * 17 + ConvertChecked(AddCheckedUInt32(ch, 1) >>> 0, 0, 65535) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                var v = checked(--a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x & 65535;
          try {
            const value = ConvertChecked(SubtractCheckedUInt32(ch, 1) >>> 0, 0, 65535);
            return value * 17 + value | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CharPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            char a = unchecked((char)x);
            try
            {
                var v = checked(a--);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { ConvertChecked, SubtractCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const ch = x & 65535;
          try {
            return ch * 17 + ConvertChecked(SubtractCheckedUInt32(ch, 1) >>> 0, 0, 65535) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (int)(a + b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = (x & 2) + 1;
          try {
            return AddCheckedInt32(x, value);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (int)(a - b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = (x & 2) + 1;
          try {
            return SubtractCheckedInt32(x, value);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (int)(a * b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { MultiplyCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = (x & 2) + 1;
          try {
            return MultiplyCheckedInt32(x, value);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                var v = checked(++a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            const value = AddCheckedInt32(x, 1);
            return value * 17 + value | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                var v = checked(a++);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            return x * 17 + AddCheckedInt32(x, 1) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                var v = checked(--a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            const value = SubtractCheckedInt32(x, 1);
            return value * 17 + value | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task IntPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            int a = unchecked((int)x);
            try
            {
                var v = checked(a--);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            return x * 17 + SubtractCheckedInt32(x, 1) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (uint)(a + b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = (x & 2) + 1;
          try {
            return AddCheckedUInt32(x, value);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (uint)(a - b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { SubtractCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = (x & 2) + 1;
          try {
            return SubtractCheckedUInt32(x, value);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (uint)(a * b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { MultiplyCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = (x & 2) + 1;
          try {
            return MultiplyCheckedUInt32(x, value);
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                var v = checked(++a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            const value = AddCheckedUInt32(x, 1);
            return value * 17 + value | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                var v = checked(a++);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            return x * 17 + AddCheckedUInt32(x, 1) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                var v = checked(--a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { SubtractCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            const value = SubtractCheckedUInt32(x, 1);
            return value * 17 + value | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task UIntPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            uint a = unchecked((uint)x);
            try
            {
                var v = checked(a--);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { SubtractCheckedUInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            return x * 17 + SubtractCheckedUInt32(x, 1) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (long)(a + b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          const value2 = BigInt((x & 2) + 1);
          try {
            return Number(BigInt.asIntN(32, AddCheckedInt64(value, value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (long)(a - b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { SubtractCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          const value2 = BigInt((x & 2) + 1);
          try {
            return Number(BigInt.asIntN(32, SubtractCheckedInt64(value, value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (long)(a * b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { MultiplyCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          const value2 = BigInt((x & 2) + 1);
          try {
            return Number(BigInt.asIntN(32, MultiplyCheckedInt64(value, value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                var v = checked(++a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          try {
            const value2 = AddCheckedInt64(value, 1n);
            return Number(BigInt.asIntN(32, value2)) * 17 + Number(BigInt.asIntN(32, value2)) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                var v = checked(a++);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          try {
            const value2 = AddCheckedInt64(value, 1n);
            return Number(BigInt.asIntN(32, value)) * 17 + Number(BigInt.asIntN(32, value2)) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                var v = checked(--a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { SubtractCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          try {
            const value2 = SubtractCheckedInt64(value, 1n);
            return Number(BigInt.asIntN(32, value2)) * 17 + Number(BigInt.asIntN(32, value2)) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task LongPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            long a = unchecked((long)x);
            try
            {
                var v = checked(a--);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { SubtractCheckedInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          try {
            const value2 = SubtractCheckedInt64(value, 1n);
            return Number(BigInt.asIntN(32, value)) * 17 + Number(BigInt.asIntN(32, value2)) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (ulong)(a + b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          const value2 = BigInt((x & 2) + 1);
          try {
            return Number(BigInt.asIntN(32, AddCheckedUInt64(value, value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (ulong)(a - b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { SubtractCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          const value2 = BigInt((x & 2) + 1);
          try {
            return Number(BigInt.asIntN(32, SubtractCheckedUInt64(value, value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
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
            try
            {
                checked
                {
                    a = (ulong)(a * b);
                }

                return unchecked((int)a);
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { MultiplyCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          const value2 = BigInt((x & 2) + 1);
          try {
            return Number(BigInt.asIntN(32, MultiplyCheckedUInt64(value, value2)));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -42;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongPrefixIncrement() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                var v = checked(++a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          try {
            const value2 = AddCheckedUInt64(value, 1n);
            return Number(BigInt.asIntN(32, value2)) * 17 + Number(BigInt.asIntN(32, value2)) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongPostfixIncrement() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                var v = checked(a++);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { AddCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          try {
            const value2 = AddCheckedUInt64(value, 1n);
            return Number(BigInt.asIntN(32, value)) * 17 + Number(BigInt.asIntN(32, value2)) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongPrefixDecrement() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                var v = checked(--a);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { SubtractCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          try {
            const value2 = SubtractCheckedUInt64(value, 1n);
            return Number(BigInt.asIntN(32, value2)) * 17 + Number(BigInt.asIntN(32, value2)) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task ULongPostfixDecrement() => Check(
        """
        public static int Run(int x)
        {
            ulong a = unchecked((ulong)x);
            try
            {
                var v = checked(a--);
                return (int)v * 17 + (int)a;
            }
            catch (OverflowException)
            {
                return -51;
            }
        }
        """,
        """
        import { SubtractCheckedUInt64 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const value = BigInt(x);
          try {
            const value2 = SubtractCheckedUInt64(value, 1n);
            return Number(BigInt.asIntN(32, value)) * 17 + Number(BigInt.asIntN(32, value2)) | 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return -51;
            } else
              throw $caught;
          }
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
