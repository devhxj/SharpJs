using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class StandardQueryTests : SyntaxTest
{
    [Fact]
    public Task ArrayIndexed() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q = a.Select((v, i) => v * 10 + i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let total = 0;
          for (const [i, v] of Int32Array.of(x, 1, 2, x).entries()) {
            const item = v * 10 + i | 0;
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayFilter() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q = a.Where((v, i) => i % 2 == 0);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let total = 0;
          for (const [i, item] of Int32Array.of(x, 1, 2, x).entries()) {
            if (i % 2 === 0) {
              total = total * 17 + item | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArraySkip() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q = a.Skip(x).Take(2);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Skip, Take } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Take(Skip(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]), x), 2);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayConcat() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q = a.Concat(new[] { x, 3 });
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Concat(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]), CreateArray(Int32Array, 2, "System.Int32", [x, 3]));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayWhile() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q = a.TakeWhile(v => v != 1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { TakeWhile } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = TakeWhile(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]), v => (v | 0) !== 1);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArraySkipWhile() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q = a.SkipWhile((v, i) => v > i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = SkipWhileIndexed(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]), (v, i) => (v | 0) > (i | 0));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayFrom() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q =
                from left in a
                from right in new[]
                {
                    left,
                    x
                }

                where right > 0
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, right) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_1(left, right) {
            return new _3C_3Ef__AnonymousType0(left, right);
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = this.x;
            return array;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = value.x;
          array[1] = 1;
          array[2] = 2;
          array[3] = value.x;
          const value2 = Select(Where(SelectManyProjected(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayJoin() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Join } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Join(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]), CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, (left, right) => left * 10 + right | 0, "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayGroupJoin() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right into matches
                select left * 10 + matches.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupJoin } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return left * 10 + Count(matches) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = GroupJoin(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]), CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayOuterJoin() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2
                }

                on left equals right into matches
                from r in matches.DefaultIfEmpty(-1)select left * 10 + r;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, matches) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $callback0_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return new _3C_3Ef__AnonymousType0(left, matches);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier0, r) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + r | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = SelectManyProjected(GroupJoin(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]), CreateArray(Int32Array, 2, "System.Int32", [1, 2]), left => left, right => right, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32"), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayNestedLet() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q =
                from left in a
                let inner = new[]
                {
                    left,
                    x
                }

                from next in inner
                where next != 0
                select left + next;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, inner) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor(_3C_3Eh__TransparentIdentifier0, next) {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $callback0_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0, next) {
            return new _3C_3Ef__AnonymousType1(_3C_3Eh__TransparentIdentifier0, next);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier1) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0) !== 0 ? 1 : 0;
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier1) {
            return EnsureNotNull(EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get__3C_3Eh__TransparentIdentifier0()).get_left() + EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0;
          }
        }

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = this.x;
            return new _3C_3Ef__AnonymousType0(left, array);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const array = new Int32Array(4);
          array[0] = value.x;
          array[1] = 1;
          array[2] = 2;
          array[3] = value.x;
          const value2 = Select(Where(SelectManyProjected(Select(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayOrderGroup() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q =
                from v in a
                orderby v descending
                group v by v & 1 into g
                    orderby g.Key
                    select g.First() + g.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, First, GetGroupingKey, GroupBy, OrderBy, OrderByDescending, Select } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(v) {
            return v;
          }
          $lambda$Run$0_1(v) {
            return v & 1;
          }
          $lambda$Run$0_2(g) {
            return GetGroupingKey(g);
          }
          $lambda$Run$0_3(g) {
            return First(g) + Count(g) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = Select(OrderBy(GroupBy(OrderByDescending(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]), v => v), v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayZip() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q = a.Zip(new[] { 1, 2, 3 }, (left, right) => left + right);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Zip(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]), CreateArray(Int32Array, 3, "System.Int32", [1, 2, 3]), (left, right) => left + right | 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayDefault() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q = a.Where(v => v > x).DefaultIfEmpty(-1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = DefaultIfEmpty(Where(Int32Array.of(x, 1, 2, x), v => (v | 0) > x), -1);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayChunk() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
            var q = a.Chunk(2).Select(part => part.Sum());
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { AdoptArray, CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Chunk, Select, Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(part) {
            return Sum(part);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = Select(Chunk(CreateArray(Int32Array, 4, "System.Int32", [x, 1, 2, x]), 2, "System.Int32[]", $array$int32), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayTakeRange() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, x + 1, 2, x];
            var q = a.Take(1..^1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { TakeRange } from "./bcl/EnumerableModule.js";
        import { Create, FromStart } from "./bcl/IndexModule.js";
        import { Create as Create$1 } from "./bcl/RangeModule.js";

        export function Run(x) {
          x |= 0;
          const value2 = TakeRange(CreateArray(Int32Array, 4, "System.Int32", [x, x + 1, 2, x]), Create$1(FromStart(1), Create(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total * 17 + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            if ((value ?? null) !== null) {
              DisposeCollectionEnumerator(value);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListIndexed() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Select((v, i) => v * 10 + i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { SelectIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value = SelectIndexed(value2, (v, i) => v * 10 + i | 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListFilter() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Where((v, i) => i % 2 == 0);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { WhereIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value = WhereIndexed(value2, (v, i) => ((i | 0) % 2 | 0) === 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListSkip() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Skip(x).Take(2);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { Skip, Take } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value, x);
          Add(value, 1);
          Add(value, 2);
          Add(value, x);
          const value2 = Take(Skip(value, x), 2);
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListConcat() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Concat(new[] { x, 3 });
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value, x);
          Add(value, 1);
          Add(value, 2);
          Add(value, x);
          const value2 = Concat(value, CreateArray(Int32Array, 2, "System.Int32", [x, 3]));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListWhile() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.TakeWhile(v => v != 1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { TakeWhile } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value = TakeWhile(value2, v => (v | 0) !== 1);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListSkipWhile() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.SkipWhile((v, i) => v > i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value = SkipWhileIndexed(value2, (v, i) => (v | 0) > (i | 0));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListFrom() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from left in a
                from right in new[]
                {
                    left,
                    x
                }

                where right > 0
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, right) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_1(left, right) {
            return new _3C_3Ef__AnonymousType0(left, right);
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = this.x;
            return array;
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
          Add(value3, value.x);
          const value2 = Select(Where(SelectManyProjected(value3, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListJoin() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Join } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value = Join(value2, CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, (left, right) => left * 10 + right | 0, "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListGroupJoin() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right into matches
                select left * 10 + matches.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupJoin } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return left * 10 + Count(matches) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value = GroupJoin(value2, CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListOuterJoin() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2
                }

                on left equals right into matches
                from r in matches.DefaultIfEmpty(-1)select left * 10 + r;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, matches) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $callback0_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return new _3C_3Ef__AnonymousType0(left, matches);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier0, r) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + r | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value = SelectManyProjected(GroupJoin(value2, CreateArray(Int32Array, 2, "System.Int32", [1, 2]), left => left, right => right, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32"), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListNestedLet() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from left in a
                let inner = new[]
                {
                    left,
                    x
                }

                from next in inner
                where next != 0
                select left + next;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, inner) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor(_3C_3Eh__TransparentIdentifier0, next) {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $callback0_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0, next) {
            return new _3C_3Ef__AnonymousType1(_3C_3Eh__TransparentIdentifier0, next);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier1) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0) !== 0 ? 1 : 0;
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier1) {
            return EnsureNotNull(EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get__3C_3Eh__TransparentIdentifier0()).get_left() + EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0;
          }
        }

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = this.x;
            return new _3C_3Ef__AnonymousType0(left, array);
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
          Add(value3, value.x);
          const value2 = Select(Where(SelectManyProjected(Select(value3, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListOrderGroup() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from v in a
                orderby v descending
                group v by v & 1 into g
                    orderby g.Key
                    select g.First() + g.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, First, GetGroupingKey, GroupBy, OrderBy, OrderByDescending, Select } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(v) {
            return v;
          }
          $lambda$Run$0_1(v) {
            return v & 1;
          }
          $lambda$Run$0_2(g) {
            return GetGroupingKey(g);
          }
          $lambda$Run$0_3(g) {
            return First(g) + Count(g) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value = Select(OrderBy(GroupBy(OrderByDescending(value2, v => v), v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListZip() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Zip(new[] { 1, 2, 3 }, (left, right) => left + right);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value = Zip(value2, CreateArray(Int32Array, 3, "System.Int32", [1, 2, 3]), (left, right) => left + right | 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListDefault() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Where(v => v > x).DefaultIfEmpty(-1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value, x);
          Add(value, 1);
          Add(value, 2);
          Add(value, x);
          const value2 = DefaultIfEmpty(Where(value, v => (v | 0) > x), -1);
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListChunk() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Chunk(2).Select(part => part.Sum());
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { AdoptArray, CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Chunk, Select, Sum } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(part) {
            return Sum(part);
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value = Select(Chunk(value2, 2, "System.Int32[]", $array$int32), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ListTakeRange() => Check(
        """
        public static int Run(int x)
        {
            var a = new List<int>
            {
                x,
                x + 1,
                2,
                x
            };
            var q = a.Take(1..^1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { TakeRange } from "./bcl/EnumerableModule.js";
        import { Create, FromStart } from "./bcl/IndexModule.js";
        import { Add, Create as Create$1 } from "./bcl/ListT1Module.js";
        import { Create as Create$2 } from "./bcl/RangeModule.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create$1("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, x + 1 | 0);
          Add(value2, 2);
          Add(value2, x);
          const value3 = TakeRange(value2, Create$2(FromStart(1), Create(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total * 17 + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            if ((value ?? null) !== null) {
              DisposeCollectionEnumerator(value);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamIndexed() => Check(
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
            var q = a.Select((v, i) => v * 10 + i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { SelectIndexed } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = SelectIndexed(Items(x), (v, i) => v * 10 + i | 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamFilter() => Check(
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
            var q = a.Where((v, i) => i % 2 == 0);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { WhereIndexed } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = WhereIndexed(Items(x), (v, i) => ((i | 0) % 2 | 0) === 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamSkip() => Check(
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
            var q = a.Skip(x).Take(2);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { Skip, Take } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = Take(Skip(Items(x), x), 2);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamConcat() => Check(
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
            var q = a.Concat(new[] { x, 3 });
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = Concat(Items(x), CreateArray(Int32Array, 2, "System.Int32", [x, 3]));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamWhile() => Check(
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
            var q = a.TakeWhile(v => v != 1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { TakeWhile } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = TakeWhile(Items(x), v => (v | 0) !== 1);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamSkipWhile() => Check(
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
            var q = a.SkipWhile((v, i) => v > i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = SkipWhileIndexed(Items(x), (v, i) => (v | 0) > (i | 0));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamFrom() => Check(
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
                from left in a
                from right in new[]
                {
                    left,
                    x
                }

                where right > 0
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, right) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_1 = null;
          static $callback1_2 = null;
          static $callback1_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$1_1(left, right) {
            return new _3C_3Ef__AnonymousType0(left, right);
          }
          $lambda$Run$1_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$1_3(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = this.x;
            return array;
          }
        }

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure1_0;
          value.x = x;
          const value2 = Select(Where(SelectManyProjected(Items(value.x), CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2)), Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__1_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback1_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamJoin() => Check(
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
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { Join } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = Join(Items(x), CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, (left, right) => left * 10 + right | 0, "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamGroupJoin() => Check(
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
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right into matches
                select left * 10 + matches.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupJoin } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          $lambda$Run$1_0(left) {
            return left;
          }
          $lambda$Run$1_1(right) {
            return right;
          }
          $lambda$Run$1_2(left, matches) {
            return left * 10 + Count(matches) | 0;
          }
        }

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = GroupJoin(Items(x), CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamOuterJoin() => Check(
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
                from left in a
                join right in new[]
                {
                    1,
                    2
                }

                on left equals right into matches
                from r in matches.DefaultIfEmpty(-1)select left * 10 + r;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, matches) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
          static $callback1_1 = null;
          static $callback1_2 = null;
          static $callback1_3 = null;
          static $callback1_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$1_0(left) {
            return left;
          }
          $lambda$Run$1_1(right) {
            return right;
          }
          $lambda$Run$1_2(left, matches) {
            return new _3C_3Ef__AnonymousType0(left, matches);
          }
          $lambda$Run$1_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$1_4(_3C_3Eh__TransparentIdentifier0, r) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + r | 0;
          }
        }

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = SelectManyProjected(GroupJoin(Items(x), CreateArray(Int32Array, 2, "System.Int32", [1, 2]), left => left, right => right, Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32"), Probe$Lambdas.$callback1_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback1_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamNestedLet() => Check(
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
                from left in a
                let inner = new[]
                {
                    left,
                    x
                }

                from next in inner
                where next != 0
                select left + next;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, inner) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor(_3C_3Eh__TransparentIdentifier0, next) {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_1 = null;
          static $callback1_2 = null;
          static $callback1_3 = null;
          static $callback1_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$1_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$1_2(_3C_3Eh__TransparentIdentifier0, next) {
            return new _3C_3Ef__AnonymousType1(_3C_3Eh__TransparentIdentifier0, next);
          }
          $lambda$Run$1_3(_3C_3Eh__TransparentIdentifier1) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0) !== 0 ? 1 : 0;
          }
          $lambda$Run$1_4(_3C_3Eh__TransparentIdentifier1) {
            return EnsureNotNull(EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get__3C_3Eh__TransparentIdentifier0()).get_left() + EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0;
          }
        }

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = this.x;
            return new _3C_3Ef__AnonymousType0(left, array);
          }
        }

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure1_0;
          value.x = x;
          const value2 = Select(Where(SelectManyProjected(Select(Items(value.x), CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1)), Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2)), Probe$Lambdas.$callback1_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$1_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__1_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback1_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamOrderGroup() => Check(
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
                group v by v & 1 into g
                    orderby g.Key
                    select g.First() + g.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, First, GetGroupingKey, GroupBy, OrderBy, OrderByDescending, Select } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
          static $callback1_1 = null;
          static $callback1_2 = null;
          static $callback1_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$1_0(v) {
            return v;
          }
          $lambda$Run$1_1(v) {
            return v & 1;
          }
          $lambda$Run$1_2(g) {
            return GetGroupingKey(g);
          }
          $lambda$Run$1_3(g) {
            return First(g) + Count(g) | 0;
          }
        }

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = Select(OrderBy(GroupBy(OrderByDescending(Items(x), v => v), v => v & 1, "System.Int32"), Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), Probe$Lambdas.$callback1_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamZip() => Check(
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
            var q = a.Zip(new[] { 1, 2, 3 }, (left, right) => left + right);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = Zip(Items(x), CreateArray(Int32Array, 3, "System.Int32", [1, 2, 3]), (left, right) => left + right | 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamDefault() => Check(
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
            var q = a.Where(v => v > x).DefaultIfEmpty(-1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = DefaultIfEmpty(Where(Items(x), v => (v | 0) > x), -1);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamChunk() => Check(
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
            var q = a.Chunk(2).Select(part => part.Sum());
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { AdoptArray, CreateArray } from "./bcl/ArrayModule.js";
        import { IteratorCursor } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Chunk, Select, Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$1_0(part) {
            return Sum(part);
          }
        }

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value = Select(Chunk(Items(x), 2, "System.Int32[]", $array$int32), Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StreamTakeRange() => Check(
        """
        static IEnumerable<int> Items(int n)
        {
            yield return n;
            yield return n - 1;
            yield return n + 1;
        }

        public static int Run(int x)
        {
            var a = Items(x);
            var q = a.Take(1..^1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { TakeRange } from "./bcl/EnumerableModule.js";
        import { Create, FromStart } from "./bcl/IndexModule.js";
        import { Create as Create$1 } from "./bcl/RangeModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield n - 1 | 0;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x |= 0;
          const value2 = TakeRange(Items(x), Create$1(FromStart(1), Create(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total * 17 + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            if ((value ?? null) !== null) {
              DisposeCollectionEnumerator(value);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesIndexed() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.Select((v, i) => v * 10 + i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { SelectIndexed } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = SelectIndexed(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), (v, i) => v * 10 + i | 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesFilter() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.Where((v, i) => i % 2 == 0);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { WhereIndexed } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = WhereIndexed(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), (v, i) => ((i | 0) % 2 | 0) === 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesSkip() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.Skip(x).Take(2);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { Skip, Take } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Take(Skip(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), x), 2);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesConcat() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.Concat(new[] { x, 3 });
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Concat(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), CreateArray(Int32Array, 2, "System.Int32", [x, 3]));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesWhile() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.TakeWhile(v => v != 1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { TakeWhile } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = TakeWhile(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), v => (v | 0) !== 1);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesSkipWhile() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.SkipWhile((v, i) => v > i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = SkipWhileIndexed(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), (v, i) => (v | 0) > (i | 0));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesFrom() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from left in a
                from right in new[]
                {
                    left,
                    x
                }

                where right > 0
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, right) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_1(left, right) {
            return new _3C_3Ef__AnonymousType0(left, right);
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = EnsureNotNull(this).x;
            return array;
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const value = new Probe$Closure0_0;
          value.x = x;
          if ((value.x | 0) >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = value.x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value2 = Select(Where(SelectManyProjected(merged, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesJoin() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { Join } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Join(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, (left, right) => left * 10 + right | 0, "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesGroupJoin() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right into matches
                select left * 10 + matches.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupJoin } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return left * 10 + Count(matches) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = GroupJoin(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesOuterJoin() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2
                }

                on left equals right into matches
                from r in matches.DefaultIfEmpty(-1)select left * 10 + r;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, matches) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $callback0_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return new _3C_3Ef__AnonymousType0(left, matches);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier0, r) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + r | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = SelectManyProjected(GroupJoin(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), CreateArray(Int32Array, 2, "System.Int32", [1, 2]), left => left, right => right, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32"), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesNestedLet() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from left in a
                let inner = new[]
                {
                    left,
                    x
                }

                from next in inner
                where next != 0
                select left + next;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, inner) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor(_3C_3Eh__TransparentIdentifier0, next) {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $callback0_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0, next) {
            return new _3C_3Ef__AnonymousType1(_3C_3Eh__TransparentIdentifier0, next);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier1) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0) !== 0 ? 1 : 0;
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier1) {
            return EnsureNotNull(EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get__3C_3Eh__TransparentIdentifier0()).get_left() + EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0;
          }
        }

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = EnsureNotNull(this).x;
            return new _3C_3Ef__AnonymousType0(left, array);
          }
        }

        export function Run(x) {
          x |= 0;
          let merged;
          const value = new Probe$Closure0_0;
          value.x = x;
          if ((value.x | 0) >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = value.x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value2 = Select(Where(SelectManyProjected(Select(merged, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesOrderGroup() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q =
                from v in a
                orderby v descending
                group v by v & 1 into g
                    orderby g.Key
                    select g.First() + g.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, First, GetGroupingKey, GroupBy, OrderBy, OrderByDescending, Select } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(v) {
            return v;
          }
          $lambda$Run$0_1(v) {
            return v & 1;
          }
          $lambda$Run$0_2(g) {
            return GetGroupingKey(g);
          }
          $lambda$Run$0_3(g) {
            return First(g) + Count(g) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = Select(OrderBy(GroupBy(OrderByDescending(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), v => v), v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesZip() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.Zip(new[] { 1, 2, 3 }, (left, right) => left + right);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Zip(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), CreateArray(Int32Array, 3, "System.Int32", [1, 2, 3]), (left, right) => left + right | 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesDefault() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.Where(v => v > x).DefaultIfEmpty(-1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          let merged;
          if (x >= 0) {
            merged = CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]);
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value = DefaultIfEmpty(Where(merged, v => (v | 0) > x), -1);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesChunk() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.Chunk(2).Select(part => part.Sum());
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { AdoptArray, CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Chunk, Select, Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(part) {
            return Sum(part);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = Select(Chunk(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), 2, "System.Int32[]", $array$int32), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task EmptyOrValuesTakeRange() => Check(
        """
        public static int Run(int x)
        {
            int[] a = x < 0 ? [] : [x, 1, 2];
            var q = a.Take(1..^1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { TakeRange } from "./bcl/EnumerableModule.js";
        import { Create, FromStart } from "./bcl/IndexModule.js";
        import { Create as Create$1 } from "./bcl/RangeModule.js";

        export function Run(x) {
          x |= 0;
          const value2 = TakeRange(x >= 0 ? CreateArray(Int32Array, 3, "System.Int32", [x, 1, 2]) : Empty("System.Int32[]", $array$int32), Create$1(FromStart(1), Create(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total * 17 + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            if ((value ?? null) !== null) {
              DisposeCollectionEnumerator(value);
            }
          }
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetIndexed() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Select((v, i) => v * 10 + i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { SelectIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value = SelectIndexed(value2, (v, i) => v * 10 + i | 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetFilter() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Where((v, i) => i % 2 == 0);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { WhereIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value = WhereIndexed(value2, (v, i) => ((i | 0) % 2 | 0) === 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetSkip() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Skip(x).Take(2);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { Skip, Take } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value, x, "System.Int32");
          Add(value, 1, "System.Int32");
          Add(value, 2, "System.Int32");
          Add(value, x, "System.Int32");
          const value2 = Take(Skip(value, x), 2);
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetConcat() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Concat(new[] { x, 3 });
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value, x, "System.Int32");
          Add(value, 1, "System.Int32");
          Add(value, 2, "System.Int32");
          Add(value, x, "System.Int32");
          const value2 = Concat(value, CreateArray(Int32Array, 2, "System.Int32", [x, 3]));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetWhile() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.TakeWhile(v => v != 1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { TakeWhile } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value = TakeWhile(value2, v => (v | 0) !== 1);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetSkipWhile() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.SkipWhile((v, i) => v > i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value = SkipWhileIndexed(value2, (v, i) => (v | 0) > (i | 0));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetFrom() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from left in a
                from right in new[]
                {
                    left,
                    x
                }

                where right > 0
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, right) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_1(left, right) {
            return new _3C_3Ef__AnonymousType0(left, right);
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = this.x;
            return array;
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
          Add(value3, value.x, "System.Int32");
          const value2 = Select(Where(SelectManyProjected(value3, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetJoin() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Join } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value = Join(value2, CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, (left, right) => left * 10 + right | 0, "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetGroupJoin() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right into matches
                select left * 10 + matches.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupJoin } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return left * 10 + Count(matches) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value = GroupJoin(value2, CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetOuterJoin() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from left in a
                join right in new[]
                {
                    1,
                    2
                }

                on left equals right into matches
                from r in matches.DefaultIfEmpty(-1)select left * 10 + r;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, matches) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $callback0_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return new _3C_3Ef__AnonymousType0(left, matches);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier0, r) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + r | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value = SelectManyProjected(GroupJoin(value2, CreateArray(Int32Array, 2, "System.Int32", [1, 2]), left => left, right => right, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32"), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetNestedLet() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from left in a
                let inner = new[]
                {
                    left,
                    x
                }

                from next in inner
                where next != 0
                select left + next;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, inner) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor(_3C_3Eh__TransparentIdentifier0, next) {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $callback0_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0, next) {
            return new _3C_3Ef__AnonymousType1(_3C_3Eh__TransparentIdentifier0, next);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier1) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0) !== 0 ? 1 : 0;
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier1) {
            return EnsureNotNull(EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get__3C_3Eh__TransparentIdentifier0()).get_left() + EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0;
          }
        }

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = this.x;
            return new _3C_3Ef__AnonymousType0(left, array);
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
          Add(value3, value.x, "System.Int32");
          const value2 = Select(Where(SelectManyProjected(Select(value3, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetOrderGroup() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q =
                from v in a
                orderby v descending
                group v by v & 1 into g
                    orderby g.Key
                    select g.First() + g.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, First, GetGroupingKey, GroupBy, OrderBy, OrderByDescending, Select } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(v) {
            return v;
          }
          $lambda$Run$0_1(v) {
            return v & 1;
          }
          $lambda$Run$0_2(g) {
            return GetGroupingKey(g);
          }
          $lambda$Run$0_3(g) {
            return First(g) + Count(g) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value = Select(OrderBy(GroupBy(OrderByDescending(value2, v => v), v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetZip() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Zip(new[] { 1, 2, 3 }, (left, right) => left + right);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value = Zip(value2, CreateArray(Int32Array, 3, "System.Int32", [1, 2, 3]), (left, right) => left + right | 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetDefault() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Where(v => v > x).DefaultIfEmpty(-1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x |= 0;
          const value = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value, x, "System.Int32");
          Add(value, 1, "System.Int32");
          Add(value, 2, "System.Int32");
          Add(value, x, "System.Int32");
          const value2 = DefaultIfEmpty(Where(value, v => (v | 0) > x), -1);
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetChunk() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Chunk(2).Select(part => part.Sum());
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { AdoptArray, CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Chunk, Select, Sum } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(part) {
            return Sum(part);
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value = Select(Chunk(value2, 2, "System.Int32[]", $array$int32), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SetTakeRange() => Check(
        """
        public static int Run(int x)
        {
            var a = new HashSet<int>
            {
                x,
                1,
                2,
                x
            };
            var q = a.Take(1..^1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { TakeRange } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { Create as Create$1, FromStart } from "./bcl/IndexModule.js";
        import { Create as Create$2 } from "./bcl/RangeModule.js";

        export function Run(x) {
          x |= 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value3 = TakeRange(value2, Create$2(FromStart(1), Create$1(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total * 17 + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            if ((value ?? null) !== null) {
              DisposeCollectionEnumerator(value);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceIndexed() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.Select((v, i) => v * 10 + i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let total = 0;
          for (const [i, v] of Int32Array.of(x, 2, 1).entries()) {
            const item = v * 10 + i | 0;
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceFilter() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.Where((v, i) => i % 2 == 0);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        export function Run(x) {
          x |= 0;
          let total = 0;
          for (const [i, item] of Int32Array.of(x, 2, 1).entries()) {
            if (i % 2 === 0) {
              total = total * 17 + item | 0;
            }
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceSkip() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.Skip(x).Take(2);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Skip, Take } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Take(Skip(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), x), 2);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceConcat() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.Concat(new[] { x, 3 });
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Concat(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), CreateArray(Int32Array, 2, "System.Int32", [x, 3]));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceWhile() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.TakeWhile(v => v != 1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { TakeWhile } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = TakeWhile(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), v => (v | 0) !== 1);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceSkipWhile() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.SkipWhile((v, i) => v > i);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = SkipWhileIndexed(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), (v, i) => (v | 0) > (i | 0));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceFrom() => Check(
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
                from left in a
                from right in new[]
                {
                    left,
                    x
                }

                where right > 0
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, right) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_1(left, right) {
            return new _3C_3Ef__AnonymousType0(left, right);
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = this.x;
            return array;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = value.x;
          array[1] = 2;
          array[2] = 1;
          const value2 = Select(Where(SelectManyProjected(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2)), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceJoin() => Check(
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
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right
                select left * 10 + right;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Join } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Join(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, (left, right) => left * 10 + right | 0, "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceGroupJoin() => Check(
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
                from left in a
                join right in new[]
                {
                    1,
                    2,
                    2,
                    x
                }

                on left equals right into matches
                select left * 10 + matches.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupJoin } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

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
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return left * 10 + Count(matches) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = GroupJoin(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), CreateArray(Int32Array, 4, "System.Int32", [1, 2, 2, x]), left => left, right => right, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceOuterJoin() => Check(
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
                from left in a
                join right in new[]
                {
                    1,
                    2
                }

                on left equals right into matches
                from r in matches.DefaultIfEmpty(-1)select left * 10 + r;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, matches) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $callback0_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return new _3C_3Ef__AnonymousType0(left, matches);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier0, r) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left() * 10 + r | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = SelectManyProjected(GroupJoin(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), CreateArray(Int32Array, 2, "System.Int32", [1, 2]), left => left, right => right, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32"), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceNestedLet() => Check(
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
                from left in a
                let inner = new[]
                {
                    left,
                    x
                }

                from next in inner
                where next != 0
                select left + next;
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor(left, inner) {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor(_3C_3Eh__TransparentIdentifier0, next) {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
        }

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $callback0_4 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0, next) {
            return new _3C_3Ef__AnonymousType1(_3C_3Eh__TransparentIdentifier0, next);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier1) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0) !== 0 ? 1 : 0;
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier1) {
            return EnsureNotNull(EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get__3C_3Eh__TransparentIdentifier0()).get_left() + EnsureNotNull(_3C_3Eh__TransparentIdentifier1).get_next() | 0;
          }
        }

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.Object"], Probe$Closure0_0.prototype, null);
          }
          x = 0;
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", [left, 0]);
            array[1] = this.x;
            return new _3C_3Ef__AnonymousType0(left, array);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = new Probe$Closure0_0;
          value.x = x;
          const array = new Int32Array(3);
          array[0] = value.x;
          array[1] = 2;
          array[2] = 1;
          const value2 = Select(Where(SelectManyProjected(Select(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1)), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1)), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value2) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceOrderGroup() => Check(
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
                group v by v & 1 into g
                    orderby g.Key
                    select g.First() + g.Count();
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, First, GetGroupingKey, GroupBy, OrderBy, OrderByDescending, Select } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $callback0_1 = null;
          static $callback0_2 = null;
          static $callback0_3 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(v) {
            return v;
          }
          $lambda$Run$0_1(v) {
            return v & 1;
          }
          $lambda$Run$0_2(g) {
            return GetGroupingKey(g);
          }
          $lambda$Run$0_3(g) {
            return First(g) + Count(g) | 0;
          }
        }

        export function Run(x) {
          x |= 0;
          const value = Select(OrderBy(GroupBy(OrderByDescending(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), v => v), v => v & 1, "System.Int32"), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1)), Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceZip() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.Zip(new[] { 1, 2, 3 }, (left, right) => left + right);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = Zip(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), CreateArray(Int32Array, 3, "System.Int32", [1, 2, 3]), (left, right) => left + right | 0);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceDefault() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.Where(v => v > x).DefaultIfEmpty(-1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x |= 0;
          const value = DefaultIfEmpty(Where(Int32Array.of(x, 2, 1), v => (v | 0) > x), -1);
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceChunk() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
                1
            };
            var q = a.Chunk(2).Select(part => part.Sum());
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { AdoptArray, CreateArray } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Chunk, Select, Sum } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
          static $singleton = null;
          static {
            Probe$Lambdas.$singleton = new Probe$Lambdas;
          }
          $lambda$Run$0_0(part) {
            return Sum(part);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = Select(Chunk(CreateArray(Int32Array, 3, "System.Int32", [x, 2, 1]), 2, "System.Int32[]", $array$int32), Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          for (const item of value) {
            total = total * 17 + item | 0;
          }
          return total;
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task InterfaceTakeRange() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                x + 2,
                1
            };
            var q = a.Take(1..^1);
            int sum = 0;
            foreach (int v in q)
                sum = sum * 17 + v;
            return sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { TakeRange } from "./bcl/EnumerableModule.js";
        import { Create, FromStart } from "./bcl/IndexModule.js";
        import { Create as Create$1 } from "./bcl/RangeModule.js";

        export function Run(x) {
          x |= 0;
          const value2 = TakeRange(CreateArray(Int32Array, 3, "System.Int32", [x, x + 2, 1]), Create$1(FromStart(1), Create(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = total * 17 + GetCollectionEnumeratorCurrent(value) | 0;
            }
            return total;
          } finally {
            if ((value ?? null) !== null) {
              DisposeCollectionEnumerator(value);
            }
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
