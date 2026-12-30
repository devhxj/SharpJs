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
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          try {
            return ConvertChecked(AddCheckedInt32(value, value2), -128, 127, false, false);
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
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          try {
            return ConvertChecked(SubtractCheckedInt32(value, value2), -128, 127, false, false);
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
          x = x | 0;
          const value = x << 24 >> 24;
          const value2 = ((x & 2) + 1 | 0) << 24 >> 24;
          try {
            return ConvertChecked(MultiplyCheckedInt32(value, value2), -128, 127, false, false);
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
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            const value2 = ConvertChecked(AddCheckedInt32(value, 1), -128, 127, false, false);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + ConvertChecked(AddCheckedInt32(value2, 1), -128, 127, false, false) | 0;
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
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            const value2 = ConvertChecked(SubtractCheckedInt32(value, 1), -128, 127, false, false);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x << 24 >> 24;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + ConvertChecked(SubtractCheckedInt32(value2, 1), -128, 127, false, false) | 0;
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
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          try {
            return ConvertChecked(AddCheckedInt32(value, value2), 0, 255, false, false);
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
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          try {
            return ConvertChecked(SubtractCheckedInt32(value, value2), 0, 255, false, false);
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
          x = x | 0;
          const value = x & 255;
          const value2 = ((x & 2) + 1 | 0) & 255;
          try {
            return ConvertChecked(MultiplyCheckedInt32(value, value2), 0, 255, false, false);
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
          x = x | 0;
          const value = x & 255;
          try {
            const value2 = ConvertChecked(AddCheckedUInt32(value, 1) >>> 0, 0, 255, false, false);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x & 255;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + ConvertChecked(AddCheckedUInt32(value2, 1) >>> 0, 0, 255, false, false) | 0;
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
          x = x | 0;
          const value = x & 255;
          try {
            const value2 = ConvertChecked(SubtractCheckedUInt32(value, 1) >>> 0, 0, 255, false, false);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x & 255;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + ConvertChecked(SubtractCheckedUInt32(value2, 1) >>> 0, 0, 255, false, false) | 0;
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
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          try {
            return ConvertChecked(AddCheckedInt32(value, value2), -32768, 32767, false, false);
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
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          try {
            return ConvertChecked(SubtractCheckedInt32(value, value2), -32768, 32767, false, false);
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
          x = x | 0;
          const value = x << 16 >> 16;
          const value2 = ((x & 2) + 1 | 0) << 16 >> 16;
          try {
            return ConvertChecked(MultiplyCheckedInt32(value, value2), -32768, 32767, false, false);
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
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            const value2 = ConvertChecked(AddCheckedInt32(value, 1), -32768, 32767, false, false);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + ConvertChecked(AddCheckedInt32(value2, 1), -32768, 32767, false, false) | 0;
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
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            const value2 = ConvertChecked(SubtractCheckedInt32(value, 1), -32768, 32767, false, false);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x << 16 >> 16;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + ConvertChecked(SubtractCheckedInt32(value2, 1), -32768, 32767, false, false) | 0;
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
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          try {
            return ConvertChecked(AddCheckedInt32(value, value2), 0, 65535, false, false);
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
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          try {
            return ConvertChecked(SubtractCheckedInt32(value, value2), 0, 65535, false, false);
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
          x = x | 0;
          const value = x & 65535;
          const value2 = ((x & 2) + 1 | 0) & 65535;
          try {
            return ConvertChecked(MultiplyCheckedInt32(value, value2), 0, 65535, false, false);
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
          x = x | 0;
          const value = x & 65535;
          try {
            const value2 = ConvertChecked(AddCheckedUInt32(value, 1) >>> 0, 0, 65535, false, false);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x & 65535;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + ConvertChecked(AddCheckedUInt32(value2, 1) >>> 0, 0, 65535, false, false) | 0;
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
          x = x | 0;
          const value = x & 65535;
          try {
            const value2 = ConvertChecked(SubtractCheckedUInt32(value, 1) >>> 0, 0, 65535, false, false);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x & 65535;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + ConvertChecked(SubtractCheckedUInt32(value2, 1) >>> 0, 0, 65535, false, false) | 0;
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
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          try {
            return ConvertChecked(AddCheckedInt32(ch, ch2), 0, 65535, false, false);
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
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          try {
            return ConvertChecked(SubtractCheckedInt32(ch, ch2), 0, 65535, false, false);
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
          x = x | 0;
          const ch = x & 65535;
          const ch2 = ((x & 2) + 1 | 0) & 65535;
          try {
            return ConvertChecked(MultiplyCheckedInt32(ch, ch2), 0, 65535, false, false);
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
          x = x | 0;
          const ch = x & 65535;
          try {
            const value = ConvertChecked(AddCheckedUInt32(ch, 1) >>> 0, 0, 65535, false, false);
            return Math.imul(value, 17) + value | 0;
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
          x = x | 0;
          const ch = x & 65535;
          try {
            const value = ch;
            return Math.imul(value, 17) + ConvertChecked(AddCheckedUInt32(value, 1) >>> 0, 0, 65535, false, false) | 0;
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
          x = x | 0;
          const ch = x & 65535;
          try {
            const value = ConvertChecked(SubtractCheckedUInt32(ch, 1) >>> 0, 0, 65535, false, false);
            return Math.imul(value, 17) + value | 0;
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
          x = x | 0;
          const ch = x & 65535;
          try {
            const value = ch;
            return Math.imul(value, 17) + ConvertChecked(SubtractCheckedUInt32(value, 1) >>> 0, 0, 65535, false, false) | 0;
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return AddCheckedInt32(value, value2);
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return SubtractCheckedInt32(value, value2);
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return MultiplyCheckedInt32(value, value2);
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
          x = x | 0;
          const value = x;
          try {
            const value2 = AddCheckedInt32(value, 1);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + AddCheckedInt32(value2, 1) | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value2 = SubtractCheckedInt32(value, 1);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + SubtractCheckedInt32(value2, 1) | 0;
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return AddCheckedUInt32(value, value2);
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return SubtractCheckedUInt32(value, value2);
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return MultiplyCheckedUInt32(value, value2);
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
          x = x | 0;
          const value = x;
          try {
            const value2 = AddCheckedUInt32(value, 1);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + AddCheckedUInt32(value2, 1) | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value2 = SubtractCheckedUInt32(value, 1);
            return Math.imul(value2, 17) + value2 | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value2 = value;
            return Math.imul(value2, 17) + SubtractCheckedUInt32(value2, 1) | 0;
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return AddCheckedInt64(value, value2) | 0;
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return SubtractCheckedInt64(value, value2) | 0;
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return MultiplyCheckedInt64(value, value2) | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value2 = AddCheckedInt64(value, 1);
            return Math.imul(value2 | 0, 17) + (value2 | 0) | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value3 = value;
            const value2 = AddCheckedInt64(value3, 1);
            return Math.imul(value3 | 0, 17) + (value2 | 0) | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value2 = SubtractCheckedInt64(value, 1);
            return Math.imul(value2 | 0, 17) + (value2 | 0) | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value3 = value;
            const value2 = SubtractCheckedInt64(value3, 1);
            return Math.imul(value3 | 0, 17) + (value2 | 0) | 0;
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return AddCheckedUInt64(value, value2) | 0;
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return SubtractCheckedUInt64(value, value2) | 0;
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
          x = x | 0;
          const value = x;
          const value2 = (x & 2) + 1 | 0;
          try {
            return MultiplyCheckedUInt64(value, value2) | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value2 = AddCheckedUInt64(value, 1);
            return Math.imul(value2 | 0, 17) + (value2 | 0) | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value3 = value;
            const value2 = AddCheckedUInt64(value3, 1);
            return Math.imul(value3 | 0, 17) + (value2 | 0) | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value2 = SubtractCheckedUInt64(value, 1);
            return Math.imul(value2 | 0, 17) + (value2 | 0) | 0;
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
          x = x | 0;
          const value = x;
          try {
            const value3 = value;
            const value2 = SubtractCheckedUInt64(value3, 1);
            return Math.imul(value3 | 0, 17) + (value2 | 0) | 0;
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
