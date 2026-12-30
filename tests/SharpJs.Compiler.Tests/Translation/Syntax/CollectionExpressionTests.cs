using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class CollectionExpressionTests : SyntaxTest
{
    [Fact]
    public Task EmptyCollection() => Check(
        """
        public static int Run(int x)
        {
            List<int> a = [];
            if (x > 0)
                a.Add(x);
            return a.Count;
        }
        """,
        """
        import { Add, Count, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          if (!(x <= 0)) {
            Add(value, x);
          }
          return Count(value);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task ArraySpread() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 2];
            int[] b = [1, ..a, x + 1];
            return b[1] * 10 + b[3];
        }
        """,
        """
        import { CreateArray, SetArrayElement, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          array4[0] = x;
          array4[1] = 2;
          const value = 1;
          const array2 = array4;
          const value2 = 0;
          const array3 = CreateArray(Int32Array, 2 + array2.length | 0, "System.Int32", null);
          SetArrayElement(array3, value2, value | 0, false);
          const value4 = value2 + 1 | 0;
          let value3 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array3, null), value4, GetSpanLength(value3)));
          SetArrayElement(array3, value4 + GetSpanLength(value3) | 0, x + 1 | 0, false);
          const array = array3;
          return Math.imul(array[1] ?? ThrowIndexOutOfRange(), 10) + (array[3] ?? ThrowIndexOutOfRange()) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SpreadOrder() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x++, ..new[]
            {
                x++,
                x++
            }, x++];
            return a[0] * 1000 + a[1] * 100 + a[2] * 10 + a[3];
        }
        """,
        """
        import { CreateArray, SetArrayElement, ThrowIndexOutOfRange } from "./bcl/ArrayModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";
        import { CopySpanTo, GetSpanLength, SliceSpan, SpanFromArray, WritableSpan } from "./bcl/SpanModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          const value9 = x;
          x = value9 + 1 | 0;
          value = value9;
          const array4 = CreateArray(Int32Array, 2, "System.Int32", null);
          const value8 = x;
          x = value8 + 1 | 0;
          array4[0] = value8;
          const value7 = x;
          x = value7 + 1 | 0;
          array4[1] = value7;
          const array2 = array4;
          const value2 = 0;
          const array3 = CreateArray(Int32Array, 2 + array2.length | 0, "System.Int32", null);
          SetArrayElement(array3, value2, value | 0, false);
          const value4 = value2 + 1 | 0;
          let value3 = SpanFromArray(array2);
          CopySpanTo(CreateReference(() => value3, $v => {
            value3 = $v;
          }), SliceSpan(WritableSpan(array3, null), value4, GetSpanLength(value3)));
          const value5 = value4 + GetSpanLength(value3) | 0;
          const value6 = x;
          x = value6 + 1 | 0;
          SetArrayElement(array3, value5, value6 | 0, false);
          const array = array3;
          return ((Math.imul(array[0] ?? ThrowIndexOutOfRange(), 1000) + Math.imul(array[1] ?? ThrowIndexOutOfRange(), 100) | 0) + Math.imul(array[2] ?? ThrowIndexOutOfRange(), 10) | 0) + (array[3] ?? ThrowIndexOutOfRange()) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task AddInitializer() => Check(
        """
        public static int Run(int x)
        {
            var items = new List<int>
            {
                x,
                2,
                3
            };
            return items[0] + items.Count;
        }
        """,
        """
        import { Add, Count, Create, GetItem } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 2);
          Add(value2, 3);
          const value = value2;
          return GetItem(value, 0) + Count(value) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task DictionaryInitializer() => Check(
        """
        public static int Run(int x)
        {
            var d = new Dictionary<int, int>
            {
                {
                    1,
                    x
                },
                {
                    2,
                    x + 1
                }
            };
            return d[2] - d[1] + x;
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x = x | 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          Add(value2, 1, x, "System.Int32");
          Add(value2, 2, x + 1 | 0, "System.Int32");
          const value = value2;
          return (GetItem(value, 2, "System.Int32") - GetItem(value, 1, "System.Int32") | 0) + x | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task IndexInitializer() => Check(
        """
        public static int Run(int x)
        {
            var d = new Dictionary<int, int>
            {
                [1] = x,
                [1] = x + 1
            };
            return d[1] + d.Count;
        }
        """,
        """
        import { Count, Create, GetItem, SetItem } from "./bcl/DictionaryT2Module.js";

        export function Run(x) {
          x = x | 0;
          const value2 = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value2, 1, x, "System.Int32");
          SetItem(value2, 1, x + 1 | 0, "System.Int32");
          const value = value2;
          return GetItem(value, 1, "System.Int32") + Count(value) | 0;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SetDuplicates() => Check(
        """
        public static int Run(int x)
        {
            var set = new HashSet<int>
            {
                1,
                x,
                x
            };
            return set.Count;
        }
        """,
        """
        import { Add, Count, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x = x | 0;
          const value = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value, 1, "System.Int32");
          Add(value, x, "System.Int32");
          Add(value, x, "System.Int32");
          return Count(value);
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NestedInitializer() => Check(
        """
        sealed class Box
        {
            public List<int> Values { get; } = new();
        }

        public static int Run(int x)
        {
            var b = new Box
            {
                Values =
                {
                    x,
                    x + 1
                }
            };
            return b.Values[1];
        }
        """,
        """
        import { Add, Create, GetItem } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Box {
          constructor() {
            RegisterType(this, ["Probe/Box", "System.Object"], Box.prototype, null);
          }
          $backing$Values = null;
          get_Values() {
            return this.$backing$Values;
          }
          static $new() {
            const $o = new Box;
            $o.$ctor();
            return $o;
          }
          $ctor() {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            this.$backing$Values = value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const box = Box.$new();
          Add(box.get_Values(), x);
          Add(box.get_Values(), x + 1 | 0);
          return GetItem(box.get_Values(), 1);
        }

        """u8,
        [-3, 0, 1, 4]);
}
