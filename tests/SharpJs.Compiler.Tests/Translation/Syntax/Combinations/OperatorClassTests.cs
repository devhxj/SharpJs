using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class OperatorClassTests : SyntaxTest
{
    [Fact]
    public Task AddBinary() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Addition(a, b) {
            return new V(EnsureNotNull(a).get_N() + EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          return V.op_Explicit(V.op_Addition(V.op_Implicit(x), V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddLeft() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Addition(a, b) {
            return new V(EnsureNotNull(a).get_N() + EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_Addition(V.op_Implicit(x), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddRight() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Addition(a, b) {
            return new V(EnsureNotNull(a).get_N() + EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          V.op_Implicit(2);
          return V.op_Explicit(V.op_Addition(value, V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddCompound() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Addition(a, b) {
            return new V(EnsureNotNull(a).get_N() + EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Addition(value, V.op_Implicit(2));
          return EnsureNotNull(value).get_N() * 7 + EnsureNotNull(value2).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddArray() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Addition(a, b) {
            return new V(EnsureNotNull(a).get_N() + EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const array = CreateArray(null, 2, "Probe/V", null);
          SetArrayElement(array, 0, value, false);
          SetArrayElement(array, 1, value2, false);
          const reference = GetArrayElementReference(array, 0, false, "Probe/V");
          const value3 = reference.get();
          reference.set(V.op_Addition(value3, value2));
          return EnsureNotNull(GetArrayElement(array, 0, false)).get_N() * 7 + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddClosure() => Check(
        """
        sealed class V(int n)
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
            a = x + 3;
            return (int)f();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          a = null;
          b = null;
          $lambda$Run$0() {
            return V.op_Addition(this.a, this.b);
          }
        }

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Addition(a, b) {
            return new V(EnsureNotNull(a).get_N() + EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure1_0;
          const value3 = V.op_Implicit(x);
          value4.a = value3;
          const value2 = V.op_Implicit(2);
          value4.b = value2;
          const value = V.op_Implicit(x + 3 | 0);
          value4.a = value;
          return V.op_Explicit(value4.$lambda$Run$0());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddChain() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Addition(a, b) {
            return new V(EnsureNotNull(a).get_N() + EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_Addition(V.op_Addition(value2, value), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AddNullable() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return EnsureNotNull(this)._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Addition(a, b) {
            return new V(EnsureNotNull(a).get_N() + EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const result = x >= 0 ? value : null;
          return V.op_Addition(result, value2)?.get_N() ?? 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractBinary() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Subtraction(a, b) {
            return new V(EnsureNotNull(a).get_N() - EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          return V.op_Explicit(V.op_Subtraction(V.op_Implicit(x), V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractLeft() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Subtraction(a, b) {
            return new V(EnsureNotNull(a).get_N() - EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_Subtraction(V.op_Implicit(x), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractRight() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Subtraction(a, b) {
            return new V(EnsureNotNull(a).get_N() - EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          V.op_Implicit(2);
          return V.op_Explicit(V.op_Subtraction(value, V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractCompound() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Subtraction(a, b) {
            return new V(EnsureNotNull(a).get_N() - EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Subtraction(value, V.op_Implicit(2));
          return EnsureNotNull(value).get_N() * 7 + EnsureNotNull(value2).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractArray() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Subtraction(a, b) {
            return new V(EnsureNotNull(a).get_N() - EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const array = CreateArray(null, 2, "Probe/V", null);
          SetArrayElement(array, 0, value, false);
          SetArrayElement(array, 1, value2, false);
          const reference = GetArrayElementReference(array, 0, false, "Probe/V");
          const value3 = reference.get();
          reference.set(V.op_Subtraction(value3, value2));
          return EnsureNotNull(GetArrayElement(array, 0, false)).get_N() * 7 + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractClosure() => Check(
        """
        sealed class V(int n)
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
            a = x + 3;
            return (int)f();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          a = null;
          b = null;
          $lambda$Run$0() {
            return V.op_Subtraction(this.a, this.b);
          }
        }

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Subtraction(a, b) {
            return new V(EnsureNotNull(a).get_N() - EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure1_0;
          const value3 = V.op_Implicit(x);
          value4.a = value3;
          const value2 = V.op_Implicit(2);
          value4.b = value2;
          const value = V.op_Implicit(x + 3 | 0);
          value4.a = value;
          return V.op_Explicit(value4.$lambda$Run$0());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractChain() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Subtraction(a, b) {
            return new V(EnsureNotNull(a).get_N() - EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_Subtraction(V.op_Subtraction(value2, value), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SubtractNullable() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return EnsureNotNull(this)._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Subtraction(a, b) {
            return new V(EnsureNotNull(a).get_N() - EnsureNotNull(b).get_N() | 0);
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const result = x >= 0 ? value : null;
          return V.op_Subtraction(result, value2)?.get_N() ?? 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyBinary() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Multiply(a, b) {
            return new V(Math.imul(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          return V.op_Explicit(V.op_Multiply(V.op_Implicit(x), V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyLeft() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Multiply(a, b) {
            return new V(Math.imul(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_Multiply(V.op_Implicit(x), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyRight() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Multiply(a, b) {
            return new V(Math.imul(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          V.op_Implicit(2);
          return V.op_Explicit(V.op_Multiply(value, V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyCompound() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Multiply(a, b) {
            return new V(Math.imul(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Multiply(value, V.op_Implicit(2));
          return EnsureNotNull(value).get_N() * 7 + EnsureNotNull(value2).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyArray() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Multiply(a, b) {
            return new V(Math.imul(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const array = CreateArray(null, 2, "Probe/V", null);
          SetArrayElement(array, 0, value, false);
          SetArrayElement(array, 1, value2, false);
          const reference = GetArrayElementReference(array, 0, false, "Probe/V");
          const value3 = reference.get();
          reference.set(V.op_Multiply(value3, value2));
          return EnsureNotNull(GetArrayElement(array, 0, false)).get_N() * 7 + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyClosure() => Check(
        """
        sealed class V(int n)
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
            a = x + 3;
            return (int)f();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          a = null;
          b = null;
          $lambda$Run$0() {
            return V.op_Multiply(this.a, this.b);
          }
        }

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Multiply(a, b) {
            return new V(Math.imul(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure1_0;
          const value3 = V.op_Implicit(x);
          value4.a = value3;
          const value2 = V.op_Implicit(2);
          value4.b = value2;
          const value = V.op_Implicit(x + 3 | 0);
          value4.a = value;
          return V.op_Explicit(value4.$lambda$Run$0());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyChain() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Multiply(a, b) {
            return new V(Math.imul(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_Multiply(V.op_Multiply(value2, value), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MultiplyNullable() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return EnsureNotNull(this)._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Multiply(a, b) {
            return new V(Math.imul(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const result = x >= 0 ? value : null;
          return V.op_Multiply(result, value2)?.get_N() ?? 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideBinary() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Division(a, b) {
            return new V(DivideInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          return V.op_Explicit(V.op_Division(V.op_Implicit(x), V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideLeft() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Division(a, b) {
            return new V(DivideInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_Division(V.op_Implicit(x), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideRight() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Division(a, b) {
            return new V(DivideInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          V.op_Implicit(2);
          return V.op_Explicit(V.op_Division(value, V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideCompound() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Division(a, b) {
            return new V(DivideInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Division(value, V.op_Implicit(2));
          return EnsureNotNull(value).get_N() * 7 + EnsureNotNull(value2).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideArray() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Division(a, b) {
            return new V(DivideInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const array = CreateArray(null, 2, "Probe/V", null);
          SetArrayElement(array, 0, value, false);
          SetArrayElement(array, 1, value2, false);
          const reference = GetArrayElementReference(array, 0, false, "Probe/V");
          const value3 = reference.get();
          reference.set(V.op_Division(value3, value2));
          return EnsureNotNull(GetArrayElement(array, 0, false)).get_N() * 7 + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideClosure() => Check(
        """
        sealed class V(int n)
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
            a = x + 3;
            return (int)f();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          a = null;
          b = null;
          $lambda$Run$0() {
            return V.op_Division(this.a, this.b);
          }
        }

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Division(a, b) {
            return new V(DivideInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure1_0;
          const value3 = V.op_Implicit(x);
          value4.a = value3;
          const value2 = V.op_Implicit(2);
          value4.b = value2;
          const value = V.op_Implicit(x + 3 | 0);
          value4.a = value;
          return V.op_Explicit(value4.$lambda$Run$0());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideChain() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Division(a, b) {
            return new V(DivideInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_Division(V.op_Division(value2, value), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DivideNullable() => Check(
        """
        sealed class V(int n)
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
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return EnsureNotNull(this)._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Division(a, b) {
            return new V(DivideInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const result = x >= 0 ? value : null;
          return V.op_Division(result, value2)?.get_N() ?? 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderBinary() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Modulus(a, b) {
            return new V(RemainderInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          return V.op_Explicit(V.op_Modulus(V.op_Implicit(x), V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderLeft() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Modulus(a, b) {
            return new V(RemainderInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_Modulus(V.op_Implicit(x), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderRight() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Modulus(a, b) {
            return new V(RemainderInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          V.op_Implicit(2);
          return V.op_Explicit(V.op_Modulus(value, V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderCompound() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Modulus(a, b) {
            return new V(RemainderInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Modulus(value, V.op_Implicit(2));
          return EnsureNotNull(value).get_N() * 7 + EnsureNotNull(value2).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderArray() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Modulus(a, b) {
            return new V(RemainderInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const array = CreateArray(null, 2, "Probe/V", null);
          SetArrayElement(array, 0, value, false);
          SetArrayElement(array, 1, value2, false);
          const reference = GetArrayElementReference(array, 0, false, "Probe/V");
          const value3 = reference.get();
          reference.set(V.op_Modulus(value3, value2));
          return EnsureNotNull(GetArrayElement(array, 0, false)).get_N() * 7 + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderClosure() => Check(
        """
        sealed class V(int n)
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
            a = x + 3;
            return (int)f();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          a = null;
          b = null;
          $lambda$Run$0() {
            return V.op_Modulus(this.a, this.b);
          }
        }

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Modulus(a, b) {
            return new V(RemainderInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure1_0;
          const value3 = V.op_Implicit(x);
          value4.a = value3;
          const value2 = V.op_Implicit(2);
          value4.b = value2;
          const value = V.op_Implicit(x + 3 | 0);
          value4.a = value;
          return V.op_Explicit(value4.$lambda$Run$0());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderChain() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_Modulus(a, b) {
            return new V(RemainderInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_Modulus(V.op_Modulus(value2, value), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RemainderNullable() => Check(
        """
        sealed class V(int n)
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
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return EnsureNotNull(this)._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Modulus(a, b) {
            return new V(RemainderInt32(EnsureNotNull(a).get_N(), EnsureNotNull(b).get_N()));
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const result = x >= 0 ? value : null;
          return V.op_Modulus(result, value2)?.get_N() ?? 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndBinary() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_BitwiseAnd(a, b) {
            return new V(EnsureNotNull(a).get_N() & EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          return V.op_Explicit(V.op_BitwiseAnd(V.op_Implicit(x), V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndLeft() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_BitwiseAnd(a, b) {
            return new V(EnsureNotNull(a).get_N() & EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_BitwiseAnd(V.op_Implicit(x), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndRight() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_BitwiseAnd(a, b) {
            return new V(EnsureNotNull(a).get_N() & EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          V.op_Implicit(2);
          return V.op_Explicit(V.op_BitwiseAnd(value, V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndCompound() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_BitwiseAnd(a, b) {
            return new V(EnsureNotNull(a).get_N() & EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_BitwiseAnd(value, V.op_Implicit(2));
          return EnsureNotNull(value).get_N() * 7 + EnsureNotNull(value2).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndArray() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_BitwiseAnd(a, b) {
            return new V(EnsureNotNull(a).get_N() & EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const array = CreateArray(null, 2, "Probe/V", null);
          SetArrayElement(array, 0, value, false);
          SetArrayElement(array, 1, value2, false);
          const reference = GetArrayElementReference(array, 0, false, "Probe/V");
          const value3 = reference.get();
          reference.set(V.op_BitwiseAnd(value3, value2));
          return EnsureNotNull(GetArrayElement(array, 0, false)).get_N() * 7 + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndClosure() => Check(
        """
        sealed class V(int n)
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
            a = x + 3;
            return (int)f();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          a = null;
          b = null;
          $lambda$Run$0() {
            return V.op_BitwiseAnd(this.a, this.b);
          }
        }

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_BitwiseAnd(a, b) {
            return new V(EnsureNotNull(a).get_N() & EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure1_0;
          const value3 = V.op_Implicit(x);
          value4.a = value3;
          const value2 = V.op_Implicit(2);
          value4.b = value2;
          const value = V.op_Implicit(x + 3 | 0);
          value4.a = value;
          return V.op_Explicit(value4.$lambda$Run$0());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndChain() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_BitwiseAnd(a, b) {
            return new V(EnsureNotNull(a).get_N() & EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_BitwiseAnd(V.op_BitwiseAnd(value2, value), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AndNullable() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return EnsureNotNull(this)._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_BitwiseAnd(a, b) {
            return new V(EnsureNotNull(a).get_N() & EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const result = x >= 0 ? value : null;
          return V.op_BitwiseAnd(result, value2)?.get_N() ?? 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrBinary() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_BitwiseOr(a, b) {
            return new V(EnsureNotNull(a).get_N() | EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          return V.op_Explicit(V.op_BitwiseOr(V.op_Implicit(x), V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrLeft() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_BitwiseOr(a, b) {
            return new V(EnsureNotNull(a).get_N() | EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_BitwiseOr(V.op_Implicit(x), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrRight() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_BitwiseOr(a, b) {
            return new V(EnsureNotNull(a).get_N() | EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          V.op_Implicit(2);
          return V.op_Explicit(V.op_BitwiseOr(value, V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrCompound() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_BitwiseOr(a, b) {
            return new V(EnsureNotNull(a).get_N() | EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_BitwiseOr(value, V.op_Implicit(2));
          return EnsureNotNull(value).get_N() * 7 + EnsureNotNull(value2).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrArray() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_BitwiseOr(a, b) {
            return new V(EnsureNotNull(a).get_N() | EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const array = CreateArray(null, 2, "Probe/V", null);
          SetArrayElement(array, 0, value, false);
          SetArrayElement(array, 1, value2, false);
          const reference = GetArrayElementReference(array, 0, false, "Probe/V");
          const value3 = reference.get();
          reference.set(V.op_BitwiseOr(value3, value2));
          return EnsureNotNull(GetArrayElement(array, 0, false)).get_N() * 7 + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrClosure() => Check(
        """
        sealed class V(int n)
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
            a = x + 3;
            return (int)f();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          a = null;
          b = null;
          $lambda$Run$0() {
            return V.op_BitwiseOr(this.a, this.b);
          }
        }

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_BitwiseOr(a, b) {
            return new V(EnsureNotNull(a).get_N() | EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure1_0;
          const value3 = V.op_Implicit(x);
          value4.a = value3;
          const value2 = V.op_Implicit(2);
          value4.b = value2;
          const value = V.op_Implicit(x + 3 | 0);
          value4.a = value;
          return V.op_Explicit(value4.$lambda$Run$0());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrChain() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_BitwiseOr(a, b) {
            return new V(EnsureNotNull(a).get_N() | EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_BitwiseOr(V.op_BitwiseOr(value2, value), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task OrNullable() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return EnsureNotNull(this)._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_BitwiseOr(a, b) {
            return new V(EnsureNotNull(a).get_N() | EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const result = x >= 0 ? value : null;
          return V.op_BitwiseOr(result, value2)?.get_N() ?? 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorBinary() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_ExclusiveOr(a, b) {
            return new V(EnsureNotNull(a).get_N() ^ EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          return V.op_Explicit(V.op_ExclusiveOr(V.op_Implicit(x), V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorLeft() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_ExclusiveOr(a, b) {
            return new V(EnsureNotNull(a).get_N() ^ EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_ExclusiveOr(V.op_Implicit(x), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorRight() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_ExclusiveOr(a, b) {
            return new V(EnsureNotNull(a).get_N() ^ EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          V.op_Implicit(2);
          return V.op_Explicit(V.op_ExclusiveOr(value, V.op_Implicit(2)));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorCompound() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_ExclusiveOr(a, b) {
            return new V(EnsureNotNull(a).get_N() ^ EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_ExclusiveOr(value, V.op_Implicit(2));
          return EnsureNotNull(value).get_N() * 7 + EnsureNotNull(value2).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorArray() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_ExclusiveOr(a, b) {
            return new V(EnsureNotNull(a).get_N() ^ EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const array = CreateArray(null, 2, "Probe/V", null);
          SetArrayElement(array, 0, value, false);
          SetArrayElement(array, 1, value2, false);
          const reference = GetArrayElementReference(array, 0, false, "Probe/V");
          const value3 = reference.get();
          reference.set(V.op_ExclusiveOr(value3, value2));
          return EnsureNotNull(GetArrayElement(array, 0, false)).get_N() * 7 + 1 | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorClosure() => Check(
        """
        sealed class V(int n)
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
            a = x + 3;
            return (int)f();
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          a = null;
          b = null;
          $lambda$Run$0() {
            return V.op_ExclusiveOr(this.a, this.b);
          }
        }

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_ExclusiveOr(a, b) {
            return new V(EnsureNotNull(a).get_N() ^ EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value4 = new Probe$Closure1_0;
          const value3 = V.op_Implicit(x);
          value4.a = value3;
          const value2 = V.op_Implicit(2);
          value4.b = value2;
          const value = V.op_Implicit(x + 3 | 0);
          value4.a = value;
          return V.op_Explicit(value4.$lambda$Run$0());
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorChain() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return this._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_Explicit(v) {
            return EnsureNotNull(v).get_N();
          }
          static op_ExclusiveOr(a, b) {
            return new V(EnsureNotNull(a).get_N() ^ EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value2 = V.op_Implicit(x);
          const value = V.op_Implicit(2);
          return V.op_Explicit(V.op_ExclusiveOr(V.op_ExclusiveOr(value2, value), value));
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task XorNullable() => Check(
        """
        sealed class V(int n)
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
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class V {
          constructor(n) {
            RegisterType(this, ["Probe/V", "System.Object"], V.prototype, null);
            this._3Cn_3EP = n | 0;
          }
          _3Cn_3EP = 0;
          get_N() {
            return EnsureNotNull(this)._3Cn_3EP;
          }
          static op_Implicit(v) {
            return new V(v);
          }
          static op_ExclusiveOr(a, b) {
            return new V(EnsureNotNull(a).get_N() ^ EnsureNotNull(b).get_N());
          }
        }

        export function Run(x) {
          x |= 0;
          const value = V.op_Implicit(x);
          const value2 = V.op_Implicit(2);
          const result = x >= 0 ? value : null;
          return V.op_ExclusiveOr(result, value2)?.get_N() ?? 7;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
