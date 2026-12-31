using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class OverflowScopeTests : SyntaxTest
{
    [Fact]
    public Task CheckedInsideAdd() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                unchecked
                {
                    int a = x + 1;
                    checked
                    {
                        return a + (x + 1);
                    }
                }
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
          try {
            return AddCheckedInt32(x + 1 | 0, AddCheckedInt32(x, 1));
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
    public Task UncheckedInsideAdd() => Check(
        """
        public static int Run(int x)
        {
            checked
            {
                unchecked
                {
                    return x + 1;
                }
            }
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return x + 1 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CheckedInsideUnary() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                unchecked
                {
                    int a = -x;
                    checked
                    {
                        return a + (-x);
                    }
                }
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt32, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            return AddCheckedInt32(-x | 0, SubtractCheckedInt32(0, x));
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
    public Task UncheckedInsideUnary() => Check(
        """
        public static int Run(int x)
        {
            checked
            {
                unchecked
                {
                    return -x;
                }
            }
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return -x | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CheckedInsideProduct() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                unchecked
                {
                    int a = x * 2;
                    checked
                    {
                        return a + (x * 2);
                    }
                }
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt32, MultiplyCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            return AddCheckedInt32(x * 2 | 0, MultiplyCheckedInt32(x, 2));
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
    public Task UncheckedInsideProduct() => Check(
        """
        public static int Run(int x)
        {
            checked
            {
                unchecked
                {
                    return x * 2;
                }
            }
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return x * 2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CheckedInsideConversion() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                unchecked
                {
                    int a = (byte)x;
                    checked
                    {
                        return a + ((byte)x);
                    }
                }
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
          try {
            return AddCheckedInt32(x & 255, ConvertChecked(x, 0, 255, false, false));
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
    public Task UncheckedInsideConversion() => Check(
        """
        public static int Run(int x)
        {
            checked
            {
                unchecked
                {
                    return (byte)x;
                }
            }
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return x & 255;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CheckedInsidePreIncrement() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                unchecked
                {
                    int a = ++x;
                    checked
                    {
                        return a + (++x);
                    }
                }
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
          try {
            const value = x + 1 | 0;
            x = value;
            x = AddCheckedInt32(x, 1);
            return AddCheckedInt32(value, x);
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
    public Task UncheckedInsidePreIncrement() => Check(
        """
        public static int Run(int x)
        {
            checked
            {
                unchecked
                {
                    return ++x;
                }
            }
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return x + 1 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);

    [Fact]
    public Task CheckedInsideCompound() => Check(
        """
        public static int Run(int x)
        {
            try
            {
                unchecked
                {
                    int a = x -= 2;
                    checked
                    {
                        return a + (x -= 2);
                    }
                }
            }
            catch (OverflowException)
            {
                return -42;
            }
        }
        """,
        """
        import { AddCheckedInt32, SubtractCheckedInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          try {
            const value = x - 2 | 0;
            x = value;
            x = SubtractCheckedInt32(x, 2);
            return AddCheckedInt32(value, x);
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
    public Task UncheckedInsideCompound() => Check(
        """
        public static int Run(int x)
        {
            checked
            {
                unchecked
                {
                    return x -= 2;
                }
            }
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          return x - 2 | 0;
        }

        """u8,
        [int.MinValue, -129, -1, 0, 1, 127, 256, int.MaxValue]);
}
