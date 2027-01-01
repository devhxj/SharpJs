using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class QueryExpressionTests : SyntaxTest
{
    [Fact]
    public Task SelectProjection() => Check(
        """
        public static int Run(int x)
        {
            var q =
                from n in new[]
                {
                    x,
                    2,
                    3
                }

                select n * 2;
            return q.Sum();
        }
        """,
        """
        import { Select, Sum } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          return Sum(Select(Int32Array.of(x, 2, 3), n => n * 2 | 0));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task WhereAndSelect() => Check(
        """
        public static int Run(int x)
        {
            var q =
                from n in new[]
                {
                    x,
                    2,
                    3
                }

                where n > 0
                select n + 1;
            return q.Sum();
        }
        """,
        """
        import { Select, Sum, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          return Sum(Select(Where(Int32Array.of(x, 2, 3), n => (n | 0) > 0), n => n + 1 | 0));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task CapturedFilter() => Check(
        """
        public static int Run(int x)
        {
            var q =
                from n in new[]
                {
                    1,
                    2,
                    3
                }

                where n > x
                select n;
            return q.Count();
        }
        """,
        """
        import { Count, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          return Count(Where(Int32Array.of(1, 2, 3), n => (n | 0) > x));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LetBinding() => Check(
        """
        public static int Run(int x)
        {
            var q =
                from n in new[]
                {
                    x,
                    2,
                    3
                }

                let square = n * n
                where square > 1
                select square + n;
            return q.Sum();
        }
        """,
        """
        import { Select, Sum, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class AnonymousType0 {
          constructor(n, square) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this.n = n | 0;
            this.square = square | 0;
          }
          n = 0;
          square = 0;
          get_n() {
            return this.n;
          }
          get_square() {
            return this.square;
          }
        }

        export function Run(x) {
          x |= 0;
          return Sum(Select(Where(Select(Int32Array.of(x, 2, 3), n => new AnonymousType0(n, Math.imul(n, n))), row => (EnsureNotNull(row).get_square() | 0) > 1), row => EnsureNotNull(row).get_square() + EnsureNotNull(row).get_n() | 0));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task OrderDescending() => Check(
        """
        public static int Run(int x)
        {
            var q =
                from n in new[]
                {
                    x,
                    2,
                    3
                }

                orderby n descending
                select n;
            return q.First();
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { First, OrderByDescending } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          return First(OrderByDescending(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 3]), n => n, "System.Int32", null));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task SecondaryOrdering() => Check(
        """
        public static int Run(int x)
        {
            var q =
                from n in new[]
                {
                    x,
                    2,
                    3
                }

                orderby n % 2, n descending
                select n;
            return q.First();
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { First, OrderBy, ThenByDescending } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          return First(ThenByDescending(OrderBy(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 3]), n => (n | 0) % 2 | 0, "System.Int32", null), n => n, "System.Int32", null));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task GroupInto() => Check(
        """
        public static int Run(int x)
        {
            var q =
                from n in new[]
                {
                    x,
                    1,
                    2
                }

                group n by n & 1 into g
                    select g.Count() * (g.Key + 1);
            return q.Sum();
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Count, GetGroupingKey, GroupBy, Select, Sum } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          return Sum(Select(GroupBy(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]), n => n & 1, "System.Int32"), g => Math.imul(Count(g), GetGroupingKey(g) + 1)));
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task DeferredCapture() => Check(
        """
        public static int Run(int x)
        {
            var q =
                from n in new[]
                {
                    1,
                    2,
                    3
                }

                select n + x;
            x++;
            return q.Sum();
        }
        """,
        """
        import { Select, Sum } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Select(Int32Array.of(1, 2, 3), n => n + x | 0);
          x = x + 1 | 0;
          return Sum(value);
        }

        """u8,
        [-3, 0, 1, 4]);
}
