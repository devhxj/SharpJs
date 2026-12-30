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
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(n) {
            return Math.imul(n, 2);
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 3;
          const value = array;
          return Sum(Select(value, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)));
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
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Sum, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(n) {
            return (n | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_1(n) {
            return n + 1 | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 3;
          const value2 = array;
          const value = Where(value2, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          return Sum(Select(value, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)));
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(n) {
            return (n | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          return Count(Where(array, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1)));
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
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Sum, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cn_3Ei__Field = 0;
          _3Csquare_3Ei__Field = 0;
          get_n() {
            return this._3Cn_3Ei__Field;
          }
          get_square() {
            return this._3Csquare_3Ei__Field;
          }
          static $new(n, square) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(n, square);
            return $o;
          }
          $ctor(n, square) {
            this._3Cn_3Ei__Field = n | 0;
            this._3Csquare_3Ei__Field = square | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(n) {
            return _3C_3Ef__AnonymousType0.$new(n, Math.imul(n, n));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_square() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_square() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_n() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 3;
          const value3 = array;
          const value2 = Select(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value = Where(value2, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          return Sum(Select(value, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)));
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { First, OrderByDescending } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(n) {
            return n;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 3;
          const value = array;
          return First(OrderByDescending(value, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)));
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
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { First, OrderBy, ThenByDescending } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(n) {
            return RemainderInt32(n, 2);
          }
          $lambda$Run$0_1(n) {
            return n;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 3;
          const value2 = array;
          const value = OrderBy(value2, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          return First(ThenByDescending(value, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)));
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
                    select g.Count() * g.Count();
            return q.Sum();
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Select, Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(n) {
            return n & 1;
          }
          $lambda$Run$0_1(g) {
            return Math.imul(Count(g), Count(g));
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          const value2 = array;
          const value = GroupBy(value2, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          return Sum(Select(value, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)));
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(n) {
            return n + EnsureNotNull(this).x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          const value2 = Select(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          return Sum(value2);
        }

        """u8,
        [-3, 0, 1, 4]);
}
