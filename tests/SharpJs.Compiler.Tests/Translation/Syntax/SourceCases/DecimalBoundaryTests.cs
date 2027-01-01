using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class DecimalBoundaryTests : SyntaxTest
{
    [Fact]
    public Task Add() => Check(
        """
        public static string Run(int x)
        {
            decimal n = x switch
            {
                -3 => decimal.MinValue,
                -2 => -2.5m,
                -1 => -0.0m,
                0 => 0m,
                1 => 2.5m,
                2 => decimal.MaxValue,
                _ => 0.0000000000000000000000000001m
            };
            try
            {
                return (n + 1m).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { InvariantCulture } from "./bcl/CultureInfoModule.js";
        import { AddDecimal, DecimalConstant, DecimalText, _6784ce5c0d43280c, _d98990037e09c84c } from "./bcl/DecimalModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = DecimalConstant(-1, -1, -1, -2147483648);
              break;
            case -2:
              result = DecimalConstant(25, 0, 0, -2147418112);
              break;
            case -1:
              result = DecimalConstant(0, 0, 0, -2147418112);
              break;
            case 0:
              result = _d98990037e09c84c();
              break;
            case 1:
              result = DecimalConstant(25, 0, 0, 65536);
              break;
            case 2:
              result = DecimalConstant(-1, -1, -1, 0);
              break;
            default:
              result = DecimalConstant(1, 0, 0, 1835008);
          }
          const value = result;
          try {
            result = AddDecimal(value, _6784ce5c0d43280c());
            return DecimalText(CreateReference(() => result, $v => {
              result = $v;
            }), InvariantCulture("System.Globalization.CultureInfo"));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -2, -1, 0, 1, 2, 3]);

    [Fact]
    public Task Subtract() => Check(
        """
        public static string Run(int x)
        {
            decimal n = x switch
            {
                -3 => decimal.MinValue,
                -2 => -2.5m,
                -1 => -0.0m,
                0 => 0m,
                1 => 2.5m,
                2 => decimal.MaxValue,
                _ => 0.0000000000000000000000000001m
            };
            try
            {
                return (n - 1m).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { InvariantCulture } from "./bcl/CultureInfoModule.js";
        import { DecimalConstant, DecimalText, SubtractDecimal, _6784ce5c0d43280c, _d98990037e09c84c } from "./bcl/DecimalModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = DecimalConstant(-1, -1, -1, -2147483648);
              break;
            case -2:
              result = DecimalConstant(25, 0, 0, -2147418112);
              break;
            case -1:
              result = DecimalConstant(0, 0, 0, -2147418112);
              break;
            case 0:
              result = _d98990037e09c84c();
              break;
            case 1:
              result = DecimalConstant(25, 0, 0, 65536);
              break;
            case 2:
              result = DecimalConstant(-1, -1, -1, 0);
              break;
            default:
              result = DecimalConstant(1, 0, 0, 1835008);
          }
          const value = result;
          try {
            result = SubtractDecimal(value, _6784ce5c0d43280c());
            return DecimalText(CreateReference(() => result, $v => {
              result = $v;
            }), InvariantCulture("System.Globalization.CultureInfo"));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -2, -1, 0, 1, 2, 3]);

    [Fact]
    public Task Multiply() => Check(
        """
        public static string Run(int x)
        {
            decimal n = x switch
            {
                -3 => decimal.MinValue,
                -2 => -2.5m,
                -1 => -0.0m,
                0 => 0m,
                1 => 2.5m,
                2 => decimal.MaxValue,
                _ => 0.0000000000000000000000000001m
            };
            try
            {
                return (n * 2m).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { InvariantCulture } from "./bcl/CultureInfoModule.js";
        import { DecimalConstant, DecimalText, _73803c605efacb8d, _d98990037e09c84c } from "./bcl/DecimalModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = DecimalConstant(-1, -1, -1, -2147483648);
              break;
            case -2:
              result = DecimalConstant(25, 0, 0, -2147418112);
              break;
            case -1:
              result = DecimalConstant(0, 0, 0, -2147418112);
              break;
            case 0:
              result = _d98990037e09c84c();
              break;
            case 1:
              result = DecimalConstant(25, 0, 0, 65536);
              break;
            case 2:
              result = DecimalConstant(-1, -1, -1, 0);
              break;
            default:
              result = DecimalConstant(1, 0, 0, 1835008);
          }
          const value = result;
          try {
            result = _73803c605efacb8d(value, DecimalConstant(2, 0, 0, 0));
            return DecimalText(CreateReference(() => result, $v => {
              result = $v;
            }), InvariantCulture("System.Globalization.CultureInfo"));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -2, -1, 0, 1, 2, 3]);

    [Fact]
    public Task Division() => Check(
        """
        public static string Run(int x)
        {
            decimal n = x switch
            {
                -3 => decimal.MinValue,
                -2 => -2.5m,
                -1 => -0.0m,
                0 => 0m,
                1 => 2.5m,
                2 => decimal.MaxValue,
                _ => 0.0000000000000000000000000001m
            };
            try
            {
                return (n / 3m).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { InvariantCulture } from "./bcl/CultureInfoModule.js";
        import { DecimalConstant, DecimalText, _d8444f4532723413, _d98990037e09c84c } from "./bcl/DecimalModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = DecimalConstant(-1, -1, -1, -2147483648);
              break;
            case -2:
              result = DecimalConstant(25, 0, 0, -2147418112);
              break;
            case -1:
              result = DecimalConstant(0, 0, 0, -2147418112);
              break;
            case 0:
              result = _d98990037e09c84c();
              break;
            case 1:
              result = DecimalConstant(25, 0, 0, 65536);
              break;
            case 2:
              result = DecimalConstant(-1, -1, -1, 0);
              break;
            default:
              result = DecimalConstant(1, 0, 0, 1835008);
          }
          const value = result;
          try {
            result = _d8444f4532723413(value, DecimalConstant(3, 0, 0, 0));
            return DecimalText(CreateReference(() => result, $v => {
              result = $v;
            }), InvariantCulture("System.Globalization.CultureInfo"));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -2, -1, 0, 1, 2, 3]);

    [Fact]
    public Task Remainder() => Check(
        """
        public static string Run(int x)
        {
            decimal n = x switch
            {
                -3 => decimal.MinValue,
                -2 => -2.5m,
                -1 => -0.0m,
                0 => 0m,
                1 => 2.5m,
                2 => decimal.MaxValue,
                _ => 0.0000000000000000000000000001m
            };
            try
            {
                return (n % 3m).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { InvariantCulture } from "./bcl/CultureInfoModule.js";
        import { DecimalConstant, DecimalText, Remainder, _d98990037e09c84c } from "./bcl/DecimalModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = DecimalConstant(-1, -1, -1, -2147483648);
              break;
            case -2:
              result = DecimalConstant(25, 0, 0, -2147418112);
              break;
            case -1:
              result = DecimalConstant(0, 0, 0, -2147418112);
              break;
            case 0:
              result = _d98990037e09c84c();
              break;
            case 1:
              result = DecimalConstant(25, 0, 0, 65536);
              break;
            case 2:
              result = DecimalConstant(-1, -1, -1, 0);
              break;
            default:
              result = DecimalConstant(1, 0, 0, 1835008);
          }
          const value = result;
          try {
            result = Remainder(value, DecimalConstant(3, 0, 0, 0));
            return DecimalText(CreateReference(() => result, $v => {
              result = $v;
            }), InvariantCulture("System.Globalization.CultureInfo"));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -2, -1, 0, 1, 2, 3]);

    [Fact]
    public Task ToInt() => Check(
        """
        public static string Run(int x)
        {
            decimal n = x switch
            {
                -3 => decimal.MinValue,
                -2 => -2.5m,
                -1 => -0.0m,
                0 => 0m,
                1 => 2.5m,
                2 => decimal.MaxValue,
                _ => 0.0000000000000000000000000001m
            };
            try
            {
                return (decimal.ToInt32(n)).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { InvariantCulture } from "./bcl/CultureInfoModule.js";
        import { DecimalConstant, _87bb8767b60b19b0, _d98990037e09c84c } from "./bcl/DecimalModule.js";
        import { IntegerText } from "./bcl/NumericModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          let value;
          switch (x) {
            case -3:
              result = DecimalConstant(-1, -1, -1, -2147483648);
              break;
            case -2:
              result = DecimalConstant(25, 0, 0, -2147418112);
              break;
            case -1:
              result = DecimalConstant(0, 0, 0, -2147418112);
              break;
            case 0:
              result = _d98990037e09c84c();
              break;
            case 1:
              result = DecimalConstant(25, 0, 0, 65536);
              break;
            case 2:
              result = DecimalConstant(-1, -1, -1, 0);
              break;
            default:
              result = DecimalConstant(1, 0, 0, 1835008);
          }
          try {
            value = _87bb8767b60b19b0(result);
            return IntegerText(CreateReference(() => value, $v => {
              value = $v | 0;
            }), InvariantCulture("System.Globalization.CultureInfo"));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -2, -1, 0, 1, 2, 3]);

    [Fact]
    public Task Ceiling() => Check(
        """
        public static string Run(int x)
        {
            decimal n = x switch
            {
                -3 => decimal.MinValue,
                -2 => -2.5m,
                -1 => -0.0m,
                0 => 0m,
                1 => 2.5m,
                2 => decimal.MaxValue,
                _ => 0.0000000000000000000000000001m
            };
            try
            {
                return (decimal.Ceiling(n)).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { InvariantCulture } from "./bcl/CultureInfoModule.js";
        import { Ceiling, DecimalConstant, DecimalText, _d98990037e09c84c } from "./bcl/DecimalModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = DecimalConstant(-1, -1, -1, -2147483648);
              break;
            case -2:
              result = DecimalConstant(25, 0, 0, -2147418112);
              break;
            case -1:
              result = DecimalConstant(0, 0, 0, -2147418112);
              break;
            case 0:
              result = _d98990037e09c84c();
              break;
            case 1:
              result = DecimalConstant(25, 0, 0, 65536);
              break;
            case 2:
              result = DecimalConstant(-1, -1, -1, 0);
              break;
            default:
              result = DecimalConstant(1, 0, 0, 1835008);
          }
          const value = result;
          try {
            result = Ceiling(value);
            return DecimalText(CreateReference(() => result, $v => {
              result = $v;
            }), InvariantCulture("System.Globalization.CultureInfo"));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -2, -1, 0, 1, 2, 3]);

    [Fact]
    public Task Floor() => Check(
        """
        public static string Run(int x)
        {
            decimal n = x switch
            {
                -3 => decimal.MinValue,
                -2 => -2.5m,
                -1 => -0.0m,
                0 => 0m,
                1 => 2.5m,
                2 => decimal.MaxValue,
                _ => 0.0000000000000000000000000001m
            };
            try
            {
                return (decimal.Floor(n)).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { InvariantCulture } from "./bcl/CultureInfoModule.js";
        import { DecimalConstant, DecimalText, Floor, _d98990037e09c84c } from "./bcl/DecimalModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = DecimalConstant(-1, -1, -1, -2147483648);
              break;
            case -2:
              result = DecimalConstant(25, 0, 0, -2147418112);
              break;
            case -1:
              result = DecimalConstant(0, 0, 0, -2147418112);
              break;
            case 0:
              result = _d98990037e09c84c();
              break;
            case 1:
              result = DecimalConstant(25, 0, 0, 65536);
              break;
            case 2:
              result = DecimalConstant(-1, -1, -1, 0);
              break;
            default:
              result = DecimalConstant(1, 0, 0, 1835008);
          }
          const value = result;
          try {
            result = Floor(value);
            return DecimalText(CreateReference(() => result, $v => {
              result = $v;
            }), InvariantCulture("System.Globalization.CultureInfo"));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -2, -1, 0, 1, 2, 3]);

    [Fact]
    public Task Even() => Check(
        """
        public static string Run(int x)
        {
            decimal n = x switch
            {
                -3 => decimal.MinValue,
                -2 => -2.5m,
                -1 => -0.0m,
                0 => 0m,
                1 => 2.5m,
                2 => decimal.MaxValue,
                _ => 0.0000000000000000000000000001m
            };
            try
            {
                return (decimal.Round(n, 0, MidpointRounding.ToEven)).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { InvariantCulture } from "./bcl/CultureInfoModule.js";
        import { DecimalConstant, DecimalText, Round, _d98990037e09c84c } from "./bcl/DecimalModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = DecimalConstant(-1, -1, -1, -2147483648);
              break;
            case -2:
              result = DecimalConstant(25, 0, 0, -2147418112);
              break;
            case -1:
              result = DecimalConstant(0, 0, 0, -2147418112);
              break;
            case 0:
              result = _d98990037e09c84c();
              break;
            case 1:
              result = DecimalConstant(25, 0, 0, 65536);
              break;
            case 2:
              result = DecimalConstant(-1, -1, -1, 0);
              break;
            default:
              result = DecimalConstant(1, 0, 0, 1835008);
          }
          const value = result;
          try {
            result = Round(value, 0, 0);
            return DecimalText(CreateReference(() => result, $v => {
              result = $v;
            }), InvariantCulture("System.Globalization.CultureInfo"));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -2, -1, 0, 1, 2, 3]);

    [Fact]
    public Task Away() => Check(
        """
        public static string Run(int x)
        {
            decimal n = x switch
            {
                -3 => decimal.MinValue,
                -2 => -2.5m,
                -1 => -0.0m,
                0 => 0m,
                1 => 2.5m,
                2 => decimal.MaxValue,
                _ => 0.0000000000000000000000000001m
            };
            try
            {
                return (decimal.Round(n, 0, MidpointRounding.AwayFromZero)).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return "overflow";
            }
        }
        """,
        """
        import { InvariantCulture } from "./bcl/CultureInfoModule.js";
        import { DecimalConstant, DecimalText, Round, _d98990037e09c84c } from "./bcl/DecimalModule.js";
        import { CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          let result;
          switch (x) {
            case -3:
              result = DecimalConstant(-1, -1, -1, -2147483648);
              break;
            case -2:
              result = DecimalConstant(25, 0, 0, -2147418112);
              break;
            case -1:
              result = DecimalConstant(0, 0, 0, -2147418112);
              break;
            case 0:
              result = _d98990037e09c84c();
              break;
            case 1:
              result = DecimalConstant(25, 0, 0, 65536);
              break;
            case 2:
              result = DecimalConstant(-1, -1, -1, 0);
              break;
            default:
              result = DecimalConstant(1, 0, 0, 1835008);
          }
          const value = result;
          try {
            result = Round(value, 0, 1);
            return DecimalText(CreateReference(() => result, $v => {
              result = $v;
            }), InvariantCulture("System.Globalization.CultureInfo"));
          } catch ($caught) {
            if (IsInstance($caught, "System.OverflowException") !== null) {
              return "overflow";
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -2, -1, 0, 1, 2, 3]);
}
