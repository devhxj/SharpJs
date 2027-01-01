using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class SuppressionTests : SyntaxTest
{
    [Fact]
    public Task Property() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? null : x == 0 ? "" : "ok";
            try
            {
                return s!.Length;
            }
            catch (NullReferenceException)
            {
                return -7;
            }
            catch (IndexOutOfRangeException)
            {
                return -8;
            }
        }
        """,
        """
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const text = x < 0 ? null : x ? "ok" : "";
          try {
            return EnsureNotNull(text).length;
          } catch ($caught) {
            if (IsInstance($caught, "System.NullReferenceException") !== null) {
              return -7;
            } else if (IsInstance($caught, "System.IndexOutOfRangeException") !== null) {
              return -8;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Element() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? null : x == 0 ? "" : "ok";
            try
            {
                return s![0];
            }
            catch (NullReferenceException)
            {
                return -7;
            }
            catch (IndexOutOfRangeException)
            {
                return -8;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x |= 0;
          const text = x < 0 ? null : x ? "ok" : "";
          try {
            return _c1eba4adc0194ef4(text, 0);
          } catch ($caught) {
            if (IsInstance($caught, "System.NullReferenceException") !== null) {
              return -7;
            } else if (IsInstance($caught, "System.IndexOutOfRangeException") !== null) {
              return -8;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Conditional() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? null : x == 0 ? "" : "ok";
            try
            {
                return s?.Length ?? -1;
            }
            catch (NullReferenceException)
            {
                return -7;
            }
            catch (IndexOutOfRangeException)
            {
                return -8;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const text = x < 0 ? null : x ? "ok" : "";
          try {
            return text?.length ?? -1;
          } catch ($caught) {
            if (IsInstance($caught, "System.NullReferenceException") !== null) {
              return -7;
            } else if (IsInstance($caught, "System.IndexOutOfRangeException") !== null) {
              return -8;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Coalesce() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? null : x == 0 ? "" : "ok";
            try
            {
                return (s ?? "z")!.Length;
            }
            catch (NullReferenceException)
            {
                return -7;
            }
            catch (IndexOutOfRangeException)
            {
                return -8;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const text = x < 0 ? null : x ? "ok" : "";
          try {
            return (text ?? "z").length;
          } catch ($caught) {
            if (IsInstance($caught, "System.NullReferenceException") !== null) {
              return -7;
            } else if (IsInstance($caught, "System.IndexOutOfRangeException") !== null) {
              return -8;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Pattern() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? null : x == 0 ? "" : "ok";
            try
            {
                return s!is { Length: > 0 } ? 1 : 0;
            }
            catch (NullReferenceException)
            {
                return -7;
            }
            catch (IndexOutOfRangeException)
            {
                return -8;
            }
        }
        """,
        """
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x |= 0;
          const text = x < 0 ? null : x ? "ok" : "";
          try {
            return text ? 1 : 0;
          } catch ($caught) {
            if (IsInstance($caught, "System.NullReferenceException") !== null) {
              return -7;
            } else if (IsInstance($caught, "System.IndexOutOfRangeException") !== null) {
              return -8;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Lambda() => Check(
        """
        public static int Run(int x)
        {
            string s = x < 0 ? null : x == 0 ? "" : "ok";
            try
            {
                return ((Func<int>)(() => s!.Length))();
            }
            catch (NullReferenceException)
            {
                return -7;
            }
            catch (IndexOutOfRangeException)
            {
                return -8;
            }
        }
        """,
        """
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          s = null;
          $lambda$Run$0() {
            return EnsureNotNull(this.s).length;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.s = x < 0 ? null : x ? "ok" : "";
          try {
            return value.$lambda$Run$0();
          } catch ($caught) {
            if (IsInstance($caught, "System.NullReferenceException") !== null) {
              return -7;
            } else if (IsInstance($caught, "System.IndexOutOfRangeException") !== null) {
              return -8;
            } else
              throw $caught;
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
