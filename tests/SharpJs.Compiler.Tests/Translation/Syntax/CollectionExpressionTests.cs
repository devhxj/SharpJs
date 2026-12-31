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
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          if (x > 0) {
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
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2);
          const array2 = new Int32Array(4);
          array2[0] = 1;
          array2.set(array, 1);
          array2[3] = x + 1;
          return array2[1] * 10 + array2[3] | 0;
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
        export function Run(x) {
          x |= 0;
          const value2 = x + 1 | 0;
          const array2 = new Int32Array(2);
          const value = value2 + 1 | 0;
          array2[0] = value2;
          array2[1] = value;
          const array = new Int32Array(4);
          array[0] = x;
          array.set(array2, 1);
          array[3] = value + 1;
          return array[0] * 1000 + array[1] * 100 + array[2] * 10 + array[3] | 0;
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
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value, x);
          Add(value, 2);
          Add(value, 3);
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
          x |= 0;
          const value = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          Add(value, 1, x, "System.Int32");
          Add(value, 2, x + 1 | 0, "System.Int32");
          return GetItem(value, 2, "System.Int32") - GetItem(value, 1, "System.Int32") + x | 0;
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
          x |= 0;
          const value = Create("System.Collections.Generic.Dictionary<System.Int32, System.Int32>", "System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>");
          SetItem(value, 1, x, "System.Int32");
          SetItem(value, 1, x + 1 | 0, "System.Int32");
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
          x |= 0;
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

        class Box {
          constructor() {
            const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
            this.$backing$Values = value;
          }
          $backing$Values = null;
          get_Values() {
            return this.$backing$Values;
          }
        }

        export function Run(x) {
          x |= 0;
          const box = new Box;
          Add(box.get_Values(), x);
          Add(box.get_Values(), x + 1 | 0);
          return GetItem(box.get_Values(), 1);
        }

        """u8,
        [-3, 0, 1, 4]);
}
