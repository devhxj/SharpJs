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
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ok" : "";
          } else {
            merged = null;
          }
          const text = merged;
          try {
            return _108a0cebdc4430d6(text);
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
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ok" : "";
          } else {
            merged = null;
          }
          const text = merged;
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
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ok" : "";
          } else {
            merged = null;
          }
          const text = merged;
          try {
            return (text ?? null) === null ? -1 : _108a0cebdc4430d6(text);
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
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ok" : "";
          } else {
            merged = null;
          }
          const text = merged;
          try {
            return _108a0cebdc4430d6(text ?? "z");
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
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "ok" : "";
          } else {
            merged = null;
          }
          const text = merged;
          try {
            return (text ?? null) !== null && (_108a0cebdc4430d6(text) | 0) > 0 ? 1 : 0;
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          s = null;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return _108a0cebdc4430d6(EnsureNotNull(this).s);
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          const value2 = value;
          if (x >= 0) {
            merged = x ? "ok" : "";
          } else {
            merged = null;
          }
          value2.s = merged;
          try {
            return CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/0/int32|", "System.Func<System.Int32>", 1, 0)();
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
