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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Sum, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(n, square) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cn_3Ei__Field = n | 0;
            this._3Csquare_3Ei__Field = square | 0;
          }
          _3Cn_3Ei__Field = 0;
          _3Csquare_3Ei__Field = 0;
          get_n() {
            return this._3Cn_3Ei__Field;
          }
          get_square() {
            return this._3Csquare_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(n) {
            return new _3C_3Ef__AnonymousType0(n, Math.imul(n, n));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_square() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_square() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_n() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          return Sum(Select(Where(Select(Int32Array.of(x, 2, 3), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)));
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
          return First(OrderByDescending(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 3]), n => n));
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
          return First(ThenByDescending(OrderBy(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 3]), n => (n | 0) % 2 | 0), n => n));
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GetGroupingKey, GroupBy, Select, Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(n) {
            return n & 1;
          }
          $lambda$Run$0_1(g) {
            return Math.imul(Count(g), GetGroupingKey(g) + 1);
          }
        }

        export function Run(x) {
          x |= 0;
          return Sum(Select(GroupBy(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]), n => n & 1, "System.Int32"), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)));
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
