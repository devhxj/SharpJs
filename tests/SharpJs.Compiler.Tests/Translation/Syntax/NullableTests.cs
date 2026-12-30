using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class NullableTests : SyntaxTest
{
    [Fact]
    public Task HasValueAndValue() => Check(
        """
        public static int Run(int x)
        {
            int? n = x == 0 ? null : x;
            return n.HasValue ? n.Value : 7;
        }
        """,
        """
        import { NullableValue } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let value = x ? x : null;
          return (value ?? null) === null ? 7 : NullableValue(value);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task DefaultValue() => Check(
        """
        public static int Run(int x)
        {
            int? n = x < 0 ? null : x;
            return n.GetValueOrDefault(12);
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          return (x >= 0 ? x : null) ?? 12;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NullableCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int? a = x == 0 ? null : x;
            int? b = x < 0 ? null : x + 1;
            return a ?? b ?? -1;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          if (x >= 0) {
            merged2 = x + 1 | 0;
          } else {
            result = null;
            merged2 = result;
          }
          const value = merged2;
          result = merged;
          return result ?? (value ?? -1);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CoalescingWrite() => Check(
        """
        public static int Run(int x)
        {
            int? n = x == 0 ? null : x;
            n ??= ++x;
            return n.Value * 10 + x;
        }
        """,
        """
        import { NullableValue } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let result = x ? x : null;
          result ?? 0;
          if ((result ?? null) === null) {
            const value = x + 1 | 0;
            x = value;
            result = value;
          }
          return Math.imul(NullableValue(result), 10) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ReferenceCoalescing() => Check(
        """
        public static string Run(int x)
        {
            string s = x < 0 ? null : x == 0 ? "" : "a";
            return s ?? "missing";
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            merged = x ? "a" : "";
          } else {
            merged = null;
          }
          if ((merged ?? null) === null) {
            merged = "missing";
          }
          return merged;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CoalescingProperty() => Check(
        """
        sealed class Box
        {
            public int? N { get; set; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                N = x < 0 ? null : x
            };
            b.N ??= ++x;
            return b.N.Value * 10 + x;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableValue } from "./bcl/NullableModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          const box = Box.$new();
          const value3 = box;
          if ((x | 0) >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          value3.set_N(merged);
          const value = box;
          result = value.get_N();
          result ?? 0;
          if ((result ?? null) === null) {
            const value2 = x + 1 | 0;
            x = value2;
            value.set_N(value2);
          }
          result = box.get_N();
          return Math.imul(NullableValue(result), 10) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConditionalIndex() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? null : [3, 4];
            int i = 0;
            return (a?[i++] ?? 9) + i * 10;
        }
        """,
        """
        import { CreateArray, GetArrayElement } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = 3;
            array[1] = 4;
            merged = array;
          } else {
            merged = null;
          }
          let total = 0;
          if ((merged ?? null) === null) {
            merged2 = 9;
          } else {
            const value = total;
            total = value + 1 | 0;
            merged2 = GetArrayElement(merged, value, false) | 0;
          }
          return merged2 + Math.imul(total, 10) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConditionalMethod() => Check(
        """
        public static string Run(int x)
        {
            string s = x < 0 ? null : "abcd";
            return s?.Substring(1) ?? "none";
        }
        """,
        """
        import { _d4513492f3afc741 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          const result = x >= 0 ? "abcd" : null;
          let merged = (result ?? null) === null ? null : _d4513492f3afc741(result, 1);
          if ((merged ?? null) === null) {
            merged = "none";
          }
          return merged;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConditionalChain() => Check(
        """
        sealed class Box
        {
            public Box Child;
            public int N;
        }

        public static int Run(int x)
        {
            Box b = x < 0 ? null : new Box
            {
                Child = x == 0 ? null : new Box
                {
                    N = x
                }
            };
            return b?.Child?.N ?? 9;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          Child = null;
          N = 0;
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let box;
          let box2;
          let merged;
          if (x >= 0) {
            box = Box.$new();
            const value = box;
            if (x) {
              const box3 = Box.$new();
              box3.N = x | 0;
              box2 = box3;
            } else {
              box2 = null;
            }
            EnsureNotNull(value).Child = box2;
          } else {
            box = null;
          }
          if ((box ?? null) === null) {
            result = null;
            merged = result;
          } else {
            const child = EnsureNotNull(box).Child;
            if ((child ?? null) === null) {
              result = null;
              merged = result;
            } else {
              merged = EnsureNotNull(child).N;
            }
          }
          result = merged;
          return result ?? 9;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LiftedAddition() => Check(
        """
        public static int Run(int x)
        {
            int? a = x == 0 ? null : x;
            return (a + 3) ?? 7;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let result2 = null;
          let merged;
          let merged2;
          if (x) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          result = merged;
          if ((result ?? null) === null) {
            result2 = null;
            merged2 = result2;
          } else {
            merged2 = (result ?? 0) + 3 | 0;
          }
          result2 = merged2;
          return result2 ?? 7;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LiftedComparison() => Check(
        """
        public static bool Run(int x)
        {
            int? a = x == 0 ? null : x;
            return a <= 0;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          if (x) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          result = merged;
          return Boolean((!(((result ?? 0) | 0) > 0) ? 1 : 0) & (result ?? null) !== null);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LiftedEquality() => Check(
        """
        public static bool Run(int x)
        {
            int? a = x < 0 ? null : x;
            int? b = x <= 0 ? null : 1;
            return a == b;
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x > 0) {
            merged2 = 1;
          } else {
            result = null;
            merged2 = result;
          }
          result = value;
          let value2 = merged2;
          return Boolean((((result ?? 0) | 0) === ((value2 ?? 0) | 0) ? 1 : 0) & (((result ?? null) !== null | 0) === ((value2 ?? null) !== null | 0) ? 1 : 0));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LiftedBooleanAnd() => Check(
        """
        public static int Run(int x)
        {
            bool? a = x < 0 ? null : x > 0;
            bool? b = x > 0 ? null : false;
            return (a & b) switch
            {
                true => 1,
                false => 0,
                null => 9
            };
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x > 0;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x <= 0) {
            merged2 = false;
          } else {
            result = null;
            merged2 = result;
          }
          let value2 = value;
          let value3 = merged2;
          result = !(value2 ?? false) && ((value3 ?? false) || (value2 ?? null) !== null) ? value2 : value3;
          if ((result ?? null) === null) {
            return 9;
          }
          return result ?? false ? 1 : 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LiftedBooleanOr() => Check(
        """
        public static int Run(int x)
        {
            bool? a = x < 0 ? null : x > 0;
            bool? b = x > 0 ? null : true;
            return (a | b) switch
            {
                true => 1,
                false => 0,
                null => 9
            };
        }
        """,
        """
        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          let merged2;
          if (x >= 0) {
            merged = x > 0;
          } else {
            result = null;
            merged = result;
          }
          const value = merged;
          if (x <= 0) {
            merged2 = true;
          } else {
            result = null;
            merged2 = result;
          }
          let value2 = value;
          let value3 = merged2;
          result = !(value2 ?? false) && ((value3 ?? false) || (value2 ?? null) !== null) ? value3 : value2;
          if ((result ?? null) === null) {
            return 9;
          }
          return result ?? false ? 1 : 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NullableBox() => Check(
        """
        public static int Run(int x)
        {
            int? n = x == 0 ? null : x;
            object box = n;
            return (int? )box ?? 5;
        }
        """,
        """
        import { NullableBox, NullableUnbox } from "./bcl/NullableModule.js";

        export function Run(x) {
          x = x | 0;
          let result = null;
          let merged;
          if (x) {
            merged = x;
          } else {
            result = null;
            merged = result;
          }
          result = NullableUnbox(NullableBox("System.Int32", merged), "System.Int32");
          return result ?? 5;
        }

        """u8,
        [-3, 0, 1, 4]);
}
