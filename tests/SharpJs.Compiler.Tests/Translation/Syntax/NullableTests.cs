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
        export function Run(x) {
          x |= 0;
          return x ? x : 7;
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
          x |= 0;
          return x >= 0 ? x : 12;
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
          x |= 0;
          const result = x ? x : null;
          const value = x >= 0 ? x + 1 | 0 : null;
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
        export function Run(x) {
          x |= 0;
          let result = x ? x : null;
          result ??= x = x + 1 | 0;
          return result * 10 + x | 0;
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
          x |= 0;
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
        import { NullableValue } from "./bcl/NullableModule.js";

        class Box {
          $backing$N = null;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          box.set_N(x >= 0 ? x : null);
          if ((box.get_N() ?? null) === null) {
            x = x + 1 | 0;
            box.set_N(x);
          }
          return NullableValue(box.get_N()) * 10 + x | 0;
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
        export function Run(x) {
          x |= 0;
          let merged;
          const result2 = x >= 0 ? Int32Array.of(3, 4) : null;
          let result = 0;
          if (result2 === null) {
            merged = 9;
          } else {
            result = 1;
            merged = result2[0];
          }
          return merged + result * 10 | 0;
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
          x |= 0;
          const result = x >= 0 ? "abcd" : null;
          let merged = result === null ? null : _d4513492f3afc741(result, 1);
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
        }

        export function Run(x) {
          x |= 0;
          let box;
          let box2;
          let merged;
          if (x >= 0) {
            box = new Box;
            const value = box;
            if (x) {
              const box3 = new Box;
              box3.N = x;
              box2 = box3;
            } else {
              box2 = null;
            }
            EnsureNotNull(value).Child = box2;
          } else {
            box = null;
          }
          if ((box ?? null) === null) {
            merged = null;
          } else {
            const child = EnsureNotNull(box).Child;
            merged = (child ?? null) === null ? null : EnsureNotNull(child).N;
          }
          return merged ?? 9;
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
          x |= 0;
          const value = x ? x : null;
          return value === null ? 7 : value + 3 | 0;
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
          x |= 0;
          const value = x ? x : null;
          return value !== null && value <= 0;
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
          x |= 0;
          const value = x >= 0 ? x : null;
          const result = x > 0 ? 1 : null;
          return value === result;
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
          x |= 0;
          const value = x >= 0 ? x > 0 : null;
          const result = x <= 0 ? false : null;
          const value2 = !value && (result || value !== null) ? value : result;
          if (value2 === null) {
            return 9;
          }
          return value2 ? 1 : 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LiftedBooleanOr() => Check(
        """
        public static int Run(int x)
        {
            bool? a = x < 0 ? null : x > 0;
            bool? b = x > 0 ? null : x < -1;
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
          x |= 0;
          const value = x >= 0 ? x > 0 : null;
          const result = x <= 0 ? x < -1 : null;
          const value2 = !value && (result || value !== null) ? result : value;
          if (value2 === null) {
            return 9;
          }
          return value2 ? 1 : 0;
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
        export function Run(x) {
          x |= 0;
          return x ? x : 5;
        }

        """u8,
        [-3, 0, 1, 4]);
}
