using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class QueryPatternTests : SyntaxTest
{
    [Fact]
    public Task Join() => Check(
        """
        sealed class Single(int n)
        {
            public int Value => n;

            public int Join(Single other, Func<int, int> left, Func<int, int> right, Func<int, int, int> result) => left(n) == right(other.Value) ? result(n, other.Value) : -1;
            public int SelectMany(Func<int, Single> get, Func<int, int, int> result) => result(n, get(n).Value);
            public int GroupJoin(Single other, Func<int, int> left, Func<int, int> right, Func<int, int[], int> result) => result(n, left(n) == right(other.Value) ? new[] { other.Value } : Array.Empty<int>());
        }

        public static int Run(int x) =>
            from a in new Single(x)join b in new Single(2)on a & 1 equals b & 1
            select a + b;
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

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
          $lambda$Run$1_0(a) {
            return a & 1;
          }
          $lambda$Run$1_1(b) {
            return b & 1;
          }
          $lambda$Run$1_2(a, b) {
            return a + b | 0;
          }
        }

        class Single {
          constructor() {
            RegisterType(this, ["Probe/Single", "System.Object"], Single.prototype, null);
          }
          _3Cn_3EP = 0;
          static $new(n) {
            const $o = new Single;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_Value() {
            return this._3Cn_3EP;
          }
          Join(other, left, right, result) {
            const value5 = EnsureNotNull(this)._3Cn_3EP;
            const value3 = EnsureNotNull(left)(value5);
            const value4 = EnsureNotNull(other).get_Value();
            if ((value3 | 0) !== (EnsureNotNull(right)(value4) | 0)) {
              return -1;
            }
            const value2 = EnsureNotNull(this)._3Cn_3EP;
            const value = EnsureNotNull(other).get_Value();
            return EnsureNotNull(result)(value2, value);
          }
        }

        export function Run(x) {
          x = x | 0;
          const single2 = Single.$new(x);
          const single = Single.$new(2);
          const callback = Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const callback2 = Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Single.prototype.Join.call(single2, single, callback, callback2, Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_2|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GroupJoin() => Check(
        """
        sealed class Single(int n)
        {
            public int Value => n;

            public int Join(Single other, Func<int, int> left, Func<int, int> right, Func<int, int, int> result) => left(n) == right(other.Value) ? result(n, other.Value) : -1;
            public int SelectMany(Func<int, Single> get, Func<int, int, int> result) => result(n, get(n).Value);
            public int GroupJoin(Single other, Func<int, int> left, Func<int, int> right, Func<int, int[], int> result) => result(n, left(n) == right(other.Value) ? new[] { other.Value } : Array.Empty<int>());
        }

        public static int Run(int x) =>
            from a in new Single(x)join b in new Single(2)on a equals b into g
            select a + g.Length;
        """,
        """
        import { AdoptArray, CreateArray, Empty } from "./bcl/ArrayModule.js";
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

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
          $lambda$Run$1_0(a) {
            return a;
          }
          $lambda$Run$1_1(b) {
            return b;
          }
          $lambda$Run$1_2(a, g) {
            return a + EnsureNotNull(g).length | 0;
          }
        }

        class Single {
          constructor() {
            RegisterType(this, ["Probe/Single", "System.Object"], Single.prototype, null);
          }
          _3Cn_3EP = 0;
          static $new(n) {
            const $o = new Single;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_Value() {
            return this._3Cn_3EP;
          }
          GroupJoin(other, left, right, result) {
            let merged;
            const value5 = result;
            const value4 = EnsureNotNull(this)._3Cn_3EP;
            const value3 = EnsureNotNull(this)._3Cn_3EP;
            const value = EnsureNotNull(left)(value3);
            const value2 = EnsureNotNull(other).get_Value();
            if ((value | 0) === (EnsureNotNull(right)(value2) | 0)) {
              const array = CreateArray(Int32Array, 1, "System.Int32", null);
              array[0] = EnsureNotNull(other).get_Value();
              merged = array;
            } else {
              merged = Empty("System.Int32[]", $array$int32);
            }
            return EnsureNotNull(value5)(value4, merged);
          }
        }

        export function Run(x) {
          x = x | 0;
          const single2 = Single.$new(x);
          const single = Single.$new(2);
          const callback = Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          const callback2 = Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/1/int32<int32>|", "System.Func<System.Int32, System.Int32>", 2, 1);
          return Single.prototype.GroupJoin.call(single2, single, callback, callback2, Probe$Lambdas.$callback1_2 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => {
            $a[1] = AdoptArray($a[1], "System.Int32[]", $array$int32);
            return Probe$Lambdas.prototype.$lambda$Run$1_2.call($t, ...$a);
          }, "[Example]Probe/<>c::<Run>b__1_2|32/0/2/int32<int32,int32[]>|", "System.Func<System.Int32, System.Int32[], System.Int32>", 3, 2));
        }

        function $array$int32($length) {
          return CreateArray(Int32Array, $length, "System.Int32", null);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SelectMany() => Check(
        """
        sealed class Single(int n)
        {
            public int Value => n;

            public int Join(Single other, Func<int, int> left, Func<int, int> right, Func<int, int, int> result) => left(n) == right(other.Value) ? result(n, other.Value) : -1;
            public int SelectMany(Func<int, Single> get, Func<int, int, int> result) => result(n, get(n).Value);
            public int GroupJoin(Single other, Func<int, int> left, Func<int, int> right, Func<int, int[], int> result) => result(n, left(n) == right(other.Value) ? new[] { other.Value } : Array.Empty<int>());
        }

        public static int Run(int x) =>
            from a in new Single(x)from b in new Single(a + 2)select a * b;
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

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
          $lambda$Run$1_0(a) {
            return Single.$new(a + 2 | 0);
          }
          $lambda$Run$1_1(a, b) {
            return Math.imul(a, b);
          }
        }

        class Single {
          constructor() {
            RegisterType(this, ["Probe/Single", "System.Object"], Single.prototype, null);
          }
          _3Cn_3EP = 0;
          static $new(n) {
            const $o = new Single;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_Value() {
            return this._3Cn_3EP;
          }
          SelectMany(get, result) {
            const value3 = EnsureNotNull(this)._3Cn_3EP;
            const value2 = EnsureNotNull(this)._3Cn_3EP;
            const value = EnsureNotNull(EnsureNotNull(get)(value2)).get_Value();
            return EnsureNotNull(result)(value3, value);
          }
        }

        export function Run(x) {
          x = x | 0;
          const single = Single.$new(x);
          const callback = Probe$Lambdas.$callback1_0 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_0.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_0|32/0/1/[Example]Probe/Single<int32>|", "System.Func<System.Int32, Probe/Single>", 2, 1);
          return Single.prototype.SelectMany.call(single, callback, Probe$Lambdas.$callback1_1 ??= CreateDelegate(Probe$Lambdas.$singleton, ($t, ...$a) => Probe$Lambdas.prototype.$lambda$Run$1_1.call($t, ...$a), "[Example]Probe/<>c::<Run>b__1_1|32/0/2/int32<int32,int32>|", "System.Func<System.Int32, System.Int32, System.Int32>", 3, 2));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
