using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class QueryMaterializationTests : SyntaxTest
{
    [Fact]
    public Task ArrayWhere() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x + 1];
            var q =
                from v in a
                where v > x
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1, 2, x + 1).filter(v => v > x);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArraySelect() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x + 1];
            var q =
                from v in a
                select v * x;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 1, 2, x + 1).map(v => Math.imul(v, x));
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayLet() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x + 1];
            var q =
                from v in a
                let b = v * v
                where b > 1
                select v + b;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(v, b) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Where(Select(Int32Array.of(x, 1, 2, x + 1), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayOrder() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x + 1];
            var q =
                from v in a
                orderby v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderByDescending, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(OrderByDescending(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x + 1]), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayThen() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x + 1];
            var q =
                from v in a
                orderby v & 1, v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderBy, ThenByDescending, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(ThenByDescending(OrderBy(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x + 1]), v => v & 1), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayGroup() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x + 1];
            var q =
                from v in a
                group v by v & 1 into g
                    select g.Key * 10 + g.Count();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GetGroupingKey, GroupBy, Select, ToArray } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return GetGroupingKey(g) * 10 + Count(g) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(GroupBy(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x + 1]), v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayContinue() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x + 1];
            var q =
                from v in a
                select v * 2 into u
                    where u > x
                    select u + 1;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Where(Select(Int32Array.of(x, 1, 2, x + 1), v => v * 2 | 0), u => (u | 0) > x), u => u + 1 | 0), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayDistinct() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x + 1];
            var q = a.Distinct();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Distinct, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(Distinct(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x + 1]), "System.Int32"), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayLazy() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x + 1];
            var q = a.Select(v => v + x++);
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(v) {
            const x = this.x;
            this.x = x + 1 | 0;
            return v + x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const array2 = new Int32Array(4);
          array2[0] = value.x;
          array2[1] = 1;
          array2[2] = 2;
          array2[3] = value.x + 1;
          const array = ToArray(Select(array2, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          if (!array.length) {
            return value.x;
          }
          const value2 = array[0] * 11 | 0;
          return value2 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayProjection() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x + 1];
            var q =
                from v in a
                select new
                {
                    N = v,
                    Next = v + 1
                }

                    into b
                    select b.N + b.Next;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(N, Next) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
        }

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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Select(Int32Array.of(x, 1, 2, x + 1), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListWhere() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                where v > x
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { ToArray, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value, x);
          Add(value, 1);
          Add(value, 2);
          Add(value, x + 1 | 0);
          const array = ToArray(Where(value, v => (v | 0) > x), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListSelect() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                select v * x;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value, x);
          Add(value, 1);
          Add(value, 2);
          Add(value, x + 1 | 0);
          const array = ToArray(Select(value, v => Math.imul(v, x)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListLet() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                let b = v * v
                where b > 1
                select v + b;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(v, b) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x + 1 | 0);
          const array = ToArray(Select(Where(Select(value2, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListOrder() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                orderby v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderByDescending, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x + 1 | 0);
          const array = ToArray(OrderByDescending(value2, v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListThen() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                orderby v & 1, v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderBy, ThenByDescending, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x + 1 | 0);
          const array = ToArray(ThenByDescending(OrderBy(value2, v => v & 1), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListGroup() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                group v by v & 1 into g
                    select g.Key * 10 + g.Count();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GetGroupingKey, GroupBy, Select, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return GetGroupingKey(g) * 10 + Count(g) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x + 1 | 0);
          const array = ToArray(Select(GroupBy(value2, v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListContinue() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                select v * 2 into u
                    where u > x
                    select u + 1;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value, x);
          Add(value, 1);
          Add(value, 2);
          Add(value, x + 1 | 0);
          const array = ToArray(Select(Where(Select(value, v => v * 2 | 0), u => (u | 0) > x), u => u + 1 | 0), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListDistinct() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q = a.Distinct();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Distinct, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x + 1 | 0);
          const array = ToArray(Distinct(value2, "System.Int32"), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListLazy() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q = a.Select(v => v + x++);
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(v) {
            const x = this.x;
            this.x = x + 1 | 0;
            return v + x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, value.x);
          Add(value3, 1);
          Add(value3, 2);
          Add(value3, value.x + 1 | 0);
          const array = ToArray(Select(value3, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          if (!array.length) {
            return value.x;
          }
          const value2 = array[0] * 11 | 0;
          return value2 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListProjection() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                select new
                {
                    N = v,
                    Next = v + 1
                }

                    into b
                    select b.N + b.Next;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(N, Next) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
        }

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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x + 1 | 0);
          const array = ToArray(Select(Select(value2, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamWhere() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q =
                from v in a
                where v > x
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { ToArray, Where } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const array = ToArray(Where(Items(x), v => (v | 0) > x), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamSelect() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q =
                from v in a
                select v * x;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Items(x), v => Math.imul(v, x)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamLet() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q =
                from v in a
                let b = v * v
                where b > 1
                select v + b;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(v, b) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
          static $callback1_1 = null;
          static $callback1_2 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$1_0(v) {
            return new _3C_3Ef__AnonymousType0(v, Math.imul(v, v));
          }
          $lambda$Run$1_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$1_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Where(Select(Items(x), Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamOrder() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q =
                from v in a
                orderby v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderByDescending, ToArray } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const array = ToArray(OrderByDescending(Items(x), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamThen() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q =
                from v in a
                orderby v & 1, v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderBy, ThenByDescending, ToArray } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const array = ToArray(ThenByDescending(OrderBy(Items(x), v => v & 1), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamGroup() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q =
                from v in a
                group v by v & 1 into g
                    select g.Count();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
          static $callback1_1 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$1_0(v) {
            return v & 1;
          }
          $lambda$Run$1_1(g) {
            return Count(g);
          }
        }

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(GroupBy(Items(x), v => v & 1, "System.Int32"), Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamContinue() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q =
                from v in a
                select v * 2 into u
                    where u > x
                    select u + 1;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Where(Select(Items(x), v => v * 2 | 0), u => (u | 0) > x), u => u + 1 | 0), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamDistinct() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q = a.Distinct();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Distinct, ToArray } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const array = ToArray(Distinct(Items(x), "System.Int32"), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamLazy() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q = a.Select(v => v + x++);
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(v) {
            const x = this.x;
            this.x = x + 1 | 0;
            return v + x | 0;
          }
        }

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure1_0;
          value.x = x;
          const array = ToArray(Select(Items(value.x), CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          if (!array.length) {
            return value.x;
          }
          const value2 = array[0] * 11 | 0;
          return value2 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamProjection() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q =
                from v in a
                select new
                {
                    N = v,
                    Next = v + 1
                }

                    into b
                    select b.N + b.Next;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(N, Next) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
          static $callback1_1 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$1_0(v) {
            return new _3C_3Ef__AnonymousType0(v, v + 1 | 0);
          }
          $lambda$Run$1_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        function Items(n) {
          return { *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } };
        }
        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Select(Items(x), Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesWhere() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from v in a
                where v > x
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { ToArray, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]);
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = ToArray(Where(merged, v => (v | 0) > x), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesSelect() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from v in a
                select v * x;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]);
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = ToArray(Select(merged, v => Math.imul(v, x)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesLet() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from v in a
                let b = v * v
                where b > 1
                select v + b;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(v, b) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Where(Select(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesOrder() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from v in a
                orderby v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { OrderByDescending, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(OrderByDescending(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesThen() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from v in a
                orderby v & 1, v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { OrderBy, ThenByDescending, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(ThenByDescending(OrderBy(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), v => v & 1), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesGroup() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from v in a
                group v by v & 1 into g
                    select g.Count();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Select, ToArray } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return Count(g);
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(GroupBy(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesContinue() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from v in a
                select v * 2 into u
                    where u > x
                    select u + 1;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]);
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = ToArray(Select(Where(Select(merged, v => v * 2 | 0), u => (u | 0) > x), u => u + 1 | 0), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesDistinct() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.Distinct();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { Distinct, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(Distinct(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), "System.Int32"), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesLazy() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.Select(v => v + x++);
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(v) {
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return v + x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const value = new Probe$Closure0_0;
          value.x = x;
          if ((value.x | 0) >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = value.x;
            array2[1] = 1;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = ToArray(Select(merged, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          if (!array.length) {
            return value.x;
          }
          const value2 = array[0] * 11 | 0;
          return value2 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesProjection() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from v in a
                select new
                {
                    N = v,
                    Next = v + 1
                }

                    into b
                    select b.N + b.Next;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(N, Next) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
        }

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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Select(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetWhere() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                where v > x
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { ToArray, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value, x, "System.Int32");
          Add(value, 1, "System.Int32");
          Add(value, 2, "System.Int32");
          Add(value, x + 1 | 0, "System.Int32");
          const array = ToArray(Where(value, v => (v | 0) > x), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetSelect() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                select v * x;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value, x, "System.Int32");
          Add(value, 1, "System.Int32");
          Add(value, 2, "System.Int32");
          Add(value, x + 1 | 0, "System.Int32");
          const array = ToArray(Select(value, v => Math.imul(v, x)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetLet() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                let b = v * v
                where b > 1
                select v + b;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(v, b) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x + 1 | 0, "System.Int32");
          const array = ToArray(Select(Where(Select(value2, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetOrder() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                orderby v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderByDescending, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x + 1 | 0, "System.Int32");
          const array = ToArray(OrderByDescending(value2, v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetThen() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                orderby v & 1, v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderBy, ThenByDescending, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x + 1 | 0, "System.Int32");
          const array = ToArray(ThenByDescending(OrderBy(value2, v => v & 1), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetGroup() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                group v by v & 1 into g
                    select g.Count();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Select, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return Count(g);
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x + 1 | 0, "System.Int32");
          const array = ToArray(Select(GroupBy(value2, v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetContinue() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                select v * 2 into u
                    where u > x
                    select u + 1;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value, x, "System.Int32");
          Add(value, 1, "System.Int32");
          Add(value, 2, "System.Int32");
          Add(value, x + 1 | 0, "System.Int32");
          const array = ToArray(Select(Where(Select(value, v => v * 2 | 0), u => (u | 0) > x), u => u + 1 | 0), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetDistinct() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q = a.Distinct();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Distinct, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x + 1 | 0, "System.Int32");
          const array = ToArray(Distinct(value2, "System.Int32"), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetLazy() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q = a.Select(v => v + x++);
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(v) {
            const x = this.x;
            this.x = x + 1 | 0;
            return v + x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const value3 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value3, value.x, "System.Int32");
          Add(value3, 1, "System.Int32");
          Add(value3, 2, "System.Int32");
          Add(value3, value.x + 1 | 0, "System.Int32");
          const array = ToArray(Select(value3, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          if (!array.length) {
            return value.x;
          }
          const value2 = array[0] * 11 | 0;
          return value2 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetProjection() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x + 1
            };
            var q =
                from v in a
                select new
                {
                    N = v,
                    Next = v + 1
                }

                    into b
                    select b.N + b.Next;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(N, Next) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
        }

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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x + 1 | 0, "System.Int32");
          const array = ToArray(Select(Select(value2, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReversedWhere() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1,
                2
            }.Reverse();
            var q =
                from v in a
                where v > x
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Reverse, ToArray, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(Where(Reverse(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2])), v => (v | 0) > x), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReversedSelect() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1,
                2
            }.Reverse();
            var q =
                from v in a
                select v * x;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Reverse, Select, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Reverse(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2])), v => Math.imul(v, x)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReversedLet() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1,
                2
            }.Reverse();
            var q =
                from v in a
                let b = v * v
                where b > 1
                select v + b;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Reverse, Select, ToArray, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(v, b) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Where(Select(Reverse(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2])), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReversedOrder() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1,
                2
            }.Reverse();
            var q =
                from v in a
                orderby v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderByDescending, Reverse, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(OrderByDescending(Reverse(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2])), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReversedThen() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1,
                2
            }.Reverse();
            var q =
                from v in a
                orderby v & 1, v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderBy, Reverse, ThenByDescending, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(ThenByDescending(OrderBy(Reverse(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2])), v => v & 1), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReversedGroup() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1,
                2
            }.Reverse();
            var q =
                from v in a
                group v by v & 1 into g
                    select g.Count();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Reverse, Select, ToArray } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return Count(g);
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(GroupBy(Reverse(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2])), v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReversedContinue() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1,
                2
            }.Reverse();
            var q =
                from v in a
                select v * 2 into u
                    where u > x
                    select u + 1;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Reverse, Select, ToArray, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Where(Select(Reverse(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2])), v => v * 2 | 0), u => (u | 0) > x), u => u + 1 | 0), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReversedDistinct() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1,
                2
            }.Reverse();
            var q = a.Distinct();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Distinct, Reverse, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(Distinct(Reverse(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2])), "System.Int32"), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReversedLazy() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1,
                2
            }.Reverse();
            var q = a.Select(v => v + x++);
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Reverse, Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(v) {
            const x = this.x;
            this.x = x + 1 | 0;
            return v + x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
          array2[0] = value.x;
          array2[1] = 1;
          array2[2] = 2;
          const array = ToArray(Select(Reverse(array2), CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          if (!array.length) {
            return value.x;
          }
          const value2 = array[0] * 11 | 0;
          return value2 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ReversedProjection() => Check(
        """
        public static int Run(int x)
        {
            var a = new[]
            {
                x,
                1,
                2
            }.Reverse();
            var q =
                from v in a
                select new
                {
                    N = v,
                    Next = v + 1
                }

                    into b
                    select b.N + b.Next;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Reverse, Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(N, Next) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
        }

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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Select(Reverse(CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2])), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceWhere() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q =
                from v in a
                where v > x
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 1).filter(v => v > x);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceSelect() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q =
                from v in a
                select v * x;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          const array = Int32Array.of(x, 2, 1).map(v => Math.imul(v, x));
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceLet() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q =
                from v in a
                let b = v * v
                where b > 1
                select v + b;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(v, b) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Where(Select(Int32Array.of(x, 2, 1), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceOrder() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q =
                from v in a
                orderby v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderByDescending, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(OrderByDescending(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceThen() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q =
                from v in a
                orderby v & 1, v descending
                select v;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { OrderBy, ThenByDescending, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(ThenByDescending(OrderBy(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), v => v & 1), v => v), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceGroup() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q =
                from v in a
                group v by v & 1 into g
                    select g.Key * 10 + g.Count();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GetGroupingKey, GroupBy, Select, ToArray } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return GetGroupingKey(g) * 10 + Count(g) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(GroupBy(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceContinue() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q =
                from v in a
                select v * 2 into u
                    where u > x
                    select u + 1;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Select, ToArray, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Where(Select(Int32Array.of(x, 2, 1), v => v * 2 | 0), u => (u | 0) > x), u => u + 1 | 0), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          return array[0] * 11 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceDistinct() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.Distinct();
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Distinct, ToArray } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const array = ToArray(Distinct(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), "System.Int32"), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceLazy() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.Select(v => v + x++);
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(v) {
            const x = this.x;
            this.x = x + 1 | 0;
            return v + x | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const array2 = new Int32Array(3);
          array2[0] = value.x;
          array2[1] = 2;
          array2[2] = 1;
          const array = ToArray(Select(array2, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          if (!array.length) {
            return value.x;
          }
          const value2 = array[0] * 11 | 0;
          return value2 + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceProjection() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q =
                from v in a
                select new
                {
                    N = v,
                    Next = v + 1
                }

                    into b
                    select b.N + b.Next;
            var values = q.ToArray();
            x++;
            return values.Length == 0 ? x : values[0] * 11 + values[^1] + values.Length;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, ToArray } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(N, Next) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
        }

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
          $lambda$Run$0_0(v) {
            return new _3C_3Ef__AnonymousType0(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const array = ToArray(Select(Select(Int32Array.of(x, 2, 1), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1)), "System.Int32[]", $array$int32);
          x = x + 1 | 0;
          if (!array.length) {
            return x;
          }
          const value = array[0] * 11 | 0;
          return value + array[array.length - 1] + array.length | 0;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
