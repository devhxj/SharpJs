using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class QueryReuseTests : SyntaxTest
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Where } from "./bcl/EnumerableModule.js";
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
          array[3] = value.x + 1 | 0;
          const value2 = Where(array, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            return Math.imul(v, EnsureNotNull(this).x);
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
          array[3] = value.x + 1 | 0;
          const value2 = Select(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
          }
          static $new(v, b) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(v, b);
            return $o;
          }
          $ctor(v, b) {
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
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
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x + 1 | 0;
          const value6 = array;
          const value5 = Select(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value4 = Where(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderByDescending } from "./bcl/EnumerableModule.js";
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
            return v;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x + 1 | 0;
          const value4 = array;
          const value = OrderByDescending(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderBy, ThenByDescending } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(v) {
            return v;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x + 1 | 0;
          const value5 = array;
          const value4 = OrderBy(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value = ThenByDescending(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
                    select g.Count();
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Select } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return Count(g);
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x + 1 | 0;
          const value5 = array;
          const value4 = GroupBy(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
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
          $lambda$Run$0_0(v) {
            return Math.imul(v, 2);
          }
          $lambda$Run$0_2(u) {
            return u + 1 | 0;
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
          $lambda$Run$1(u) {
            return (u | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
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
          array[3] = value.x + 1 | 0;
          const value6 = array;
          const value5 = Where(Select(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const value2 = Select(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Distinct } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x + 1 | 0;
          const value = Distinct(array, "System.Int32");
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return v + x | 0;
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
          array[3] = value.x + 1 | 0;
          const value2 = Select(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
          static $new(N, Next) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(N, Next);
            return $o;
          }
          $ctor(N, Next) {
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 4, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          array[3] = x + 1 | 0;
          const value5 = array;
          const value4 = Select(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Where } from "./bcl/EnumerableModule.js";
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
          const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value5, value.x);
          Add(value5, 1);
          Add(value5, 2);
          Add(value5, value.x + 1 | 0);
          const value2 = Where(value5, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            return Math.imul(v, EnsureNotNull(this).x);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value5, value.x);
          Add(value5, 1);
          Add(value5, 2);
          Add(value5, value.x + 1 | 0);
          const value2 = Select(value5, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
          }
          static $new(v, b) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(v, b);
            return $o;
          }
          $ctor(v, b) {
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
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
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value6 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value6, x);
          Add(value6, 1);
          Add(value6, 2);
          Add(value6, x + 1 | 0);
          const value7 = value6;
          const value5 = Select(value7, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value4 = Where(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderByDescending } from "./bcl/EnumerableModule.js";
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
            return v;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, x);
          Add(value4, 1);
          Add(value4, 2);
          Add(value4, x + 1 | 0);
          const value5 = value4;
          const value = OrderByDescending(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderBy, ThenByDescending } from "./bcl/EnumerableModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(v) {
            return v;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value5, x);
          Add(value5, 1);
          Add(value5, 2);
          Add(value5, x + 1 | 0);
          const value6 = value5;
          const value4 = OrderBy(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value = ThenByDescending(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
                    select g.Count();
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Select } from "./bcl/EnumerableModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return Count(g);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value5, x);
          Add(value5, 1);
          Add(value5, 2);
          Add(value5, x + 1 | 0);
          const value6 = value5;
          const value4 = GroupBy(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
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
          $lambda$Run$0_0(v) {
            return Math.imul(v, 2);
          }
          $lambda$Run$0_2(u) {
            return u + 1 | 0;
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
          $lambda$Run$1(u) {
            return (u | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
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
          Add(value6, value.x + 1 | 0);
          const value7 = value6;
          const value5 = Where(Select(value7, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const value2 = Select(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Distinct } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";

        export function Run(x) {
          x = x | 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, x);
          Add(value4, 1);
          Add(value4, 2);
          Add(value4, x + 1 | 0);
          const value = Distinct(value4, "System.Int32");
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return v + x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value5, value.x);
          Add(value5, 1);
          Add(value5, 2);
          Add(value5, value.x + 1 | 0);
          const value2 = Select(value5, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
          static $new(N, Next) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(N, Next);
            return $o;
          }
          $ctor(N, Next) {
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value5 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value5, x);
          Add(value5, 1);
          Add(value5, 2);
          Add(value5, x + 1 | 0);
          const value6 = value5;
          const value4 = Select(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Where } from "./bcl/EnumerableModule.js";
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
          const value2 = Where(Items(value.x), CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            return Math.imul(v, EnsureNotNull(this).x);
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
          const value2 = Select(Items(value.x), CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
          }
          static $new(v, b) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(v, b);
            return $o;
          }
          $ctor(v, b) {
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, Math.imul(v, v));
          }
          $lambda$Run$1_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$1_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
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
          const value5 = Select(value6, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value4 = Where(value5, Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderByDescending } from "./bcl/EnumerableModule.js";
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
            return v;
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
          const value4 = Items(x);
          const value = OrderByDescending(value4, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderBy, ThenByDescending } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
          static $callback1_1 = null;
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
            return v & 1;
          }
          $lambda$Run$1_1(v) {
            return v;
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
          const value4 = OrderBy(value5, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value = ThenByDescending(value4, Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Select } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
          static $callback1_1 = null;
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
            return v & 1;
          }
          $lambda$Run$1_1(g) {
            return Count(g);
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
          const value4 = GroupBy(value5, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value = Select(value4, Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback1_0 = null;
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
          $lambda$Run$1_0(v) {
            return Math.imul(v, 2);
          }
          $lambda$Run$1_2(u) {
            return u + 1 | 0;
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
          $lambda$Run$1(u) {
            return (u | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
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
          const value5 = Where(Select(value6, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure1_0.prototype.$lambda$Run$1.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__1|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const value2 = Select(value5, Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Distinct } from "./bcl/EnumerableModule.js";

        function Items(n) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield n;
            yield 1;
            yield n + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }
        export function Run(x) {
          x = x | 0;
          const value = Distinct(Items(x), "System.Int32");
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return v + x | 0;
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
          const value2 = Select(Items(value.x), CreateDelegate(value, ($t, ...$a) => Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
          static $new(N, Next) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(N, Next);
            return $o;
          }
          $ctor(N, Next) {
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$1_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, v + 1 | 0);
          }
          $lambda$Run$1_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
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
          const value4 = Select(value5, Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Where } from "./bcl/EnumerableModule.js";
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
          const value2 = Where(merged, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            return Math.imul(v, EnsureNotNull(this).x);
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
          const value2 = Select(merged, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
          }
          static $new(v, b) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(v, b);
            return $o;
          }
          $ctor(v, b) {
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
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
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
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
          const value5 = Select(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value4 = Where(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderByDescending } from "./bcl/EnumerableModule.js";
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
            return v;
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
          const value = OrderByDescending(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderBy, ThenByDescending } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(v) {
            return v;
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
          const value4 = OrderBy(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value = ThenByDescending(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Select } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return Count(g);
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
          const value4 = GroupBy(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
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
          $lambda$Run$0_0(v) {
            return Math.imul(v, 2);
          }
          $lambda$Run$0_2(u) {
            return u + 1 | 0;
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
          $lambda$Run$1(u) {
            return (u | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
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
          const value5 = Where(Select(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const value2 = Select(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Distinct } from "./bcl/EnumerableModule.js";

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
          const value = Distinct(merged, "System.Int32");
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return v + x | 0;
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
          const value2 = Select(merged, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
          static $new(N, Next) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(N, Next);
            return $o;
          }
          $ctor(N, Next) {
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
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
          const value4 = Select(merged, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Where } from "./bcl/EnumerableModule.js";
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
          const value5 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value5, value.x, "System.Int32");
          Add(value5, 1, "System.Int32");
          Add(value5, 2, "System.Int32");
          Add(value5, value.x + 1 | 0, "System.Int32");
          const value2 = Where(value5, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            return Math.imul(v, EnsureNotNull(this).x);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value5 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value5, value.x, "System.Int32");
          Add(value5, 1, "System.Int32");
          Add(value5, 2, "System.Int32");
          Add(value5, value.x + 1 | 0, "System.Int32");
          const value2 = Select(value5, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
          }
          static $new(v, b) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(v, b);
            return $o;
          }
          $ctor(v, b) {
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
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
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value6 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value6, x, "System.Int32");
          Add(value6, 1, "System.Int32");
          Add(value6, 2, "System.Int32");
          Add(value6, x + 1 | 0, "System.Int32");
          const value7 = value6;
          const value5 = Select(value7, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value4 = Where(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderByDescending } from "./bcl/EnumerableModule.js";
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
            return v;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value4 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value4, x, "System.Int32");
          Add(value4, 1, "System.Int32");
          Add(value4, 2, "System.Int32");
          Add(value4, x + 1 | 0, "System.Int32");
          const value5 = value4;
          const value = OrderByDescending(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderBy, ThenByDescending } from "./bcl/EnumerableModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(v) {
            return v;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value5 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value5, x, "System.Int32");
          Add(value5, 1, "System.Int32");
          Add(value5, 2, "System.Int32");
          Add(value5, x + 1 | 0, "System.Int32");
          const value6 = value5;
          const value4 = OrderBy(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value = ThenByDescending(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Select } from "./bcl/EnumerableModule.js";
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return Count(g);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value5 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value5, x, "System.Int32");
          Add(value5, 1, "System.Int32");
          Add(value5, 2, "System.Int32");
          Add(value5, x + 1 | 0, "System.Int32");
          const value6 = value5;
          const value4 = GroupBy(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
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
          $lambda$Run$0_0(v) {
            return Math.imul(v, 2);
          }
          $lambda$Run$0_2(u) {
            return u + 1 | 0;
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
          $lambda$Run$1(u) {
            return (u | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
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
          Add(value6, value.x + 1 | 0, "System.Int32");
          const value7 = value6;
          const value5 = Where(Select(value7, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const value2 = Select(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Distinct } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";

        export function Run(x) {
          x = x | 0;
          const value4 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value4, x, "System.Int32");
          Add(value4, 1, "System.Int32");
          Add(value4, 2, "System.Int32");
          Add(value4, x + 1 | 0, "System.Int32");
          const value = Distinct(value4, "System.Int32");
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return v + x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const value5 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value5, value.x, "System.Int32");
          Add(value5, 1, "System.Int32");
          Add(value5, 2, "System.Int32");
          Add(value5, value.x + 1 | 0, "System.Int32");
          const value2 = Select(value5, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
        import { Add, Create } from "./bcl/HashSetT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
          static $new(N, Next) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(N, Next);
            return $o;
          }
          $ctor(N, Next) {
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value5 = Create("System.Collections.Generic.HashSet<System.Int32>", "System.Int32");
          Add(value5, x, "System.Int32");
          Add(value5, 1, "System.Int32");
          Add(value5, 2, "System.Int32");
          Add(value5, x + 1 | 0, "System.Int32");
          const value6 = value5;
          const value4 = Select(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Reverse, Where } from "./bcl/EnumerableModule.js";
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
          array[1] = 1;
          array[2] = 2;
          const value2 = Where(Reverse(array), CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Reverse, Select } from "./bcl/EnumerableModule.js";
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
            return Math.imul(v, EnsureNotNull(this).x);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = value.x;
          array[1] = 1;
          array[2] = 2;
          const value2 = Select(Reverse(array), CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Reverse, Select, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
          }
          static $new(v, b) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(v, b);
            return $o;
          }
          $ctor(v, b) {
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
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
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          const value6 = Reverse(array);
          const value5 = Select(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value4 = Where(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderByDescending, Reverse } from "./bcl/EnumerableModule.js";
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
            return v;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          const value4 = Reverse(array);
          const value = OrderByDescending(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderBy, Reverse, ThenByDescending } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(v) {
            return v;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          const value5 = Reverse(array);
          const value4 = OrderBy(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value = ThenByDescending(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Reverse, Select } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return Count(g);
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          const value5 = Reverse(array);
          const value4 = GroupBy(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Reverse, Select, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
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
          $lambda$Run$0_0(v) {
            return Math.imul(v, 2);
          }
          $lambda$Run$0_2(u) {
            return u + 1 | 0;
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
          $lambda$Run$1(u) {
            return (u | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = value.x;
          array[1] = 1;
          array[2] = 2;
          const value6 = Reverse(array);
          const value5 = Where(Select(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const value2 = Select(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Distinct, Reverse } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          const value = Distinct(Reverse(array), "System.Int32");
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Reverse, Select } from "./bcl/EnumerableModule.js";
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
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return v + x | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Probe$Closure0_0.$new();
          value.x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = value.x;
          array[1] = 1;
          array[2] = 2;
          const value2 = Select(Reverse(array), CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Reverse, Select } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
          static $new(N, Next) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(N, Next);
            return $o;
          }
          $ctor(N, Next) {
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 1;
          array[2] = 2;
          const value5 = Reverse(array);
          const value4 = Select(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Where } from "./bcl/EnumerableModule.js";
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
          const value2 = Where(array, CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            return Math.imul(v, EnsureNotNull(this).x);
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
          const value2 = Select(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3Cb_3Ei__Field = 0;
          _3Cv_3Ei__Field = 0;
          get_v() {
            return this._3Cv_3Ei__Field;
          }
          get_b() {
            return this._3Cb_3Ei__Field;
          }
          static $new(v, b) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(v, b);
            return $o;
          }
          $ctor(v, b) {
            this._3Cv_3Ei__Field = v | 0;
            this._3Cb_3Ei__Field = b | 0;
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
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, Math.imul(v, v));
          }
          $lambda$Run$0_1(_3C_3Eh__TransparentIdentifier0) {
            return (EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0) > 1 ? 1 : 0;
          }
          $lambda$Run$0_2(_3C_3Eh__TransparentIdentifier0) {
            return EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_v() + EnsureNotNull(_3C_3Eh__TransparentIdentifier0).get_b() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value6 = array;
          const value5 = Select(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value4 = Where(value5, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Boolean(Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a)), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/bool<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Boolean>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderByDescending } from "./bcl/EnumerableModule.js";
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
            return v;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value4 = array;
          const value = OrderByDescending(value4, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { OrderBy, ThenByDescending } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(v) {
            return v;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value5 = array;
          const value4 = OrderBy(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const value = ThenByDescending(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
                    select g.Count();
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Count, GroupBy, Select } from "./bcl/EnumerableModule.js";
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
          $lambda$Run$0_0(v) {
            return v & 1;
          }
          $lambda$Run$0_1(g) {
            return Count(g);
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value5 = array;
          const value4 = GroupBy(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1), "System.Int32");
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<System.Linq.IGrouping`2<int32,int32>>|", "System.Func<System.Linq.IGrouping<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select, Where } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Lambdas {
          constructor() {
            RegisterType(this, ["Probe/<>c", "System.Object"], Probe$Lambdas.prototype, null);
          }
          static $callback0_0 = null;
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
          $lambda$Run$0_0(v) {
            return Math.imul(v, 2);
          }
          $lambda$Run$0_2(u) {
            return u + 1 | 0;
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
          $lambda$Run$1(u) {
            return (u | 0) > (EnsureNotNull(this).x | 0) ? 1 : 0;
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
          const value5 = Where(Select(value6, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1)), CreateDelegate(value, ($t, ...$a) => Boolean(Probe$Closure0_0.prototype.$lambda$Run$1.call($t, ...$a)), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__1|32/0/1/bool<int32>|", "System.Func<System.Int32, System.Boolean>", 2, 1));
          const value2 = Select(value5, Probe$Lambdas.$callback0_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_2|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Distinct } from "./bcl/EnumerableModule.js";

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value = Distinct(array, "System.Int32");
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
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
            const x = EnsureNotNull(this).x;
            EnsureNotNull(this).x = x + 1 | 0;
            return v + x | 0;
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
          const value2 = Select(array, CreateDelegate(value, ($t, ...$a) => Probe$Closure0_0.prototype.$lambda$Run$0.call($t, ...$a), "[Example]Probe/<>c__DisplayClass0_0::<Run>b__0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1));
          const x3 = value.x;
          value.x = x3 + 1 | 0;
          let result = 0;
          const value4 = GetCollectionEnumerator(value2);
          try {
            if (MoveNextCollectionEnumerator(value4)) {
              result = GetCollectionEnumeratorCurrent(value4);
            }
          } finally {
            if ((value4 ?? null) !== null) {
              DisposeCollectionEnumerator(value4);
            }
          }
          const x2 = value.x;
          value.x = x2 + 1 | 0;
          let total = 0;
          const value3 = GetCollectionEnumerator(value2);
          try {
            while (MoveNextCollectionEnumerator(value3)) {
              total = total + GetCollectionEnumeratorCurrent(value3) | 0;
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          return Math.imul(result, 10) + total | 0;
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
            x++;
            int first = 0;
            foreach (int i in q)
            {
                first = i;
                break;
            }

            x++;
            int sum = 0;
            foreach (int i in q)
                sum += i;
            return first * 10 + sum;
        }
        """,
        """
        import { CreateArray } from "./bcl/ArrayModule.js";
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { Select } from "./bcl/EnumerableModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class _3C_3Ef__AnonymousType0 {
          constructor() {
            RegisterType(this, ["<>f__AnonymousType0<System.Int32, System.Int32>", "System.Object"], _3C_3Ef__AnonymousType0.prototype, null, "<>f__AnonymousType0<int32, int32>");
          }
          _3CN_3Ei__Field = 0;
          _3CNext_3Ei__Field = 0;
          get_N() {
            return this._3CN_3Ei__Field;
          }
          get_Next() {
            return this._3CNext_3Ei__Field;
          }
          static $new(N, Next) {
            const $o = new _3C_3Ef__AnonymousType0;
            $o.$ctor(N, Next);
            return $o;
          }
          $ctor(N, Next) {
            this._3CN_3Ei__Field = N | 0;
            this._3CNext_3Ei__Field = Next | 0;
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
            Probe$Lambdas.$singleton = Probe$Lambdas.$new();
          }
          static $new() {
            const $o = new Probe$Lambdas;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0_0(v) {
            return _3C_3Ef__AnonymousType0.$new(v, v + 1 | 0);
          }
          $lambda$Run$0_1(b) {
            return EnsureNotNull(b).get_N() + EnsureNotNull(b).get_Next() | 0;
          }
        }

        export function Run(x) {
          x = x | 0;
          const array = CreateArray(Int32Array, 3, "System.Int32", null);
          array[0] = x;
          array[1] = 2;
          array[2] = 1;
          const value5 = array;
          const value4 = Select(value5, Probe$Lambdas.$callback0_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_0|32/0/1/[Example]<>f__AnonymousType0`2<int32,int32><int32>|", "System.Func<System.Int32, <>f__AnonymousType0<System.Int32, System.Int32>>", 2, 1));
          const value = Select(value4, Probe$Lambdas.$callback0_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$0_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__0_1|32/0/1/int32<[Example]<>f__AnonymousType0`2<int32,int32>>|", "System.Func<<>f__AnonymousType0<System.Int32, System.Int32>, System.Int32>", 2, 1));
          x = x + 1 | 0;
          let result = 0;
          const value3 = GetCollectionEnumerator(value);
          try {
            if (MoveNextCollectionEnumerator(value3)) {
              result = GetCollectionEnumeratorCurrent(value3);
            }
          } finally {
            if ((value3 ?? null) !== null) {
              DisposeCollectionEnumerator(value3);
            }
          }
          x = x + 1 | 0;
          let total = 0;
          const value2 = GetCollectionEnumerator(value);
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              total = total + GetCollectionEnumeratorCurrent(value2) | 0;
            }
          } finally {
            if ((value2 ?? null) !== null) {
              DisposeCollectionEnumerator(value2);
            }
          }
          return Math.imul(result, 10) + total | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
