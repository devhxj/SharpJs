using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ReceiverDispatchTests : SyntaxTest
{
    [Fact]
    public Task ClassCopy() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = a;
            int r = b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(c.Next(x), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassByValue() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Call(c), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassByRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(ref C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassReadonly() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(in C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassInterface() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value = c;
          return Math.imul(Math.imul(value.$i$Example_Probe_2FI$Next(1), 10) + value.$i$Example_Probe_2FI$Next(2) | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassInterfaceArgument() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(I b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Call(c), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(CreateReference(() => b, $v => {
            b = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Call(c), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassRefConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(ref T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassInConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(in T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          let value = b.get();
          return EnsureNotNull(CreateReference(() => value, $v => {
            value = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassBox() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = ((C)b).Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(CastClass(c, "Probe/C").Next(2), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassPattern() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          c.N = x | 0;
          const i = IsInstance(c, "Probe/I");
          return Math.imul((i ?? null) !== null && (value = i, 1) ? EnsureNotNull(value).$i$Example_Probe_2FI$Next(x) : 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ClassDynamic() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed class C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            dynamic b = a;
            int r = (int)b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(DynamicConvert(DynamicInvokeMember(c, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructCopy() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = a;
            int r = b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c3 = new C;
          c3.N = x | 0;
          const c = Clone(c3);
          let c2 = Clone(c);
          return Math.imul(c2.Next(x), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructByValue() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          return Math.imul(Call(Clone(c)), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructByRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(ref C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructReadonly() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(in C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructInterface() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          const value = Box("Probe/C", c, true);
          return Math.imul(Math.imul(value.$i$Example_Probe_2FI$Next(1), 10) + value.$i$Example_Probe_2FI$Next(2) | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructInterfaceArgument() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(I b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          return Math.imul(Call(Box("Probe/C", c, true)), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          return Math.imul(Call(Clone(c)), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructRefConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(ref T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructInConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(in T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructBox() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = ((C)b).Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxValue } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          c2 = Clone(UnboxValue(Box("Probe/C", c, true), "Probe/C"), c2);
          return Math.imul(c2.Next(2), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructPattern() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          let c2 = new C;
          c2.N = x | 0;
          const c = Clone(c2);
          const i = IsInstance(Box("Probe/C", c, true), "Probe/I");
          return Math.imul((i ?? null) !== null && (value = i, 1) ? EnsureNotNull(value).$i$Example_Probe_2FI$Next(x) : 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task StructDynamic() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            dynamic b = a;
            int r = (int)b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.N = $source.N;
            return $c;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.N = x | 0;
          let c = Clone(c2);
          return Math.imul(DynamicConvert(DynamicInvokeMember(Box("Probe/C", c, true), "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordCopy() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = a;
            int r = b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          return Math.imul(c.Next(x), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordByValue() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordByRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(ref C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordReadonly() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(in C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordInterface() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const value = c;
          return Math.imul(Math.imul(value.$i$Example_Probe_2FI$Next(1), 10) + value.$i$Example_Probe_2FI$Next(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordInterfaceArgument() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(I b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(CreateReference(() => b, $v => {
            b = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordRefConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(ref T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordInConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(in T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          let value = b.get();
          return EnsureNotNull(CreateReference(() => value, $v => {
            value = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordBox() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = ((C)b).Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          return Math.imul(CastClass(c, "Probe/C").Next(2), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordPattern() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          const i = IsInstance(c, "Probe/I");
          return Math.imul((i ?? null) !== null && (value = i, 1) ? EnsureNotNull(value).$i$Example_Probe_2FI$Next(x) : 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordDynamic() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        sealed record C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            dynamic b = a;
            int r = (int)b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new$db48b6597e68412d() {
            const $o = new C;
            $o.$ctor$db48b6597e68412d();
            return $o;
          }
          $ctor$db48b6597e68412d() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          const c = C.$new$db48b6597e68412d();
          c.set_N(x);
          return Math.imul(DynamicConvert(DynamicInvokeMember(c, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructCopy() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = a;
            int r = b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c3 = new C;
          c3.set_N(x);
          let c = Clone(c3);
          let c2 = Clone(c);
          return Math.imul(c2.Next(x), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructByValue() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(Clone(c)), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructByRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(ref C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructReadonly() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(in C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructInterface() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const value = Box("Probe/C", c, true);
          return Math.imul(Math.imul(value.$i$Example_Probe_2FI$Next(1), 10) + value.$i$Example_Probe_2FI$Next(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructInterfaceArgument() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(I b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(Box("Probe/C", c, true)), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(Clone(c)), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructRefConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(ref T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructInConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(in T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructBox() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = ((C)b).Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxValue } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          c2 = Clone(UnboxValue(Box("Probe/C", c, true), "Probe/C"), c2);
          return Math.imul(c2.Next(2), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructPattern() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const i = IsInstance(Box("Probe/C", c, true), "Probe/I");
          return Math.imul((i ?? null) !== null && (value = i, 1) ? EnsureNotNull(value).$i$Example_Probe_2FI$Next(x) : 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task RecordStructDynamic() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        record struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            dynamic b = a;
            int r = (int)b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.IEquatable<Probe/C>", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(DynamicConvert(DynamicInvokeMember(Box("Probe/C", c, true), "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyCopy() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = a;
            int r = b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(c.Next(x), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyByValue() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyByRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(ref C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyReadonly() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(in C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyInterface() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = c;
          return Math.imul(Math.imul(value.$i$Example_Probe_2FI$Next(1), 10) + value.$i$Example_Probe_2FI$Next(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyInterfaceArgument() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(I b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(CreateReference(() => b, $v => {
            b = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyRefConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(ref T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyInConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(in T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          let value = b.get();
          return EnsureNotNull(CreateReference(() => value, $v => {
            value = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyBox() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = ((C)b).Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(CastClass(c, "Probe/C").Next(2), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyPattern() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          c.set_N(x);
          const i = IsInstance(c, "Probe/I");
          return Math.imul((i ?? null) !== null && (value = i, 1) ? EnsureNotNull(value).$i$Example_Probe_2FI$Next(x) : 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PropertyDynamic() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            dynamic b = a;
            int r = (int)b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return EnsureNotNull(this).$backing$N;
          }
          set_N(value) {
            EnsureNotNull(this).$backing$N = value | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(DynamicConvert(DynamicInvokeMember(c, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyCopy() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = a;
            int r = b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c3 = new C;
          c3.set_N(x);
          let c = Clone(c3);
          let c2 = Clone(c);
          return Math.imul(c2.Next(x), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyByValue() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(Clone(c)), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyByRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(ref C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyReadonly() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(in C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyInterface() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const value = Box("Probe/C", c, true);
          return Math.imul(Math.imul(value.$i$Example_Probe_2FI$Next(1), 10) + value.$i$Example_Probe_2FI$Next(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyInterfaceArgument() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(I b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(Box("Probe/C", c, true)), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          return b.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(Clone(c)), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyRefConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(ref T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          return b.get().Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyInConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(in T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        function Call(b) {
          let c = Clone(b.get());
          return c.Next(2);
        }
        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(Call(CreateReference(() => c, $v => {
            c = Clone($v, c);
          })), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyBox() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = ((C)b).Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, UnboxValue } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          c2 = Clone(UnboxValue(Box("Probe/C", c, true), "Probe/C"), c2);
          return Math.imul(c2.Next(2), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyPattern() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone, EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          const i = IsInstance(Box("Probe/C", c, true), "Probe/I");
          return Math.imul((i ?? null) !== null && (value = i, 1) ? EnsureNotNull(value).$i$Example_Probe_2FI$Next(x) : 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ValuePropertyDynamic() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        struct C : I
        {
            public int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            dynamic b = a;
            int r = (int)b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Box, Clone } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.ValueType", "System.Object"], C.prototype, C.$copy);
          }
          $backing$N = 0;
          static $copy($source, $c) {
            $c ??= new C;
            $c.$backing$N = $source.$backing$N;
            return $c;
          }
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          let c2 = new C;
          c2.set_N(x);
          let c = Clone(c2);
          return Math.imul(DynamicConvert(DynamicInvokeMember(Box("Probe/C", c, true), "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorCopy() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = a;
            int r = b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(c.Next(x), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorByValue() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorByRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(ref C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorReadonly() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(in C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorInterface() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = c;
          return Math.imul(Math.imul(value.$i$Example_Probe_2FI$Next(1), 10) + value.$i$Example_Probe_2FI$Next(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorInterfaceArgument() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(I b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(CreateReference(() => b, $v => {
            b = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorRefConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(ref T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorInConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(in T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          let value = b.get();
          return EnsureNotNull(CreateReference(() => value, $v => {
            value = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorBox() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = ((C)b).Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(CastClass(c, "Probe/C").Next(2), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorPattern() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          c.set_N(x);
          const i = IsInstance(c, "Probe/I");
          return Math.imul((i ?? null) !== null && (value = i, 1) ? EnsureNotNull(value).$i$Example_Probe_2FI$Next(x) : 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task AccessorDynamic() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            int value;
            public int N { get => value + 1; set => this.value = value * 2; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            dynamic b = a;
            int r = (int)b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          value = 0;
          get_N() {
            return EnsureNotNull(this).value + 1 | 0;
          }
          set_N(value) {
            const value2 = Math.imul(value, 2);
            EnsureNotNull(this).value = value2 | 0;
          }
          Next(v) {
            const value2 = C.prototype.get_N.call(this) + v | 0;
            const value = value2;
            C.prototype.set_N.call(this, value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(DynamicConvert(DynamicInvokeMember(c, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryCopy() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = a;
            int r = b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          return Math.imul(c.Next(x), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryByValue() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          return Math.imul(Call(c), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryByRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(ref C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryReadonly() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(in C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryInterface() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          const value = c;
          return Math.imul(Math.imul(value.$i$Example_Probe_2FI$Next(1), 10) + value.$i$Example_Probe_2FI$Next(2) | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryInterfaceArgument() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(I b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          return Math.imul(Call(c), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(CreateReference(() => b, $v => {
            b = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          return Math.imul(Call(c), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryRefConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(ref T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryInConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(in T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          let value = b.get();
          return EnsureNotNull(CreateReference(() => value, $v => {
            value = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryBox() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = ((C)b).Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          return Math.imul(CastClass(c, "Probe/C").Next(2), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryPattern() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new(2);
          c.N = x | 0;
          const i = IsInstance(c, "Probe/I");
          return Math.imul((i ?? null) !== null && (value = i, 1) ? EnsureNotNull(value).$i$Example_Probe_2FI$Next(x) : 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task PrimaryDynamic() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C(int seed = 2) : I
        {
            public int N = seed;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            dynamic b = a;
            int r = (int)b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          N = 0;
          static $new(seed) {
            const $o = new C;
            $o.$ctor(seed);
            return $o;
          }
          $ctor(seed) {
            this.N = seed | 0;
          }
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          const c = C.$new(2);
          c.N = x | 0;
          return Math.imul(DynamicConvert(DynamicInvokeMember(c, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualCopy() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            var b = a;
            int r = b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(c.Next(x), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualByValue() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualByRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(ref C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualReadonly() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(in C b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualInterface() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          const value = c;
          return Math.imul(Math.imul(value.$i$Example_Probe_2FI$Next(1), 10) + value.$i$Example_Probe_2FI$Next(2) | 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualInterfaceArgument() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(I b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(CreateReference(() => b, $v => {
            b = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(Call(c), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualRefConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(ref T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualInConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(in T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          let value = b.get();
          return EnsureNotNull(CreateReference(() => value, $v => {
            value = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualBox() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = ((C)b).Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(CastClass(c, "Probe/C").Next(2), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualPattern() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          c.set_N(x);
          const i = IsInstance(c, "Probe/I");
          return Math.imul((i ?? null) !== null && (value = i, 1) ? EnsureNotNull(value).$i$Example_Probe_2FI$Next(x) : 0, 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task VirtualDynamic() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C : I
        {
            public virtual int N { get; set; }

            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C
            {
                N = x
            };
            dynamic b = a;
            int r = (int)b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C", "Probe/I", "System.Object"], C.prototype, null);
          }
          $backing$N = 0;
          get_N() {
            return this.$backing$N;
          }
          set_N(value) {
            this.$backing$N = value | 0;
          }
          Next(v) {
            const value2 = this.get_N() + v | 0;
            const value = value2;
            this.set_N(value2);
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.set_N(x);
          return Math.imul(DynamicConvert(DynamicInvokeMember(c, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null), 10) + c.get_N() | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericCopy() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            var b = a;
            int r = b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(c.Next(x), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericByValue() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(C<int> b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Call(c), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericByRef() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(ref C<int> b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericReadonly() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(in C<int> b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericInterface() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            I b = a;
            int r = b.Next(1) * 10 + b.Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          const value = c;
          return Math.imul(Math.imul(value.$i$Example_Probe_2FI$Next(1), 10) + value.$i$Example_Probe_2FI$Next(2) | 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericInterfaceArgument() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call(I b) => b.Next(2);

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Call(c), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = Call(a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(CreateReference(() => b, $v => {
            b = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(Call(c), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericRefConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(ref T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = Call(ref a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          return EnsureNotNull(b.get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericInConstrained() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        static int Call<T>(in T b)
            where T : I => b.Next(2);

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            int r = Call(in a);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CreateReference, EnsureNotNull } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        function Call(b) {
          let value = b.get();
          return EnsureNotNull(CreateReference(() => value, $v => {
            value = $v;
          }).get()).$i$Example_Probe_2FI$Next(2);
        }
        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          let value = c;
          return Math.imul(Call(CreateReference(() => value, $v => {
            value = $v;
          })), 10) + EnsureNotNull(value).N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericBox() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            object b = a;
            int r = ((C<int>)b).Next(2);
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { CastClass } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(CastClass(c, "Probe/C<System.Int32>").Next(2), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericPattern() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            object b = a;
            int r = b is I item ? item.Next(x) : 0;
            return r * 10 + a.N;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$Example_Probe_2FI$Next($a0) {
            return this.Next($a0);
          }
        }

        export function Run(x) {
          x = x | 0;
          let value;
          const c = C.$new();
          c.N = x | 0;
          const i = IsInstance(c, "Probe/I");
          return Math.imul((i ?? null) !== null && (value = i, 1) ? EnsureNotNull(value).$i$Example_Probe_2FI$Next(x) : 0, 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task GenericDynamic() => Check(
        """
        interface I
        {
            int Next(int v);
        }

        class C<T> : I
        {
            public int N;
            public T Data;
            public int Next(int v)
            {
                return N += v;
            }

            public int this[int i] { get => N + i; set => N = value - i; }
        }

        public static int Run(int x)
        {
            var a = new C<int>
            {
                N = x
            };
            dynamic b = a;
            int r = (int)b.Next(x);
            return r * 10 + a.N;
        }
        """,
        """
        import { DynamicConvert, DynamicInvokeMember, DynamicRegisterMember } from "./bcl/DynamicModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class C {
          constructor() {
            RegisterType(this, ["Probe/C<System.Int32>", "Probe/I", "System.Object"], C.prototype, null, "Probe/C<int32>");
          }
          Data = 0;
          N = 0;
          Next(v) {
            const value2 = this.N + v | 0;
            const value = value2;
            this.N = value2 | 0;
            return value;
          }
          static $new() {
            const $o = new C;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
        }

        DynamicRegisterMember(C.prototype, 1708, "Next", "Next", 1, null, ["System.Int32"], [1], "System.Int32", [["System.Byte", "System.Char", "System.Int16", "System.SByte", "System.UInt16"]], null, null, false);

        export function Run(x) {
          x = x | 0;
          const c = C.$new();
          c.N = x | 0;
          return Math.imul(DynamicConvert(DynamicInvokeMember(c, "Next", null, null, [x], ["System.Int32"], null), "System.Int32", 16, 1, null), 10) + c.N | 0;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
