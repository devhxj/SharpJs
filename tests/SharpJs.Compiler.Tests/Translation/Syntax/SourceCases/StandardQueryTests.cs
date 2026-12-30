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
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SelectIndexed } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v, i) {
            return Math.imul(v, 10) + i | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x;
          const value3 = array;
          const value2 = SelectIndexed(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { WhereIndexed } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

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
          $lambda$Run$0_0(v, i) {
            return (RemainderInt32(i, 2) | 0) === 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x;
          const value3 = array;
          const value2 = WhereIndexed(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Skip, Take } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x;
          const value2 = Take(Skip(array, x), 2);
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 4, "System.Int32", null);
          array2[0] = x;
          array2[1] = 1;
          array2[2] = 2;
          array2[3] = x;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 3;
          const value2 = Concat(array2, array);
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { TakeWhile } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return (v | 0) !== 1 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x;
          const value3 = array;
          const value2 = TakeWhile(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v, i) {
            return (v | 0) > (i | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x;
          const value3 = array;
          const value2 = SkipWhileIndexed(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
          static $new(left, right) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, right);
            return $o;
          }
          $ctor(left, right) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_1(left, right) {
            return _3C_3Ef__AnonymousType0.$new(left, right);
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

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
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return array;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = value.x;
          array[1] = 1;
          array[2] = 2;
          array[3] = value.x;
          const value6 = array;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1);
          const value5 = SelectManyProjected(value6, callback, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Join } from "./bcl/EnumerableModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, right) {
            return Math.imul(left, 10) + right | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 4, "System.Int32", null);
          array2[0] = x;
          array2[1] = 1;
          array2[2] = 2;
          array2[3] = x;
          const value3 = array2;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = Join(value3, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return Math.imul(left, 10) + Count(matches) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 4, "System.Int32", null);
          array2[0] = x;
          array2[1] = 1;
          array2[2] = 2;
          array2[3] = x;
          const value3 = array2;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = GroupJoin(value3, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
          static $new(left, matches) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, matches);
            return $o;
          }
          $ctor(left, matches) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return _3C_3Ef__AnonymousType0.$new(left, matches);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier0, r) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + r | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 4, "System.Int32", null);
          array2[0] = x;
          array2[1] = 1;
          array2[2] = 2;
          array2[3] = x;
          const value5 = array2;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = 1;
          array[1] = 2;
          const value4 = array;
          const value3 = GroupJoin(value5, value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32");
          const value2 = SelectManyProjected(value3, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
          static $new(left, inner) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, inner);
            return $o;
          }
          $ctor(left, inner) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
          static $new(_3C_3Eh__TransparentIdentifier0, next) {
            const $o = new _3C_3Ef__AnonymousType1;
            $o.$ctor(_3C_3Eh__TransparentIdentifier0, next);
            return $o;
          }
          $ctor(_3C_3Eh__TransparentIdentifier0, next) {
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0, next) {
            return _3C_3Ef__AnonymousType1.$new(_3C_3Eh__TransparentIdentifier0, next);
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return _3C_3Ef__AnonymousType0.$new(left, array);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = value.x;
          array[1] = 1;
          array[2] = 2;
          array[3] = value.x;
          const value6 = Select(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1));
          const value5 = SelectManyProjected(value6, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x;
          const value6 = array;
          const value5 = OrderByDescending(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value4 = GroupBy(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value3 = OrderBy(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          const value2 = Select(value3, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(left, right) {
            return left + right | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 4, "System.Int32", null);
          array2[0] = x;
          array2[1] = 1;
          array2[2] = 2;
          array2[3] = x;
          const value3 = array2;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          const value2 = Zip(value3, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0(v) {
            return (v | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = value.x;
          array[1] = 1;
          array[2] = 2;
          array[3] = value.x;
          const value3 = DefaultIfEmpty(Where(array, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1)), -1);
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(part) {
            return Sum(part);
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x;
          const value3 = Chunk(array, 2, "System.Int32[]", $array$int32);
          const value2 = Select(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
    public Task ArrayTakeRange() => Check(
        """
        public static int Run(int x)
        {
            int[] a = [x, 1, 2, x];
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
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x;
          const value2 = TakeRange(array, Create$1(FromStart(1), Create(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SelectIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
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
          $lambda$Run$0_0(v, i) {
            return Math.imul(v, 10) + i | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 1);
          Add(value3, 2);
          Add(value3, x);
          const value4 = value3;
          const value2 = SelectIndexed(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { WhereIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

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
          $lambda$Run$0_0(v, i) {
            return (RemainderInt32(i, 2) | 0) === 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 1);
          Add(value3, 2);
          Add(value3, x);
          const value4 = value3;
          const value2 = WhereIndexed(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Skip, Take } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value3 = Take(Skip(value2, x), 2);
          let total = 0;
          const value = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          const value2 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 3;
          const value3 = Concat(value2, array);
          let total = 0;
          const value = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { TakeWhile } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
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
          $lambda$Run$0_0(v) {
            return (v | 0) !== 1 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 1);
          Add(value3, 2);
          Add(value3, x);
          const value4 = value3;
          const value2 = TakeWhile(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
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
          $lambda$Run$0_0(v, i) {
            return (v | 0) > (i | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 1);
          Add(value3, 2);
          Add(value3, x);
          const value4 = value3;
          const value2 = SkipWhileIndexed(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
          static $new(left, right) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, right);
            return $o;
          }
          $ctor(left, right) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_1(left, right) {
            return _3C_3Ef__AnonymousType0.$new(left, right);
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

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
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return array;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value6, value.x);
          Add(value6, 1);
          Add(value6, 2);
          Add(value6, value.x);
          const value7 = value6;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1);
          const value5 = SelectManyProjected(value7, callback, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Join } from "./bcl/EnumerableModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, right) {
            return Math.imul(left, 10) + right | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 1);
          Add(value3, 2);
          Add(value3, x);
          const value4 = value3;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = Join(value4, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return Math.imul(left, 10) + Count(matches) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 1);
          Add(value3, 2);
          Add(value3, x);
          const value4 = value3;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = GroupJoin(value4, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
          static $new(left, matches) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, matches);
            return $o;
          }
          $ctor(left, matches) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return _3C_3Ef__AnonymousType0.$new(left, matches);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier0, r) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + r | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value5, x);
          Add(value5, 1);
          Add(value5, 2);
          Add(value5, x);
          const value6 = value5;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = 1;
          array[1] = 2;
          const value4 = array;
          const value3 = GroupJoin(value6, value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32");
          const value2 = SelectManyProjected(value3, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
          static $new(left, inner) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, inner);
            return $o;
          }
          $ctor(left, inner) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
          static $new(_3C_3Eh__TransparentIdentifier0, next) {
            const $o = new _3C_3Ef__AnonymousType1;
            $o.$ctor(_3C_3Eh__TransparentIdentifier0, next);
            return $o;
          }
          $ctor(_3C_3Eh__TransparentIdentifier0, next) {
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0, next) {
            return _3C_3Ef__AnonymousType1.$new(_3C_3Eh__TransparentIdentifier0, next);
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return _3C_3Ef__AnonymousType0.$new(left, array);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value6, value.x);
          Add(value6, 1);
          Add(value6, 2);
          Add(value6, value.x);
          const value7 = Select(value6, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1));
          const value5 = SelectManyProjected(value7, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value6, x);
          Add(value6, 1);
          Add(value6, 2);
          Add(value6, x);
          const value7 = value6;
          const value5 = OrderByDescending(value7, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value4 = GroupBy(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value3 = OrderBy(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          const value2 = Select(value3, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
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
          $lambda$Run$0_0(left, right) {
            return left + right | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 1);
          Add(value3, 2);
          Add(value3, x);
          const value4 = value3;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          const value2 = Zip(value4, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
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
          $lambda$Run$0(v) {
            return (v | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, value.x);
          Add(value3, 1);
          Add(value3, 2);
          Add(value3, value.x);
          const value4 = DefaultIfEmpty(Where(value3, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1)), -1);
          let total = 0;
          const value2 = GetCollectionEnumerator(value4);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(part) {
            return Sum(part);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 1);
          Add(value3, 2);
          Add(value3, x);
          const value4 = Chunk(value3, 2, "System.Int32[]", $array$int32);
          const value2 = Select(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
    public Task ListTakeRange() => Check(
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
          x = x | 0;
          const value2 = Create$1("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value2, x);
          Add(value2, 1);
          Add(value2, 2);
          Add(value2, x);
          const value3 = TakeRange(value2, Create$2(FromStart(1), Create(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SelectIndexed } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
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
          $lambda$Run$1_0(v, i) {
            return Math.imul(v, 10) + i | 0;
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
          x = x | 0;
          const value3 = Items(x);
          const value2 = SelectIndexed(value3, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { WhereIndexed } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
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
          $lambda$Run$1_0(v, i) {
            return (RemainderInt32(i, 2) | 0) === 0 ? 1 : 0;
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
          x = x | 0;
          const value3 = Items(x);
          const value2 = WhereIndexed(value3, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__1_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Skip, Take } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x = x | 0;
          const value2 = Take(Skip(Items(x), x), 2);
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x = x | 0;
          const value2 = Items(x);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 3;
          const value3 = Concat(value2, array);
          let total = 0;
          const value = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { TakeWhile } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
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
          $lambda$Run$1_0(v) {
            return (v | 0) !== 1 ? 1 : 0;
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
          x = x | 0;
          const value3 = Items(x);
          const value2 = TakeWhile(value3, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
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
          $lambda$Run$1_0(v, i) {
            return (v | 0) > (i | 0) ? 1 : 0;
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
          x = x | 0;
          const value3 = Items(x);
          const value2 = SkipWhileIndexed(value3, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__1_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
          static $new(left, right) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, right);
            return $o;
          }
          $ctor(left, right) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1_1(left, right) {
            return _3C_3Ef__AnonymousType0.$new(left, right);
          }
          $lambda$Run$1_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$1_3(_3C_3Eh__TransparentIdentifier0) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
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
          x = x | 0;
          const value = Probe$Closure1_0.$new();
          value.x = x | 0;
          const value6 = Items(value.x);
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1);
          const value5 = SelectManyProjected(value6, callback, Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__1_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback1_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Join } from "./bcl/EnumerableModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1_0(left) {
            return left;
          }
          $lambda$Run$1_1(right) {
            return right;
          }
          $lambda$Run$1_2(left, right) {
            return Math.imul(left, 10) + right | 0;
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
          x = x | 0;
          const value3 = Items(x);
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = Join(value3, array, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1_0(left) {
            return left;
          }
          $lambda$Run$1_1(right) {
            return right;
          }
          $lambda$Run$1_2(left, matches) {
            return Math.imul(left, 10) + Count(matches) | 0;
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
          x = x | 0;
          const value3 = Items(x);
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = GroupJoin(value3, array, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
          static $new(left, matches) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, matches);
            return $o;
          }
          $ctor(left, matches) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1_0(left) {
            return left;
          }
          $lambda$Run$1_1(right) {
            return right;
          }
          $lambda$Run$1_2(left, matches) {
            return _3C_3Ef__AnonymousType0.$new(left, matches);
          }
          $lambda$Run$1_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$1_4(_3C_3Eh__TransparentIdentifier0, r) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + r | 0;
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
          x = x | 0;
          const value5 = Items(x);
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = 1;
          array[1] = 2;
          const value4 = array;
          const value3 = GroupJoin(value5, value4, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32");
          const value2 = SelectManyProjected(value3, Probe$Lambdas.$callback1_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback1_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
          static $new(left, inner) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, inner);
            return $o;
          }
          $ctor(left, inner) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
          static $new(_3C_3Eh__TransparentIdentifier0, next) {
            const $o = new _3C_3Ef__AnonymousType1;
            $o.$ctor(_3C_3Eh__TransparentIdentifier0, next);
            return $o;
          }
          $ctor(_3C_3Eh__TransparentIdentifier0, next) {
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$1_2(_3C_3Eh__TransparentIdentifier0, next) {
            return _3C_3Ef__AnonymousType1.$new(_3C_3Eh__TransparentIdentifier0, next);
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
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return _3C_3Ef__AnonymousType0.$new(left, array);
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
          x = x | 0;
          const value = Probe$Closure1_0.$new();
          value.x = x | 0;
          const value6 = Select(Items(value.x), CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1));
          const value5 = SelectManyProjected(value6, Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback1_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$1_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__1_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback1_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          const value6 = Items(x);
          const value5 = OrderByDescending(value6, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value4 = GroupBy(value5, Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value3 = OrderBy(value4, Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          const value2 = Select(value3, Probe$Lambdas.$callback1_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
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
          $lambda$Run$1_0(left, right) {
            return left + right | 0;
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
          x = x | 0;
          const value3 = Items(x);
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          const value2 = Zip(value3, array, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          x = 0;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(v) {
            return (v | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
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
          x = x | 0;
          const value = Probe$Closure1_0.$new();
          value.x = x | 0;
          const value3 = DefaultIfEmpty(Where(Items(value.x), CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1)), -1);
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          const value3 = Chunk(Items(x), 2, "System.Int32[]", $array$int32);
          const value2 = Select(value3, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
    public Task StreamTakeRange() => Check(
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
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x = x | 0;
          const value2 = TakeRange(Items(x), Create$1(FromStart(1), Create(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SelectIndexed } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v, i) {
            return Math.imul(v, 10) + i | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value2 = SelectIndexed(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { WhereIndexed } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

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
          $lambda$Run$0_0(v, i) {
            return (RemainderInt32(i, 2) | 0) === 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value2 = WhereIndexed(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Skip, Take } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value2 = Take(Skip(merged, x), 2);
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = x;
            array2[1] = 1;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 3;
          const value2 = Concat(merged, array);
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { TakeWhile } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return (v | 0) !== 1 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value2 = TakeWhile(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v, i) {
            return (v | 0) > (i | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value2 = SkipWhileIndexed(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
          static $new(left, right) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, right);
            return $o;
          }
          $ctor(left, right) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_1(left, right) {
            return _3C_3Ef__AnonymousType0.$new(left, right);
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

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
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return array;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          if ((value.x | 0) >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = value.x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1);
          const value5 = SelectManyProjected(merged, callback, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { CreateArray, Empty, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Join } from "./bcl/EnumerableModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, right) {
            return Math.imul(left, 10) + right | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = x;
            array2[1] = 1;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = Join(merged, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, Empty, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return Math.imul(left, 10) + Count(matches) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = x;
            array2[1] = 1;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = GroupJoin(merged, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
          static $new(left, matches) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, matches);
            return $o;
          }
          $ctor(left, matches) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return _3C_3Ef__AnonymousType0.$new(left, matches);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier0, r) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + r | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = x;
            array2[1] = 1;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = 1;
          array[1] = 2;
          const value4 = array;
          const value3 = GroupJoin(merged, value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32");
          const value2 = SelectManyProjected(value3, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
          static $new(left, inner) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, inner);
            return $o;
          }
          $ctor(left, inner) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
          static $new(_3C_3Eh__TransparentIdentifier0, next) {
            const $o = new _3C_3Ef__AnonymousType1;
            $o.$ctor(_3C_3Eh__TransparentIdentifier0, next);
            return $o;
          }
          $ctor(_3C_3Eh__TransparentIdentifier0, next) {
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0, next) {
            return _3C_3Ef__AnonymousType1.$new(_3C_3Eh__TransparentIdentifier0, next);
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return _3C_3Ef__AnonymousType0.$new(left, array);
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          if ((value.x | 0) >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = value.x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value6 = Select(merged, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1));
          const value5 = SelectManyProjected(value6, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value5 = OrderByDescending(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value4 = GroupBy(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value3 = OrderBy(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          const value2 = Select(value3, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, Empty, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(left, right) {
            return left + right | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
            array2[0] = x;
            array2[1] = 1;
            array2[2] = 2;
            merged = array2;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          const value2 = Zip(merged, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0(v) {
            return (v | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          if ((value.x | 0) >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = value.x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value3 = DefaultIfEmpty(Where(merged, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1)), -1);
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(part) {
            return Sum(part);
          }
        }

        export function Run(x) {
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value3 = Chunk(merged, 2, "System.Int32[]", $array$int32);
          const value2 = Select(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
          x = x | 0;
          let merged;
          if (x >= 0) {
            const array = CreateArray(Int32Array, 3, "System.Int32", null);
            array[0] = x;
            array[1] = 1;
            array[2] = 2;
            merged = array;
          } else {
            merged = Empty("System.Int32[]", $array$int32);
          }
          const value2 = TakeRange(merged, Create$1(FromStart(1), Create(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SelectIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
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
          $lambda$Run$0_0(v, i) {
            return Math.imul(v, 10) + i | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value3, x, "System.Int32");
          Add(value3, 1, "System.Int32");
          Add(value3, 2, "System.Int32");
          Add(value3, x, "System.Int32");
          const value4 = value3;
          const value2 = SelectIndexed(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { WhereIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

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
          $lambda$Run$0_0(v, i) {
            return (RemainderInt32(i, 2) | 0) === 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value3, x, "System.Int32");
          Add(value3, 1, "System.Int32");
          Add(value3, 2, "System.Int32");
          Add(value3, x, "System.Int32");
          const value4 = value3;
          const value2 = WhereIndexed(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Skip, Take } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x = x | 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const value3 = Take(Skip(value2, x), 2);
          let total = 0;
          const value = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x = x | 0;
          const value2 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value2, x, "System.Int32");
          Add(value2, 1, "System.Int32");
          Add(value2, 2, "System.Int32");
          Add(value2, x, "System.Int32");
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 3;
          const value3 = Concat(value2, array);
          let total = 0;
          const value = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { TakeWhile } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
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
          $lambda$Run$0_0(v) {
            return (v | 0) !== 1 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value3, x, "System.Int32");
          Add(value3, 1, "System.Int32");
          Add(value3, 2, "System.Int32");
          Add(value3, x, "System.Int32");
          const value4 = value3;
          const value2 = TakeWhile(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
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
          $lambda$Run$0_0(v, i) {
            return (v | 0) > (i | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value3, x, "System.Int32");
          Add(value3, 1, "System.Int32");
          Add(value3, 2, "System.Int32");
          Add(value3, x, "System.Int32");
          const value4 = value3;
          const value2 = SkipWhileIndexed(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
          static $new(left, right) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, right);
            return $o;
          }
          $ctor(left, right) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_1(left, right) {
            return _3C_3Ef__AnonymousType0.$new(left, right);
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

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
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return array;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value6 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value6, value.x, "System.Int32");
          Add(value6, 1, "System.Int32");
          Add(value6, 2, "System.Int32");
          Add(value6, value.x, "System.Int32");
          const value7 = value6;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1);
          const value5 = SelectManyProjected(value7, callback, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Join } from "./bcl/EnumerableModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, right) {
            return Math.imul(left, 10) + right | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value3, x, "System.Int32");
          Add(value3, 1, "System.Int32");
          Add(value3, 2, "System.Int32");
          Add(value3, x, "System.Int32");
          const value4 = value3;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = Join(value4, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return Math.imul(left, 10) + Count(matches) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value3, x, "System.Int32");
          Add(value3, 1, "System.Int32");
          Add(value3, 2, "System.Int32");
          Add(value3, x, "System.Int32");
          const value4 = value3;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = GroupJoin(value4, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
          static $new(left, matches) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, matches);
            return $o;
          }
          $ctor(left, matches) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return _3C_3Ef__AnonymousType0.$new(left, matches);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier0, r) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + r | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value5 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value5, x, "System.Int32");
          Add(value5, 1, "System.Int32");
          Add(value5, 2, "System.Int32");
          Add(value5, x, "System.Int32");
          const value6 = value5;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = 1;
          array[1] = 2;
          const value4 = array;
          const value3 = GroupJoin(value6, value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32");
          const value2 = SelectManyProjected(value3, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
          static $new(left, inner) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, inner);
            return $o;
          }
          $ctor(left, inner) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
          static $new(_3C_3Eh__TransparentIdentifier0, next) {
            const $o = new _3C_3Ef__AnonymousType1;
            $o.$ctor(_3C_3Eh__TransparentIdentifier0, next);
            return $o;
          }
          $ctor(_3C_3Eh__TransparentIdentifier0, next) {
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0, next) {
            return _3C_3Ef__AnonymousType1.$new(_3C_3Eh__TransparentIdentifier0, next);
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return _3C_3Ef__AnonymousType0.$new(left, array);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value6 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value6, value.x, "System.Int32");
          Add(value6, 1, "System.Int32");
          Add(value6, 2, "System.Int32");
          Add(value6, value.x, "System.Int32");
          const value7 = Select(value6, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1));
          const value5 = SelectManyProjected(value7, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          const value6 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value6, x, "System.Int32");
          Add(value6, 1, "System.Int32");
          Add(value6, 2, "System.Int32");
          Add(value6, x, "System.Int32");
          const value7 = value6;
          const value5 = OrderByDescending(value7, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value4 = GroupBy(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value3 = OrderBy(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          const value2 = Select(value3, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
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
          $lambda$Run$0_0(left, right) {
            return left + right | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value3, x, "System.Int32");
          Add(value3, 1, "System.Int32");
          Add(value3, 2, "System.Int32");
          Add(value3, x, "System.Int32");
          const value4 = value3;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          const value2 = Zip(value4, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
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
          $lambda$Run$0(v) {
            return (v | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value3 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value3, value.x, "System.Int32");
          Add(value3, 1, "System.Int32");
          Add(value3, 2, "System.Int32");
          Add(value3, value.x, "System.Int32");
          const value4 = DefaultIfEmpty(Where(value3, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1)), -1);
          let total = 0;
          const value2 = GetCollectionEnumerator(value4);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(part) {
            return Sum(part);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value3 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value3, x, "System.Int32");
          Add(value3, 1, "System.Int32");
          Add(value3, 2, "System.Int32");
          Add(value3, x, "System.Int32");
          const value4 = Chunk(value3, 2, "System.Int32[]", $array$int32);
          const value2 = Select(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
          x = x | 0;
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
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SelectIndexed } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v, i) {
            return Math.imul(v, 10) + i | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value3 = array;
          const value2 = SelectIndexed(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { WhereIndexed } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";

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
          $lambda$Run$0_0(v, i) {
            return (RemainderInt32(i, 2) | 0) === 0 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value3 = array;
          const value2 = WhereIndexed(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Skip, Take } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value2 = Take(Skip(array, x), 2);
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Concat } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          array2[2] = 1;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = x;
          array[1] = 3;
          const value2 = Concat(array2, array);
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { TakeWhile } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return (v | 0) !== 1 ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value3 = array;
          const value2 = TakeWhile(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { SkipWhileIndexed } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v, i) {
            return (v | 0) > (i | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value3 = array;
          const value2 = SkipWhileIndexed(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/bool<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Boolean>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cright_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_right() {
            return this._3Cright_3Ei__Field;
          }
          static $new(left, right) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, right);
            return $o;
          }
          $ctor(left, right) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cright_3Ei__Field = right | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_1(left, right) {
            return _3C_3Ef__AnonymousType0.$new(left, right);
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0) > 0 ? 1 : 0;
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_right() | 0;
          }
        }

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
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return array;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = value.x;
          array[1] = 2;
          array[2] = 1;
          const value6 = array;
          const callback = CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/System.Collections.Generic.IEnumerable`1<int32><int32>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1);
          const value5 = SelectManyProjected(value6, callback, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/2/[Example]<>f__AnonymousType0`2<int32,int32><int32,int32>|", "System.Func<System.Int32, System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Join } from "./bcl/EnumerableModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, right) {
            return Math.imul(left, 10) + right | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          array2[2] = 1;
          const value3 = array2;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = Join(value3, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return Math.imul(left, 10) + Count(matches) | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          array2[2] = 1;
          const value3 = array2;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0000\u0000\u0000\u0000");
          array[3] = x;
          const value2 = GroupJoin(value3, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/int32<int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, System.Int32>", 3, 2), "System.Int32");
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, GroupJoin, SelectManyProjected } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, System.Collections.Generic.IEnumerable<int32>>");
          }
          _3Cleft_3Ei__Field = 0;
          _3Cmatches_3Ei__Field = null;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_matches() {
            return this._3Cmatches_3Ei__Field;
          }
          static $new(left, matches) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, matches);
            return $o;
          }
          $ctor(left, matches) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cmatches_3Ei__Field = matches;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(left) {
            return left;
          }
          $lambda$Run$0_1(right) {
            return right;
          }
          $lambda$Run$0_2(left, matches) {
            return _3C_3Ef__AnonymousType0.$new(left, matches);
          }
          $lambda$Run$0_3(_3C_3Eh__TransparentIdentifier0) {
            return DefaultIfEmpty(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_matches(), -1);
          }
          $lambda$Run$0_4(_3C_3Eh__TransparentIdentifier0, r) {
            return Math.imul(EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_left(), 10) + r | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          array2[2] = 1;
          const value5 = array2;
          const array = CreateArray(Int32Array, 2, "System.Int32", null);
          array[0] = 1;
          array[1] = 2;
          const value4 = array;
          const value3 = GroupJoin(value5, value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>><int32,System.Collections.Generic.IEnumerable`1<int32>>|", "System.Func<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>, <>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>>", 3, 2), "System.Int32");
          const value2 = SelectManyProjected(value3, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/2/int32<[Example]<>f__AnonymousType0`2<int32,System.Collections.Generic.IEnumerable`1<int32>>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Collections.Generic.IEnumerable<System.Int32>>, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, SelectManyProjected, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32[]>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32[]>");
          }
          _3Cinner_3Ei__Field = null;
          _3Cleft_3Ei__Field = 0;
          get_left() {
            return this._3Cleft_3Ei__Field;
          }
          get_inner() {
            return this._3Cinner_3Ei__Field;
          }
          static $new(left, inner) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(left, inner);
            return $o;
          }
          $ctor(left, inner) {
            this._3Cleft_3Ei__Field = left | 0;
            this._3Cinner_3Ei__Field = inner;
          }
        }

        class _3C_3Ef__AnonymousType1 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType1.prototype, null, "<>f__AnonymousType1<<>f__AnonymousType0<int32, int32[]>, int32>");
          }
          _3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = null;
          _3Cnext_3Ei__Field = 0;
          get__3C_3Eh__TransparentIdentifier0() {
            return this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field;
          }
          get_next() {
            return this._3Cnext_3Ei__Field;
          }
          static $new(_3C_3Eh__TransparentIdentifier0, next) {
            const $o = new _3C_3Ef__AnonymousType1;
            $o.$ctor(_3C_3Eh__TransparentIdentifier0, next);
            return $o;
          }
          $ctor(_3C_3Eh__TransparentIdentifier0, next) {
            this._3C_3C_3Eh__TransparentIdentifier0_3Ei__Field = _3C_3Eh__TransparentIdentifier0;
            this._3Cnext_3Ei__Field = next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_inner();
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0, next) {
            return _3C_3Ef__AnonymousType1.$new(_3C_3Eh__TransparentIdentifier0, next);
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
          static $new() {
            const $o = new Probe$Closure0_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0(left) {
            const array = CreateArray(Int32Array, 2, "System.Int32", null);
            array[0] = left;
            array[1] = EnsureNotNull(this).x;
            return _3C_3Ef__AnonymousType0.$new(left, array);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = value.x;
          array[1] = 2;
          array[2] = 1;
          const value6 = Select(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32[]><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32[]>>", 2, 1));
          const value5 = SelectManyProjected(value6, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/System.Collections.Generic.IEnumerable`1<int32><[Example]<>f__AnonymousType0`2<int32,int32[]>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Collections.Generic.IEnumerable<System.Int32>>", 2, 1), Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/2/[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32><[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32, <>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>>", 3, 2));
          const value4 = Where(value5, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/bool<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Boolean>", 2, 1));
          const value3 = Select(value4, Probe$Lambdas.$callback0_4 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_4.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_4|32/0/1/int32<[Example]<>f__AnonymousType1`2<[Example]<>f__AnonymousType0`2<int32,int32[]>,int32>>|", "System.Func<<>f__AnonymousType1<<>f__AnonymousType0<System.Int32, System.Int32[]>, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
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
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value6 = array;
          const value5 = OrderByDescending(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value4 = GroupBy(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value3 = OrderBy(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          const value2 = Select(value3, Probe$Lambdas.$callback0_3 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_3.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_3|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray, InitializeArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Zip } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(left, right) {
            return left + right | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array2 = CreateArray(Int32Array, 3, "System.Int32", null);
          array2[0] = x;
          array2[1] = 2;
          array2[2] = 1;
          const value3 = array2;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          InitializeArray(array, "\u0000\u0001\u0000\u0000\u0000\u0002\u0000\u0000\u0000\u0003\u0000\u0000\u0000");
          const value2 = Zip(value3, array, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { DefaultIfEmpty, Where } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0(v) {
            return (v | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = value.x;
          array[1] = 2;
          array[2] = 1;
          const value3 = DefaultIfEmpty(Where(array, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1)), -1);
          let total = 0;
          const value2 = GetCollectionEnumerator(value3);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value2) | 0;
            }
            return total;
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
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
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(part) {
            return Sum(part);
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value3 = Chunk(array, 2, "System.Int32[]", $array$int32);
          const value2 = Select(value3, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[0] = AdoptArray($a[0], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32[]>|", "System.Func<System.Int32[], System.Int32>", 2, 1));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
    public Task InterfaceTakeRange() => Check(
        """
        public static int Run(int x)
        {
            IEnumerable<int> a = new[]
            {
                x,
                2,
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
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value2 = TakeRange(array, Create$1(FromStart(1), Create(1, 1)));
          let total = 0;
          const value = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value)) {
              total = Math.imul(total, 17) + GetCollectionEnumeratorCurrent(value) | 0;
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
