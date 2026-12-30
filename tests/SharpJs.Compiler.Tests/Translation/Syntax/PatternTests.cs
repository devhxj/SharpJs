using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class PatternTests : SyntaxTest
{
    [Fact]
    public Task RelationalAnd() => Check(
        """
        public static bool Run(int x) => x is >= 0 and < 4;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x >= 0 && x < 4;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ConstantOr() => Check(
        """
        public static bool Run(int x) => x is -3 or 1 or 2;
        """,
        """
        export function Run(x) {
          x = x | 0;
          return x === 1 || x === 2 || x === -3;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ParenthesizedNot() => Check(
        """
        public static bool Run(int x) => x is not (0 or 1);
        """,
        """
        export function Run(x) {
          x = x | 0;
          return Boolean(x && x !== 1);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task VarPattern() => Check(
        """
        public static int Run(int x) => x + 2 is var n && n > 1 ? n : 0;
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x + 2 | 0;
          return value <= 1 ? 0 : value;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task TypeAndDeclaration() => Check(
        """
        public static int Run(int x)
        {
            object o = x < 0 ? "left" : x;
            return o is int n ? n + 1 : -1;
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x >= 0 ? Box("System.Int32", x, true) : "left";
          if (IsInstance(value, "System.Int32") === null) {
            return -1;
          }
          return UnboxAny(value, "System.Int32", true) + 1 | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NegatedType() => Check(
        """
        public static int Run(int x)
        {
            object o = x == 0 ? null : x;
            if (o is not int n)
                return -1;
            return n;
        }
        """,
        """
        import { Box, IsInstance, UnboxAny } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = x ? Box("System.Int32", x, true) : null;
          return IsInstance(value, "System.Int32") === null ? -1 : UnboxAny(value, "System.Int32", true);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task PropertyCapture() => Check(
        """
        sealed class Box
        {
            public int N { get; init; }
        }

        public static int Run(int x)
        {
            Box box = x < 0 ? null : new Box
            {
                N = x
            };
            return box is { N: > 0 and var n } ? n : 9;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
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
          let box;
          if (x >= 0) {
            const box2 = Box.$new();
            box2.set_N(x);
            box = box2;
          } else {
            box = null;
          }
          const value = box;
          if ((value ?? null) !== null) {
            const n = value.get_N();
            if ((n | 0) > 0) {
              return n;
            }
          }
          return 9;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ExtendedProperty() => Check(
        """
        sealed class Box
        {
            public string Text { get; init; }
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                Text = x < 0 ? null : x == 0 ? "" : "abc"
            };
            return b is { Text.Length: > 1 } ? 1 : 0;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _108a0cebdc4430d6 } from "./bcl/StringModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          $backing$Text = null;
          get_Text() {
            return this.$backing$Text;
          }
          set_Text(value) {
            this.$backing$Text = value;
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
          let merged;
          let merged2;
          $join0: {
            const box = Box.$new();
            const value2 = box;
            if (x >= 0) {
              merged = x ? "abc" : "";
            } else {
              merged = null;
            }
            value2.set_Text(merged);
            const value = box;
            if ((value ?? null) !== null) {
              const text = value.get_Text();
              if ((text ?? null) !== null) {
                merged2 = (_108a0cebdc4430d6(text) | 0) > 1 ? 1 : 0;
                break $join0;
              }
            }
            merged2 = 0;
          }
          return (merged2 | 0) !== 0 ? 1 : 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task TuplePositional() => Check(
        """
        public static int Run(int x) => (x, x + 1) switch
        {
            (< 0, _) => -1,
            (0, 1) => 10,
            (var a, var b)when a > 1 => a + b,
            _ => 0
        };
        """,
        """
        export function Run(x) {
          x = x | 0;
          const value = x;
          const value2 = x + 1 | 0;
          if (value < 0) {
            return -1;
          }
          if (!value && value2 === 1) {
            return 10;
          }
          return value > 1 ? value + value2 | 0 : 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ListExact() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2, 3];
            return a is [> 0, var n, 3] ? x + n : -1;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 3;
          if ((array ?? null) !== null && ((array.length | 0) === 3 && !((array[0] | 0) <= 0))) {
            const value = array[1];
            if ((array[2] | 0) === 3) {
              return x + value | 0;
            }
          }
          return -1;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ListWithSlice() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [1, x, x + 1, 4];
            return a is [1, ..var middle, 4] ? middle[1] : 0;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetSubArray, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { Create } from "./bcl/IndexModule.js";
        import { Create as Create$1 } from "./bcl/RangeModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = 1;
          array[1] = x;
          array[2] = x + 1 | 0;
          array[3] = 4;
          if ((array ?? null) !== null) {
            const value = array.length;
            if (!((value | 0) < 2) && (array[0] | 0) === 1) {
              const array2 = GetSubArray(array, Create$1(Create(1, 0), Create(1, 1)), "System.Int32[]", $array$int32);
              if (((array[value - 1 | 0] ?? ThrowIndexOutOfRange()) | 0) === 4) {
                return GetArrayElement(array2, 1, false) | 0;
              }
            }
          }
          return 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ListPrefixSuffix() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x == 0 ? [] : [x, 1, 2];
            return a is [> 0, .., 2] ? 1 : 0;
        }
        """,
        """
        import { CreateArray, Empty, GetArrayElement } from "./bcl/ArrayModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let merged2;
          $join0: {
            if (x) {
              const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
              array2[0] = x;
              array2[1] = 1;
              array2[2] = 2;
              merged = array2;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
            const array = merged;
            if ((array ?? null) !== null) {
              const value = EnsureNotNull(array).length;
              if ((value | 0) >= 2 && (GetArrayElement(array, 0, false) | 0) > 0) {
                merged2 = (GetArrayElement(array, value - 1 | 0, false) | 0) === 2 ? 1 : 0;
                break $join0;
              }
            }
            merged2 = 0;
          }
          return (merged2 | 0) !== 0 ? 1 : 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CustomDeconstruct() => Check(
        """
        sealed class Pair(int n)
        {
            public void Deconstruct(out int a, out int b)
            {
                a = n;
                b = n + 1;
            }
        }

        public static int Run(int x) => new Pair(x)is (> 0, var b) ? b : 0;
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        class Pair {
          constructor() {
            RegisterType(this, ["Probe/Pair", "System.Object"], Pair.prototype, null);
          }
          _3Cn_3EP = 0;
          static $new(n) {
            const $o = new Pair;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          Deconstruct(a, b) {
            const value2 = this._3Cn_3EP;
            a.set(value2 | 0);
            const value = this._3Cn_3EP + 1 | 0;
            b.set(value | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          let value2;
          const pair = Pair.$new(x);
          if ((pair ?? null) !== null) {
            const reference2 = CreateReference(() => value2, $v => {
              value2 = $v | 0;
            });
            const reference = CreateReference(() => value, $v => {
              value = $v | 0;
            });
            pair.Deconstruct(reference2, reference);
            if ((value2 | 0) > 0) {
              return value;
            }
          }
          return 0;
        }

        """u8,
        [-3, 0, 1, 4]);
}
