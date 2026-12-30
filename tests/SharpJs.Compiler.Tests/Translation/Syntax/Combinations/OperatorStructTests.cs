using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class OperatorStructTests : SyntaxTest
{
    [Fact]
    public Task AddBinary() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator +(V a, V b) => new V(a.N + b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a + b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Addition(a, b) {
            return V.$new(a.get_N() + b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          return V.op_Explicit(Clone(V.op_Addition(Clone(V.op_Implicit(x)), Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddLeft() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator +(V a, V b) => new V(a.N + b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(x + b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Addition(a, b) {
            return V.$new(a.get_N() + b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Addition(Clone(V.op_Implicit(x)), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddRight() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator +(V a, V b) => new V(a.N + b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a + 2);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Addition(a, b) {
            return V.$new(a.get_N() + b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Addition(value, Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddCompound() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator +(V a, V b) => new V(a.N + b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            var copy = a;
            a += b;
            return copy.N * 7 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Addition(a, b) {
            return V.$new(a.get_N() + b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          let v3 = Clone(v);
          v = Clone(V.op_Addition(Clone(v), Clone(v2)), v);
          return Math.imul(v3.get_N(), 7) + v.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddArray() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator +(V a, V b) => new V(a.N + b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V[] items = [a, b];
            int i = 0;
            items[i++] += b;
            return items[0].N * 7 + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Addition(a, b) {
            return V.$new(a.get_N() + b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          const array = CreateArray(null, 2, "Probe/V", () => new V);
          SetArrayElement(array, 0, v, true);
          SetArrayElement(array, 1, v2, true);
          const value3 = array;
          let total = 0;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(value3, value2, true);
          const value = Clone(reference.get());
          reference.set(V.op_Addition(value, Clone(v2)));
          return Math.imul(GetArrayElement(value3, 0, false).get_N(), 7) + total | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddClosure() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator +(V a, V b) => new V(a.N + b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            Func<V> f = () => a + b;
            a = 3;
            return (int)f();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = new V;
          b = new V;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return Clone(V.op_Addition(Clone(EnsureNotNull(this).a), Clone(EnsureNotNull(this).b)));
          }
        }

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $state = new WeakMap;
          static $fromObject($source) {
            const $result = V.$state.has($source) ? V.$copy(V.$state.get($source)) : new V;
            return $result;
          }
          static $toObject($source) {
            const $result = {};
            V.$state.set($result, V.$copy($source));
            return $result;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Addition(a, b) {
            return V.$new(a.get_N() + b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value4 = Probe$Closure1_0.$new();
          const value3 = Clone(V.op_Implicit(x));
          value4.a = Clone(value3, value4.a);
          const value2 = Clone(V.op_Implicit(2));
          value4.b = Clone(value2, value4.b);
          const callback = CreateDelegate(value4, ($t, ...$a) => V.$toObject(Clone(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a))), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/[Example]Probe/V|", "System.Func<Probe/V>", 1, 0);
          const value = Clone(V.op_Implicit(3));
          value4.a = Clone(value, value4.a);
          return V.op_Explicit(V.$fromObject(callback()));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddChain() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator +(V a, V b) => new V(a.N + b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)((a + b) + b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Addition(a, b) {
            return V.$new(a.get_N() + b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Addition(Clone(V.op_Addition(value, Clone(v))), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddNullable() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator +(V a, V b) => new V(a.N + b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V? c = x < 0 ? null : a;
            return (c + b)?.N ?? 7;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault, NullableHasValue } from "./bcl/NullableModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Addition(a, b) {
            return V.$new(a.get_N() + b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let result2 = null;
          let merged;
          let merged2;
          const v = Clone(V.op_Implicit(x));
          const value = Clone(V.op_Implicit(2));
          if (x >= 0) {
            merged = Clone(v);
          } else {
            result = null;
            merged = Clone(result);
          }
          result = Clone(merged);
          const copy = Clone(value);
          if ((result ?? null) === null) {
            result2 = null;
            merged2 = Clone(result2);
          } else {
            merged2 = Clone(V.op_Addition(Clone(NullableDefault(CreateReference(() => result, $v => {
              result = Clone($v, result);
            }), new V)), Clone(copy)));
          }
          result2 = Clone(merged2);
          const reference = CreateReference(() => result2, $v => {
            result2 = Clone($v, result2);
          });
          if (!NullableHasValue(reference)) {
            return 7;
          }
          let v2 = Clone(NullableDefault(reference, new V));
          return v2.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractBinary() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator -(V a, V b) => new V(a.N - b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a - b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Subtraction(a, b) {
            return V.$new(a.get_N() - b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          return V.op_Explicit(Clone(V.op_Subtraction(Clone(V.op_Implicit(x)), Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractLeft() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator -(V a, V b) => new V(a.N - b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(x - b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Subtraction(a, b) {
            return V.$new(a.get_N() - b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Subtraction(Clone(V.op_Implicit(x)), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractRight() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator -(V a, V b) => new V(a.N - b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a - 2);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Subtraction(a, b) {
            return V.$new(a.get_N() - b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Subtraction(value, Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractCompound() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator -(V a, V b) => new V(a.N - b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            var copy = a;
            a -= b;
            return copy.N * 7 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Subtraction(a, b) {
            return V.$new(a.get_N() - b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          let v3 = Clone(v);
          v = Clone(V.op_Subtraction(Clone(v), Clone(v2)), v);
          return Math.imul(v3.get_N(), 7) + v.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractArray() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator -(V a, V b) => new V(a.N - b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V[] items = [a, b];
            int i = 0;
            items[i++] -= b;
            return items[0].N * 7 + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Subtraction(a, b) {
            return V.$new(a.get_N() - b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          const array = CreateArray(null, 2, "Probe/V", () => new V);
          SetArrayElement(array, 0, v, true);
          SetArrayElement(array, 1, v2, true);
          const value3 = array;
          let total = 0;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(value3, value2, true);
          const value = Clone(reference.get());
          reference.set(V.op_Subtraction(value, Clone(v2)));
          return Math.imul(GetArrayElement(value3, 0, false).get_N(), 7) + total | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractClosure() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator -(V a, V b) => new V(a.N - b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            Func<V> f = () => a - b;
            a = 3;
            return (int)f();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = new V;
          b = new V;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return Clone(V.op_Subtraction(Clone(EnsureNotNull(this).a), Clone(EnsureNotNull(this).b)));
          }
        }

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $state = new WeakMap;
          static $fromObject($source) {
            const $result = V.$state.has($source) ? V.$copy(V.$state.get($source)) : new V;
            return $result;
          }
          static $toObject($source) {
            const $result = {};
            V.$state.set($result, V.$copy($source));
            return $result;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Subtraction(a, b) {
            return V.$new(a.get_N() - b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value4 = Probe$Closure1_0.$new();
          const value3 = Clone(V.op_Implicit(x));
          value4.a = Clone(value3, value4.a);
          const value2 = Clone(V.op_Implicit(2));
          value4.b = Clone(value2, value4.b);
          const callback = CreateDelegate(value4, ($t, ...$a) => V.$toObject(Clone(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a))), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/[Example]Probe/V|", "System.Func<Probe/V>", 1, 0);
          const value = Clone(V.op_Implicit(3));
          value4.a = Clone(value, value4.a);
          return V.op_Explicit(V.$fromObject(callback()));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractChain() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator -(V a, V b) => new V(a.N - b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)((a - b) - b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Subtraction(a, b) {
            return V.$new(a.get_N() - b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Subtraction(Clone(V.op_Subtraction(value, Clone(v))), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractNullable() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator -(V a, V b) => new V(a.N - b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V? c = x < 0 ? null : a;
            return (c - b)?.N ?? 7;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault, NullableHasValue } from "./bcl/NullableModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Subtraction(a, b) {
            return V.$new(a.get_N() - b.get_N() | 0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let result2 = null;
          let merged;
          let merged2;
          const v = Clone(V.op_Implicit(x));
          const value = Clone(V.op_Implicit(2));
          if (x >= 0) {
            merged = Clone(v);
          } else {
            result = null;
            merged = Clone(result);
          }
          result = Clone(merged);
          const copy = Clone(value);
          if ((result ?? null) === null) {
            result2 = null;
            merged2 = Clone(result2);
          } else {
            merged2 = Clone(V.op_Subtraction(Clone(NullableDefault(CreateReference(() => result, $v => {
              result = Clone($v, result);
            }), new V)), Clone(copy)));
          }
          result2 = Clone(merged2);
          const reference = CreateReference(() => result2, $v => {
            result2 = Clone($v, result2);
          });
          if (!NullableHasValue(reference)) {
            return 7;
          }
          let v2 = Clone(NullableDefault(reference, new V));
          return v2.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyBinary() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator *(V a, V b) => new V(a.N * b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a * b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Multiply(a, b) {
            return V.$new(Math.imul(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          return V.op_Explicit(Clone(V.op_Multiply(Clone(V.op_Implicit(x)), Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyLeft() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator *(V a, V b) => new V(a.N * b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(x * b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Multiply(a, b) {
            return V.$new(Math.imul(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Multiply(Clone(V.op_Implicit(x)), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyRight() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator *(V a, V b) => new V(a.N * b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a * 2);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Multiply(a, b) {
            return V.$new(Math.imul(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Multiply(value, Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyCompound() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator *(V a, V b) => new V(a.N * b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            var copy = a;
            a *= b;
            return copy.N * 7 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Multiply(a, b) {
            return V.$new(Math.imul(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          let v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          let v3 = Clone(v);
          v = Clone(V.op_Multiply(Clone(v), Clone(v2)), v);
          return Math.imul(v3.get_N(), 7) + v.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyArray() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator *(V a, V b) => new V(a.N * b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V[] items = [a, b];
            int i = 0;
            items[i++] *= b;
            return items[0].N * 7 + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Multiply(a, b) {
            return V.$new(Math.imul(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          const array = CreateArray(null, 2, "Probe/V", () => new V);
          SetArrayElement(array, 0, v, true);
          SetArrayElement(array, 1, v2, true);
          const value3 = array;
          let total = 0;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(value3, value2, true);
          const value = Clone(reference.get());
          reference.set(V.op_Multiply(value, Clone(v2)));
          return Math.imul(GetArrayElement(value3, 0, false).get_N(), 7) + total | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyClosure() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator *(V a, V b) => new V(a.N * b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            Func<V> f = () => a * b;
            a = 3;
            return (int)f();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = new V;
          b = new V;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return Clone(V.op_Multiply(Clone(EnsureNotNull(this).a), Clone(EnsureNotNull(this).b)));
          }
        }

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $state = new WeakMap;
          static $fromObject($source) {
            const $result = V.$state.has($source) ? V.$copy(V.$state.get($source)) : new V;
            return $result;
          }
          static $toObject($source) {
            const $result = {};
            V.$state.set($result, V.$copy($source));
            return $result;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Multiply(a, b) {
            return V.$new(Math.imul(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value4 = Probe$Closure1_0.$new();
          const value3 = Clone(V.op_Implicit(x));
          value4.a = Clone(value3, value4.a);
          const value2 = Clone(V.op_Implicit(2));
          value4.b = Clone(value2, value4.b);
          const callback = CreateDelegate(value4, ($t, ...$a) => V.$toObject(Clone(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a))), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/[Example]Probe/V|", "System.Func<Probe/V>", 1, 0);
          const value = Clone(V.op_Implicit(3));
          value4.a = Clone(value, value4.a);
          return V.op_Explicit(V.$fromObject(callback()));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyChain() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator *(V a, V b) => new V(a.N * b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)((a * b) * b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Multiply(a, b) {
            return V.$new(Math.imul(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Multiply(Clone(V.op_Multiply(value, Clone(v))), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyNullable() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator *(V a, V b) => new V(a.N * b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V? c = x < 0 ? null : a;
            return (c * b)?.N ?? 7;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault, NullableHasValue } from "./bcl/NullableModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Multiply(a, b) {
            return V.$new(Math.imul(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let result2 = null;
          let merged;
          let merged2;
          const v = Clone(V.op_Implicit(x));
          const value = Clone(V.op_Implicit(2));
          if (x >= 0) {
            merged = Clone(v);
          } else {
            result = null;
            merged = Clone(result);
          }
          result = Clone(merged);
          const copy = Clone(value);
          if ((result ?? null) === null) {
            result2 = null;
            merged2 = Clone(result2);
          } else {
            merged2 = Clone(V.op_Multiply(Clone(NullableDefault(CreateReference(() => result, $v => {
              result = Clone($v, result);
            }), new V)), Clone(copy)));
          }
          result2 = Clone(merged2);
          const reference = CreateReference(() => result2, $v => {
            result2 = Clone($v, result2);
          });
          if (!NullableHasValue(reference)) {
            return 7;
          }
          let v2 = Clone(NullableDefault(reference, new V));
          return v2.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideBinary() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator /(V a, V b) => new V(a.N / b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a / b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Division(a, b) {
            return V.$new(DivideInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          return V.op_Explicit(Clone(V.op_Division(Clone(V.op_Implicit(x)), Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideLeft() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator /(V a, V b) => new V(a.N / b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(x / b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Division(a, b) {
            return V.$new(DivideInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Division(Clone(V.op_Implicit(x)), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideRight() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator /(V a, V b) => new V(a.N / b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a / 2);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Division(a, b) {
            return V.$new(DivideInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Division(value, Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideCompound() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator /(V a, V b) => new V(a.N / b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            var copy = a;
            a /= b;
            return copy.N * 7 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Division(a, b) {
            return V.$new(DivideInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          let v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          let v3 = Clone(v);
          v = Clone(V.op_Division(Clone(v), Clone(v2)), v);
          return Math.imul(v3.get_N(), 7) + v.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideArray() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator /(V a, V b) => new V(a.N / b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V[] items = [a, b];
            int i = 0;
            items[i++] /= b;
            return items[0].N * 7 + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Division(a, b) {
            return V.$new(DivideInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          const array = CreateArray(null, 2, "Probe/V", () => new V);
          SetArrayElement(array, 0, v, true);
          SetArrayElement(array, 1, v2, true);
          const value3 = array;
          let total = 0;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(value3, value2, true);
          const value = Clone(reference.get());
          reference.set(V.op_Division(value, Clone(v2)));
          return Math.imul(GetArrayElement(value3, 0, false).get_N(), 7) + total | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideClosure() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator /(V a, V b) => new V(a.N / b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            Func<V> f = () => a / b;
            a = 3;
            return (int)f();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = new V;
          b = new V;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return Clone(V.op_Division(Clone(EnsureNotNull(this).a), Clone(EnsureNotNull(this).b)));
          }
        }

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $state = new WeakMap;
          static $fromObject($source) {
            const $result = V.$state.has($source) ? V.$copy(V.$state.get($source)) : new V;
            return $result;
          }
          static $toObject($source) {
            const $result = {};
            V.$state.set($result, V.$copy($source));
            return $result;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Division(a, b) {
            return V.$new(DivideInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value4 = Probe$Closure1_0.$new();
          const value3 = Clone(V.op_Implicit(x));
          value4.a = Clone(value3, value4.a);
          const value2 = Clone(V.op_Implicit(2));
          value4.b = Clone(value2, value4.b);
          const callback = CreateDelegate(value4, ($t, ...$a) => V.$toObject(Clone(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a))), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/[Example]Probe/V|", "System.Func<Probe/V>", 1, 0);
          const value = Clone(V.op_Implicit(3));
          value4.a = Clone(value, value4.a);
          return V.op_Explicit(V.$fromObject(callback()));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideChain() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator /(V a, V b) => new V(a.N / b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)((a / b) / b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Division(a, b) {
            return V.$new(DivideInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Division(Clone(V.op_Division(value, Clone(v))), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideNullable() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator /(V a, V b) => new V(a.N / b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V? c = x < 0 ? null : a;
            return (c / b)?.N ?? 7;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault, NullableHasValue } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Division(a, b) {
            return V.$new(DivideInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let result2 = null;
          let merged;
          let merged2;
          const v = Clone(V.op_Implicit(x));
          const value = Clone(V.op_Implicit(2));
          if (x >= 0) {
            merged = Clone(v);
          } else {
            result = null;
            merged = Clone(result);
          }
          result = Clone(merged);
          const copy = Clone(value);
          if ((result ?? null) === null) {
            result2 = null;
            merged2 = Clone(result2);
          } else {
            merged2 = Clone(V.op_Division(Clone(NullableDefault(CreateReference(() => result, $v => {
              result = Clone($v, result);
            }), new V)), Clone(copy)));
          }
          result2 = Clone(merged2);
          const reference = CreateReference(() => result2, $v => {
            result2 = Clone($v, result2);
          });
          if (!NullableHasValue(reference)) {
            return 7;
          }
          let v2 = Clone(NullableDefault(reference, new V));
          return v2.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderBinary() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator %(V a, V b) => new V(a.N % b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a % b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Modulus(a, b) {
            return V.$new(RemainderInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          return V.op_Explicit(Clone(V.op_Modulus(Clone(V.op_Implicit(x)), Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderLeft() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator %(V a, V b) => new V(a.N % b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(x % b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Modulus(a, b) {
            return V.$new(RemainderInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Modulus(Clone(V.op_Implicit(x)), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderRight() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator %(V a, V b) => new V(a.N % b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a % 2);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Modulus(a, b) {
            return V.$new(RemainderInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Modulus(value, Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderCompound() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator %(V a, V b) => new V(a.N % b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            var copy = a;
            a %= b;
            return copy.N * 7 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Modulus(a, b) {
            return V.$new(RemainderInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          let v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          let v3 = Clone(v);
          v = Clone(V.op_Modulus(Clone(v), Clone(v2)), v);
          return Math.imul(v3.get_N(), 7) + v.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderArray() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator %(V a, V b) => new V(a.N % b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V[] items = [a, b];
            int i = 0;
            items[i++] %= b;
            return items[0].N * 7 + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Modulus(a, b) {
            return V.$new(RemainderInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          const array = CreateArray(null, 2, "Probe/V", () => new V);
          SetArrayElement(array, 0, v, true);
          SetArrayElement(array, 1, v2, true);
          const value3 = array;
          let total = 0;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(value3, value2, true);
          const value = Clone(reference.get());
          reference.set(V.op_Modulus(value, Clone(v2)));
          return Math.imul(GetArrayElement(value3, 0, false).get_N(), 7) + total | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderClosure() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator %(V a, V b) => new V(a.N % b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            Func<V> f = () => a % b;
            a = 3;
            return (int)f();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = new V;
          b = new V;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return Clone(V.op_Modulus(Clone(EnsureNotNull(this).a), Clone(EnsureNotNull(this).b)));
          }
        }

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $state = new WeakMap;
          static $fromObject($source) {
            const $result = V.$state.has($source) ? V.$copy(V.$state.get($source)) : new V;
            return $result;
          }
          static $toObject($source) {
            const $result = {};
            V.$state.set($result, V.$copy($source));
            return $result;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Modulus(a, b) {
            return V.$new(RemainderInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value4 = Probe$Closure1_0.$new();
          const value3 = Clone(V.op_Implicit(x));
          value4.a = Clone(value3, value4.a);
          const value2 = Clone(V.op_Implicit(2));
          value4.b = Clone(value2, value4.b);
          const callback = CreateDelegate(value4, ($t, ...$a) => V.$toObject(Clone(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a))), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/[Example]Probe/V|", "System.Func<Probe/V>", 1, 0);
          const value = Clone(V.op_Implicit(3));
          value4.a = Clone(value, value4.a);
          return V.op_Explicit(V.$fromObject(callback()));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderChain() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator %(V a, V b) => new V(a.N % b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)((a % b) % b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_Modulus(a, b) {
            return V.$new(RemainderInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_Modulus(Clone(V.op_Modulus(value, Clone(v))), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderNullable() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator %(V a, V b) => new V(a.N % b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V? c = x < 0 ? null : a;
            return (c % b)?.N ?? 7;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault, NullableHasValue } from "./bcl/NullableModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Modulus(a, b) {
            return V.$new(RemainderInt32(a.get_N(), b.get_N()));
          }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let result2 = null;
          let merged;
          let merged2;
          const v = Clone(V.op_Implicit(x));
          const value = Clone(V.op_Implicit(2));
          if (x >= 0) {
            merged = Clone(v);
          } else {
            result = null;
            merged = Clone(result);
          }
          result = Clone(merged);
          const copy = Clone(value);
          if ((result ?? null) === null) {
            result2 = null;
            merged2 = Clone(result2);
          } else {
            merged2 = Clone(V.op_Modulus(Clone(NullableDefault(CreateReference(() => result, $v => {
              result = Clone($v, result);
            }), new V)), Clone(copy)));
          }
          result2 = Clone(merged2);
          const reference = CreateReference(() => result2, $v => {
            result2 = Clone($v, result2);
          });
          if (!NullableHasValue(reference)) {
            return 7;
          }
          let v2 = Clone(NullableDefault(reference, new V));
          return v2.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndBinary() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator &(V a, V b) => new V(a.N & b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a & b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_BitwiseAnd(a, b) {
            return V.$new(a.get_N() & b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          return V.op_Explicit(Clone(V.op_BitwiseAnd(Clone(V.op_Implicit(x)), Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndLeft() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator &(V a, V b) => new V(a.N & b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(x & b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_BitwiseAnd(a, b) {
            return V.$new(a.get_N() & b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_BitwiseAnd(Clone(V.op_Implicit(x)), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndRight() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator &(V a, V b) => new V(a.N & b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a & 2);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_BitwiseAnd(a, b) {
            return V.$new(a.get_N() & b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_BitwiseAnd(value, Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndCompound() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator &(V a, V b) => new V(a.N & b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            var copy = a;
            a &= b;
            return copy.N * 7 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_BitwiseAnd(a, b) {
            return V.$new(a.get_N() & b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          let v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          let v3 = Clone(v);
          v = Clone(V.op_BitwiseAnd(Clone(v), Clone(v2)), v);
          return Math.imul(v3.get_N(), 7) + v.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndArray() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator &(V a, V b) => new V(a.N & b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V[] items = [a, b];
            int i = 0;
            items[i++] &= b;
            return items[0].N * 7 + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_BitwiseAnd(a, b) {
            return V.$new(a.get_N() & b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          const array = CreateArray(null, 2, "Probe/V", () => new V);
          SetArrayElement(array, 0, v, true);
          SetArrayElement(array, 1, v2, true);
          const value3 = array;
          let total = 0;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(value3, value2, true);
          const value = Clone(reference.get());
          reference.set(V.op_BitwiseAnd(value, Clone(v2)));
          return Math.imul(GetArrayElement(value3, 0, false).get_N(), 7) + total | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndClosure() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator &(V a, V b) => new V(a.N & b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            Func<V> f = () => a & b;
            a = 3;
            return (int)f();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = new V;
          b = new V;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return Clone(V.op_BitwiseAnd(Clone(EnsureNotNull(this).a), Clone(EnsureNotNull(this).b)));
          }
        }

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $state = new WeakMap;
          static $fromObject($source) {
            const $result = V.$state.has($source) ? V.$copy(V.$state.get($source)) : new V;
            return $result;
          }
          static $toObject($source) {
            const $result = {};
            V.$state.set($result, V.$copy($source));
            return $result;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_BitwiseAnd(a, b) {
            return V.$new(a.get_N() & b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const value4 = Probe$Closure1_0.$new();
          const value3 = Clone(V.op_Implicit(x));
          value4.a = Clone(value3, value4.a);
          const value2 = Clone(V.op_Implicit(2));
          value4.b = Clone(value2, value4.b);
          const callback = CreateDelegate(value4, ($t, ...$a) => V.$toObject(Clone(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a))), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/[Example]Probe/V|", "System.Func<Probe/V>", 1, 0);
          const value = Clone(V.op_Implicit(3));
          value4.a = Clone(value, value4.a);
          return V.op_Explicit(V.$fromObject(callback()));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndChain() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator &(V a, V b) => new V(a.N & b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)((a & b) & b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_BitwiseAnd(a, b) {
            return V.$new(a.get_N() & b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_BitwiseAnd(Clone(V.op_BitwiseAnd(value, Clone(v))), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndNullable() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator &(V a, V b) => new V(a.N & b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V? c = x < 0 ? null : a;
            return (c & b)?.N ?? 7;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault, NullableHasValue } from "./bcl/NullableModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_BitwiseAnd(a, b) {
            return V.$new(a.get_N() & b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let result2 = null;
          let merged;
          let merged2;
          const v = Clone(V.op_Implicit(x));
          const value = Clone(V.op_Implicit(2));
          if (x >= 0) {
            merged = Clone(v);
          } else {
            result = null;
            merged = Clone(result);
          }
          result = Clone(merged);
          const copy = Clone(value);
          if ((result ?? null) === null) {
            result2 = null;
            merged2 = Clone(result2);
          } else {
            merged2 = Clone(V.op_BitwiseAnd(Clone(NullableDefault(CreateReference(() => result, $v => {
              result = Clone($v, result);
            }), new V)), Clone(copy)));
          }
          result2 = Clone(merged2);
          const reference = CreateReference(() => result2, $v => {
            result2 = Clone($v, result2);
          });
          if (!NullableHasValue(reference)) {
            return 7;
          }
          let v2 = Clone(NullableDefault(reference, new V));
          return v2.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrBinary() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator |(V a, V b) => new V(a.N | b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a | b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_BitwiseOr(a, b) {
            return V.$new(a.get_N() | b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          return V.op_Explicit(Clone(V.op_BitwiseOr(Clone(V.op_Implicit(x)), Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrLeft() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator |(V a, V b) => new V(a.N | b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(x | b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_BitwiseOr(a, b) {
            return V.$new(a.get_N() | b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_BitwiseOr(Clone(V.op_Implicit(x)), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrRight() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator |(V a, V b) => new V(a.N | b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a | 2);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_BitwiseOr(a, b) {
            return V.$new(a.get_N() | b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_BitwiseOr(value, Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrCompound() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator |(V a, V b) => new V(a.N | b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            var copy = a;
            a |= b;
            return copy.N * 7 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_BitwiseOr(a, b) {
            return V.$new(a.get_N() | b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          let v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          let v3 = Clone(v);
          v = Clone(V.op_BitwiseOr(Clone(v), Clone(v2)), v);
          return Math.imul(v3.get_N(), 7) + v.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrArray() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator |(V a, V b) => new V(a.N | b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V[] items = [a, b];
            int i = 0;
            items[i++] |= b;
            return items[0].N * 7 + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_BitwiseOr(a, b) {
            return V.$new(a.get_N() | b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          const array = CreateArray(null, 2, "Probe/V", () => new V);
          SetArrayElement(array, 0, v, true);
          SetArrayElement(array, 1, v2, true);
          const value3 = array;
          let total = 0;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(value3, value2, true);
          const value = Clone(reference.get());
          reference.set(V.op_BitwiseOr(value, Clone(v2)));
          return Math.imul(GetArrayElement(value3, 0, false).get_N(), 7) + total | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrClosure() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator |(V a, V b) => new V(a.N | b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            Func<V> f = () => a | b;
            a = 3;
            return (int)f();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = new V;
          b = new V;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return Clone(V.op_BitwiseOr(Clone(EnsureNotNull(this).a), Clone(EnsureNotNull(this).b)));
          }
        }

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $state = new WeakMap;
          static $fromObject($source) {
            const $result = V.$state.has($source) ? V.$copy(V.$state.get($source)) : new V;
            return $result;
          }
          static $toObject($source) {
            const $result = {};
            V.$state.set($result, V.$copy($source));
            return $result;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_BitwiseOr(a, b) {
            return V.$new(a.get_N() | b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const value4 = Probe$Closure1_0.$new();
          const value3 = Clone(V.op_Implicit(x));
          value4.a = Clone(value3, value4.a);
          const value2 = Clone(V.op_Implicit(2));
          value4.b = Clone(value2, value4.b);
          const callback = CreateDelegate(value4, ($t, ...$a) => V.$toObject(Clone(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a))), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/[Example]Probe/V|", "System.Func<Probe/V>", 1, 0);
          const value = Clone(V.op_Implicit(3));
          value4.a = Clone(value, value4.a);
          return V.op_Explicit(V.$fromObject(callback()));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrChain() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator |(V a, V b) => new V(a.N | b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)((a | b) | b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_BitwiseOr(a, b) {
            return V.$new(a.get_N() | b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_BitwiseOr(Clone(V.op_BitwiseOr(value, Clone(v))), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrNullable() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator |(V a, V b) => new V(a.N | b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V? c = x < 0 ? null : a;
            return (c | b)?.N ?? 7;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault, NullableHasValue } from "./bcl/NullableModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_BitwiseOr(a, b) {
            return V.$new(a.get_N() | b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let result2 = null;
          let merged;
          let merged2;
          const v = Clone(V.op_Implicit(x));
          const value = Clone(V.op_Implicit(2));
          if (x >= 0) {
            merged = Clone(v);
          } else {
            result = null;
            merged = Clone(result);
          }
          result = Clone(merged);
          const copy = Clone(value);
          if ((result ?? null) === null) {
            result2 = null;
            merged2 = Clone(result2);
          } else {
            merged2 = Clone(V.op_BitwiseOr(Clone(NullableDefault(CreateReference(() => result, $v => {
              result = Clone($v, result);
            }), new V)), Clone(copy)));
          }
          result2 = Clone(merged2);
          const reference = CreateReference(() => result2, $v => {
            result2 = Clone($v, result2);
          });
          if (!NullableHasValue(reference)) {
            return 7;
          }
          let v2 = Clone(NullableDefault(reference, new V));
          return v2.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorBinary() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator ^(V a, V b) => new V(a.N ^ b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a ^ b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_ExclusiveOr(a, b) {
            return V.$new(a.get_N() ^ b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          return V.op_Explicit(Clone(V.op_ExclusiveOr(Clone(V.op_Implicit(x)), Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorLeft() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator ^(V a, V b) => new V(a.N ^ b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(x ^ b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_ExclusiveOr(a, b) {
            return V.$new(a.get_N() ^ b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_ExclusiveOr(Clone(V.op_Implicit(x)), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorRight() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator ^(V a, V b) => new V(a.N ^ b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)(a ^ 2);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_ExclusiveOr(a, b) {
            return V.$new(a.get_N() ^ b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_ExclusiveOr(value, Clone(V.op_Implicit(2)))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorCompound() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator ^(V a, V b) => new V(a.N ^ b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            var copy = a;
            a ^= b;
            return copy.N * 7 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_ExclusiveOr(a, b) {
            return V.$new(a.get_N() ^ b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          let v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          let v3 = Clone(v);
          v = Clone(V.op_ExclusiveOr(Clone(v), Clone(v2)), v);
          return Math.imul(v3.get_N(), 7) + v.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorArray() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator ^(V a, V b) => new V(a.N ^ b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V[] items = [a, b];
            int i = 0;
            items[i++] ^= b;
            return items[0].N * 7 + i;
        }
        """,
        """
        import { CreateArray, GetArrayElement, GetArrayElementReference, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_ExclusiveOr(a, b) {
            return V.$new(a.get_N() ^ b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const v = Clone(V.op_Implicit(x));
          const v2 = Clone(V.op_Implicit(2));
          const array = CreateArray(null, 2, "Probe/V", () => new V);
          SetArrayElement(array, 0, v, true);
          SetArrayElement(array, 1, v2, true);
          const value3 = array;
          let total = 0;
          const value2 = total;
          total = value2 + 1 | 0;
          const reference = GetArrayElementReference(value3, value2, true);
          const value = Clone(reference.get());
          reference.set(V.op_ExclusiveOr(value, Clone(v2)));
          return Math.imul(GetArrayElement(value3, 0, false).get_N(), 7) + total | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorClosure() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator ^(V a, V b) => new V(a.N ^ b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            Func<V> f = () => a ^ b;
            a = 3;
            return (int)f();
        }
        """,
        """
        import { CreateDelegate } from "./bcl/DelegateModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.Object"], Probe$Closure1_0.prototype, null);
          }
          a = new V;
          b = new V;
          static $new() {
            const $o = new Probe$Closure1_0;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $lambda$Run$0() {
            return Clone(V.op_ExclusiveOr(Clone(EnsureNotNull(this).a), Clone(EnsureNotNull(this).b)));
          }
        }

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $state = new WeakMap;
          static $fromObject($source) {
            const $result = V.$state.has($source) ? V.$copy(V.$state.get($source)) : new V;
            return $result;
          }
          static $toObject($source) {
            const $result = {};
            V.$state.set($result, V.$copy($source));
            return $result;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_ExclusiveOr(a, b) {
            return V.$new(a.get_N() ^ b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const value4 = Probe$Closure1_0.$new();
          const value3 = Clone(V.op_Implicit(x));
          value4.a = Clone(value3, value4.a);
          const value2 = Clone(V.op_Implicit(2));
          value4.b = Clone(value2, value4.b);
          const callback = CreateDelegate(value4, ($t, ...$a) => V.$toObject(Clone(Probe$Closure1_0.prototype.$lambda$Run$0.call($t, ...$a))), "[Example]Probe/<>c__DisplayClass1_0::<Run>b__0|32/0/0/[Example]Probe/V|", "System.Func<Probe/V>", 1, 0);
          const value = Clone(V.op_Implicit(3));
          value4.a = Clone(value, value4.a);
          return V.op_Explicit(V.$fromObject(callback()));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorChain() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator ^(V a, V b) => new V(a.N ^ b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            return (int)((a ^ b) ^ b);
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_Explicit(v) {
            return v.get_N();
          }
          static op_ExclusiveOr(a, b) {
            return V.$new(a.get_N() ^ b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          const value = Clone(V.op_Implicit(x));
          const v = Clone(V.op_Implicit(2));
          return V.op_Explicit(Clone(V.op_ExclusiveOr(Clone(V.op_ExclusiveOr(value, Clone(v))), Clone(v))));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorNullable() => Check(
        """
        readonly struct V(int n)
        {
            public int N => n;

            public static implicit operator V(int v) => new V(v);
            public static explicit operator int (V v) => v.N;
            public static V operator ^(V a, V b) => new V(a.N ^ b.N);
        }

        public static int Run(int x)
        {
            V a = x;
            V b = 2;
            V? c = x < 0 ? null : a;
            return (c ^ b)?.N ?? 7;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { NullableDefault, NullableHasValue } from "./bcl/NullableModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class V {
          constructor() {
            RegisterType(this, ["Probe/V", "System.ValueType", "System.Object"], V.prototype, V.$copy);
          }
          _3Cn_3EP = 0;
          static $copy($source, $c) {
            $c ??= new V;
            $c._3Cn_3EP = $source._3Cn_3EP;
            return $c;
          }
          static $new(n) {
            const $o = new V;
            $o.$ctor(n);
            return $o;
          }
          $ctor(n) {
            this._3Cn_3EP = n | 0;
          }
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return V.$new(v);
          }
          static op_ExclusiveOr(a, b) {
            return V.$new(a.get_N() ^ b.get_N());
          }
        }

        export function Run(x) {
          x = x | 0;
          let result = null;
          let result2 = null;
          let merged;
          let merged2;
          const v = Clone(V.op_Implicit(x));
          const value = Clone(V.op_Implicit(2));
          if (x >= 0) {
            merged = Clone(v);
          } else {
            result = null;
            merged = Clone(result);
          }
          result = Clone(merged);
          const copy = Clone(value);
          if ((result ?? null) === null) {
            result2 = null;
            merged2 = Clone(result2);
          } else {
            merged2 = Clone(V.op_ExclusiveOr(Clone(NullableDefault(CreateReference(() => result, $v => {
              result = Clone($v, result);
            }), new V)), Clone(copy)));
          }
          result2 = Clone(merged2);
          const reference = CreateReference(() => result2, $v => {
            result2 = Clone($v, result2);
          });
          if (!NullableHasValue(reference)) {
            return 7;
          }
          let v2 = Clone(NullableDefault(reference, new V));
          return v2.get_N();
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
